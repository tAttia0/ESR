using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("VAULTRECAPSUMMARYVALUES")]
    public partial class VaultRecapSummaryValues : IValidatableObject
    {
        [Key, Range(0, int.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VaultRecapSummaryNo { get; set; }

        [Key]
        [Display(Name = "Currency Note")]
        [Column(Order = 1)]
        public decimal CurrencyNote { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Beginning Bulk Cash Position")]
        public decimal BeginningBulkCashPositionValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(+) Inbound Bulk Value")]
        public decimal InboundBulkPlusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(+) Inbound Residual Value")]
        public decimal InboundResidualPlusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(+) Cash Deposit Value")]
        public decimal CashDepositPlusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(+) Adjustment Value")]
        public decimal AdjustmentPlusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(-) Adjustment Value")]
        public decimal AdjustmentMinusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(-) Outbound Replenishment Value")]
        public decimal OutboundReplenishmentMinusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(-) Outbound Bulk Value")]
        public decimal OutboundBulkMinusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "Expected Physical Count")]
        public decimal ExpectedPhysicalCountValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(-) Emergency Cash Value")]
        public decimal EmergencyCashMinusValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        [Display(Name = "(-) Stage Cash Value")]
        public decimal StageCashMinusValue { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var ValidExpectedPhysicalCount = ExpectedPhysicalCountValue == 
                                            BeginningBulkCashPositionValue 
                                            + InboundBulkPlusValue
                                            + InboundResidualPlusValue
                                            + CashDepositPlusValue
                                            + AdjustmentPlusValue
                                            - AdjustmentMinusValue
                                            - OutboundReplenishmentMinusValue
                                            - OutboundBulkMinusValue;

            if (!ValidExpectedPhysicalCount)
                yield return new ValidationResult("Expected Physical Count for Currency Note (" + CurrencyNote + ") not equal to Beginning Bulk Cash Position + Inbound Bulk + Cash Deposit + Inbound Residual + Adjustment - Adjustment - Outbound Replenishment - Outbound Bulk");


            var ValidCashAvailable = ExpectedPhysicalCountValue - EmergencyCashMinusValue - StageCashMinusValue > 0;

            //if (!ValidCashAvailable)
            //    yield return new ValidationResult("Cash Available for Currency Note (" + CurrencyNote + ") cannot be less than zero.");
        }
    }
}
