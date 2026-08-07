using System;
using System.Data;
using Database_Project;

namespace Back_End_Project
{
    public class clsTestAppointments
    {
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }

        public static int AddNewTestAppointment(int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, decimal paidFees, int createdByUserID)
        {
            return clsDBTestAppointments.AddNewTestAppointment(testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID);
        }

        public static DataTable GetTestAppointments(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return clsDBTestAppointments.GetTestAppointments(localDrivingLicenseApplicationID, testTypeID);
        }

        public static clsTestAppointments FindByID(int testAppointmentID)
        {
            int testTypeID = 0;
            int localDrivingLicenseApplicationID = 0;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = 0;
            bool isLocked = false;

            if (clsDBTestAppointments.FindByID(testAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked))
            {
                return new clsTestAppointments
                {
                    TestAppointmentID = testAppointmentID,
                    TestTypeID = testTypeID,
                    LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID,
                    AppointmentDate = appointmentDate,
                    PaidFees = paidFees,
                    CreatedByUserID = createdByUserID,
                    IsLocked = isLocked
                };
            }

            return null;
        }

        public static bool LockAppointment(int testAppointmentID)
        {
            return clsDBTestAppointments.LockAppointment(testAppointmentID);
        }

        public static int GetPassedTestsCount(int localDrivingLicenseApplicationID)
        {
            return clsDBTestAppointments.GetPassedTestsCount(localDrivingLicenseApplicationID);
        }

        public static bool HasPassedTest(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return clsDBTestAppointments.HasPassedTest(localDrivingLicenseApplicationID, testTypeID);
        }

        public static bool HasActiveAppointment(int localDrivingLicenseApplicationID, int testTypeID)
        {
            return clsDBTestAppointments.HasActiveAppointment(localDrivingLicenseApplicationID, testTypeID);
        }

        public static bool UpdateTestAppointmentDate(int testAppointmentID, DateTime newDate)
        {
            return clsDBTestAppointments.UpdateTestAppointmentDate(testAppointmentID, newDate);
        }
    }
}