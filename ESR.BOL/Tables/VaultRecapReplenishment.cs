using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("VAULTRECAPREPLENISHMENT")]
    public partial class VaultRecapReplenishment
    {
        [Key, Range(0, int.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VaultRecapSummaryNo { get; set; }

        [Key, Range(0, short.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short ReplenishmentNo { get; set; }

        [ForeignKey(nameof(ReplenishmentNo))]
        public virtual Replenishment replenishment { get; set; }

    }
}
