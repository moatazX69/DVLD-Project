using System;
using System.Data;
using Database_Project;

namespace Back_End_Project
{
    public class clsLicenseClasses
    {
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidityLength { get; set; }
        public decimal ClassFees { get; set; }

        public static DataTable GetAllLicenseClasses()
        {
            return clsDBLicenseClasses.GetAllLicenseClasses();
        }

        public static clsLicenseClasses FindByID(int licenseClassID)
        {
            string className = "";
            string classDescription = "";
            byte minimumAllowedAge = 0;
            byte defaultValidityLength = 0;
            decimal classFees = 0;

            if (clsDBLicenseClasses.FindByID(licenseClassID, ref className, ref classDescription,
                ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
            {
                return new clsLicenseClasses
                {
                    LicenseClassID = licenseClassID,
                    ClassName = className,
                    ClassDescription = classDescription,
                    MinimumAllowedAge = minimumAllowedAge,
                    DefaultValidityLength = defaultValidityLength,
                    ClassFees = classFees
                };
            }

            return null;
        }

        public static decimal GetClassFees(int licenseClassID)
        {
            return clsDBLicenseClasses.GetClassFees(licenseClassID);
        }
    }
}