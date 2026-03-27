using DataBaseAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ClientDataAccessLayer
{
    public class clsClientDataAccessLayer
    {
        public static bool FindClientByAccountNumber(string AccountNumber)
        {
            bool Finde=false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select * from Client
                            where AcountNumber=@AccountNumber";
            SqlCommand command = new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@AccountNumber",AccountNumber);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Finde = true;


                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {  connection.Close(); }
            return Finde;
        }

        public static bool PhoneIsExiste(string Phone)
        {
            bool Finde = false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select * from People
                            where Phone=@Phone";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Phone", Phone);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                Finde = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }
            return Finde;
        }

        public static int GetActiveClients()
        {
            int NumberActiveClient = 0;
            SqlConnection connection =new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select Count(*)  from Client"; 
               
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                NumberActiveClient = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return NumberActiveClient;
        }

        public static float GetTotalBalaces()
        {
            float TotalBalances = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = "select sum(AcountBalance)  from Client";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if(result != DBNull.Value)
                {
                    TotalBalances = Convert.ToSingle(result);
                }
                else
                {
                    TotalBalances = 0;
                }
                
                
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return TotalBalances;
        }

        public static DataTable GetAllClientsInfo()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select ClientID,AcountNumber,FirstName,LastName,Email,Phone,DateOfBirth,Address,ClientPassword,AcountBalance
                        from Client join People on Client.PeopleID=People.PeopleID";
            SqlCommand command = new SqlCommand(query,connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch(Exception ex)
            {

            }
            finally { connection.Close(); }
            return dt;

        }

        public static DataTable SearchClientByAcountNumber(string AcountNumber)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select ClientID,AcountNumber,FirstName,LastName,Email,Phone,DateOfBirth,Address,ClientPassword,AcountBalance
                        from Client join People on Client.PeopleID=People.PeopleID
                            where AcountNumber like @AcountNumber ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AcountNumber", "%"+AcountNumber+"%");
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);

                }
                reader.Close();

            }
            catch (Exception ex)
            {

            }
            finally { connection.Close(); }
            return dt;

        }

        public static bool GetClientInfoByAcountNumber(ref int ClientID,ref int PeopleID, string AcountNumber, ref string FirstName, ref string LastName, ref string Email,
       ref string Phone, ref string Address,ref float Accountbalance, ref string ClientPassword, ref DateTime DateOfBirth)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select ClientID,People.PeopleID,AcountNumber,FirstName,LastName,Email,Phone,DateOfBirth,Address,ClientPassword,AcountBalance
                        from Client join People on Client.PeopleID=People.PeopleID
                            where AcountNumber like @AcountNumber ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AcountNumber", AcountNumber );
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    ClientID = (int)reader["ClientID"];
                    PeopleID = (int)reader["PeopleID"];
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Address = (string)reader["Address"];
                    ClientPassword = (string)reader["ClientPassword"];
                    Accountbalance = Convert.ToSingle(reader["AcountBalance"]); 
                    
                }
                reader.Close();

            }
            catch (Exception ex)
            {

            }
            finally { connection.Close(); }
            return IsFound;

        }

        public static int AddNewPeople(string FirstName, string LastName, DateTime DateOfBirth, string Phone,
             string Email, string Address)
        {
            int PeopleID = -1;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Insert into People Values(@FirstName,@LastName,@DateOfBirth,
                        @Phone,@Email,@Address);
                        SElECT SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Address", Address);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertID))
                {
                    PeopleID = insertID;
                }
            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }
            return PeopleID;
        }

        public static bool DeletePeople(int PeopleID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Delete From People
                            where PeopleID=@PeopleID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PeopleID", PeopleID);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

        public static bool UpdateClient(string AccountNumber,int PeopleID,int ClientID, string FirstName, string LastName, DateTime DateOfBirth, string Phone,
             string Email, string Address,string ClientPassword,float AccountBalance)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Update People set 
                             FirstName=@FirstName,
                             LastName=@LastName,
                             Phone=@Phone,
                             Email=@Email,
                             Address=@Address,
                             DateOfBirth=@DateOfBirth
                             where PeopleID=@PeopleID;
                             Update Client set 
                             ClientPassword=@ClientPassword,
                             AcountBalance=@AcountBalance
                             where AcountNumber=@AcountNumber;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@PeopleID", PeopleID);
            command.Parameters.AddWithValue("@ClientPassword", ClientPassword);
            command.Parameters.AddWithValue("@AcountBalance", AccountBalance);
            command.Parameters.AddWithValue("@AcountNumber", AccountNumber);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                
            }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

        public static int AddNewClient(int PeopleID,string AccountNumber,string ClientPassword,float AccountBalnce)
        {
            int ClientID = -1;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Insert into Client Values(@PeopleID,@AcountNumber,@ClientPassword,@AcountBalance);
                        SElECT SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PeopleID", PeopleID);
            command.Parameters.AddWithValue("@AcountNumber", AccountNumber);
            command.Parameters.AddWithValue("@ClientPassword", ClientPassword);
            command.Parameters.AddWithValue("@AcountBalance", AccountBalnce);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertID))
                {
                    PeopleID = insertID;
                }
            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }
            return PeopleID;
        }

        public static bool DeleteClient(int ClientID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Delete From Client 
                            where ClientID=@ClientID";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClientID", ClientID);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

        public static DataTable GetTransactionLog()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select Users.UserName As LogUserName, TransactionLog.AcountNumber,ProcessDate,FinancialProcsess,FinancialAmont,AcountTransferTo
                            from TransactionLog join Users on LogUserID=UserID
                            join Client on TransactionLog.AcountNumber=Client.AcountNumber";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {

            }
            finally { connection.Close(); }
            return dt;
        }

        public static bool SetTransaction(string TransactionName,int LogUserID,string AccountNumber,float Amount ,string AccountTransferTo)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Insert into TransactionLog Values(@LogUserID,@ProcessDate,@FinancialProcsess,@FinancialAmont,@AcountTransferTo,@AcountNumber)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LogUserID", LogUserID);
            command.Parameters.AddWithValue("@ProcessDate", DateTime.Now);
            command.Parameters.AddWithValue("@FinancialProcsess",TransactionName );
            command.Parameters.AddWithValue("@FinancialAmont", Amount);
            command.Parameters.AddWithValue("@AcountTransferTo", AccountTransferTo);
            command.Parameters.AddWithValue("@AcountNumber", AccountNumber);

            try
            {
                connection.Open();
                RowsAffected= command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                
            }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

    }
}

