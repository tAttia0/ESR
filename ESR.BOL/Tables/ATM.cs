using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ESR.BOL.Tables
{
    
    public partial class ATMSchedulerPlanner
    {
        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }
        public bool Sunday { get; set; }

        public byte SchedulerTypeNo { get; set; }
        public byte EveryOtherWeekTypeNo { get; set; }
        public byte EveryOtherWeekDayNo { get; set; }
        public byte MonthlyRepeaterTypeNo { get; set; }
        public byte MonthlyRepeaterNo { get; set; }
        public byte MonthlyRepeaterDayNo { get; set; }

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


    }
    public partial class ATMDepositSchedulerPlanner: ATMSchedulerPlanner
    {

        public bool DepositMonday { get; set; }
        public bool DepositTuesday { get; set; }
        public bool DepositWednesday { get; set; }
        public bool DepositThursday { get; set; }
        public bool DepositFriday { get; set; }
        public bool DepositSaturday { get; set; }
        public bool DepositSunday { get; set; }
        
        public byte DepositSchedulerTypeNo { get; set; }
        public byte DepositEveryOtherWeekTypeNo { get; set; }
        public byte DepositEveryOtherWeekDayNo { get; set; }
        public byte DepositMonthlyRepeaterTypeNo { get; set; }
        public byte DepositMonthlyRepeaterNo { get; set; }
        public byte DepositMonthlyRepeaterDayNo { get; set; }

        
        [ForeignKey(nameof(DepositSchedulerTypeNo))]
        public virtual SchedulerType DepositSchedulerType { get; set; }

        [ForeignKey(nameof(DepositEveryOtherWeekTypeNo))]
        public virtual EveryOtherWeekType DepositEveryOtherWeekType { get; set; }

        [ForeignKey(nameof(DepositEveryOtherWeekDayNo))]
        public virtual WeekDays DepositEveryOtherWeekDay { get; set; }

        [ForeignKey(nameof(DepositMonthlyRepeaterTypeNo))]
        public virtual MonthlyRepeaterTypes DepositMonthlyRepeaterType { get; set; }

        [ForeignKey(nameof(DepositMonthlyRepeaterNo))]
        public virtual MonthlyRepeater DepositMonthlyRepeater { get; set; }

        [ForeignKey(nameof(DepositMonthlyRepeaterDayNo))]
        public virtual WeekDays DepositMonthlyRepeaterDay { get; set; }
    }

    //[Table(nameof(ATM))]
    [Table("ATM")]
    public partial class ATM: ATMDepositSchedulerPlanner
    {
        [Key]
        [StringLength(10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "ATM ID")]
        public string ATMID { get; set; }

        [Required]
        [StringLength(15, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Branch")]
        [ForeignKey(nameof(Branch))]
        public string BranchID { get; set; }

        [StringLength(200, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "ATM Address")]
        public string Address { get; set; }
        public bool Active { get; set; }

        [ForeignKey(nameof(BranchID))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(ATMID))]
        public virtual ICollection<ATMscheduledCassette> ATMscheduledCassette { get; set; }

        [NotMapped]
        public int NoOfCassettes => ATMscheduledCassette == null ? 0 : ATMscheduledCassette.Count;

        [NotMapped]
        public decimal TotalScheduledValue => ATMscheduledCassette == null ? 0 : ATMscheduledCassette.Sum(x=> x.ScheduledValue).GetValueOrDefault(0);
    }
}
