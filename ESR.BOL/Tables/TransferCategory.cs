using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.BOL.Tables
{
    //[Table(nameof(TransferCategory))]
    [Table("TRANSFERCATEGORY")]
    public partial class TransferCategory
    {

        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Transfer Category Number")]
        [ForeignKey(nameof(BulkCashMediaType))]
        public byte TransferCategoryNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        [Display(Name = "Transfer Category Description")]
        public string Description { get; set; }

        [XmlIgnore]
        [ForeignKey(nameof(TransferCategoryNo))]
        public virtual ICollection<BulkCashMediaType> BulkCashMediaType { get; set; }
}
}
