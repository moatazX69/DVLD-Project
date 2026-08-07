using System;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBLicense
    {
        public static int AddNewLicense(int applicationID, int driverID, int licenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, byte issueReason, int createdByUserID)
        {
            int newLicenseID = -1;

            string query = @"
                INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, 
                                      Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, 
                        @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        command.Parameters.AddWithValue("@DriverID", driverID);
                        command.Parameters.AddWithValue("@LicenseClass", licenseClassID);
                        command.Parameters.AddWithValue("@IssueDate", issueDate);
                        command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                        command.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PaidFees", paidFees);
                        command.Parameters.AddWithValue("@IsActive", isActive);
                        command.Parameters.AddWithValue("@IssueReason", issueReason);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newLicenseID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new license: " + ex.Message);
            }

            return newLicenseID;
        }

        // NEW: Find license by Application ID
        public static bool FindByApplicationID(int applicationID, ref int licenseID, ref int driverID,
            ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"
                SELECT LicenseID, DriverID, LicenseClass, IssueDate, ExpirationDate,
                       Notes, PaidFees, IsActive, IssueReason, CreatedByUserID
                FROM Licenses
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
                                licenseID = Convert.ToInt32(reader["LicenseID"]);
                                driverID = Convert.ToInt32(reader["DriverID"]);
                                licenseClassID = Convert.ToInt32(reader["LicenseClass"]);
                                issueDate = Convert.ToDateTime(reader["IssueDate"]);
                                expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                                notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "";
                                paidFees = Convert.ToDecimal(reader["PaidFees"]);
                                isActive = Convert.ToBoolean(reader["IsActive"]);
                                issueReason = Convert.ToByte(reader["IssueReason"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding license by application ID: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // NEW: Find license by License ID
        public static bool FindByID(int licenseID, ref int applicationID, ref int driverID,
            ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"
                SELECT ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate,
                       Notes, PaidFees, IsActive, IssueReason, CreatedByUserID
                FROM Licenses
                WHERE LicenseID = @LicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseID", licenseID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationID = Convert.ToInt32(reader["ApplicationID"]);
                                driverID = Convert.ToInt32(reader["DriverID"]);
                                licenseClassID = Convert.ToInt32(reader["LicenseClass"]);
                                issueDate = Convert.ToDateTime(reader["IssueDate"]);
                                expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                                notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "";
                                paidFees = Convert.ToDecimal(reader["PaidFees"]);
                                isActive = Convert.ToBoolean(reader["IsActive"]);
                                issueReason = Convert.ToByte(reader["IssueReason"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding license by ID: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Deactivate a license (set IsActive = 0) — used when renewing/replacing
        public static bool DeactivateLicense(int licenseID)
        {
            int rowsAffected = 0;

            string query = @"
                UPDATE Licenses
                SET IsActive = 0
                WHERE LicenseID = @LicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseID", licenseID);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deactivating license: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }
    }
}