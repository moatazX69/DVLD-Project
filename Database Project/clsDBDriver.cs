using System;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBDriver
    {
        public static int AddNewDriver(int personID, int createdByUserID)
        {
            int newDriverID = -1;

            string query = @"
                INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate)
                VALUES (@PersonID, @CreatedByUserID, @CreatedDate);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", personID);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
                        command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newDriverID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new driver: " + ex.Message);
            }

            return newDriverID;
        }

        // NEW: Find driver by Person ID
        public static bool FindByPersonID(int personID, ref int driverID, ref int createdByUserID, ref DateTime createdDate)
        {
            bool isFound = false;

            string query = @"
                SELECT DriverID, CreatedByUserID, CreatedDate
                FROM Drivers
                WHERE PersonID = @PersonID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", personID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                driverID = Convert.ToInt32(reader["DriverID"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding driver by person ID: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // NEW: Find driver by Driver ID
        public static bool FindByID(int driverID, ref int personID, ref int createdByUserID, ref DateTime createdDate)
        {
            bool isFound = false;

            string query = @"
                SELECT PersonID, CreatedByUserID, CreatedDate
                FROM Drivers
                WHERE DriverID = @DriverID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DriverID", driverID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                personID = Convert.ToInt32(reader["PersonID"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding driver by ID: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }
    }
}