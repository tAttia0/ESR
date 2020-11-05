using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.BOL.Tables
{
    //[Table(nameof(CIT))]
    [Table("CIT")]
    public partial class CIT
    {
        [Key]
        [StringLength(10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "CIT ID")]
        public string CITID { get; set; }

        [StringLength(100, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Display(Name = "CIT Name")]
        [Index(IsUnique = true)]
        public string CITName { get; set; }

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Address { get; set; }

        [Display(Name = "CIT City")]
        [ForeignKey(nameof(CountyCity))]
        public short? CityNo { get; set; }

        [Display(Name = "LATITUDE")]
        public double? LATITUDE { get; set; }

        [Display(Name = "LONGITUDE")]
        public double? LONGITUDE { get; set; }

        [ForeignKey(nameof(CityNo))]
        public virtual CountyCity CountyCity { get; set; }

        [XmlIgnore]
        [ForeignKey(nameof(CITID))]
        public virtual ICollection<Branch> Branch { get; set; }


    }
}
