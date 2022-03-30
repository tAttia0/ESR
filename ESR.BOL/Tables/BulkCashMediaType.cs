using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(BulkCashMediaType))]
    [Table("BULKCASHMEDIATYPE")]
    public partial class BulkCashMediaType: IValidatableObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Bulk Cash")]
        [ForeignKey(nameof(BulkCash))]
        public int BulkCashNo { get; set; }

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
        [Display(Name = "Requested Note Amount")]
        public decimal ValueNoteAmount => CurrencyNote == 0 ? 0 : MediaValue / CurrencyNote;

        [NotMapped]
        [Display(Name = "Transfer Code")]
        //plus value= false or null, minus value = true
        public bool? TransferCode {get
            {
                if (BulkCash != null) return BulkCash.TransferCode;
                return null;
            } }

        [NotMapped]
        //[Column(TypeName = "money")]
        [Display(Name = "Cash In")]
        public decimal CashIn => (TransferCode == null || TransferCode == false) ? MediaValue : 0;

        [NotMapped]
        //[Column(TypeName = "money")]
        [Display(Name = "Cash Out")]
        public decimal CashOut => TransferCode == true ? MediaValue : 0;

        [ForeignKey(nameof(BulkCashNo))]
        public virtual BulkCash BulkCash { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ValueNoteAmount % 1 != 0)
                yield return new ValidationResult("Note Amount (" + ValueNoteAmount + ") for Currency Note (" + CurrencyNote + ") Should be integer.");

            if (MediaValue <= 0)
                yield return new ValidationResult("Media Value (" + MediaValue + ") for Media Type Value (" + CurrencyNote + ") Should be integer and greater than zero");

            if (CurrencyNote <= 0)
                yield return new ValidationResult("Media Type Value (" + CurrencyNote + ") for Scheduled Value(" + MediaValue + ") Should be greater than zero");
        }
    }
}
