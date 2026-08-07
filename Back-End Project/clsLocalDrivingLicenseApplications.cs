using Database_Project;
using System;
using System.Data;

namespace Back_End_Project
{
    public class clsLocalDrivingLicenseApplications
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        // Related Application info
        public clsApplications ApplicationInfo { get; set; }
        public clsLicenseClasses LicenseClassInfo { get; set; }

        public static int AddNewLocalDrivingLicenseApplication(int applicationID, int licenseClassID)
        {
            return clsDBLocalDrivingLicenseApplications.AddNewLocalDrivingLicenseApplication(applicationID, licenseClassID);
        }

        public static clsLocalDrivingLicenseApplications FindByID(int localDrivingLicenseApplicationID)
        {
            int applicationID = 0;
            int licenseClassID = 0;

            if (clsDBLocalDrivingLicenseApplications.FindByID(localDrivingLicenseApplicationID, ref applicationID, ref licenseClassID))
            {
                return new clsLocalDrivingLicenseApplications
                {
                    LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID,
                    ApplicationID = applicationID,
                    LicenseClassID = licenseClassID,
                    ApplicationInfo = clsApplications.FindByID(applicationID),
                    LicenseClassInfo = clsLicenseClasses.FindByID(licenseClassID)
                };
            }

            return null;
        }

        // Add this method inside clsLocalDrivingLicenseApplications class:
        public static bool IsPersonHasApplicationForClass(int applicantPersonID, int licenseClassID)
        {
            return clsDBLocalDrivingLicenseApplications.IsPersonHasApplicationForClass(applicantPersonID, licenseClassID);
        }

        // Add this method inside clsLocalDrivingLicenseApplications class:
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsDBLocalDrivingLicenseApplications.GetAllLocalDrivingLicenseApplications();
        }
    }
}