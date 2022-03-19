using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("ATMDEPOSITMEDIATYPE")]
    public partial class ATMDepositMediaType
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

    }
}
