using DataBaseAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace UserDataAccessLayer
{
    public class clsUserDataAccessLayer
    {
        public static bool FindUserByUserName(string UserName)
        {
            bool Finde = false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select * from Users
                            where UserName=@UserName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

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
            { connection.Close(); }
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

        public static int GetAllUsers()
        {
            int NumberAllUsers = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select Count(*)  from Users";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                NumberAllUsers = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return NumberAllUsers;
        }

        public static DataTable GetAllUsersInfo()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Select UserID,UserName,UserPassword,FirstName,LastName,Email,Phone,Permissions
                        from Users join People on Users.PeopleID=People.PeopleID";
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

        public static DataTable SearchUsersByUserName(string UserName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Select UserID,UserName,UserPassword,FirstName,LastName,Email,Phone,Permissions
                        from Users join People on Users.PeopleID=People.PeopleID
                            where UserName like @UserName ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName","%"+ UserName + "%");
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

        public static bool GetUserInfoByUserName(ref int UserID, ref int PeopleID, string UserName, ref string FirstName,
            ref string LastName, ref string Email,  ref string Phone, ref string Address,ref int Permissions,
            ref string UserPassword, ref DateTime DateOfBirth)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select UserID,People.PeopleID,UserName,FirstName,LastName,Email,Phone,DateOfBirth,Address,UserPassword,Permissions
                        from Users join People on Users.PeopleID=People.PeopleID
                            where UserName like @UserName ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    UserID = (int)reader["UserID"];
                    PeopleID = (int)reader["PeopleID"];
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Address = (string)reader["Address"];
                    UserPassword = (string)reader["UserPassword"];
                    Permissions = (int)reader["Permissions"];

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

        public static bool UpdateUser(string UserName, int PeopleID, int UserID, string FirstName, 
            string LastName, DateTime DateOfBirth, string Phone,
             string Email, string Address, string UserPassword,int Permissions)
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
                             Update Users set 
                             UserPassword=@UserPassword,
                             Permissions=@Permissions
                             where UserName=@UserName;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@PeopleID", PeopleID);
            command.Parameters.AddWithValue("@UserPassword", UserPassword);
            command.Parameters.AddWithValue("@Permissions", Permissions);
            command.Parameters.AddWithValue("@UserName", UserName);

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

        public static int AddNewUser(int PeopleID, string UserName, string UserPassword, int Permissions)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Insert into Users Values(@PeopleID,@UserName,@UserPassword,@Permissions);
                        SElECT SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PeopleID", PeopleID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@UserPassword", UserPassword);
            command.Parameters.AddWithValue("@Permissions",Permissions);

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

        public static bool DeleteUser(int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Delete From Users 
                            where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

        public static DataTable GetUserLoginLog()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select LogUserID,UserName as LogUserName,PERMISSIONS as UserPermissions,LogDate
                            from LoginLog join Users on LogUserID=users.UserID";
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

        public static bool LogIn(string UserName,string Password)
        {
            bool Finde = false;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"select * from Users where UserName= @UserName and UserPassword= @Password";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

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

        public static bool SetLogin(int LogUserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataBaseAccess.ConnectionString);
            string query = @"Insert into LoginLog Values(@LogUserID,@LogDate)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LogUserID", LogUserID);
            command.Parameters.AddWithValue("@LogDate", DateTime.Now);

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


    }

   
}
