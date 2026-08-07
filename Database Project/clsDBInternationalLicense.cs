using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBInternationalLicense
    {
        // Add new international license and return the new InternationalLicenseID (SCOPE_IDENTITY)
        public static int AddNewInternationalLicense(int applicationID, int driverID,
            int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int createdByUserID)
        {
            int newInternationalLicenseID = -1;

            string query = @"
                INSERT INTO InternationalLicenses (
                    ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                    IssueDate, ExpirationDate, IsActive, CreatedByUserID
                )
                VALUES (
                    @ApplicationID, @DriverID, @IssuedUsingLocalLicenseID,
                    @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID
                );
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        command.Parameters.AddWithValue("@DriverID", driverID);
                        command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", issuedUsingLocalLicenseID);
                        command.Parameters.AddWithValue("@IssueDate", issueDate);
                        command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                        command.Parameters.AddWithValue("@IsActive", isActive);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newInternationalLicenseID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new international license: " + ex.Message);
                newInternationalLicenseID = -1;
            }

            return newInternationalLicenseID;
        }

        // Find international license by ID
        public static bool FindByID(int internationalLicenseID, ref int applicationID,
            ref int driverID, ref int issuedUsingLocalLicenseID, ref DateTime issueDate,
            ref DateTime expirationDate, ref bool isActive, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"
                SELECT ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                       IssueDate, ExpirationDate, IsActive, CreatedByUserID
                FROM InternationalLicenses
                WHERE InternationalLicenseID = @InternationalLicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@InternationalLicenseID", internationalLicenseID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationID = Convert.ToInt32(reader["ApplicationID"]);
                                driverID = Convert.ToInt32(reader["DriverID"]);
                                issuedUsingLocalLicenseID = Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);
                                issueDate = Convert.ToDateTime(reader["IssueDate"]);
                                expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                                isActive = Convert.ToBoolean(reader["IsActive"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding international license: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Find international license by Application ID
        public static bool FindByApplicationID(int applicationID, ref int internationalLicenseID,
            ref int driverID, ref int issuedUsingLocalLicenseID, ref DateTime issueDate,
            ref DateTime expirationDate, ref bool isActive, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"
                SELECT InternationalLicenseID, DriverID, IssuedUsingLocalLicenseID,
                       IssueDate, ExpirationDate, IsActive, CreatedByUserID
                FROM InternationalLicenses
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
                                internationalLicenseID = Convert.ToInt32(reader["InternationalLicenseID"]);
                                driverID = Convert.ToInt32(reader["DriverID"]);
                                issuedUsingLocalLicenseID = Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);
                                issueDate = Convert.ToDateTime(reader["IssueDate"]);
                                expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                                isActive = Convert.ToBoolean(reader["IsActive"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding international license by application: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Check if a local license already has an active international license
        public static bool IsLocalLicenseHasActiveInternational(int localLicenseID)
        {
            bool hasActive = false;

            string query = @"
                SELECT COUNT(*)
                FROM InternationalLicenses
                WHERE IssuedUsingLocalLicenseID = @LocalLicenseID
                AND IsActive = 1;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalLicenseID", localLicenseID);

                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        hasActive = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking active international license: " + ex.Message);
            }

            return hasActive;
        }

        // Get all international licenses
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    I.InternationalLicenseID,
                    I.ApplicationID,
                    I.DriverID,
                    I.IssuedUsingLocalLicenseID,
                    I.IssueDate,
                    I.ExpirationDate,
                    I.IsActive,
                    I.CreatedByUserID
                FROM InternationalLicenses I
                ORDER BY I.InternationalLicenseID DESC;";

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
                Console.WriteLine("Error retrieving international licenses: " + ex.Message);
                dt = null;
            }

            return dt;
        }
    }
}
