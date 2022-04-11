using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ESR.BOL.Tables
{
    //[Table(nameof(Replenishment))]
    [Table("REPLENISHMENT")]
    public partial class Replenishment: IValidatableObject
    {

        [Key, Range(0, short.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Replenishment number")]
        [ForeignKey(nameof(ReplenishmentCassette))]
        public short ReplenishmentNo { get; set; }

        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Control ID")]
        //[ForeignKey(nameof(ReplenishmentControl))]
        public string ControlID { get; set; }

        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        //[ForeignKey(nameof(Branch))]
        public string BranchID { get; set; }

        [Required]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM ID")]
        [ForeignKey(nameof(ATM))]        
        public string ATMID { get; set; }

        public bool ATMinSchedule { get; set; }

        [Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Required]
        [Display(Name = "Replenishment Type")]
        [ForeignKey(nameof(ReplenishmentType))]
        public byte ReplenishmentTypeNo { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Working Day")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? WorkingDay { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Adjustment Working Day")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? AdjustmentWorkingDay { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Settlement Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? SettlementDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Begin Balance Value")]
        public decimal? BeginBalanceValue { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Dispense Balance Value")]
        public decimal? DispenseValue { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Ending Balance Value")]
        public decimal? EndingBalanceValue { get; set; } = 0;

        [Column(TypeName = "date")]
        [Display(Name = "vault Recap Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? vaultRecapDate { get; set; }

        public int? VaultRecapSummaryNo { get; set; }
        public int? AdjustmentVaultRecapSummaryNo { get; set; }


        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Comments")]
        public string Comments { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "vault Recap Adjustment Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? vaultRecapAdjustmentDate { get; set; }


        [Display(Name = "CreatedDate")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}", ConvertEmptyStringToNull = true)]
        public DateTime? CreatedDate { get; set; }

        [Display(Name = "Updated Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}", ConvertEmptyStringToNull = true)]
        public DateTime? UpdatedDate { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Closed Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? ClosedDate { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Replenished Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? ReplenishedDate { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [NotMapped]
        public int DifferentDays
        {
            get
            {
                if (WorkingDay == null || SettlementDate == null) return 0;
                DateTime tempDate = (DateTime)SettlementDate;
                return WorkingDay.GetValueOrDefault().Subtract(tempDate).Days;
            }
        }

        [NotMapped]
        public int DaysLate
        {
            get
            {
                if (WorkingDay.GetValueOrDefault() == default) return 0;
                return WorkingDay.GetValueOrDefault().Subtract(DateTime.Now).Days;
            }
        }

        [NotMapped]
        [Display(Name = "Total Requested Value")]
        public decimal TotalRequestedValue
        {
            get
            {
                if (ReplenishmentCassette is null) return 0;
                return ReplenishmentCassette
                    .Where(WhereRow => WhereRow.ReplenishmentNo == ReplenishmentNo)
                    .Sum(SumRow => SumRow.RequestedValue.GetValueOrDefault(0));
            }
        }

        [NotMapped]
        [Display(Name = "Total Replenishment Value")]
        public decimal TotalReplenishedValue
        {
            get
            {
                if (ReplenishmentCassette is null) return 0;
                return ReplenishmentCassette
                    .Where(WhereRow => WhereRow.ReplenishmentNo == ReplenishmentNo)
                    .Sum(SumRow => SumRow.ReplenishedValue.GetValueOrDefault(0));
            }
        }

        [NotMapped]
        [Display(Name = "Total Residual Value")]
        [DisplayFormat(DataFormatString = "{#,##0.00}")]
        public decimal TotalResidualValue { get 
            {
                if (ReplenishmentCassette is null) return 0;
                return ReplenishmentCassette
                    .Where(WhereRow => WhereRow.ReplenishmentNo == ReplenishmentNo)
                    .Sum(SumRow => SumRow.ResidualValue.GetValueOrDefault());
            }  
        }

        [NotMapped]
        [Display(Name = "Total Adjustment Replenished Value")]
        [DisplayFormat(DataFormatString = "{#,##0.00}")]
        public decimal TotalAdjustmentReplenishedValue
        {
            get
            {
                if (ReplenishmentCassette is null) return 0;
                return ReplenishmentCassette
                    .Where(WhereRow => WhereRow.ReplenishmentNo == ReplenishmentNo)
                    .Sum(SumRow => SumRow.AdjustmentReplenishedValue.GetValueOrDefault());
            }
        }

        [NotMapped]
        [Display(Name = "Total Adjustment Residual Value")]
        [DisplayFormat(DataFormatString = "{#,##0.00}")]
        public decimal TotalAdjustmentResidualValue
        {
            get
            {
                if (ReplenishmentCassette is null) return 0;
                return ReplenishmentCassette
                    .Where(WhereRow => WhereRow.ReplenishmentNo == ReplenishmentNo)
                    .Sum(SumRow => SumRow.AdjustmentResidualValue.GetValueOrDefault());
            }
        }

        [NotMapped]
        [Display(Name = "Over or short value")]
        public decimal OverOrShortValue => TotalResidualValue - EndingBalanceValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Over value")]
        public decimal OverValue => OverOrShortValue >= 0 ? OverOrShortValue : 0;

        [NotMapped]
        [Display(Name = "Short value")]
        public decimal ShortValue => OverOrShortValue < 0 ? Math.Abs(OverOrShortValue) : 0;

        [ForeignKey(nameof(ReplenishmentNo))]
        public virtual ICollection<ReplenishmentCassette> ReplenishmentCassette { get; set; }

        [ForeignKey(nameof(ReplenishmentTypeNo))]
        public virtual ReplenishmentType ReplenishmentType { get; set; }

        [ForeignKey(nameof(ATMID))]
        public virtual ATM ATM { get; set; }

        [ForeignKey(nameof(ControlID) + ", " + nameof(BranchID))]
        public virtual ReplenishmentControl ReplenishmentControl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BeginBalanceValue.GetValueOrDefault(0) - DispenseValue.GetValueOrDefault(0) != EndingBalanceValue.GetValueOrDefault(0))
            {
                yield return new ValidationResult("Begin Balance and Dispense Balance are not the same as Ending Balance", new[] { nameof(EndingBalanceValue) });
            }
        }
    }

    [NotMapped]
    public partial class ReplenishATMResult
    {
        public Replenishment Replenishment { get; set; }
        public string Result { get; set; }
        public bool IsReplenished { get; set; }
    }

    [NotMapped]
    public partial class CountOfRowsByGroup
    {
        public string GroupByFiled { get; set; }
        public int CountOfRows { get; set; }
    }
}
