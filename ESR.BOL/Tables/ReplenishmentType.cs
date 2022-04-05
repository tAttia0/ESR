using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ReplenishmentType))]
    [Table("REPLENISHMENTTYPE")]
    public partial class ReplenishmentType
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Replenishment Type Number")]
        public byte ReplenishmentTypeNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        [Display(Name = "Replenishment Type Description")]
        public string Description { get; set; }

        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Index(IsUnique = true)]
        [Display(Name = "Replenishment symbol for XML")]
        public string XmlSymbol { get; set; }
    }
}
