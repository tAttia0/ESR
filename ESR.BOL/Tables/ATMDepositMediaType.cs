using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("ATMDEPOSITMEDIATYPE")]
    public partial class ATMDepositMediaType: IValidatableObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey(nameof(atmDeposit))]
        public int ATMDepositNo { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Currency Note")]
        public decimal CurrencyNote { get; set; }

        //[Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Value")]
        public decimal MediaValue { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }


        [NotMapped]
        [Display(Name = "Note Amount")]
        public decimal ValueNoteAmount => CurrencyNote == 0 ? 0 : MediaValue / CurrencyNote;



        [ForeignKey(nameof(ATMDepositNo))]
        public virtual ATMDeposit atmDeposit { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(ValueNoteAmount % 1 != 0)
                yield return new ValidationResult("Note Amount (" + ValueNoteAmount + ") for Currency Note (" + CurrencyNote + ") Should be integer.");

            if (MediaValue <= 0)
                yield return new ValidationResult("Media Value (" + MediaValue + ") for Currency Note (" + CurrencyNote + ") Should be greater than zero");

            if (CurrencyNote <= 0)
                yield return new ValidationResult("Currency Note (" + CurrencyNote + ") for Scheduled Value(" + MediaValue + ") Should be greater than zero");
        }

    }
}
