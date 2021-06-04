using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("VAULTRECAPSUMMARY")]
    public partial class VaultRecapSummary
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public byte VaultRecapSummaryNo { get; set; }

        [Required]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Bank")]
        public string BankID { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        public string BranchID { get; set; }

        [Required]
        [Index(IsUnique = true)]
        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        public DateTime VaultRecapSummaryDate { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Closed Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? ClosedDate { get; set; }

        [ForeignKey(nameof(VaultRecapSummaryNo))]
        public virtual ICollection<VaultRecapSummaryValues> VaultRecapSummaryValues { get; set; }

    }

}
