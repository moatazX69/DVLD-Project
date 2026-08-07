using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBLocalDrivingLicenseApplications
    {
        // Add new local driving license application and return the new LocalDrivingLicenseApplicationID
        public static int AddNewLocalDrivingLicenseApplication(int applicationID, int licenseClassID)
        {
            int newLocalDrivingLicenseApplicationID = -1;

            string query = @"
                INSERT INTO LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
                VALUES (@ApplicationID, @LicenseClassID);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newLocalDrivingLicenseApplicationID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new local driving license application: " + ex.Message);
                newLocalDrivingLicenseApplicationID = -1;
            }

            return newLocalDrivingLicenseApplicationID;
        }

        public static bool FindByID(int localDrivingLicenseApplicationID, ref int applicationID, ref int licenseClassID)
        {
            bool isFound = false;

            string query = @"SELECT ApplicationID, LicenseClassID
                             FROM LocalDrivingLicenseApplications 
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationID = Convert.ToInt32(reader["ApplicationID"]);
                                licenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding local driving license application: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        // Add this method inside clsDBLocalDrivingLicenseApplications class:

        public static bool IsPersonHasApplicationForClass(int applicantPersonID, int licenseClassID)
        {
            bool hasApplication = false;

            string query = @"
        SELECT COUNT(*) 
        FROM LocalDrivingLicenseApplications L
        INNER JOIN Applications A ON L.ApplicationID = A.ApplicationID
        WHERE A.ApplicantPersonID = @ApplicantPersonID 
        AND L.LicenseClassID = @LicenseClassID
        AND A.ApplicationStatus <> 2;"; // 2 = Cancelled, so we ignore cancelled applications

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
                        command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        hasApplication = (count > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking existing application: " + ex.Message);
                hasApplication = false; // On error, allow the save (fail-safe)
            }

            return hasApplication;
        }

        // Add this method inside clsDBLocalDrivingLicenseApplications class:
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            L.LocalDrivingLicenseApplicationID AS [L.D.L.AppID],
            LC.ClassName AS DrivingClass,
            P.NationalNo,
            P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') + ISNULL(P.ThirdName + ' ', '') + P.LastName AS FullName,
            A.ApplicationDate,
            -- PassedTests: count distinct TestTypeIDs from TestAppointments where test was passed
            -- Join Tests table to check TestResult = 1 (Pass)
            ISNULL((
                SELECT COUNT(DISTINCT TA.TestTypeID)
                FROM TestAppointments TA
                INNER JOIN Tests T ON TA.TestAppointmentID = T.TestAppointmentID
                WHERE TA.LocalDrivingLicenseApplicationID = L.LocalDrivingLicenseApplicationID
                AND T.TestResult = 1
            ), 0) AS PassedTests,
            -- Status text based on ApplicationStatus
            CASE A.ApplicationStatus
                WHEN 1 THEN 'New'
                WHEN 2 THEN 'Cancelled'
                WHEN 3 THEN 'Completed'
                ELSE 'Unknown'
            END AS Status
        FROM LocalDrivingLicenseApplications L
        INNER JOIN Applications A ON L.ApplicationID = A.ApplicationID
        INNER JOIN People P ON A.ApplicantPersonID = P.PersonID
        INNER JOIN LicenseClasses LC ON L.LicenseClassID = LC.LicenseClassID
        ORDER BY L.LocalDrivingLicenseApplicationID DESC;";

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
                Console.WriteLine("Error retrieving local driving license applications: " + ex.Message);
                dt = null;
            }

            return dt;
        }
    }
}