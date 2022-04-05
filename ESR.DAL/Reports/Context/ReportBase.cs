using System;

namespace ESR.DAL.Reports.Context
{
    public class ReportBase : ContextBase
    {
        public const string MediaTypeSymbol = "US ";
        public const string XMLMediaTypeSymbol = "USD";
        //public const string XmlFormatedZeroValue = "0.000";
        public const int XmlZeroValue = 0;

        public string GetValueOrDefaultDate(DateTime? dateTime)
        {
            const string ReportDateFormat = "MMddyyyy";

            if (dateTime == default)
                return "";
            else
                return dateTime.GetValueOrDefault().ToString(ReportDateFormat);
        }

        public string GetFormatedValueNumber(decimal? valueNumber,bool ThreeZerosAfterDot)
        {
            string valueNumberFormat = ThreeZerosAfterDot? "F3": "F2";

            return valueNumber.GetValueOrDefault(0).ToString(valueNumberFormat);
        }

        public string GetValueOrEmptyString(string valueString)
        {
            if (String.IsNullOrEmpty(valueString)) return "";
            return valueString;
        }
    }
}
