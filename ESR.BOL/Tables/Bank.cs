using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{

    //[Table(nameof(Bank))]
    [Table("BANK")]
    public partial class Bank
    {

        [Key]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Bank ID")]
        public string BankID { get; set; }

        [Required]
        [StringLength(100, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Bank Name")]
        [Index(IsUnique = true)]
        public string BankName { get; set; }

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Bank Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Bank City")]
        [ForeignKey(nameof(CountyCity))]
        public short? CityNo { get; set; }


        [StringLength(5, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [RegularExpression("(^\\d{5}(-\\d{4})?$)|(^[ABCEGHJKLMNPRSTVXY]{1}\\d{1}[A-Z]{1} *\\d{1}[A-Z]{1}\\d{1}$)",
            ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "InvalidField")] // US or Canada
        [Index(IsUnique = true)]
        [Display(Name = "Bank Zip Code")]
        public string ZipCode { get; set; }

        [ForeignKey(nameof(CityNo))]
        public virtual CountyCity CountyCity { get; set; }
    }
}
