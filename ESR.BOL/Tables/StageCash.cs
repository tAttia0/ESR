using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(StageCash))]
    [Table("STAGECASH")]
    public partial class StageCash
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Stage Cash Number")]
        [ForeignKey(nameof(StageCashMediaType))]
        public int StageCashNo { get; set; }

        [Required]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Bank")]
        public string BankID { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        public string BranchID { get; set; }

        [Index(IsUnique = true)]
        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        public DateTime StageCashDate { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Source/Destination")]
        public string SourceDestination { get; set; }

        [ForeignKey(nameof(StageCashNo))]
        public virtual ICollection<StageCashMediaType> StageCashMediaType { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }
    }
}
