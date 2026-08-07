using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBTestAppointments
    {
        public static int AddNewTestAppointment(int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, decimal paidFees, int createdByUserID)
        {
            int newTestAppointmentID = -1;

            string query = @"
                INSERT INTO TestAppointments (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked)
                VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserID, 0);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
                        command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
                        command.Parameters.AddWithValue("@PaidFees", paidFees);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newTestAppointmentID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new test appointment: " + ex.Message);
                newTestAppointmentID = -1;
            }

            return newTestAppointmentID;
        }

        public static DataTable GetTestAppointments(int localDrivingLicenseApplicationID, int testTypeID)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT TestAppointmentID AS [Appointment ID],
                       AppointmentDate AS [Appointment Date],
                       PaidFees AS [Paid Fees],
                       IsLocked AS [Is Locked]
                FROM TestAppointments
                WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                AND TestTypeID = @TestTypeID
                ORDER BY AppointmentDate;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);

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
                Console.WriteLine("Error retrieving test appointments: " + ex.Message);
                dt = null;
            }

            return dt;
        }

        public static bool FindByID(int testAppointmentID, ref int testTypeID, ref int localDrivingLicenseApplicationID, ref DateTime appointmentDate, ref decimal paidFees, ref int createdByUserID, ref bool isLocked)
        {
            bool isFound = false;

            string query = @"SELECT TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked
                            FROM TestAppointments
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
                                testTypeID = Convert.ToInt32(reader["TestTypeID"]);
                                localDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                                appointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                                paidFees = Convert.ToDecimal(reader["PaidFees"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isLocked = Convert.ToBoolean(reader["IsLocked"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding test appointment: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static bool LockAppointment(int testAppointmentID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE TestAppointments SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error locking appointment: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }

        public static int GetPassedTestsCount(int localDrivingLicenseApplicationID)
        {
            int passedTests = 0;

            string query = @"
                SELECT COUNT(DISTINCT TA.TestTypeID)
                FROM TestAppointments TA
                INNER JOIN Tests T ON TA.TestAppointmentID = T.TestAppointmentID
                WHERE TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                AND T.TestResult = 1;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            passedTests = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting passed tests count: " + ex.Message);
            }

            return passedTests;
        }

        public static bool HasPassedTest(int localDrivingLicenseApplicationID, int testTypeID)
        {
            bool hasPassed = false;

            string query = @"
                SELECT COUNT(*)
                FROM TestAppointments TA
                INNER JOIN Tests T ON TA.TestAppointmentID = T.TestAppointmentID
                WHERE TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                AND TA.TestTypeID = @TestTypeID
                AND T.TestResult = 1;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);

                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        hasPassed = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking passed test: " + ex.Message);
            }

            return hasPassed;
        }

        public static bool HasActiveAppointment(int localDrivingLicenseApplicationID, int testTypeID)
        {
            bool hasActive = false;

            string query = @"
                SELECT COUNT(*)
                FROM TestAppointments
                WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                AND TestTypeID = @TestTypeID
                AND IsLocked = 0;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
                        command.Parameters.AddWithValue("@TestTypeID", testTypeID);

                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        hasActive = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking active appointment: " + ex.Message);
            }

            return hasActive;
        }

        public static bool UpdateTestAppointmentDate(int testAppointmentID, DateTime newDate)
        {
            int rowsAffected = 0;
            string query = @"UPDATE TestAppointments 
                     SET AppointmentDate = @NewDate 
                     WHERE TestAppointmentID = @TestAppointmentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
                        command.Parameters.AddWithValue("@NewDate", newDate);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating appointment date: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }
    }
}