using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ATMBrand))]
    [Table("ATMBRAND")]
    public partial class ATMBrand
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "ATM Brand Number")]
        public byte ATMBrandNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        [Display(Name = "ATM Brand Description")]
        public string Description { get; set; }
    }
}
