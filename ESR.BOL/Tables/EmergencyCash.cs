using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(EmergencyCash))]
    [Table("EMERGENCYCASH")]
    public partial class EmergencyCash
    {
        //public EmergencyCash()
        //{
        //    EmergencyCashMediaType = new HashSet<EmergencyCashMediaType>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey(nameof(EmergencyCashMediaType))]
        [Display(Name = "Emergency Cash Number")]
        public int EmergencyCashNo { get; set; }

        [Required]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Bank")]
        [ForeignKey(nameof(Bank))]
        public string BankID { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        [ForeignKey(nameof(Branch))]
        public string BranchID { get; set; }

        [Index(IsUnique = true)]
        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        public DateTime EmergencyCashDate { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Source/Destination")]
        public string SourceDestination { get; set; }

        [ForeignKey(nameof(EmergencyCashNo))]
        public virtual ICollection<EmergencyCashMediaType> EmergencyCashMediaType { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }
    }
}
