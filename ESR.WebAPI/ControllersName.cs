using System.Collections.Generic;

namespace ESR.WebAPI
{
    public static class ControllerName
    {
        public const string Home = "Home";

        public const string ATM = "ATM";
        public const string MediaTypeValue = "MediaTypeValue";
        public const string Bank = "Bank";
        public const string BulkCash = "BulkCash";
        public const string CIT = "CIT";
        public const string Replenishment = "Replenishment";
        public const string ReplenishmentControl = "ReplenishmentControl";
        public const string ReplenishmentType = "ReplenishmentType";
        public const string TransferCategory = "TransferCategory";
        public const string UserAdmin = "Admin";

        public const string ReportsPDF = "PDFReports";

        public const string Branch = "Branch";
        public const string Coding = "Coding";
        public const string VaultRecapSummary = "VaultRecapSummary";

        public const string Test = "Test";
        public const string ATMDeposit = "ATMDeposit";
        public const string ViewAdjustmentsReport = "ViewAdjustmentsReport";

        public static List<string> ControllerNameList = new List<string>() {
            ATM,
            Bank,
            BulkCash,
            CIT,
            Replenishment,
            ReplenishmentControl,
            ReplenishmentType,
            TransferCategory,
            UserAdmin,

            ReportsPDF,

            Branch,

            Test,
            ATMDeposit,
            ViewAdjustmentsReport
        };

    }
}