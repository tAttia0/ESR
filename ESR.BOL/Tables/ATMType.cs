using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ATMType))]
    [Table("ATMTYPE")]
    public partial class ATMType
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "ATM Type Number")]
        public byte ATMTypeNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        [Display(Name = "ATM Type Description")]
        public string Description { get; set; }

    }
}
