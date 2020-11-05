using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
