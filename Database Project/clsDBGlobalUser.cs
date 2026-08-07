using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBGlobalUser
    {
        public static bool GetUserInfoByUserName(string userName, ref int userID, ref int personID,
            ref string nationalNo, ref string firstName, ref string secondName, ref string thirdName,
            ref string lastName, ref byte gendor, ref DateTime dateOfBirth, ref string address,
            ref string phone, ref string email, ref int nationalityCountryID, ref string nationality,
            ref string imagePath, ref string password, ref bool isActive)
        {
            using (SqlConnection conn = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    SELECT 
                        U.UserID,
                        U.PersonID,
                        P.NationalNo,
                        P.FirstName,
                        P.SecondName,
                        P.ThirdName,
                        P.LastName,
                        P.Gendor,
                        P.DateOfBirth,
                        P.Address,
                        P.Phone,
                        P.Email,
                        P.NationalityCountryID,
                        C.CountryName AS Nationality,
                        P.ImagePath,
                        U.Password,
                        U.IsActive
                    FROM Users U
                    INNER JOIN People P ON U.PersonID = P.PersonID
                    LEFT JOIN Countries C ON P.NationalityCountryID = C.CountryID
                    WHERE U.UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", userName);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userID = reader.IsDBNull(0) ? -1 : reader.GetInt32(0);
                                personID = reader.IsDBNull(1) ? -1 : reader.GetInt32(1);
                                nationalNo = reader.IsDBNull(2) ? "" : reader.GetString(2);
                                firstName = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                secondName = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                thirdName = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                lastName = reader.IsDBNull(6) ? "" : reader.GetString(6);
                                gendor = reader.IsDBNull(7) ? (byte)0 : reader.GetByte(7);
                                dateOfBirth = reader.IsDBNull(8) ? DateTime.Now : reader.GetDateTime(8);
                                address = reader.IsDBNull(9) ? "" : reader.GetString(9);
                                phone = reader.IsDBNull(10) ? "" : reader.GetString(10);
                                email = reader.IsDBNull(11) ? "" : reader.GetString(11);
                                nationalityCountryID = reader.IsDBNull(12) ? -1 : reader.GetInt32(12);
                                nationality = reader.IsDBNull(13) ? "" : reader.GetString(13);
                                imagePath = reader.IsDBNull(14) ? "" : reader.GetString(14);
                                password = reader.IsDBNull(15) ? "" : reader.GetString(15);
                                isActive = reader.IsDBNull(16) ? false : reader.GetBoolean(16);

                                return true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("GetUserInfoByUserName DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
            return false;
        }
    }
}