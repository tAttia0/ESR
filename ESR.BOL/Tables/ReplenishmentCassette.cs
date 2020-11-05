using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ReplenishmentCassette))]
    [Table("REPLENISHMENTCASSETTE")]
    public partial class ReplenishmentCassette: IValidatableObject
    {
        [Key, Range(0, short.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Replenishment number")]
        public short ReplenishmentNo { get; set; }

        [Key, Range(1, 9, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Cassette Number")]
        public byte CassetteNo { get; set; }

        [ForeignKey(nameof(MediaType))]
        [Display(Name = "Media Type")]
        public byte MediaTypeNo { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Requested Value")]
        public decimal? RequestedValue { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Replenishment Value")]
        public decimal? ReplenishedValue { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Adjustment Replenished Value")]
        public decimal? AdjustmentReplenishedValue { get ; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Residual Value")]
        public decimal? ResidualValue { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Adjustment Residual Value")]
        public decimal? AdjustmentResidualValue { get ; set; } = 0;

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Adjustment Comments")]
        public string AdjustmentComments { get; set; }

        [ForeignKey(nameof(MediaTypeNo))]
        public virtual MediaType MediaType { get; set; }

        [NotMapped]
        [Display(Name = "Currency")]
        public string MediaTypeCodeCurrency => MediaType == null ? null : MediaType.CodeCurrency; 

        [NotMapped]
        [Display(Name = "Difference")]
        public decimal ReplenishedDifference => AdjustmentReplenishedValue.GetValueOrDefault(0) == 0 ? 0: ReplenishedValue.GetValueOrDefault(0) - AdjustmentReplenishedValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Residual Difference")]
        public decimal ResidualDifference => AdjustmentResidualValue.GetValueOrDefault(0) == 0 ? 0 : ResidualValue.GetValueOrDefault(0) - AdjustmentResidualValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Actual Value")]
        public decimal ActualValue
        {
            get
            {
                if (MediaType == null) return 0;

                return AdjustmentReplenishedValue.GetValueOrDefault(0) == 0 ? RequestedValue.GetValueOrDefault(0) : AdjustmentReplenishedValue.GetValueOrDefault(0);
            }
        }

        [NotMapped]
        [Display(Name = "Requested Note Amount")]
        public decimal RequestedNoteAmount => MediaType == null ? 0 : RequestedValue.GetValueOrDefault(0) / MediaType.Currency;

        [NotMapped]
        [Display(Name = "Replenished Note Amount")]
        public decimal ReplenishedNoteAmount => MediaType == null ? 0 : ReplenishedValue.GetValueOrDefault(0) / MediaType.Currency;

        [NotMapped]
        [Display(Name = "Residual Note Amount")]
        public decimal ResidualNoteAmount => MediaType == null ? 0 : ResidualValue.GetValueOrDefault(0) / MediaType.Currency;

        [NotMapped]
        [Display(Name = "Adjustment Replenished Note Amount")]
        public decimal AdjustmentReplenishedNoteAmount => MediaType == null ? 0 : AdjustmentReplenishedValue.GetValueOrDefault(0) / MediaType.Currency;

        [NotMapped]
        [Display(Name = "Adjusted Residual Note Amount")]
        public decimal AdjustedResidualNoteAmount => MediaType == null ? 0 : AdjustmentResidualValue.GetValueOrDefault(0) / MediaType.Currency;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if ((RequestedNoteAmount % 1) != 0)
                yield return new ValidationResult("Requested Note Amount Should be integer for cassette number " + CassetteNo, new[] { nameof(RequestedNoteAmount) });

            if ((AdjustmentReplenishedNoteAmount % 1) != 0)
                yield return new ValidationResult("Adjusted Note Amount Should be integer for cassette number " + CassetteNo, new[] { nameof(AdjustmentReplenishedNoteAmount) });
        }
    }
}
