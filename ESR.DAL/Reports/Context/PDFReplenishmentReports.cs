using ESR.DAL.Reports.Documents;
using ESR.DAL.Reports.Models;
using System.Data;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class PDFReplenishmentReports: PDFReportsBase
    {
        ReplenishmentReports ReportsObj = new ReplenishmentReports();

        public Stream GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetAdjustmentsReport(filteredFields);
            
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new AdjustmentsReport();
            
            return GenerateReport(reportDocument, reportDataTable, filteredFields);

        }

        public Stream GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetBulkAcknowledgmentReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new BulkAcknowledgmentReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new SettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetOutOfBalanceReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new OutOfBalanceReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);

        }

        public Stream GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetEarlyLateSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new EarlyLateSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetMissingSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new MissingSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetReplenishmentScheduledReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new ReplenishmentScheduledReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetUnmatchedSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new UnmatchedSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetVarianceByAmountReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new VarianceByAmountReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }
    }
}
