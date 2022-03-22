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
        [Display(Name = "Media Type")]
        public decimal MediaTypeValue { get; set; }

        //[Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Value")]
        public decimal MediaValue { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }


        [NotMapped]
        [Display(Name = "Note Amount")]
        public decimal ValueNoteAmount => MediaTypeValue == 0 ? 0 : MediaValue / MediaTypeValue;



        [ForeignKey(nameof(ATMDepositNo))]
        public virtual ATMDeposit atmDeposit { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if ((MediaValue % 1) != 0 || MediaValue <= 0)
                yield return new ValidationResult("Media Value (" + MediaValue + ") for Media Type Value (" + MediaTypeValue + ") Should be integer and greater than zero");

            if (MediaTypeValue <= 0)
                yield return new ValidationResult("Media Type Value (" + MediaTypeValue + ") for Scheduled Value(" + MediaValue + ") Should be greater than zero");
        }

    }
}
