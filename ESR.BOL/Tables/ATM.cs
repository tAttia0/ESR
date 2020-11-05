using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{

    //[Table(nameof(ATM))]
    [Table("ATM")]
    public partial class ATM
    {
        [Key]
        [StringLength(10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "ATM ID")]
        public string ATMID { get; set; }

        [Required]
        [StringLength(10)]
        [Display(Name = "Bank")]
        [ForeignKey(nameof(Bank))]
        public string BankID { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        [ForeignKey(nameof(Branch))]
        public string BranchID { get; set; }

        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Serial Number")]
        //[Index(IsUnique = true)]
        public string SrlNo { get; set; }

        [Display(Name = "ATM Brand")]
        [ForeignKey(nameof(ATMBrand))]
        public byte? ATMBrandNo { get; set; }

        [Display(Name = "ATM Type")]
        [ForeignKey(nameof(ATMType))]
        public byte ATMTypeNo { get; set; }

        [StringLength(5, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Class")]
        public string Class { get; set; }

        [StringLength(5, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Model")]
        public string Model { get; set; }

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "ATM City")]
        [ForeignKey(nameof(CountyCity))]
        public short? CityNo { get; set; }

        [Display(Name = "LATITUDE")]
        public double? LATITUDE { get; set; }

        [Display(Name = "LONGITUDE")]
        public double? LONGITUDE { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(ATMBrandNo))]
        public virtual ATMBrand ATMBrand { get; set; }

        [ForeignKey(nameof(ATMTypeNo))]
        public virtual ATMType ATMType { get; set; }

        [ForeignKey(nameof(CityNo))]
        public virtual CountyCity CountyCity { get; set; }
    }
}
