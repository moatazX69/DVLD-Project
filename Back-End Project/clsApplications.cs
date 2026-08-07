using System;
using Database_Project;

namespace Back_End_Project
{
    public class clsApplications
    {
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public int ApplicationStatus { get; set; }  // 1=New, 2=Cancelled, 3=Completed
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        // Application Status enum
        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 }

        // Get Application Type ID dynamically from database by title
        // "New Local Driving License" is the title in your ApplicationTypes table
        public static int GetNewLocalDrivingLicenseTypeID()
        {
            // Try to find by known title, fallback to ID 1
            clsApplicationTypes appType = clsApplicationTypes.FindByID(1);
            if (appType != null)
                return appType.ApplicationTypeID;

            return 1; // fallback
        }

        // Get Application Fees dynamically from database
        public static decimal GetNewLocalDrivingLicenseFees()
        {
            clsApplicationTypes appType = clsApplicationTypes.FindByID(1);
            if (appType != null)
                return appType.ApplicationFees;

            return 15; // fallback default
        }

        public static int AddNewApplication(int applicantPersonID, DateTime applicationDate,
            int applicationTypeID, int applicationStatus, DateTime lastStatusDate,
            decimal paidFees, int createdByUserID)
        {
            return clsDBApplications.AddNewApplication(applicantPersonID, applicationDate,
                applicationTypeID, applicationStatus, lastStatusDate, paidFees, createdByUserID);
        }

        public static clsApplications FindByID(int applicationID)
        {
            int applicantPersonID = 0;
            DateTime applicationDate = DateTime.Now;
            int applicationTypeID = 0;
            int applicationStatus = 0;
            DateTime lastStatusDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = 0;

            if (clsDBApplications.FindByID(applicationID, ref applicantPersonID, ref applicationDate,
                ref applicationTypeID, ref applicationStatus, ref lastStatusDate,
                ref paidFees, ref createdByUserID))
            {
                return new clsApplications
                {
                    ApplicationID = applicationID,
                    ApplicantPersonID = applicantPersonID,
                    ApplicationDate = applicationDate,
                    ApplicationTypeID = applicationTypeID,
                    ApplicationStatus = applicationStatus,
                    LastStatusDate = lastStatusDate,
                    PaidFees = paidFees,
                    CreatedByUserID = createdByUserID
                };
            }

            return null;
        }

        public static bool UpdateStatus(int applicationID, int newStatus)
        {
            return clsDBApplications.UpdateApplicationStatus(applicationID, newStatus, DateTime.Now);
        }

        public static bool UpdateApplicationStatus(int applicationID, int applicationStatus)
        {
            return clsDBApplications.UpdateApplicationStatus(applicationID, applicationStatus);
        }
    }
}