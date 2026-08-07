using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBDetainedLicenses
    {
        // Add new detained license and return the new DetainID (SCOPE_IDENTITY)
        public static int AddNewDetainedLicense(int licenseID, DateTime detainDate,
            decimal fineFees, int createdByUserID, bool isReleased,
            DateTime? releaseDate, int? releasedByUserID, int? releaseApplicationID)
        {
            int newDetainID = -1;

            string query = @"
                INSERT INTO DetainedLicenses (
                    LicenseID, DetainDate, FineFees, CreatedByUserID,
                    IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                )
                VALUES (
                    @LicenseID, @DetainDate, @FineFees, @CreatedByUserID,
                    @IsReleased, @ReleaseDate, @ReleasedByUserID, @ReleaseApplicationID
                );
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseID", licenseID);
                        command.Parameters.AddWithValue("@DetainDate", detainDate);
                        command.Parameters.AddWithValue("@FineFees", fineFees);
                        command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
                        command.Parameters.AddWithValue("@IsReleased", isReleased);
                        command.Parameters.AddWithValue("@ReleaseDate", (object)releaseDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ReleasedByUserID", (object)releasedByUserID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ReleaseApplicationID", (object)releaseApplicationID ?? DBNull.Value);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newDetainID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new detained license: " + ex.Message);
                newDetainID = -1;
            }

            return newDetainID;
        }

        // Find detained license by ID
        public static bool FindByID(int detainID, ref int licenseID, ref DateTime detainDate,
            ref decimal fineFees, ref int createdByUserID, ref bool isReleased,
            ref DateTime? releaseDate, ref int? releasedByUserID, ref int? releaseApplicationID)
        {
            bool isFound = false;

            string query = @"
                SELECT LicenseID, DetainDate, FineFees, CreatedByUserID,
                       IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                FROM DetainedLicenses
                WHERE DetainID = @DetainID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DetainID", detainID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                licenseID = Convert.ToInt32(reader["LicenseID"]);
                                detainDate = Convert.ToDateTime(reader["DetainDate"]);
                                fineFees = Convert.ToDecimal(reader["FineFees"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isReleased = Convert.ToBoolean(reader["IsReleased"]);
                                releaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ReleaseDate"]) : null;
                                releasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["ReleasedByUserID"]) : null;
                                releaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["ReleaseApplicationID"]) : null;
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding detained license: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Find detained license by License ID (active detention)
        public static bool FindByLicenseID(int licenseID, ref int detainID, ref DateTime detainDate,
            ref decimal fineFees, ref int createdByUserID, ref bool isReleased,
            ref DateTime? releaseDate, ref int? releasedByUserID, ref int? releaseApplicationID)
        {
            bool isFound = false;

            string query = @"
                SELECT TOP 1 DetainID, DetainDate, FineFees, CreatedByUserID,
                       IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID
                FROM DetainedLicenses
                WHERE LicenseID = @LicenseID
                ORDER BY DetainDate DESC;";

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
                                detainID = Convert.ToInt32(reader["DetainID"]);
                                detainDate = Convert.ToDateTime(reader["DetainDate"]);
                                fineFees = Convert.ToDecimal(reader["FineFees"]);
                                createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                                isReleased = Convert.ToBoolean(reader["IsReleased"]);
                                releaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ReleaseDate"]) : null;
                                releasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["ReleasedByUserID"]) : null;
                                releaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["ReleaseApplicationID"]) : null;
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding detained license by license ID: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Check if a license is currently detained (not released)
        public static bool IsLicenseDetained(int licenseID)
        {
            bool isDetained = false;

            string query = @"
                SELECT COUNT(*)
                FROM DetainedLicenses
                WHERE LicenseID = @LicenseID
                AND IsReleased = 0;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseID", licenseID);

                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        isDetained = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking if license is detained: " + ex.Message);
            }

            return isDetained;
        }

        // Release a detained license
        public static bool ReleaseDetainedLicense(int detainID, DateTime releaseDate,
            int releasedByUserID, int releaseApplicationID)
        {
            int rowsAffected = 0;

            string query = @"
                UPDATE DetainedLicenses
                SET IsReleased = 1,
                    ReleaseDate = @ReleaseDate,
                    ReleasedByUserID = @ReleasedByUserID,
                    ReleaseApplicationID = @ReleaseApplicationID
                WHERE DetainID = @DetainID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DetainID", detainID);
                        command.Parameters.AddWithValue("@ReleaseDate", releaseDate);
                        command.Parameters.AddWithValue("@ReleasedByUserID", releasedByUserID);
                        command.Parameters.AddWithValue("@ReleaseApplicationID", releaseApplicationID);

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error releasing detained license: " + ex.Message);
                return false;
            }

            return rowsAffected > 0;
        }

        // Get all detained licenses with person info (for the grid)
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    D.DetainID,
                    D.LicenseID,
                    D.DetainDate,
                    D.IsReleased,
                    D.FineFees,
                    D.ReleaseDate,
                    P.NationalNo,
                    P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') + ISNULL(P.ThirdName + ' ', '') + P.LastName AS FullName,
                    D.ReleaseApplicationID
                FROM DetainedLicenses D
                INNER JOIN Licenses L ON D.LicenseID = L.LicenseID
                INNER JOIN Drivers Dr ON L.DriverID = Dr.DriverID
                INNER JOIN People P ON Dr.PersonID = P.PersonID
                ORDER BY D.DetainID DESC;";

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
                Console.WriteLine("Error retrieving detained licenses: " + ex.Message);
                dt = null;
            }

            return dt;
        }
    }
}
