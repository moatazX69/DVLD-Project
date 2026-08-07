using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBTestTypes
    {
        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT 
                                TestTypeID AS ID,
                                TestTypeTitle AS Title,
                                TestTypeDescription AS Description,
                                TestTypeFees AS Fees
                              FROM TestTypes
                              ORDER BY TestTypeID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving test types: " + ex.Message);
                dt = null;
            }

            return dt;
        }

        public static bool UpdateTestType(int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
        {
            int rowsAffected = 0;

            string query = @"UPDATE TestTypes 
                      SET TestTypeTitle = @TestTypeTitle,
                          TestTypeDescription = @TestTypeDescription,
                          TestTypeFees = @TestTypeFees
                      WHERE TestTypeID = @TestTypeID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);
                        command.Parameters.AddWithValue("@TestTypeTitle", testTypeTitle);
                        command.Parameters.AddWithValue("@TestTypeDescription", testTypeDescription);
                        command.Parameters.AddWithValue("@TestTypeFees", testTypeFees);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating test type: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }

        public static bool FindByID(int testTypeID, ref string testTypeTitle, ref string testTypeDescription, ref decimal testTypeFees)
        {
            bool isFound = false;

            string query = @"SELECT TestTypeTitle, TestTypeDescription, TestTypeFees 
                             FROM TestTypes 
                             WHERE TestTypeID = @TestTypeID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                testTypeTitle = reader["TestTypeTitle"].ToString();
                                testTypeDescription = reader["TestTypeDescription"].ToString();
                                testTypeFees = Convert.ToDecimal(reader["TestTypeFees"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding test type: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }
    }
}