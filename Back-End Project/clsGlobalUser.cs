using System;
using Database_Project;

namespace Back_End_Project
{
    public class clsGlobalUser
    {
        // Singleton instance - only one exists for the whole application
        private static clsGlobalUser _currentUser = null;

        public static clsGlobalUser CurrentUser
        {
            get { return _currentUser; }
        }

        public static bool IsLoggedIn
        {
            get { return _currentUser != null; }
        }

        // Person Info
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

        // User Info
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        // Private constructor - cannot create directly, must use Login()
        private clsGlobalUser() { }

        public static bool Login(string userName)
        {
            int userID = -1;
            int personID = -1;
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
            string nationality = "";
            string imagePath = "";
            string password = "";
            bool isActive = false;

            bool isFound = clsDBGlobalUser.GetUserInfoByUserName(userName,
                ref userID, ref personID,
                ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref gendor, ref dateOfBirth, ref address,
                ref phone, ref email, ref nationalityCountryID, ref nationality,
                ref imagePath, ref password, ref isActive);

            if (!isFound)
                return false;

            _currentUser = new clsGlobalUser
            {
                UserID = userID,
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
                Nationality = nationality,
                ImagePath = imagePath,
                UserName = userName,
                Password = password,
                IsActive = isActive
            };

            return true;
        }

        public static void Logout()
        {
            _currentUser = null;
        }

        // --- NEW METHOD ADDED HERE ---
        public static clsGlobalUser FindByID(int userID)
        {
            string userName = "";
            int personID = 0;
            bool isActive = false;

            if (clsDBUser.FindByID(userID, ref userName, ref personID, ref isActive))
            {
                clsGlobalUser user = new clsGlobalUser();
                user.UserID = userID;
                user.UserName = userName;
                user.PersonID = personID;
                user.IsActive = isActive;
                return user;
            }

            return null;
        }
    }
}