using System.Collections.Generic;

namespace ESR.WebAPI
{
    public static class ControllerName
    {
        public const string Home = "Home";

        public const string ATM = "ATM";
        public const string ATMType = "ATMType";
        public const string ATMBrand = "ATMBrand";
        public const string Bank = "Bank";
        public const string BulkCash = "BulkCash";
        public const string EmergencyCash = "EmergencyCash";
        public const string StageCash = "StageCash";
        public const string CIT = "CIT";
        public const string MediaType = "MediaType";
        public const string Replenishment = "Replenishment";
        public const string ReplenishmentControl = "ReplenishmentControl";
        public const string ReplenishmentType = "ReplenishmentType";
        public const string TransferCategory = "TransferCategory";
        public const string CountyCity = "CountyCity";
        public const string CountyState = "CountyState";
        public const string UserAdmin = "Admin";

        public const string Reports = "Reports";
        public const string ReportsPDF = "PDFReports";

        public const string Branch = "Branch";
        public const string CITTeam = "CITTeam";

        public const string Test = "Test";

        public const string ViewAdjustmentsReport = "ViewAdjustmentsReport";

        public static List<string> ControllerNameList = new List<string>() {
            ATM,
            ATMType,
            ATMBrand,
            Bank,
            BulkCash,
            EmergencyCash,
            StageCash,
            CIT,
            MediaType,
            Replenishment,
            ReplenishmentControl,
            ReplenishmentType,
            TransferCategory,
            CountyCity,
            CountyState,
            UserAdmin,

            Reports,
            ReportsPDF,

            Branch,
            CITTeam,

            Test,
            ViewAdjustmentsReport
        };

    }
}