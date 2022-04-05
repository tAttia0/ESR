using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ESR.BOL.Tables
{
    [Table("VAULTRECAPSUMMARY")]
    public partial class VaultRecapSummary
    {
        [Key, Range(0, int.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VaultRecapSummaryNo { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        public string BranchID { get; set; }

        [Required]
        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        public DateTime VaultRecapSummaryDate { get; set; }

        [Display(Name = "Total number Of Replenished ATMs")]
        public byte NoOfReplenishedATMs { get; set; }

        [Display(Name = "Inbound Bulk Transfer Category No")]
        public byte? InboundBulkTransferCategoryNo { get; set; }

        [Display(Name = "Outbound Bulk Transfer Category No")]
        public byte? OutboundBulkTransferCategoryNo { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Inbound Bulk Source/Destination")]
        public string InboundBulkSourceDestination { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Outbound Bulk Source/Destination")]
        public string OutboundBulkSourceDestination { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Saved Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? SavedDate { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Closed Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? ClosedDate { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch branch { get; set; }

        [ForeignKey(nameof(VaultRecapSummaryNo))]
        public virtual ICollection<VaultRecapSummaryValues> vaultRecapSummaryValues { get; set; }

        public virtual decimal BeginningBulkCashPositionValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.BeginningBulkCashPositionValue);
        public virtual decimal InboundBulkPlusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.InboundBulkPlusValue);
        public virtual decimal InboundResidualPlusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.InboundResidualPlusValue);
        public virtual decimal CashDepositPlusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.CashDepositPlusValue);
        public virtual decimal AdjustmentPlusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.AdjustmentPlusValue);
        public virtual decimal AdjustmentMinusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.AdjustmentMinusValue);
        public virtual decimal OutboundReplenishmentMinusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.OutboundReplenishmentMinusValue);
        public virtual decimal OutboundBulkMinusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.OutboundBulkMinusValue);
        public virtual decimal EmergencyCashMinusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.EmergencyCashMinusValue);
        public virtual decimal StageCashMinusValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.StageCashMinusValue);
        public virtual decimal ExpectedPhysicalCountValueTotal => vaultRecapSummaryValues == null ? 0 : vaultRecapSummaryValues.Sum(x => x.ExpectedPhysicalCountValue);

    }

}
