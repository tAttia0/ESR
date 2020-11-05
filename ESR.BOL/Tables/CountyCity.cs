using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(CountyCity))]
    [Table("COUNTYCITY")]
    public partial class CountyCity
    {

        [Key, Range(0, short.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short CityNo { get; set; }

        [Required]
        [Display(Name = "State")]
        [StringLength(2, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [ForeignKey(nameof(CountyState))]
        public string StateCode { get; set; }

        [Required]
        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "City Name")]
        public string CityName { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string County { get; set; }

        [Display(Name = "LATITUDE")]
        public double? LATITUDE { get; set; }

        [Display(Name = "LONGITUDE")]
        public double? LONGITUDE { get; set; }

        [NotMapped]
        [Display(Name = "State Name")]
        public string StateName { get { return CountyState == null ? null : CountyState.StateName; } }

        [ForeignKey(nameof(StateCode))]
        public virtual CountyState CountyState { get; set; }
    }
}
