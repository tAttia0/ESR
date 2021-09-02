using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESR.DAL.Reports.Context
{
    public class ReportBase : ContextBase
    {
        public const string MediaTypeSymbol = "US ";
        public const string XMLMediaTypeSymbol = "USD";

        public void CheckfilteredFields(FilteredFields filteredFields)
        {
            if (filteredFields == null)
                throw new ArgumentException("Please select filtered Fields");
            if (filteredFields.BankID == null || filteredFields.BankID.Trim() == "") throw new ArgumentException("Please select Bank");
            if (filteredFields.BranchIDs == null || filteredFields.BranchIDs.Count() == 0) throw new ArgumentException("Please select filtered Branch");
            filteredFields.BranchIDs = CommonFuncations.ConvertStringArrayToStringList(filteredFields.BranchIDs[0]);
        }

        public void CheckfilteredFieldsDateRange(FilteredFields filteredFields)
        {
            if (filteredFields.FromDate == default || filteredFields.ToDate == default)
                throw new ArgumentException("Please select Date Range");
        }

        public string GetValueOrDefaultDate(DateTime dateTime)
        {
            const string ReportDateFormat = "MM/dd/yyyy";

            if (dateTime == default)
                return "";
            else
                return dateTime.ToString(ReportDateFormat);
        }

    }
}
