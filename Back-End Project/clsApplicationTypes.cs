using System;
using System.Data;
using Database_Project;

namespace Back_End_Project
{
    public class clsApplicationTypes
    {
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        public static DataTable GetAllApplicationTypes()
        {
            return clsDBApplicationTypes.GetAllApplicationTypes();
        }

        public static bool UpdateApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            return clsDBApplicationTypes.UpdateApplicationType(applicationTypeID, applicationTypeTitle, applicationFees);
        }

        // NEW: Find application type by ID
        public static clsApplicationTypes FindByID(int applicationTypeID)
        {
            string title = "";
            decimal fees = 0;

            if (clsDBApplicationTypes.FindByID(applicationTypeID, ref title, ref fees))
            {
                return new clsApplicationTypes
                {
                    ApplicationTypeID = applicationTypeID,
                    ApplicationTypeTitle = title,
                    ApplicationFees = fees
                };
            }

            return null;
        }
    }
}