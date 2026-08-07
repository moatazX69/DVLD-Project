using System;
using Database_Project;

namespace Back_End_Project
{
    public class clsDriver
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        public static int AddNewDriver(int personID, int createdByUserID)
        {
            return clsDBDriver.AddNewDriver(personID, createdByUserID);
        }

        // NEW: Find driver by Person ID
        public static clsDriver FindByPersonID(int personID)
        {
            int driverID = 0;
            int createdByUserID = 0;
            DateTime createdDate = DateTime.Now;

            if (clsDBDriver.FindByPersonID(personID, ref driverID, ref createdByUserID, ref createdDate))
            {
                return new clsDriver
                {
                    DriverID = driverID,
                    PersonID = personID,
                    CreatedByUserID = createdByUserID,
                    CreatedDate = createdDate
                };
            }

            return null;
        }

        // NEW: Find driver by Driver ID
        public static clsDriver FindByID(int driverID)
        {
            int personID = 0;
            int createdByUserID = 0;
            DateTime createdDate = DateTime.Now;

            if (clsDBDriver.FindByID(driverID, ref personID, ref createdByUserID, ref createdDate))
            {
                return new clsDriver
                {
                    DriverID = driverID,
                    PersonID = personID,
                    CreatedByUserID = createdByUserID,
                    CreatedDate = createdDate
                };
            }

            return null;
        }
    }
}