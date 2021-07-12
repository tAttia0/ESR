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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VaultRecapSummaryNo { get; set; }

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

        [Display(Name = "Total number Of Replenished ATMs")]
        public byte NoOfReplenishedATMs { get; set; }

        [StringLength(250, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Closed Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? ClosedDate { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch branch { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(VaultRecapSummaryNo))]
        public virtual ICollection<VaultRecapSummaryValues> VaultRecapSummaryValues { get; set; }

    }

}
