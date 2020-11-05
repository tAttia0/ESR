using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.AccountModels
{
    [Table(nameof(Screen))]
    //[Table("SCREEN")]
    public partial class Screen
    {
        [Key]
        [StringLength(100)]
        public string ScreenName { get; set; }

        public string ScreenURL { get; set; }

        //[ForeignKey(nameof(ScreenCategory))]
        public byte ScreenCategoryNo { get; set; }

        public byte OrderNumber { get; set; }
        
        public bool Editable { get; set; }

        [NotMapped]
        public bool? CanViewList { get; set; }

        [NotMapped]
        public bool? CanAdd { get; set; }

        [NotMapped]
        public bool? CanUpdate { get; set; }

        [NotMapped]
        public bool? CanDelete { get; set; }

        //[ForeignKey(nameof(ScreenCategoryNo))]
        //public virtual ScreenCategory ScreenCategory { get; set; }

    }
}
