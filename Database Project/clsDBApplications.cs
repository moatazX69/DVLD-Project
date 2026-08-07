using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBApplications
    {
        // Add new application and return the new ApplicationID (SCOPE_IDENTITY)
        public static int AddNewApplication(int applicantPersonID, DateTime applicationDate,
            int applicationTypeID, int applicationStatus, DateTime lastStatusDate,
            decimal paidFees, int createdByUserID)
        {
            int newApplicationID = -1;

            string query = @"
                INSERT INTO Applications (
                    ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                    ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID
                )
                VALUES (
                    @ApplicantPersonID, @ApplicationDate, @ApplicationTypeID,
                    @ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID
                );
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
                        command.Parameters.AddWithValue("@ApplicationDate", applicationDate);
                        command.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
                        command.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);
                        command.Parameters.AddWithValue("@LastStatusDate", lastStatusDate);
                        command.Parameters.AddWithValue("@PaidFees", paidFees);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newApplicationID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new application: " + ex.Message);
                newApplicationID = -1;
            }

            return newApplicationID;
        }

        public static bool FindByID(int applicationID, ref int applicantPersonID, ref DateTime applicationDate,
            ref int applicationTypeID, ref int applicationStatus, ref DateTime lastStatusDate,
            ref decimal paidFees, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                                    ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID
                             FROM Applications 
                             WHERE ApplicationID = @ApplicationID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicantPersonID = Convert.ToInt32(reader["ApplicantPersonID"]);
                                applicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                                applicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                                applicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                                lastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                                paidFees = Convert.ToDecimal(reader["PaidFees"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding application: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static bool UpdateApplicationStatus(int applicationID, int newStatus, DateTime lastStatusDate)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Applications 
                     SET ApplicationStatus = @NewStatus, 
                         LastStatusDate = @LastStatusDate 
                     WHERE ApplicationID = @ApplicationID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NewStatus", newStatus);
                        command.Parameters.AddWithValue("@LastStatusDate", lastStatusDate);
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating application status: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }

        public static bool UpdateApplicationStatus(int applicationID, int applicationStatus)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Applications 
                     SET ApplicationStatus = @ApplicationStatus,
                         LastStatusDate = @LastStatusDate
                     WHERE ApplicationID = @ApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        command.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);
                        command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating application status: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }
    }
}