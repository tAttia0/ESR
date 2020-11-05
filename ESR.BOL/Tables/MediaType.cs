using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(MediaType))]
    [Table("MEDIATYPE")]
    public partial class MediaType
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Media Type Number")]
        public byte MediaTypeNo { get; set; }

        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index("IX_MediaTypeCodeCurrency", Order = 0,IsUnique =true)]
        [Display(Name = "Media Type Code")]
        public string Code { get; set; }

        [Required]
        [Range(0, short.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Index("IX_MediaTypeCodeCurrency", Order = 1, IsUnique = true)]
        [Display(Name = "Media Type Currency")]
        public short Currency { get; set; }

        [NotMapped]
        [Display(Name = "Currency")]
        public string CodeCurrency => Code + "-" + Currency;
    }
}
