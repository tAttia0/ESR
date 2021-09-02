using ESR.BOL.Tables;
using ESR.DAL.Reports.Context;
using ESR.DAL.Reports.Models;
using System.Collections.Generic;
using System.IO;

namespace ESR.BAL
{
    public class PDFReports_BAL
    {
        private PDFReplenishmentReports objReplenishment_DAL;
        private PDFVaultRecapReports objVaultRecap_DAL;

        public PDFReports_BAL()
        {
            objReplenishment_DAL = new PDFReplenishmentReports();
            objVaultRecap_DAL = new PDFVaultRecapReports();
        }

        public Stream GetVaultRecapReportPDF(FilteredFields filteredFields)
        {
            return objVaultRecap_DAL.GetVaultRecapReportPDF(filteredFields);
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            return objVaultRecap_DAL.GetVaultRecapTotalValues(filteredFields);
        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            return objVaultRecap_DAL.GetVaultRecapTotalValuesDetails(filteredFields);
        }

        public Stream GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetAdjustmentsReportPDF(filteredFields);
        }

        public Stream GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetOutOfBalanceReportPDF(filteredFields);
        }

        public Stream GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetBulkAcknowledgmentReportPDF(filteredFields);
        }

        public Stream GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetEarlyLateSettlementReportPDF(filteredFields);
        }

        public Stream GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetMissingSettlementReportPDF(filteredFields);
        }

        public Stream GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetReplenishmentScheduledReportPDF(filteredFields);
        }

        public Stream GetSettlementReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetSettlementReportPDF(filteredFields);
        }

        public Stream GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetVarianceByAmountReportPDF(filteredFields);
        }

        public Stream GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            return objReplenishment_DAL.GetUnmatchedSettlementReportPDF(filteredFields);
        }
    }
}
