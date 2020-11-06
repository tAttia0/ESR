using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.AccountModels
{
    [Table(nameof(UserScreen))]
    //[Table("USERSCREEN")]
    public partial class UserScreen
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(128)]
        public string Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [ForeignKey(nameof(Screens))]
        [StringLength(100)]
        public string ScreenName { get; set; }

        public bool CanViewList { get; set; }

        public bool CanAdd { get; set; }

        public bool CanUpdate { get; set; }

        public bool CanDelete { get; set; }

        //[NotMapped]
        //public string ScreenCategoryDescription => screen?.ScreenCategory?.Description;

        [ForeignKey(nameof(ScreenName))]
        public virtual Screen Screens { get; set; }


    }
}
