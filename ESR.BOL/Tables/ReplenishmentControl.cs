using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ESR.BOL.Tables
{
    //[Table(nameof(ReplenishmentControl))]
    [Table("REPLENISHMENTCONTROL")]
    public partial class ReplenishmentControl
    {
        [Key]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Control ID")]
        [ForeignKey(nameof(Replenishment))]
        public string ControlID { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        [Required]
        public DateTime ScheduledDate { get; set; }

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

        [ForeignKey(nameof(ControlID))]
        public virtual ICollection<Replenishment> Replenishment { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        //[ForeignKey(nameof(BankID) + ", " + nameof(BranchID))]
        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [NotMapped]
        public virtual int NoOfATMs => Replenishment is null? 0: Replenishment.Count(CountRow => CountRow.ControlID == ControlID);
       
    }
}
