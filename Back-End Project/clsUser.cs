using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Database_Project;

namespace Back_End_Project
{
    public class clsUser
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUser() { }

        public clsUser(int userID, int personID, string userName, string password, bool isActive)
        {
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            Password = password;
            IsActive = isActive;
        }

        public bool ValidateLoginUser(string userName, string password)
        {
            if (clsDBUser.ValidateLoginUser(userName, password))
            {
                return true;
            }

            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsDBUser.GetAllUsers();
        }

        public static bool IsUserNameExists(string userName)
        {
            return clsDBUser.IsUserNameExists(userName);
        }

        public static int AddNewUser(int personID, string userName, string password, bool isActive)
        {
            return clsDBUser.AddNewUser(personID, userName, password, isActive);
        }

        public static bool DeactivateUser(int userID)
        {
            return clsDBUser.DeactivateUser(userID);
        }

        public static bool ChangePassword(int userID, string currentPassword, string newPassword)
        {
            return clsDBUser.ChangePassword(userID, currentPassword, newPassword);
        }

        public static clsUser FindByID(int userID)
        {
            string userName = "";
            int personID = 0;
            bool isActive = false;

            if (clsDBUser.FindByID(userID, ref userName, ref personID, ref isActive))
            {
                return new clsUser
                {
                    UserID = userID,
                    UserName = userName,
                    PersonID = personID,
                    IsActive = isActive
                };
            }

            return null;
        }
    }
}