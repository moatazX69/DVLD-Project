using System;
using Database_Project;

namespace Back_End_Project
{
    public class clsTests
    {
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public static int AddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            return clsDBTests.AddNewTest(testAppointmentID, testResult, notes, createdByUserID);
        }

        public static clsTests FindByID(int testID)
        {
            int testAppointmentID = 0;
            bool testResult = false;
            string notes = "";
            int createdByUserID = 0;

            if (clsDBTests.FindByID(testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
            {
                return new clsTests
                {
                    TestID = testID,
                    TestAppointmentID = testAppointmentID,
                    TestResult = testResult,
                    Notes = notes,
                    CreatedByUserID = createdByUserID
                };
            }

            return null;
        }

        public static clsTests FindByTestAppointmentID(int testAppointmentID)
        {
            int testID = 0;
            bool testResult = false;
            string notes = "";
            int createdByUserID = 0;

            if (clsDBTests.FindByTestAppointmentID(testAppointmentID, ref testID, ref testResult, ref notes, ref createdByUserID))
            {
                return new clsTests
                {
                    TestID = testID,
                    TestAppointmentID = testAppointmentID,
                    TestResult = testResult,
                    Notes = notes,
                    CreatedByUserID = createdByUserID
                };
            }

            return null;
        }
    }
}