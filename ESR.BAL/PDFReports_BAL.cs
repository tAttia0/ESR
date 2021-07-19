using ESR.BOL;
using ESR.BOL.Tables;
using ESR.DAL;
using System.Collections.Generic;
using System.IO;

namespace ESR.BAL
{
    public class PDFReports_BAL
    {
        private PDFReports_DAL obj_DAL;

        public PDFReports_BAL()
        {
            obj_DAL = new PDFReports_DAL();
        }

        public Stream GetVaultRecapReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetVaultRecapReportPDF(filteredFields);
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            return obj_DAL.GetVaultRecapTotalValues(filteredFields);
        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            return obj_DAL.GetVaultRecapTotalValuesDetails(filteredFields);
        }

        public Stream GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetAdjustmentsReportPDF(filteredFields);
        }

        public Stream GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetOutOfBalanceReportPDF(filteredFields);
        }

        public Stream GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetBulkAcknowledgmentReportPDF(filteredFields);
        }

        public Stream GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetEarlyLateSettlementReportPDF(filteredFields);
        }

        public Stream GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetMissingSettlementReportPDF(filteredFields);
        }

        public Stream GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetReplenishmentScheduledReportPDF(filteredFields);
        }

        public Stream GetSettlementReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetSettlementReportPDF(filteredFields);
        }

        public Stream GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetVarianceByAmountReportPDF(filteredFields);
        }

        public Stream GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            return obj_DAL.GetUnmatchedSettlementReportPDF(filteredFields);
        }
    }
}
