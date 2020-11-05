using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(BulkCashMediaType))]
    [Table("BULKCASHMEDIATYPE")]
    public partial class BulkCashMediaType
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Bulk Cash")]
        [ForeignKey(nameof(BulkCash))]
        public int BulkCashNo { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Media Type")]
        [ForeignKey(nameof(MediaType))]
        public byte MediaTypeNo { get; set; }

        //[Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Value")]
        public decimal MediaValue { get; set; }

        [Display(Name = "Transfer Category")]
        [ForeignKey(nameof(TransferCategory))]
        public byte TransferCategoryNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }

        [ForeignKey(nameof(MediaTypeNo))]
        public virtual MediaType MediaType { get; set; }

        [NotMapped]
        [Display(Name = "Requested Note Amount")]
        public decimal ValueNoteAmount => MediaType == null ? 0 : MediaValue / MediaType.Currency;


        [NotMapped]
        [Display(Name = "Currency")]
        public string MediaTypeCodeCurrency => MediaType == null ? null : MediaType.CodeCurrency;

        [NotMapped]
        [Display(Name = "Transfer Category Description")]
        public string TransferCategoryDescription => TransferCategory == null ? null : TransferCategory.Description;

        [NotMapped]
        [Display(Name = "Transfer Code")]
        //plus value= false or null, minus value = true
        public bool? TransferCode {get
            {
                if (BulkCash != null) return BulkCash.TransferCode;
                return null;
            } }

        [NotMapped]
        //[Column(TypeName = "money")]
        [Display(Name = "Cash In")]
        public decimal CashIn => (TransferCode == null || TransferCode == false) ? MediaValue : 0;

        [NotMapped]
        //[Column(TypeName = "money")]
        [Display(Name = "Cash Out")]
        public decimal CashOut => TransferCode == true ? MediaValue : 0;

        [ForeignKey(nameof(BulkCashNo))]
        public virtual BulkCash BulkCash { get; set; }

        [ForeignKey(nameof(TransferCategoryNo))]
        public virtual TransferCategory TransferCategory { get; set; }
    }
}
