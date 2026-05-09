using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows;
using System.Windows.Forms;
using System.Data.SqlClient;

using System.IO;

namespace sampleproject

{
    public class CML
    {
        // public static SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["constring"]);// @"Provider=Microsoft.ACE.Sql.12.0;Data Source=|Data Directory|/Emp_Salary.accdb;");//Jet Sql:Database Password=password;");

        public static SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=bloodbankproject;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");


        public static string Getmonth(DateTime mm)
        {
            // String[] mmNum = mm.Contains('/') ? mm.Split('/') : mm.Split('-');
            String[] monthName = new String[] { "", "JAN", "FEB", "MAR", "APR", "MAY", "JUNE", "JULY", "AUG", "SEP", "OCT", "NOV", "DEC" };
            String date = monthName[mm.Month] + "," + mm.Year;

            return date;

        }
        public static string NumberToWords(Int64 number)
        {
            if (number == 0)
                return "Zero";

            if (number < 0)
                return "minus " + NumberToWords(Math.Abs(number));

            string words = "";
            if (number / 10000000 > 0)
            {
                words += NumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;

            }
            if ((number / 100000) > 0)
            {
                words += NumberToWords(number / 100000) + " Lakh ";
                number %= 100000;
            }

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += "And ";

                var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + unitsMap[number % 10];
                }
            }
            //words += " Only";
            return words;
        }



        static SqlDataAdapter da = null;
        static SqlCommand cmd = null;
        static DataSet ds = null;


        public static void BindToComboBox(ComboBox cmb, DataSet ds)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = new BindingSource(ds.Tables[0], null);
                cmb.DisplayMember = ds.Tables[0].Columns[0].ColumnName;
                cmb.ValueMember = ds.Tables[0].Columns[0].ColumnName;
                cmb.SelectedIndex = 0;
            }
            else
            {
                cmb.DataSource = null;
            }
        }
        public static double DateDiff(DateTime d1, DateTime d2)
        {
            TimeSpan t = (d1 - d2);

            Double diff = t.TotalDays;
            return diff;

        }
        public static DataSet ExecuteDataset(string qry)
        {
            //SqlDataAdapter da = null;
            con.Close();
            con.Open();
            cmd = new SqlCommand(qry, con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public static void FillDataSet(string qry, DataSet ds, string tableName)
        {
            con.Close();
            con.Open();

            try
            {
                cmd = new SqlCommand(qry, con);
                da = new SqlDataAdapter(cmd);

                da.Fill(ds.Tables[tableName]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "!Reset Data and try again");
            }


        }
        public static int ExecuteInsert(string str)
        {
            int res;
            con.Close();
            con.Open();
            cmd = new SqlCommand(str, con);
            res = cmd.ExecuteNonQuery();

            return res;
        }
        public static int ExecuteUpdate(string stmt)
        {
            int res;
            con.Close();
            con.Open();
            cmd = new SqlCommand(stmt, con);
            res = cmd.ExecuteNonQuery();
            return res;

        }
        public static object ExecuteScalarVal(String stmt)
        {
            con.Close();
            con.Open();
            cmd = new SqlCommand(stmt, con);
            Object ob = cmd.ExecuteScalar();
            return ob;
        }
        public static SqlDataReader ExecuteReaderVal(string stmt)
        {
            con.Close();
            con.Open();
            cmd = new SqlCommand(stmt, con);
            SqlDataReader dr = cmd.ExecuteReader();
            return dr;

        }

    }

}

