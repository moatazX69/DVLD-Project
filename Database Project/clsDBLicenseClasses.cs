using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBLicenseClasses
    {
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT 
                                LicenseClassID,
                                ClassName,
                                ClassDescription,
                                MinimumAllowedAge,
                                DefaultValidityLength,
                                ClassFees
                              FROM LicenseClasses
                              ORDER BY LicenseClassID;";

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
                Console.WriteLine("Error retrieving license classes: " + ex.Message);
                dt = null;
            }

            return dt;
        }

        public static bool FindByID(int licenseClassID, ref string className, ref string classDescription,
            ref byte minimumAllowedAge, ref byte defaultValidityLength, ref decimal classFees)
        {
            bool isFound = false;

            string query = @"SELECT ClassName, ClassDescription, MinimumAllowedAge, 
                                    DefaultValidityLength, ClassFees
                             FROM LicenseClasses 
                             WHERE LicenseClassID = @LicenseClassID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                className = reader["ClassName"].ToString();
                                classDescription = reader["ClassDescription"].ToString();
                                minimumAllowedAge = Convert.ToByte(reader["MinimumAllowedAge"]);
                                defaultValidityLength = Convert.ToByte(reader["DefaultValidityLength"]);
                                classFees = Convert.ToDecimal(reader["ClassFees"]);
                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding license class: " + ex.Message);
                isFound = false;
            }

            return isFound;
        }

        public static decimal GetClassFees(int licenseClassID)
        {
            decimal fees = 0;

            string query = "SELECT ClassFees FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            fees = Convert.ToDecimal(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting class fees: " + ex.Message);
            }

            return fees;
        }
    }
}