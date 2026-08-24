using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EmployeeDetails
{
    class User
    {
        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public int ValidateLogin(string username, string password)
        {
            int userId = 0;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                string query = "SELECT UserID FROM dbo.Users WHERE Username = @username AND Password = @password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        userId = Convert.ToInt32(result);
                }
            }
            return userId;
        }

        public bool UsernameExists(string username)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool RegisterUser(string username, string password)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                string query = "INSERT INTO dbo.Users (Username, Password) VALUES (@username, @password)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    rows = cmd.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }
    }
}