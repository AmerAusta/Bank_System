using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DataCurrencyLayer
{
    public class clsDataCurrencyLayer
    {
        public static DataTable GetAllCurrencyCountry()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = "select Country from Currencies";
            SqlCommand command= new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    table.Load(reader);
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return table;
        }

        public static bool GetCurrencyByCountryName(ref int CurrencyID, string Country, ref string CurrencyName,
       ref decimal CurrencyAgainstTheDollar)
        {
            bool IsFound=false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = "Select * From Currencies where Country=@Country";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Country", Country);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    CurrencyID = (int) reader["CurrencyID"];
                    CurrencyName = (string)reader["CurrencyName"];
                    CurrencyAgainstTheDollar = Convert.ToDecimal( reader["CurrencyAgainstTheDollar"]);
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return IsFound;

        }

    }
        
   
}
