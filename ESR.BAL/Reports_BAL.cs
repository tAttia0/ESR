using ESR.BOL;
using ESR.DAL;
using System.Collections.Generic;

namespace ESR.BAL
{
    public class Reports_BAL
    {
        private Reports_DAL obj_DAL;

        public Reports_BAL()
        {
            obj_DAL = new Reports_DAL();
        }

        public ICollection<AdjustmentsReportTable> GetAdjustmentsReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetAdjustmentsReport(filteredFields);
        }

        public ICollection<OutOfBalanceReportTable> GetOutOfBalanceReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetOutOfBalanceReport(filteredFields);
        }

        public ICollection<BulkAcknowledgmentReportTable> GetBulkAcknowledgmentReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetBulkAcknowledgmentReport(filteredFields);
        }
        
        public ICollection<EarlyLateSettlementReportTable> GetEarlyLateSettlementReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetEarlyLateSettlementReport(filteredFields);
        }

        public ICollection<MissingSettlementReportTable> GetMissingSettlementReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetMissingSettlementReport(filteredFields);
        }

        public ICollection<ReplenishmentScheduledReportTable> GetReplenishmentScheduledReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetReplenishmentScheduledReport(filteredFields);
        }

        public ICollection<SettlementReportTable> GetSettlementReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetSettlementReport(filteredFields);
        }
        
        public ICollection<VarianceByAmountReportTable> GetVarianceByAmountReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetVarianceByAmountReport(filteredFields);
        }

        public ICollection<UnmatchedSettlementReportTable> GetUnmatchedSettlementReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetUnmatchedSettlementReport(filteredFields);
        }

        public ICollection<VaultRecapReportTable> GetVaultRecapReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetVaultRecapReport(filteredFields);
        }
    }
}
