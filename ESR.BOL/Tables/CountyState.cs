using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    //[Table(nameof(CountyState))]
    [Table("COUNTRYSTATE")]
    public partial class CountyState
    {
        //public CountyState()
        //{
        //    CountyCity = new HashSet<CountyCity>();
        //}

        [Key]
        [StringLength(2, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "State Code")]
        //[ForeignKey(nameof(CountyCity))]
        public string StateCode { get; set; }

        [Required]
        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "State Name")]
        public string StateName { get; set; }

        [Display(Name = "LATITUDE")]
        public double? LATITUDE { get; set; }

        [Display(Name = "LONGITUDE")]
        public double? LONGITUDE { get; set; }

        //[ForeignKey(nameof(StateCode))]
        //public virtual ICollection<CountyCity> CountyCity { get; set; }

    }
}
