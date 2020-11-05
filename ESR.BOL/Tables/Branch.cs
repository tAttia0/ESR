using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.BOL.Tables
{

    //[Table(nameof(Branch))]
    [Table("BRANCH")]
    public partial class Branch
    {

        [Key]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Branch ID")]
        public string BranchID { get; set; }

        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "CIT")]
        [ForeignKey(nameof(CIT))]
        public string CITID { get; set; }

        [Required]
        [StringLength(100, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch Name")]
        //[Index(IsUnique = true)]
        public string BranchName { get; set; }

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Branch City")]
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
        public virtual CIT CIT { get; set; }
    }
}
