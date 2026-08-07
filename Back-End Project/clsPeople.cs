using System;
using System.Data;
using Database_Project;

namespace Back_End_Project
{
    public class clsPeople
    {
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " +
                       (string.IsNullOrEmpty(SecondName) ? "" : SecondName + " ") +
                       (string.IsNullOrEmpty(ThirdName) ? "" : ThirdName + " ") +
                       LastName;
            }
        }
        public byte Gendor { get; set; }
        public string GenderText
        {
            get
            {
                switch (Gendor)
                {
                    case 0: return "Male";
                    case 1: return "Female";
                    default: return "Unknown";
                }
            }
        }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string Nationality { get; set; }
        public string ImagePath { get; set; }

        // Default Constructor
        public clsPeople()
        {
            PersonID = -1;
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            Gendor = 0;
            DateOfBirth = DateTime.Now;
            Address = "";
            Phone = "";
            Email = "";
            NationalityCountryID = -1;
            Nationality = "";
            ImagePath = "";
        }

        // Parameterized Constructor
        public clsPeople(int personID, string nationalNo, string firstName, string secondName,
                         string thirdName, string lastName, byte gendor, DateTime dateOfBirth,
                         string address, string phone, string email, int nationalityCountryID,
                         string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            Gendor = gendor;
            DateOfBirth = dateOfBirth;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            Nationality = clsDBPeople.GetCountryName(nationalityCountryID);
        }

        public static DataTable GetAllPeople()
        {
            return clsDBPeople.GetAllPeople();
        }

        public static clsPeople FindPersonByID(int personID)
        {
            string nationalNo = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            byte gendor = 0;
            DateTime dateOfBirth = DateTime.Now;
            string address = "";
            string phone = "";
            string email = "";
            int nationalityCountryID = -1;
            string imagePath = "";

            bool isFound = clsDBPeople.FindPersonByID(personID,
                ref nationalNo,
                ref firstName,
                ref secondName,
                ref thirdName,
                ref lastName,
                ref gendor,
                ref dateOfBirth,
                ref address,
                ref phone,
                ref email,
                ref nationalityCountryID,
                ref imagePath);

            if (!isFound)
                return null;

            clsPeople person = new clsPeople
            {
                PersonID = personID,
                NationalNo = nationalNo,
                FirstName = firstName,
                SecondName = secondName,
                ThirdName = thirdName,
                LastName = lastName,
                Gendor = gendor,
                DateOfBirth = dateOfBirth,
                Address = address,
                Phone = phone,
                Email = email,
                NationalityCountryID = nationalityCountryID,
                ImagePath = imagePath,
                Nationality = clsDBPeople.GetCountryName(nationalityCountryID)
            };

            return person;
        }

        public static DataTable GetAllCountries()
        {
            return clsDBPeople.GetAllCountries();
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
            return clsDBPeople.AddNewPerson(
                nationalNo,
                firstName,
                secondName,
                thirdName,
                lastName,
                gendor,
                dateOfBirth,
                address,
                phone,
                email,
                nationalityCountryID,
                imagePath);
        }

        public static bool IsNationalNoExists(string nationalNo)
        {
            return clsDBPeople.IsNationalNoExists(nationalNo);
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
            return clsDBPeople.UpdatePerson(
                personID,
                nationalNo,
                firstName,
                secondName,
                thirdName,
                lastName,
                gendor,
                dateOfBirth,
                address,
                phone,
                email,
                nationalityCountryID,
                imagePath);
        }

        public static bool DeletePerson(int personID)
        {
            return clsDBPeople.DeletePerson(personID);
        }

    }
}