using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.AccountModels
{
    [Table(nameof(UserBranch))]
    public partial class UserBranch
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(128)]
        public string Id { get; set; }

        [Key]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch ID")]
        [Column(Order = 1)]
        public string BranchID { get; set; }

    }
}
