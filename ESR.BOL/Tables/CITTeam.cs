using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{

    //[Table(nameof(CITTeam))]
    [Table("CITTEAM")]
    public partial class CITTeam
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "CIT Name")]
        [ForeignKey(nameof(CIT))]
        public string CITID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Team Number")]
        public byte CITTeamNo { get; set; }

        [Required]
        [StringLength(100, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        [Display(Name = "Team Name")]
        public string CITTeamName { get; set; }

        [StringLength(50)]
        [EmailAddress]
        [Display(Name = "Team Email Address")]
        public string email { get; set; }

        [ForeignKey(nameof(CITID))]
        public virtual CIT CIT { get; set; }

    }
}
