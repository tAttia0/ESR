using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESR.DAL.ProcessUploadedFiles
{
    static class DaySymbol
    {
        public static string Monday = "M";
        public static string Tuesday = "T";
        public static string Wednesday = "W";
        public static string Thursday = "TH";
        public static string Friday = "F";
        public static string Saturday = "ST";
        public static string Sunday = "SN";
    }

    static class DayShortName
    {
        public static string Monday = "mon";
        public static string Tuesday = "tue";
        public static string Wednesday = "wed";
        public static string Thursday = "thu";
        public static string Friday = "fri";
        public static string Saturday = "sat";
        public static string Sunday = "sun";
    }

    public class RejectedExcelSheetRow
    {
        public string ATMID { get; set; }
        public List<string> Reason { get; set; }
        public int RowNumber { get; set; }
    }
    public class ExcelFileMediaType
    {
        public bool ProceedMediaType { get; set; }
        public string MediaTypeValueText { get; set; }
        public string ScheduledValueText { get; set; }

        public byte MediaTypeValue { get; set; }
        public decimal ScheduledValue { get; set; }
    }
    public class ExcelFileColumns
    {
        public string BankID { get; set; }
        public string Vendor { get; set; }
        public string Address { get; set; }
        public string BranchID { get; set; }
        public string ControlID { get; set; }
        public string Frequency { get; set; }
        public string NoOfMediaType { get; set; }
        public List<ExcelFileMediaType> MediaType { get; set; }
    }

    public class BaseScheduleExcelFile : ContextBase
    {
        public readonly List<string> branches;
        public readonly bool IsAdminUser;

        public BaseScheduleExcelFile(List<string> branches, bool isAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = isAdminUser;
        }

        public void CheckFields(ExcelFileColumns excelFileColumns, ref RejectedExcelSheetRow rejectedATMRow)
        {
            if (string.IsNullOrEmpty(excelFileColumns.Vendor)) rejectedATMRow.Reason.Add("Vendor column is empty");

            if (string.IsNullOrEmpty(excelFileColumns.BankID)) rejectedATMRow.Reason.Add("Bank ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.BranchID)) rejectedATMRow.Reason.Add("Branch ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.Frequency)) rejectedATMRow.Reason.Add("Frequency column is empty");

            if (db.Set<Bank>().Find(excelFileColumns.BankID) is null)
                rejectedATMRow.Reason.Add("cannot find Bank ID " + excelFileColumns.BankID + " in the database");
        }

        public int GetMonthlyRepeaterDayNo(string WeekDayString)
        {
            if (WeekDayString.StartsWith(DayShortName.Monday)) return 0;
            if (WeekDayString.StartsWith(DayShortName.Tuesday)) return 1;
            if (WeekDayString.StartsWith(DayShortName.Wednesday)) return 2;
            if (WeekDayString.StartsWith(DayShortName.Thursday)) return 3;
            if (WeekDayString.StartsWith(DayShortName.Friday)) return 4;
            if (WeekDayString.StartsWith(DayShortName.Saturday)) return 5;
            if (WeekDayString.StartsWith(DayShortName.Sunday)) return 6;
            return -1;
        }

        public int GetEveryOtherWeekDayNo(string WeekDayString)
        {
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Monday)) return 0;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Tuesday)) return 1;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Wednesday)) return 2;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Thursday)) return 3;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Friday)) return 4;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Saturday)) return 5;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Sunday)) return 6;
            return -1;
        }

    }
}
