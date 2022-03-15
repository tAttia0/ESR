using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
}
