using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ESR.BOL.Tables
{
    [Table("SCHEDULERTYPE")]
    public partial class SchedulerType
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte SchedulerTypeNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        public string Description { get; set; }
    }

    [Table("EVERYOTHERWEEKTYPE")]
    public partial class EveryOtherWeekType
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte EveryOtherWeekTypeNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        public string Description { get; set; }
    }

    [Table("WEEKDAYS")]
    public partial class WeekDays
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte WeekDayNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        public string Description { get; set; }
    }

    [Table("MONTHLYREPEATERTYPES")]
    public partial class MonthlyRepeaterTypes
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte MonthlyRepeaterTypeNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        public string Description { get; set; }
    }

    [Table("MONTHLYREPEATER")]
    public partial class MonthlyRepeater
    {
        [Key, Range(0, byte.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte MonthlyRepeaterNo { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Required]
        [Index(IsUnique = true)]
        public string Description { get; set; }
    }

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

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Address")]
        public string Address { get; set; }

        public byte SchedulerTypeNo { get; set; }

        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }
        public bool Sunday { get; set; }

        public byte EveryOtherWeekTypeNo { get; set; }

        [ForeignKey(nameof(EveryOtherWeekDay))]
        public byte EveryOtherWeekDayNo { get; set; }

        public byte MonthlyRepeaterTypeNo { get; set; }

        public byte MonthlyRepeaterNo { get; set; }

        [ForeignKey(nameof(MonthlyRepeaterDay))]
        public byte MonthlyRepeaterDayNo { get; set; }

        [ForeignKey(nameof(BankID))]
        public virtual Bank Bank { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(ATMID))]
        public virtual ICollection<ATMscheduledCassette> ATMscheduledCassette { get; set; }

        [ForeignKey(nameof(SchedulerTypeNo))]
        public virtual SchedulerType SchedulerType { get; set; }

        [ForeignKey(nameof(EveryOtherWeekTypeNo))]
        public virtual EveryOtherWeekType EveryOtherWeekType { get; set; }

        [ForeignKey(nameof(EveryOtherWeekDayNo))]
        public virtual WeekDays EveryOtherWeekDay { get; set; }

        [ForeignKey(nameof(MonthlyRepeaterTypeNo))]
        public virtual MonthlyRepeaterTypes MonthlyRepeaterType { get; set; }

        [ForeignKey(nameof(MonthlyRepeaterNo))]
        public virtual MonthlyRepeater MonthlyRepeater { get; set; }

        [ForeignKey(nameof(MonthlyRepeaterDayNo))]
        public virtual WeekDays MonthlyRepeaterDay { get; set; }

        [NotMapped]
        public int NoOfCassettes => ATMscheduledCassette == null ? 0 : ATMscheduledCassette.Count;

        [NotMapped]
        public decimal TotalScheduledValue => ATMscheduledCassette == null ? 0 : ATMscheduledCassette.Sum(x=> x.ScheduledValue).GetValueOrDefault(0);
    }
}
