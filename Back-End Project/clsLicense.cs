using System;
using Database_Project;

namespace Back_End_Project
{
    public class clsLicense
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClassID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        // Issue Reason enum
        public enum enIssueReason { FirstTime = 1, Renewal = 2, ReplacementForLost = 3, ReplacementForDamaged = 4 }

        public static int AddNewLicense(int applicationID, int driverID, int licenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, byte issueReason, int createdByUserID)
        {
            return clsDBLicense.AddNewLicense(applicationID, driverID, licenseClassID,
                issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);
        }

        // Find license by Application ID
        public static clsLicense FindByApplicationID(int applicationID)
        {
            int licenseID = 0;
            int driverID = 0;
            int licenseClassID = 0;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = "";
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = 0;

            if (clsDBLicense.FindByApplicationID(applicationID, ref licenseID, ref driverID,
                ref licenseClassID, ref issueDate, ref expirationDate, ref notes,
                ref paidFees, ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLicense
                {
                    LicenseID = licenseID,
                    ApplicationID = applicationID,
                    DriverID = driverID,
                    LicenseClassID = licenseClassID,
                    IssueDate = issueDate,
                    ExpirationDate = expirationDate,
                    Notes = notes,
                    PaidFees = paidFees,
                    IsActive = isActive,
                    IssueReason = issueReason,
                    CreatedByUserID = createdByUserID
                };
            }

            return null;
        }

        // NEW: Find license by License ID
        public static clsLicense FindByID(int licenseID)
        {
            int applicationID = 0;
            int driverID = 0;
            int licenseClassID = 0;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = "";
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = 0;

            if (clsDBLicense.FindByID(licenseID, ref applicationID, ref driverID,
                ref licenseClassID, ref issueDate, ref expirationDate, ref notes,
                ref paidFees, ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLicense
                {
                    LicenseID = licenseID,
                    ApplicationID = applicationID,
                    DriverID = driverID,
                    LicenseClassID = licenseClassID,
                    IssueDate = issueDate,
                    ExpirationDate = expirationDate,
                    Notes = notes,
                    PaidFees = paidFees,
                    IsActive = isActive,
                    IssueReason = issueReason,
                    CreatedByUserID = createdByUserID
                };
            }

            return null;
        }

        // Helper: Get issue reason text
        public string IssueReasonText
        {
            get
            {
                switch (IssueReason)
                {
                    case 1: return "First Time";
                    case 2: return "Renewal";
                    case 3: return "Replacement for Lost";
                    case 4: return "Replacement for Damaged";
                    default: return "Unknown";
                }
            }
        }

        // Helper: Get class name
        public string ClassName
        {
            get
            {
                clsLicenseClasses cls = clsLicenseClasses.FindByID(LicenseClassID);
                return cls != null ? cls.ClassName : "Unknown";
            }
        }

        // Deactivate this license (set IsActive = false)
        public static bool DeactivateLicense(int licenseID)
        {
            return clsDBLicense.DeactivateLicense(licenseID);
        }
    }
}