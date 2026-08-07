using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBTests
    {
        public static int AddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int newTestID = -1;

            string query = @"
                INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
                        command.Parameters.AddWithValue("@TestResult", testResult ? 1 : 0);
                        command.Parameters.AddWithValue("@Notes", notes);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newTestID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new test: " + ex.Message);
                newTestID = -1;
            }

            return newTestID;
        }

        public static bool FindByID(int testID, ref int testAppointmentID, ref bool testResult, ref string notes, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT TestAppointmentID, TestResult, Notes, CreatedByUserID
                            FROM Tests
                            WHERE TestID = @TestID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestID", testID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                testAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                                testResult = Convert.ToInt32(reader["TestResult"]) == 1;
                                notes = reader["Notes"].ToString();
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding test: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static bool FindByTestAppointmentID(int testAppointmentID, ref int testID, ref bool testResult, ref string notes, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT TestID, TestResult, Notes, CreatedByUserID
                            FROM Tests
                            WHERE TestAppointmentID = @TestAppointmentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                testID = Convert.ToInt32(reader["TestID"]);
                                testResult = Convert.ToInt32(reader["TestResult"]) == 1;
                                notes = reader["Notes"].ToString();
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding test by appointment: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }
    }
}