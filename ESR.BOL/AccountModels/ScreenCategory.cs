using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.BOL.AccountModels
{
    [Table(nameof(ScreenCategory))]
    //[Table("SCREENCATEGORY")]
    public partial class ScreenCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [ForeignKey(nameof(Screens))]
        public byte ScreenCategoryNo { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        [XmlIgnore]
        [ForeignKey(nameof(ScreenCategoryNo))]
        public virtual ICollection<Screen> Screens { get; set; }

    }
}
