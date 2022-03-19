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

        [Key, Range(1, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Media Type value")]
        public decimal MediaTypeValue { get; set; }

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

        [NotMapped]
        [Display(Name = "Difference")]
        public decimal ReplenishedDifference => AdjustmentReplenishedValue.GetValueOrDefault(0) == 0 ? 0: ReplenishedValue.GetValueOrDefault(0) - AdjustmentReplenishedValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Difference between Requested value and Replenished value")]
        public decimal RequestedReplenishedDifference =>  RequestedValue.GetValueOrDefault(0) - ReplenishedValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Residual Difference")]
        public decimal ResidualDifference => AdjustmentResidualValue.GetValueOrDefault(0) == 0 ? 0 : ResidualValue.GetValueOrDefault(0) - AdjustmentResidualValue.GetValueOrDefault(0);

        [NotMapped]
        [Display(Name = "Actual Value")]
        public decimal ActualReplenishedValue
        {
            get
            {
                return AdjustmentReplenishedValue.GetValueOrDefault(0) == 0 ? RequestedValue.GetValueOrDefault(0) : AdjustmentReplenishedValue.GetValueOrDefault(0);
            }
        }

        [NotMapped]
        [Display(Name = "Requested Note Amount")]
        public decimal RequestedNoteAmount => MediaTypeValue == 0 ? 0 : RequestedValue.GetValueOrDefault(0) / MediaTypeValue;

        [NotMapped]
        [Display(Name = "Replenished Note Amount")]
        public decimal ReplenishedNoteAmount => MediaTypeValue == 0 ? 0 : ReplenishedValue.GetValueOrDefault(0) / MediaTypeValue;

        [NotMapped]
        [Display(Name = "Residual Note Amount")]
        public decimal ResidualNoteAmount => MediaTypeValue == 0 ? 0 : ResidualValue.GetValueOrDefault(0) / MediaTypeValue;

        [NotMapped]
        [Display(Name = "Adjustment Replenished Note Amount")]
        public decimal AdjustmentReplenishedNoteAmount => MediaTypeValue == 0 ? 0 : AdjustmentReplenishedValue.GetValueOrDefault(0) / MediaTypeValue;

        [NotMapped]
        [Display(Name = "Adjusted Residual Note Amount")]
        public decimal AdjustedResidualNoteAmount => MediaTypeValue == 0 ? 0 : AdjustmentResidualValue.GetValueOrDefault(0) / MediaTypeValue;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if ((RequestedNoteAmount % 1) != 0)
                yield return new ValidationResult("Requested Note Amount Should be integer for media value " + MediaTypeValue, new[] { nameof(RequestedNoteAmount) });

            if ((ReplenishedNoteAmount % 1) != 0)
                yield return new ValidationResult("Replenished Note Amount Should be integer for media value " + MediaTypeValue, new[] { nameof(ReplenishedNoteAmount) });

            if ((ResidualNoteAmount % 1) != 0)
                yield return new ValidationResult("Residual Note Amount Should be integer for media value " + MediaTypeValue, new[] { nameof(ResidualNoteAmount) });

            if ((AdjustmentReplenishedNoteAmount % 1) != 0)
                yield return new ValidationResult("Adjusted Note Amount Should be integer for media value " + MediaTypeValue, new[] { nameof(AdjustmentReplenishedNoteAmount) });
        }
    }
}
