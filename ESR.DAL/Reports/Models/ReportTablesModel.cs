using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.DAL.Reports.Models
{
    [NotMapped]
    public partial class ReportHeader
    {
        public string BankID { get; set; }

        public string BankName { get; set; }

        public string CITName { get; set; }

        public string BranchID { get; set; }

        public string BranchCity { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string VaultRecapDate { get; set; }
    }

    [NotMapped]
    public partial class VaultRecapReportTable : ReportHeader
    {
        public string MediaTypeCodeCurrency { get; set; }

        public decimal BeginBalanceValue { get; set; } = 0;

        public decimal CashIn { get; set; } = 0;

        public decimal CashOut { get; set; } = 0;

        public decimal CashDepositIn { get; set; } = 0;

        public decimal AdjustmentValuePlus { get; set; } = 0;

        public decimal AdjustmentValueMinus { get; set; } = 0;

        public decimal ResidualValue { get; set; } = 0;

        public decimal ReplenishmentValue { get; set; } = 0;

        public decimal EndingBalanceValue { get; set; } = 0;

        public decimal EmergencyCashValue { get; set; } = 0;

        public decimal StageCashValue { get; set; } = 0;

        public decimal CashAvailableValue { get; set; } = 0;
    }

    [NotMapped]
    public partial class AdjustmentsReportTable : ReportHeader
    {

        public string ReplenishmentDate { get; set; }

        public string AdjustmentDate { get; set; }

        public string ATMID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        //[Column(TypeName = "money")]
        [DisplayFormat(DataFormatString = "{##,#}")]
        public decimal ReplenishmentValueAdjustment { get; set; }

        //[Column(TypeName = "money")]
        [DisplayFormat(DataFormatString = "{##,#}")]
        public decimal ReplenishmentResidualAdjustment { get; set; }

        public string Comments { get; set; }

        public string AdjustmentOffSet
        {
            get
            {
                if (ReplenishmentValueAdjustment == 0) return "-";
                if (ReplenishmentValueAdjustment > 0) return "Plus";
                if (ReplenishmentValueAdjustment < 0) return "Minus";
                return "";
            }
        }

        public string VaultRecapOffSet
        {
            get
            {
                if (ReplenishmentValueAdjustment == 0) return "-";
                if (ReplenishmentValueAdjustment > 0) return "Minus";
                if (ReplenishmentValueAdjustment < 0) return "Plus";
                return "";

            }
        }
    }

    [NotMapped]
    public partial class OutOfBalanceReportTable : ReportHeader
    {
        public string ReplenishmentDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string CUR { get; set; }

        public string ReplenishmentType { get; set; }

        public decimal EndingBalanceValue { get; set; } = 0;

        public decimal ResidualValue { get; set; } = 0;

        public decimal Difference => EndingBalanceValue - ResidualValue;

    }

    [NotMapped]
    public partial class BulkAcknowledgmentReportTable : ReportHeader
    {
        public string RecapDate { get; set; }

        public string CurrencySourceOrDestination { get; set; }

        public string SourceOrDestinationLocation { get; set; }

        public string TransferCode { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal CashIn { get; set; }

        public decimal CashOut { get; set; }

        public string TransferCategory { get; set; }
    }

    [NotMapped]
    public partial class DepositAcknowledgmentReportTable : ReportHeader
    {
        public string SettleDate { get; set; }
        public string BagNumber { get; set; }
        public string ATMID { get; set; }
        public decimal TicketAmount { get; set; }
        public decimal DepositAmount { get; set; }
        public decimal AmountOver { get; set; }
        public decimal AmountShort { get; set; }
        public decimal MediaTypeCodeCurrency { get; set; }
        public decimal MediaValue { get; set; }
    }
    [NotMapped]
    public partial class EarlyLateSettlementReportTable : ReportHeader
    {
        public string ScheduledDate { get; set; }

        public string ActualDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal ReplenishmentValue { get; set; } = 0;

        public string DifferentDays { get; set; }
    }

    [NotMapped]
    public partial class MissingSettlementReportTable : ReportHeader
    {
        public string ScheduledDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal RequestedValue { get; set; } = 0;

        public string Dayslate { get; set; }
    }

    [NotMapped]
    public partial class ReplenishmentScheduledReportTable : ReportHeader
    {
        public string ScheduledDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal RequestedValue { get; set; } = 0;

        public bool Replenished { get; set; }
    }

    [NotMapped]
    public partial class SettlementReportTable : ReportHeader
    {
        public string SettlementDate { get; set; }

        public string AdjustmentDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public string ReplenishmentType { get; set; }

        public decimal ReplenishmentValue { get; set; } = 0;

        public decimal BeginBalanceValue { get; set; } = 0;

        public decimal DispenseValue { get; set; } = 0;

        public decimal EndingBalanceValue { get; set; } = 0;

        public decimal ResidualValue { get; set; } = 0;

        public decimal OverValue { get; set; } = 0;

        public decimal ShortValue { get; set; } = 0;
    }

    [NotMapped]
    public partial class ExcelSettlementReportTable : ReportHeader
    {
        public string SettlementDate { get; set; }

        public string ATMID { get; set; }

        public decimal ReplenishmentValue { get; set; } = 0;

        public decimal BeginBalanceValue { get; set; } = 0;

        public decimal DispenseValue { get; set; } = 0;

        public decimal EndingBalanceValue { get; set; } = 0;

        public decimal ResidualValue { get; set; } = 0;

    }
    [NotMapped]
    public partial class VarianceByAmountReportTable : ReportHeader
    {
        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string SettlementDate { get; set; }

        public string ScheduledDate { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal ReplenishmentValue { get; set; } = 0;

        public decimal ScheduledValue { get; set; } = 0;

        public decimal Difference { get; set; } = 0;
    }

    [NotMapped]
    public partial class UnmatchedSettlementReportTable : ReportHeader
    {
        public string SettlementDate { get; set; }

        public string VRDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal ReplenishmentValue { get; set; } = 0;

        public decimal BeginBalanceValue { get; set; } = 0;

        public decimal DispenseValue { get; set; } = 0;

        public decimal EndingBalanceValue { get; set; } = 0;

        public decimal ResidualValue { get; set; } = 0;

        public decimal OverValue { get; set; } = 0;

        public decimal ShortValue { get; set; } = 0;

    }

    [NotMapped]
    public partial class FilteredFields
    {        
        public List<string> BranchIDs { get; set; }
        public DateTime WorkingDay { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool ReportForEachBranch { get; set; }
    }

    [NotMapped]
    public partial class VaultRecapSummaryResult
    {
        public FilteredFields filteredFields { get; set; }
        public bool IsEditable { get; set; }
        public byte NoOfReplenishedATMs { get; set; }
        public bool isForSave { get; set; }
        public DateTime? SavedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DateTime? PreviousDayClosedDate { get; set; }
        public bool IsAdmin { get; set; }

        public List<Replenishment> ReplenishedATMs { get; set; }
        public List<dynamic> PivotTable { get; set; }
    }
}
