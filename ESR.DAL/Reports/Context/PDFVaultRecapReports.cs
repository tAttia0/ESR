using ESR.BOL.Tables;
using ESR.DAL.Functions;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;

namespace ESR.DAL.Reports.Context
{
    public class PDFVaultRecapReports: PDFReportsBase
    {
        VaultRecapReports ReportsObj = new VaultRecapReports();

        public FileStreamModel GetVaultRecapReportPDF(FilteredFields filteredFields)
        {
            try
            {
                ReportFunctions.CheckfilteredFieldsForVaultRecap(filteredFields);
                ICollection<VaultRecapReportTable> ReportData = ReportsObj.GetVaultRecapReport(filteredFields);
                var reportDocument = new Documents.VaultRecapReport();

                string BranchIDFieldName = nameof(VaultRecapReportTable.BranchID);
                string branchNameFieldName = nameof(VaultRecapReportTable.BranchCity);
                return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName,filteredFields, ReportFileName.VaultRecapReport);
                
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForVaultRecap(filteredFields);

            return ReportsObj.GetVaultRecapTotalValues(filteredFields);

        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForVaultRecap(filteredFields);

            return ReportsObj.GetVaultRecapTotalValuesDetails(filteredFields);

        }

    }
}
