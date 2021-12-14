using System;

namespace ESR.DAL.Reports.Context
{
    public class ReportBase : ContextBase
    {
        public const string MediaTypeSymbol = "US ";
        public const string XMLMediaTypeSymbol = "USD";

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
