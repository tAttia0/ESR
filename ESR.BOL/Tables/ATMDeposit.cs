using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESR.BOL.Tables
{
    [Table("ATMDEPOSIT")]
    public partial class ATMDeposit: IValidatableObject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Bulk Cash Number")]
        [ForeignKey(nameof(atmDepositMediaType))]
        public int ATMDepositNo { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Settle Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime SettleDate { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string BagNumber { get; set; }

        [StringLength(10)]
        [Display(Name = "Outsource Reference Number")]
        public string ATMID { get; set; }

        [Range(0, double.MaxValue, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "Range0_254")]
        public decimal TicketAmount { get; set; }

        [StringLength(50, ErrorMessageResourceType = typeof(ErrorMessages), ErrorMessageResourceName = "FieldLenght")]
        public string Comments { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "Working Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime WorkingDay { get; set; }

        [Column(TypeName = "date")]
        [Display(Name = "vault Recap Date")]
        [DisplayFormat(DataFormatString = "{ddd, dd-MMM-yyyy HH:mm}", ConvertEmptyStringToNull = true, NullDisplayText = "Pleas select the Date")]
        public DateTime? vaultRecapDate { get; set; }

        [ForeignKey(nameof(ATMDepositNo))]
        public virtual ICollection<ATMDepositMediaType> atmDepositMediaType { get; set; }

        [ForeignKey(nameof(ATMID))]
        public virtual ATM aTM { get; set; }


        [NotMapped]
        public decimal ATMDepositMediaTypeTotal
        {
            get
            {
                if (atmDepositMediaType == default) return 0;
                if (atmDepositMediaType.Count == 0) return 0;
                decimal Total = 0;
                foreach (var item in atmDepositMediaType)
                    Total += item.MediaValue;

                return Total;
            }
        }

        [NotMapped]
        public decimal AmountOver
        {
            get
            {
                if (ATMDepositMediaTypeTotal == default || TicketAmount == default) return 0;
                var deff = TicketAmount - ATMDepositMediaTypeTotal;
                if (deff >= 0)
                    return deff;
                else
                    return 0;
            }
        }

        [NotMapped]
        public decimal AmountShort
        {
            get
            {
                if (ATMDepositMediaTypeTotal == default || TicketAmount == default) return 0;
                var deff = TicketAmount - ATMDepositMediaTypeTotal;
                if (deff < 0)
                    return Math.Abs(deff);
                else
                    return 0;
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ATMDepositMediaTypeTotal <= 0)
                yield return new ValidationResult("Total Media Value Should be greater than zero");

        }
    }
}
