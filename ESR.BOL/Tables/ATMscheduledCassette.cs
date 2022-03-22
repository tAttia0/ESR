using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ReplenishmentCassette))]
    [Table("ATMSCHEDULEDCASSETTE")]
    public partial class ATMscheduledCassette : IValidatableObject
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "ATM ID")]
        public string ATMID { get; set; }

        [Key]
        [Column(Order = 1)]
        [Display(Name = "Media Type value")]
        public decimal MediaTypeValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Scheduled Value")]
        public decimal? ScheduledValue { get; set; } = 0;

        [NotMapped]
        [Display(Name = "Scheduled Note Amount")]
        public decimal ScheduledNoteAmount => MediaTypeValue == 0 ? 0 : ScheduledValue.GetValueOrDefault(0) / MediaTypeValue;


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if ((ScheduledValue % 1) != 0 || ScheduledValue <= 0)
                yield return new ValidationResult("Scheduled Value (" + ScheduledValue + ") for Media Type Value (" + MediaTypeValue + ") Should be integer and greater than zero");

            if (MediaTypeValue <= 0 )
                yield return new ValidationResult("Media Type Value (" + MediaTypeValue + ") for Scheduled Value(" + ScheduledValue + ") Should be greater than zero");
        }
    }
}
