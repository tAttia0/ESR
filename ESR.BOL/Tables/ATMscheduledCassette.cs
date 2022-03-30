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
        [Display(Name = "Currency Note")]
        public decimal CurrencyNote { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Scheduled Value")]
        public decimal? ScheduledValue { get; set; } = 0;

        [NotMapped]
        [Display(Name = "Scheduled Note Amount")]
        public decimal ScheduledNoteAmount => CurrencyNote == 0 ? 0 : ScheduledValue.GetValueOrDefault(0) / CurrencyNote;


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ScheduledNoteAmount % 1 != 0)
                yield return new ValidationResult("Note Amount (" + ScheduledNoteAmount + ") for Currency Note (" + CurrencyNote + ") Should be integer.");

            if (ScheduledValue <= 0)
                yield return new ValidationResult("Scheduled Value (" + ScheduledValue + ") for Currency Note (" + CurrencyNote + ") Should be greater than zero");

            if (CurrencyNote <= 0 )
                yield return new ValidationResult("Currency Note (" + CurrencyNote + ") for Scheduled Value(" + ScheduledValue + ") Should be greater than zero");
        }
    }
}
