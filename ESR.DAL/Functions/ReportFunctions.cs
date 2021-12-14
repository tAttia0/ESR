using ESR.DAL.Reports.Models;
using System;
using System.Linq;

namespace ESR.DAL.Functions
{
    public class ReportFunctions
    {
        private static void CheckfilteredFields(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            if (filteredFields == null)
                throw new ArgumentException("Please select filtered Fields");
            if (filteredFields.BankID == null || filteredFields.BankID.Trim() == "")
                throw new ArgumentException("Please select Bank");
            if (filteredFields.BranchIDs == null || filteredFields.BranchIDs.Count() == 0)
                throw new ArgumentException("Please select filtered Branch");
            

            filteredFields.BranchIDs = CommonFunctions.ConvertStringArrayToStringList(filteredFields.BranchIDs[0]);
        }

        private static void CheckfilteredFieldsDateRange(FilteredFields filteredFields)
        {
            if (filteredFields.FromDate == default || filteredFields.ToDate == default)
                throw new ArgumentException("Please select Date Range");
        }


        public static void CheckfilteredFieldsForReplenishment(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            CheckfilteredFieldsDateRange(filteredFields);
        }

        public static void CheckfilteredFieldsForVaultRecap(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            if (filteredFields.WorkingDay == default) CheckfilteredFieldsDateRange(filteredFields);
        }


    }
}
