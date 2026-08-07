using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBUser
    {
        public static bool ValidateLoginUser(string userName, string password)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "SELECT IsActive FROM Users WHERE UserName = @UserName AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Password", password);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToBoolean(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Login DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
            return false;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    SELECT 
                        U.UserID,
                        U.PersonID,
                        P.FirstName + ' ' + P.SecondName + ' ' + P.ThirdName + ' ' + P.LastName AS FullName,
                        U.UserName,
                        U.IsActive
                    FROM Users U
                    INNER JOIN People P ON U.PersonID = P.PersonID
                    WHERE U.IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dtUsers.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("GetAllUsers DB Error: " + ex.Message);
                    }
                }
            }

            return dtUsers;
        }

        public static bool IsUserNameExists(string userName)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", userName);

                    try
                    {
                        conn.Open();
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("IsUserNameExists DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        public static int AddNewUser(int personID, string userName, string password, bool isActive)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    INSERT INTO Users (PersonID, UserName, Password, IsActive)
                    VALUES (@PersonID, @UserName, @Password, @IsActive);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personID);
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("AddNewUser DB Error: " + ex.Message);
                        return -1;
                    }
                }
            }
            return -1;
        }

        public static bool DeactivateUser(int userID)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "UPDATE Users SET IsActive = 0 WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("DeactivateUser DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        public static bool ChangePassword(int userID, string currentPassword, string newPassword)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                // First verify current password
                string verifyQuery = "SELECT COUNT(*) FROM Users WHERE UserID = @UserID AND Password = @CurrentPassword";

                using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                {
                    verifyCmd.Parameters.AddWithValue("@UserID", userID);
                    verifyCmd.Parameters.AddWithValue("@CurrentPassword", currentPassword);

                    try
                    {
                        conn.Open();
                        int count = (int)verifyCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            // Current password is incorrect
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("ChangePassword Verify DB Error: " + ex.Message);
                        return false;
                    }
                }

                conn.Close();

                // Update to new password
                string updateQuery = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@UserID", userID);
                    updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);

                    try
                    {
                        conn.Open();
                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("ChangePassword Update DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        public static bool FindByID(int userID, ref string userName, ref int personID, ref bool isActive)
        {
            bool isFound = false;
            string query = "SELECT UserName, PersonID, IsActive FROM Users WHERE UserID = @UserID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userName = reader["UserName"].ToString();
                                personID = Convert.ToInt32(reader["PersonID"]);
                                isActive = Convert.ToBoolean(reader["IsActive"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding user: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }
    }
}