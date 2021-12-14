using ESR.DAL.Functions;
using ESR.DAL.Reports.Documents;
using ESR.DAL.Reports.Models;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class PDFReplenishmentReports: PDFReportsBase
    {
        ReplenishmentReports ReportsObj = new ReplenishmentReports();

        public FileStreamModel GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetAdjustmentsReport(filteredFields);            
            var reportDocument = new AdjustmentsReport();

            string BranchIDFieldName = nameof(AdjustmentsReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.AdjustmentsReport);
        }

        public FileStreamModel GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetBulkAcknowledgmentReport(filteredFields);
            var reportDocument = new BulkAcknowledgmentReport();

            string BranchIDFieldName = nameof(BulkAcknowledgmentReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.BulkAcknowledgmentReport);
        }

        public FileStreamModel GetSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetSettlementReport(filteredFields);
            var reportDocument = new SettlementReport();

            string BranchIDFieldName = nameof(SettlementReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.SettlementReport);
        }

        public FileStreamModel GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetOutOfBalanceReport(filteredFields);
            var reportDocument = new OutOfBalanceReport();

            string BranchIDFieldName = nameof(OutOfBalanceReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.OutOfBalanceReport);
        }

        public FileStreamModel GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetEarlyLateSettlementReport(filteredFields);
            var reportDocument = new EarlyLateSettlementReport();

            string BranchIDFieldName = nameof(EarlyLateSettlementReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.EarlyLateSettlementReport);
        }

        public FileStreamModel GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetMissingSettlementReport(filteredFields);
            var reportDocument = new MissingSettlementReport();

            string BranchIDFieldName = nameof(MissingSettlementReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.MissingSettlementReport);
        }

        public FileStreamModel GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetReplenishmentScheduledReport(filteredFields);
            var reportDocument = new ReplenishmentScheduledReport();

            string BranchIDFieldName = nameof(ReplenishmentScheduledReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.ReplenishmentScheduledReport);
        }

        public FileStreamModel GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetUnmatchedSettlementReport(filteredFields);
            var reportDocument = new UnmatchedSettlementReport();

            string BranchIDFieldName = nameof(UnmatchedSettlementReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.UnmatchedSettlementReport);
        }

        public FileStreamModel GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetVarianceByAmountReport(filteredFields);
            var reportDocument = new VarianceByAmountReport();

            string BranchIDFieldName = nameof(VarianceByAmountReportTable.BranchID);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, filteredFields, ReportFileName.VarianceByAmountReport);
        }
    }
}
