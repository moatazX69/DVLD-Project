using Database_Project;
using System;
using System.Data;

namespace Back_End_Project
{
    public class clsDetainedLicenses
    {
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleasedByUserID { get; set; }
        public int? ReleaseApplicationID { get; set; }

        // Related info
        public clsLicense LicenseInfo { get; set; }
        public clsDriver DriverInfo { get; set; }
        public clsPeople PersonInfo { get; set; }

        public static int AddNewDetainedLicense(int licenseID, DateTime detainDate,
            decimal fineFees, int createdByUserID)
        {
            return clsDBDetainedLicenses.AddNewDetainedLicense(licenseID, detainDate,
                fineFees, createdByUserID, false, null, null, null);
        }

        public static clsDetainedLicenses FindByID(int detainID)
        {
            int licenseID = 0;
            DateTime detainDate = DateTime.Now;
            decimal fineFees = 0;
            int createdByUserID = 0;
            bool isReleased = false;
            DateTime? releaseDate = null;
            int? releasedByUserID = null;
            int? releaseApplicationID = null;

            if (clsDBDetainedLicenses.FindByID(detainID, ref licenseID, ref detainDate,
                ref fineFees, ref createdByUserID, ref isReleased,
                ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                var detained = new clsDetainedLicenses
                {
                    DetainID = detainID,
                    LicenseID = licenseID,
                    DetainDate = detainDate,
                    FineFees = fineFees,
                    CreatedByUserID = createdByUserID,
                    IsReleased = isReleased,
                    ReleaseDate = releaseDate,
                    ReleasedByUserID = releasedByUserID,
                    ReleaseApplicationID = releaseApplicationID
                };

                // Load related info
                detained.LicenseInfo = clsLicense.FindByID(licenseID);
                if (detained.LicenseInfo != null)
                {
                    detained.DriverInfo = clsDriver.FindByID(detained.LicenseInfo.DriverID);
                    if (detained.DriverInfo != null)
                    {
                        detained.PersonInfo = clsPeople.FindPersonByID(detained.DriverInfo.PersonID);
                    }
                }

                return detained;
            }

            return null;
        }

        public static clsDetainedLicenses FindByLicenseID(int licenseID)
        {
            int detainID = 0;
            DateTime detainDate = DateTime.Now;
            decimal fineFees = 0;
            int createdByUserID = 0;
            bool isReleased = false;
            DateTime? releaseDate = null;
            int? releasedByUserID = null;
            int? releaseApplicationID = null;

            if (clsDBDetainedLicenses.FindByLicenseID(licenseID, ref detainID, ref detainDate,
                ref fineFees, ref createdByUserID, ref isReleased,
                ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                var detained = new clsDetainedLicenses
                {
                    DetainID = detainID,
                    LicenseID = licenseID,
                    DetainDate = detainDate,
                    FineFees = fineFees,
                    CreatedByUserID = createdByUserID,
                    IsReleased = isReleased,
                    ReleaseDate = releaseDate,
                    ReleasedByUserID = releasedByUserID,
                    ReleaseApplicationID = releaseApplicationID
                };

                detained.LicenseInfo = clsLicense.FindByID(licenseID);
                if (detained.LicenseInfo != null)
                {
                    detained.DriverInfo = clsDriver.FindByID(detained.LicenseInfo.DriverID);
                    if (detained.DriverInfo != null)
                    {
                        detained.PersonInfo = clsPeople.FindPersonByID(detained.DriverInfo.PersonID);
                    }
                }

                return detained;
            }

            return null;
        }

        public static bool IsLicenseDetained(int licenseID)
        {
            return clsDBDetainedLicenses.IsLicenseDetained(licenseID);
        }

        public static bool ReleaseDetainedLicense(int detainID, DateTime releaseDate,
            int releasedByUserID, int releaseApplicationID)
        {
            return clsDBDetainedLicenses.ReleaseDetainedLicense(detainID, releaseDate,
                releasedByUserID, releaseApplicationID);
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDBDetainedLicenses.GetAllDetainedLicenses();
        }
    }
}