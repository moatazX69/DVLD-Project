using System;
using System.Data;
using Database_Project;

namespace Back_End_Project
{
    public class clsTestTypes
    {
        public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }

        public static DataTable GetAllTestTypes()
        {
            return clsDBTestTypes.GetAllTestTypes();
        }

        public static bool UpdateTestType(int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
        {
            return clsDBTestTypes.UpdateTestType(testTypeID, testTypeTitle, testTypeDescription, testTypeFees);
        }

        public static clsTestTypes FindByID(int testTypeID)
        {
            string title = "";
            string description = "";
            decimal fees = 0;

            if (clsDBTestTypes.FindByID(testTypeID, ref title, ref description, ref fees))
            {
                return new clsTestTypes
                {
                    TestTypeID = testTypeID,
                    TestTypeTitle = title,
                    TestTypeDescription = description,
                    TestTypeFees = fees
                };
            }

            return null;
        }
    }
}