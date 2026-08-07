using Database_Project;
using System;
using System.Data;

namespace Back_End_Project
{
    public class clsInternationalLicense
    {
        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        // Related info
        public clsApplications ApplicationInfo { get; set; }
        public clsDriver DriverInfo { get; set; }
        public clsLicense LocalLicenseInfo { get; set; }

        // Application Type ID for New International License = 6
        public static int GetInternationalLicenseApplicationTypeID()
        {
            return 6;
        }

        // Get fees from database
        public static decimal GetInternationalLicenseFees()
        {
            clsApplicationTypes appType = clsApplicationTypes.FindByID(6);
            if (appType != null)
                return appType.ApplicationFees;

            return 50; // fallback default
        }

        // Add new international license
        public static int AddNewInternationalLicense(int applicationID, int driverID,
            int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int createdByUserID)
        {
            return clsDBInternationalLicense.AddNewInternationalLicense(applicationID, driverID,
                issuedUsingLocalLicenseID, issueDate, expirationDate, isActive, createdByUserID);
        }

        // Find by ID
        public static clsInternationalLicense FindByID(int internationalLicenseID)
        {
            int applicationID = 0;
            int driverID = 0;
            int issuedUsingLocalLicenseID = 0;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            bool isActive = false;
            int createdByUserID = 0;

            if (clsDBInternationalLicense.FindByID(internationalLicenseID, ref applicationID,
                ref driverID, ref issuedUsingLocalLicenseID, ref issueDate, ref expirationDate,
                ref isActive, ref createdByUserID))
            {
                return new clsInternationalLicense
                {
                    InternationalLicenseID = internationalLicenseID,
                    ApplicationID = applicationID,
                    DriverID = driverID,
                    IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID,
                    IssueDate = issueDate,
                    ExpirationDate = expirationDate,
                    IsActive = isActive,
                    CreatedByUserID = createdByUserID,
                    ApplicationInfo = clsApplications.FindByID(applicationID),
                    DriverInfo = clsDriver.FindByID(driverID),
                    LocalLicenseInfo = clsLicense.FindByID(issuedUsingLocalLicenseID)
                };
            }

            return null;
        }

        // Find by Application ID
        public static clsInternationalLicense FindByApplicationID(int applicationID)
        {
            int internationalLicenseID = 0;
            int driverID = 0;
            int issuedUsingLocalLicenseID = 0;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            bool isActive = false;
            int createdByUserID = 0;

            if (clsDBInternationalLicense.FindByApplicationID(applicationID, ref internationalLicenseID,
                ref driverID, ref issuedUsingLocalLicenseID, ref issueDate, ref expirationDate,
                ref isActive, ref createdByUserID))
            {
                return new clsInternationalLicense
                {
                    InternationalLicenseID = internationalLicenseID,
                    ApplicationID = applicationID,
                    DriverID = driverID,
                    IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID,
                    IssueDate = issueDate,
                    ExpirationDate = expirationDate,
                    IsActive = isActive,
                    CreatedByUserID = createdByUserID,
                    ApplicationInfo = clsApplications.FindByID(applicationID),
                    DriverInfo = clsDriver.FindByID(driverID),
                    LocalLicenseInfo = clsLicense.FindByID(issuedUsingLocalLicenseID)
                };
            }

            return null;
        }

        // Check if local license already has active international license
        public static bool IsLocalLicenseHasActiveInternational(int localLicenseID)
        {
            return clsDBInternationalLicense.IsLocalLicenseHasActiveInternational(localLicenseID);
        }

        // NEW: Get all international licenses as DataTable
        public static DataTable GetAllInternationalLicenses()
        {
            return clsDBInternationalLicense.GetAllInternationalLicenses();
        }
    }
}
    