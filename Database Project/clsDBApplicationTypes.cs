using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBApplicationTypes
    {
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT 
                                ApplicationTypeID AS ID,
                                ApplicationTypeTitle AS Title,
                                ApplicationFees AS Fees
                              FROM ApplicationTypes
                              ORDER BY ApplicationTypeID;";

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
                Console.WriteLine("Error retrieving application types: " + ex.Message);
                dt = null;
            }

            return dt;
        }

        public static bool UpdateApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            int rowsAffected = 0;

            string query = @"UPDATE ApplicationTypes 
                      SET ApplicationTypeTitle = @ApplicationTypeTitle,
                          ApplicationFees = @ApplicationFees
                      WHERE ApplicationTypeID = @ApplicationTypeID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
                        command.Parameters.AddWithValue("@ApplicationTypeTitle", applicationTypeTitle);
                        command.Parameters.AddWithValue("@ApplicationFees", applicationFees);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating application type: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }

        // NEW: Find application type by ID
        public static bool FindByID(int applicationTypeID, ref string applicationTypeTitle, ref decimal applicationFees)
        {
            bool isFound = false;

            string query = @"SELECT ApplicationTypeTitle, ApplicationFees 
                             FROM ApplicationTypes 
                             WHERE ApplicationTypeID = @ApplicationTypeID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationTypeTitle = reader["ApplicationTypeTitle"].ToString();
                                applicationFees = Convert.ToDecimal(reader["ApplicationFees"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding application type: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }
    }
}