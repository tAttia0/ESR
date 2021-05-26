using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(EmergencyCashMediaType))]
    [Table("EMERGENCYCASHMEDIATYPE")]
    public partial class EmergencyCashMediaType
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Emergency Cash")]
        [ForeignKey(nameof(EmergencyCash))]
        public int EmergencyCashNo { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Media Type")]
        public byte MediaTypeValue { get; set; }

        //[Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Emergency Cash Value")]
        public decimal? MediaValue { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }

        [ForeignKey(nameof(EmergencyCashNo))]
        public virtual EmergencyCash EmergencyCash { get; set; }


        [NotMapped]
        [Display(Name = "Emergency Cash Note Amount")]
        public decimal MediaNoteAmount => MediaTypeValue == 0 ? 0 : MediaValue.GetValueOrDefault(0) / MediaTypeValue;

    }
}
