// Fawz Manzoor 4/17/26
using System;
using Microsoft.Data.SqlClient;
using System.IO;

class Program
{
    static string connectionString =
        "Server=.;Database=SalesComp;Trusted_Connection=True;";

    static void Main(string[] args)
    {
        GenerateReport1();
        GenerateReport2();
        GenerateReport3();
        GenerateReport4();
        GenerateReport5();

        Console.WriteLine("All reports generated.");
    }

    
    static void GenerateReport1()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = @"
            SELECT 
                C.C_CODE, C.C_FNAME, C.C_LNAME,
                I.INV_NUMBER,
                SUM(L.LINE_UNITS * L.LINE_PRICE) AS TOTAL
            FROM CUSTOMER C
            JOIN INVOICE I ON C.C_CODE = I.C_CODE
            JOIN LINE L ON I.INV_NUMBER = L.INV_NUMBER
            GROUP BY C.C_CODE, C.C_FNAME, C.C_LNAME, I.INV_NUMBER
            ORDER BY C.C_CODE";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            StreamWriter writer = new StreamWriter("Report1.txt");

            writer.WriteLine("INVOICE TOTALS PER INVOICE AND CUSTOMER");
            writer.WriteLine("Code First Last Invoice Total");

            decimal grandTotal = 0;

            while (reader.Read())
            {
                decimal total = Convert.ToDecimal(reader["TOTAL"]);
                grandTotal += total;

                writer.WriteLine(
                    $"{reader["C_CODE"],-6} {reader["C_FNAME"],-10} {reader["C_LNAME"],-10} {reader["INV_NUMBER"],-8} {total,10:F2}");
            }

            writer.WriteLine($"TOTALS: {grandTotal:F2}");

            writer.Close();
            reader.Close();
        }
    }

    
    static void GenerateReport2()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = @"
            SELECT 
                I.INV_NUMBER,
                L.LINE_NUMBER,
                P.P_CODE,
                P.P_DESCRIPT,
                L.LINE_UNITS,
                L.LINE_PRICE,
                (L.LINE_UNITS * L.LINE_PRICE) AS TOTAL
            FROM INVOICE I
            JOIN LINE L ON I.INV_NUMBER = L.INV_NUMBER
            JOIN PRODUCT P ON L.P_CODE = P.P_CODE
            WHERE I.C_CODE = 10011
            ORDER BY I.INV_NUMBER";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            StreamWriter writer = new StreamWriter("Report2.txt");

            writer.WriteLine("INVOICES FOR CUSTOMER 10011");
            writer.WriteLine("INV LINE CODE DESCRIPTION UNITS PRICE TOTAL");

            int totalUnits = 0;
            decimal totalPrice = 0;
            decimal grandTotal = 0;

            while (reader.Read())
            {
                int units = Convert.ToInt32(reader["LINE_UNITS"]);
                decimal price = Convert.ToDecimal(reader["LINE_PRICE"]);
                decimal total = Convert.ToDecimal(reader["TOTAL"]);

                totalUnits += units;
                totalPrice += price;
                grandTotal += total;

                writer.WriteLine(
                    $"{reader["INV_NUMBER"],-5} {reader["LINE_NUMBER"],-4} {reader["P_CODE"],-10} {reader["P_DESCRIPT"],-30} {units,5} {price,8:F2} {total,10:F2}");
            }

            writer.WriteLine($"TOTALS: {totalUnits} {totalPrice:F2} {grandTotal:F2}");

            writer.Close();
            reader.Close();
        }
    }

    
    static void GenerateReport3()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = @"
            SELECT 
                V_CODE, V_NAME, V_CONTACT, V_PHONE, V_STATE
            FROM VENDOR
            WHERE V_AREACODE = '615' OR V_STATE = 'TN'";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            StreamWriter writer = new StreamWriter("Report3.txt");

            writer.WriteLine("VENDORS IN TN OR AREA CODE 615");
            writer.WriteLine("CODE NAME CONTACT PHONE STATE");

            while (reader.Read())
            {
                writer.WriteLine(
                    $"{reader["V_CODE"],-6} {reader["V_NAME"],-20} {reader["V_CONTACT"],-12} {reader["V_PHONE"],-12} {reader["V_STATE"],-5}");
            }

            writer.Close();
            reader.Close();
        }
    }

    
    static void GenerateReport4()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = @"
            SELECT 
                P_CODE, P_DESCRIPT, P_INDATE, P_QOH, P_MIN
            FROM PRODUCT
            WHERE P_QOH <= P_MIN + 5";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            StreamWriter writer = new StreamWriter("Report4.txt");

            writer.WriteLine("PRODUCTS NEAR MINIMUM LEVEL");
            writer.WriteLine("CODE DESCRIPTION DATE QOH MIN");

            while (reader.Read())
            {
                writer.WriteLine(
                    $"{reader["P_CODE"],-10} {reader["P_DESCRIPT"],-30} {Convert.ToDateTime(reader["P_INDATE"]).ToShortDateString(),-12} {reader["P_QOH"],5} {reader["P_MIN"],5}");
            }

            writer.Close();
            reader.Close();
        }
    }

    
    static void GenerateReport5()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = @"
            SELECT 
                P_CODE, P_DESCRIPT, P_INDATE, P_QOH
            FROM PRODUCT
            WHERE P_CODE NOT IN (SELECT DISTINCT P_CODE FROM LINE)
            ORDER BY P_DESCRIPT";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            StreamWriter writer = new StreamWriter("Report5.txt");

            writer.WriteLine("PRODUCTS NOT SOLD");
            writer.WriteLine("CODE DESCRIPTION DATE QOH");

            while (reader.Read())
            {
                writer.WriteLine(
                    $"{reader["P_CODE"],-10} {reader["P_DESCRIPT"],-30} {Convert.ToDateTime(reader["P_INDATE"]).ToShortDateString(),-12} {reader["P_QOH"],5}");
            }

            writer.Close();
            reader.Close();
        }
    }
}

