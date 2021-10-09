using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class PDFVaultRecapReports: PDFReportsBase
    {
        VaultRecapReports ReportsObj = new VaultRecapReports();

        public Stream GetVaultRecapReportPDF(FilteredFields filteredFields)
        {
            try
            {
                filteredFields.BankID = "27854";

                var ReportData = ReportsObj.GetVaultRecapReport(filteredFields);
                DataTable reportDataTable = GetReportDataTable(ReportData);

                var reportDocument = new Documents.VaultRecapReport();
                var reportStream = GenerateReport(reportDocument, reportDataTable, filteredFields);
                
                return reportStream;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            return ReportsObj.GetVaultRecapTotalValues(filteredFields);

        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            return ReportsObj.GetVaultRecapTotalValuesDetails(filteredFields);

        }

    }
}
