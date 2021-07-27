using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(BulkCash))]
    [Table("BULKCASH")]
    public partial class BulkCash
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Bulk Cash Number")]
        [ForeignKey(nameof(BulkCashMediaType))]
        public int BulkCashNo { get; set; }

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

        [Required]
        //[Index(IsUnique = true)]
        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        public DateTime BulkCashDate { get; set; }

        [Display(Name = "Transfer Code")]
        //plus value= false or null, minus value = true
        public bool? TransferCode { get; set; }

        [Display(Name = "Transfer Category")]
        [ForeignKey(nameof(TransferCategory))]
        public byte TransferCategoryNo { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Source/Destination")]
        public string SourceDestination { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }

        public bool? WNC { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Working Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime WorkingDay { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "vault Recap Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? vaultRecapDate { get; set; }

        [ForeignKey(nameof(BulkCashNo))]
        public virtual ICollection<BulkCashMediaType> BulkCashMediaType { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(TransferCategoryNo))]
        public virtual TransferCategory TransferCategory { get; set; }

        [NotMapped]
        [Display(Name = "Transfer Category Description")]
        public string TransferCategoryDescription => TransferCategory == null ? null : TransferCategory.Description;

        [NotMapped]
        public decimal BulkCashMediaTypeTotal
        {
            get
            {
                if (BulkCashMediaType == default) return 0;
                if (BulkCashMediaType.Count == 0) return 0;
                decimal Total = 0;
                foreach (var item in BulkCashMediaType)
                    Total += item.MediaValue;

                return Total;
            }
        }

    }
}
