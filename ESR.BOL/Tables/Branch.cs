using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Xml.Serialization;

namespace ESR.BOL.Tables
{

    //[Table(nameof(Branch))]
    [Table("BRANCH")]
    public partial class Branch
    {

        [Key]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Branch ID")]
        public string BranchID { get; set; }

        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "CIT")]
        [ForeignKey(nameof(CIT))]
        public string CITID { get; set; }

        [Required]
        [StringLength(100, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch Name")]
        //[Index(IsUnique = true)]
        public string BranchName { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(10)]
        [Display(Name = "Bank")]
        [ForeignKey(nameof(Bank))]
        public string BankID { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual ICollection<ATM> ATMs { get; set; }

        [XmlIgnore]
        [ForeignKey(nameof(CITID))]
        public virtual CIT CIT { get; set; }

        [NotMapped]
        public int NoOfATMs
        {
            get
            {
                if (ATMs == null) return 0;
                return ATMs.Count(x => x.Active == true);
            }
        }
    }
}
