using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL
{
    [NotMapped]
    public partial class ReportHeader
    {
        public string BankID { get; set; }

        public string BankName { get; set; }

        public string CITName { get; set; }

        public string CITID { get; set; }

        public string BranchID { get; set; }

        public string BranchCity { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? FromDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? ToDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? VaultRecapDate { get; set; }

        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}")]
        public static DateTime? RunTime => DateTime.Now;

    }

    [NotMapped]
    public partial class AdjustmentsReportTable: ReportHeader
    {
        
        public DateTime? ReplenishmentDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? AdjustmentDate { get; set; }

        public string ATMID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        //[Column(TypeName = "money")]
        [DisplayFormat(DataFormatString = "{##,#}")]
        public decimal? ReplenishmentValueAdjustment { get; set; }

        //[Column(TypeName = "money")]
        [DisplayFormat(DataFormatString = "{##,#}")]
        public decimal? ReplenishmentResidualAdjustment { get; set; }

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
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? ReplenishmentDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string CUR { get; set; }

        public string ReplenishmentType { get; set; }

        public decimal? EndingBalanceValue { get; set; } = 0;

        public decimal? ResidualValue { get; set; } = 0;

        public decimal Difference => EndingBalanceValue.GetValueOrDefault(0) - ResidualValue.GetValueOrDefault(0) ;

    }

    [NotMapped]
    public partial class BulkAcknowledgmentReportTable : ReportHeader
    {        
        public DateTime? RecapDate { get; set; }

        public string CurrencySourceOrDestination { get; set; }

        public string SourceOrDestinationLocation { get; set; }

        public string TransferCode { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? CashIn { get; set; }

        public decimal? CashOut { get; set; }

        public string TransferCategory { get; set; }
    }

    [NotMapped]
    public partial class EarlyLateSettlementReportTable : ReportHeader
    {        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime ScheduledDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? ActualDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? ReplenishmentValue { get; set; } = 0;

        public string DifferentDays { get; set; }
    }

    [NotMapped]
    public partial class MissingSettlementReportTable : ReportHeader
    {        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime ScheduledDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? RequestedValue { get; set; } = 0;

        public string Dayslate { get; set; }
    }

    [NotMapped]
    public partial class ReplenishmentScheduledReportTable : ReportHeader
    {        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime ScheduledDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? RequestedValue { get; set; } = 0;

        public bool Replenished { get; set; }
    }

    [NotMapped]
    public partial class SettlementReportTable : ReportHeader
    {        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? SettlementDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? AdjustmentDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public string ReplenishmentType { get; set; }

        public decimal? ReplenishmentValue { get; set; } = 0;

        public decimal? BeginBalanceValue { get; set; } = 0;

        public decimal? DispenseValue { get; set; } = 0;

        public decimal? EndingBalanceValue { get; set; } = 0;

        public decimal? ResidualValue { get; set; } = 0;

        public decimal? OverValue { get; set; } = 0;
        
        public decimal? ShortValue { get; set; } = 0;
    }

    [NotMapped]
    public partial class VarianceByAmountReportTable : ReportHeader
    {        
        public string ATMID { get; set; }
        
        public string ControlID { get; set; }
        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? SettlementDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? ScheduledDate { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? ReplenishmentValue { get; set; } = 0;

        public decimal? ScheduledValue { get; set; } = 0;

        public decimal? Difference { get; set; } = 0;
    }

    [NotMapped]
    public partial class UnmatchedSettlementReportTable : ReportHeader
    {        
        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? SettlementDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? VRDate { get; set; }

        public string ATMID { get; set; }

        public string ControlID { get; set; }

        public string MediaTypeCodeCurrency { get; set; }

        public decimal? ReplenishmentValue { get; set; } = 0;

        public decimal? BeginBalanceValue { get; set; } = 0;

        public decimal? DispenseValue { get; set; } = 0;

        public decimal? EndingBalanceValue { get; set; } = 0;

        public decimal? ResidualValue { get; set; } = 0;

        public decimal? OverValue { get; set; } = 0;

        public decimal? ShortValue { get; set; } = 0;

    }

    [NotMapped]
    public partial class VaultRecapReportTable : ReportHeader
    {        
        public int MediaTypeValue { get; set; }
        
        public decimal? BeginBalanceValue { get; set; } = 0;

        public decimal? CashIn { get; set; } = 0;

        public decimal? CashOut { get; set; } = 0;

        public decimal? CashDepositIn { get; set; } = 0;

        public decimal? AdjustmentValuePlus { get; set; } = 0;

        public decimal? AdjustmentValueMinus { get; set; } = 0;

        public decimal? ResidualValue { get; set; } = 0;
        
        public decimal? ReplenishmentValue { get; set; } = 0;
        
        public decimal? EndingBalanceValue { get; set; } = 0;

        public decimal? EmergencyCashValue { get; set; } = 0;

        public decimal? StageCashValue { get; set; } = 0;

        public decimal? CashAvailableValue { get; set; } = 0;
    }

    [NotMapped]
    public partial class FilteredFields
    {
        public string BankID { get; set; }

        public string BranchID { get; set; }

        public string CITID { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? VaultRecapDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? FromDate { get; set; }

        [Column(TypeName = "date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}")]
        public DateTime? ToDate { get; set; }
    }

    [NotMapped]
    public partial class VaultRecapSummaryResult
    {
        public FilteredFields filteredFields { get; set; }
        public bool IsEditable { get; set; }
        public byte NoOfReplenishedATMs { get; set; }
        public int NoOfBranchATMs { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DateTime? PreviousDayClosedDate { get; set; }
        public bool IsAdmin { get; set; }
        public string Comments { get; set; }
        public List<dynamic> PivotTable { get; set; }
    }
}
