using System;
using System.Data;
using System.Data.SqlClient;

namespace Database_Project
{
    public class clsDBPeople
    {
        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    SELECT 
                        p.PersonID,
                        p.NationalNo,
                        p.FirstName + ' ' + ISNULL(p.SecondName + ' ', '') + ISNULL(p.ThirdName + ' ', '') + p.LastName AS FullName,
                        CASE 
                            WHEN p.Gendor = 0 THEN 'Male'
                            WHEN p.Gendor = 1 THEN 'Female'
                            ELSE 'Unknown'
                        END AS Gender,
                        p.DateOfBirth,
                        c.CountryName AS Nationality,
                        p.Phone,
                        p.Email
                    FROM People p
                    LEFT JOIN Countries c ON p.NationalityCountryID = c.CountryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }
            return dt;
        }

        public static bool FindPersonByID(int personID,
            ref string nationalNo,
            ref string firstName,
            ref string secondName,
            ref string thirdName,
            ref string lastName,
            ref byte gendor,
            ref DateTime dateOfBirth,
            ref string address,
            ref string phone,
            ref string email,
            ref int nationalityCountryID,
            ref string imagePath)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    SELECT 
                        NationalNo, FirstName, SecondName, ThirdName, LastName,
                        Gendor, DateOfBirth, Address, Phone, Email,
                        NationalityCountryID, ImagePath
                    FROM People 
                    WHERE PersonID = @PersonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", personID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                                nationalNo = reader["NationalNo"] != DBNull.Value ? reader["NationalNo"].ToString() : "";
                                firstName = reader["FirstName"] != DBNull.Value ? reader["FirstName"].ToString() : "";
                                secondName = reader["SecondName"] != DBNull.Value ? reader["SecondName"].ToString() : "";
                                thirdName = reader["ThirdName"] != DBNull.Value ? reader["ThirdName"].ToString() : "";
                                lastName = reader["LastName"] != DBNull.Value ? reader["LastName"].ToString() : "";
                                gendor = reader["Gendor"] != DBNull.Value ? Convert.ToByte(reader["Gendor"]) : (byte)0;
                                dateOfBirth = reader["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(reader["DateOfBirth"]) : DateTime.Now;
                                address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : "";
                                phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "";
                                email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "";
                                nationalityCountryID = reader["NationalityCountryID"] != DBNull.Value ? Convert.ToInt32(reader["NationalityCountryID"]) : -1;
                                imagePath = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        isFound = false;
                    }
                }
            }
            return isFound;
        }

        public static string GetCountryName(int countryID)
        {
            string countryName = "";

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "SELECT CountryName FROM Countries WHERE CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", countryID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            countryName = result.ToString();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }
            return countryName;
        }

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "SELECT CountryID, CountryName FROM Countries ORDER BY CountryName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }
            return dt;
        }

        public static int AddNewPerson(
            string nationalNo,
            string firstName,
            string secondName,
            string thirdName,
            string lastName,
            byte gendor,
            DateTime dateOfBirth,
            string address,
            string phone,
            string email,
            int nationalityCountryID,
            string imagePath)
        {
            int newPersonID = -1;

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
                    INSERT INTO People (
                        NationalNo, FirstName, SecondName, ThirdName, LastName,
                        Gendor, DateOfBirth, Address, Phone, Email,
                        NationalityCountryID, ImagePath
                    )
                    VALUES (
                        @NationalNo, @FirstName, @SecondName, @ThirdName, @LastName,
                        @Gendor, @DateOfBirth, @Address, @Phone, @Email,
                        @NationalityCountryID, @ImagePath
                    );
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", nationalNo);
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@SecondName",string.IsNullOrEmpty(secondName) ? (object)DBNull.Value : secondName);
                    command.Parameters.AddWithValue("@ThirdName",string.IsNullOrEmpty(thirdName) ? (object)DBNull.Value : thirdName);
                    command.Parameters.AddWithValue("@LastName", lastName);
                    command.Parameters.AddWithValue("@Gendor", gendor);
                    command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@Phone", phone);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@NationalityCountryID", nationalityCountryID);
                    command.Parameters.AddWithValue("@ImagePath",string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            newPersonID = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        newPersonID = -1;
                    }
                }
            }
            return newPersonID;
        }

        public static bool IsNationalNoExists(string nationalNo)
        {
            bool exists = false;

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "SELECT COUNT(*) FROM People WHERE NationalNo = @NationalNo";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", nationalNo);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }
            return exists;
        }

        public static bool UpdatePerson(
            int personID,
            string nationalNo,
            string firstName,
            string secondName,
            string thirdName,
            string lastName,
            byte gendor,
            DateTime dateOfBirth,
            string address,
            string phone,
            string email,
            int nationalityCountryID,
            string imagePath)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = @"
            UPDATE People SET
                NationalNo = @NationalNo,
                FirstName = @FirstName,
                SecondName = @SecondName,
                ThirdName = @ThirdName,
                LastName = @LastName,
                Gendor = @Gendor,
                DateOfBirth = @DateOfBirth,
                Address = @Address,
                Phone = @Phone,
                Email = @Email,
                NationalityCountryID = @NationalityCountryID,
                ImagePath = @ImagePath
            WHERE PersonID = @PersonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", personID);
                    command.Parameters.AddWithValue("@NationalNo", nationalNo);
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@SecondName",string.IsNullOrEmpty(secondName) ? (object)DBNull.Value : secondName);
                    command.Parameters.AddWithValue("@ThirdName",string.IsNullOrEmpty(thirdName) ? (object)DBNull.Value : thirdName);
                    command.Parameters.AddWithValue("@LastName", lastName);
                    command.Parameters.AddWithValue("@Gendor", gendor);
                    command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@Phone", phone);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@NationalityCountryID", nationalityCountryID);
                    command.Parameters.AddWithValue("@ImagePath",string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }
            }
            return rowsAffected > 0;
        }

        public static bool DeletePerson(int personID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsConnectionString.GetConnectionString))
            {
                string query = "DELETE FROM People WHERE PersonID = @PersonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", personID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }
            }
            return rowsAffected > 0;
        }
    }
}