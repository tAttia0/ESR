using ESR.DAL.Functions;
using ESR.DAL.Reports.Documents;
using ESR.DAL.Reports.Models;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class PDFReplenishmentReports: PDFReportsBase
    {
        ReplenishmentReports ReportsObj = new ReplenishmentReports();

        public FileStreamModel GetExcelSettlementReport(FilteredFields filteredFields)
        {

            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetExcelSettlementReport(filteredFields);
            var reportDocument = new SettlementExcelReport();

            string BranchIDFieldName = nameof(ExcelSettlementReportTable.BranchID);
            string branchNameFieldName = nameof(ExcelSettlementReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.ExcelSettlementReport, CrystalDecisions.Shared.ExportFormatType.XLSXPagebased);
        }

        public FileStreamModel GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetAdjustmentsReport(filteredFields);            
            var reportDocument = new AdjustmentsReport();

            string BranchIDFieldName = nameof(AdjustmentsReportTable.BranchID);
            string branchNameFieldName = nameof(AdjustmentsReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.AdjustmentsReport);
        }

        public FileStreamModel GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetBulkAcknowledgmentReport(filteredFields);
            var reportDocument = new BulkAcknowledgmentReport();

            string BranchIDFieldName = nameof(BulkAcknowledgmentReportTable.BranchID);
            string branchNameFieldName = nameof(BulkAcknowledgmentReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.BulkAcknowledgmentReport);
        }

        public FileStreamModel GetDepositAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetDepositAcknowledgmentReport(filteredFields);
            var reportDocument = new DepositAcknowledgmentReport();

            string BranchIDFieldName = nameof(DepositAcknowledgmentReportTable.BranchID);
            string branchNameFieldName = nameof(DepositAcknowledgmentReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.DepoistAcknowledgmentReport);
        }
        public FileStreamModel GetSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetSettlementReport(filteredFields);
            var reportDocument = new SettlementReport();

            string BranchIDFieldName = nameof(SettlementReportTable.BranchID);
            string branchNameFieldName = nameof(SettlementReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.SettlementReport);
        }

        public FileStreamModel GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetOutOfBalanceReport(filteredFields);
            var reportDocument = new OutOfBalanceReport();

            string BranchIDFieldName = nameof(OutOfBalanceReportTable.BranchID);
            string branchNameFieldName = nameof(OutOfBalanceReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.OutOfBalanceReport);
        }

        public FileStreamModel GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetEarlyLateSettlementReport(filteredFields);
            var reportDocument = new EarlyLateSettlementReport();

            string BranchIDFieldName = nameof(EarlyLateSettlementReportTable.BranchID);
            string branchNameFieldName = nameof(EarlyLateSettlementReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.EarlyLateSettlementReport);
        }

        public FileStreamModel GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetMissingSettlementReport(filteredFields);
            var reportDocument = new MissingSettlementReport();

            string BranchIDFieldName = nameof(MissingSettlementReportTable.BranchID);
            string branchNameFieldName = nameof(MissingSettlementReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.MissingSettlementReport);
        }

        public FileStreamModel GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetReplenishmentScheduledReport(filteredFields);
            var reportDocument = new ReplenishmentScheduledReport();

            string BranchIDFieldName = nameof(ReplenishmentScheduledReportTable.BranchID);
            string branchNameFieldName = nameof(ReplenishmentScheduledReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.ReplenishmentScheduledReport);
        }

        public FileStreamModel GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetUnmatchedSettlementReport(filteredFields);
            var reportDocument = new UnmatchedSettlementReport();

            string BranchIDFieldName = nameof(UnmatchedSettlementReportTable.BranchID);
            string branchNameFieldName = nameof(UnmatchedSettlementReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.UnmatchedSettlementReport);
        }

        public FileStreamModel GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);
            var ReportData = ReportsObj.GetVarianceByAmountReport(filteredFields);
            var reportDocument = new VarianceByAmountReport();

            string BranchIDFieldName = nameof(VarianceByAmountReportTable.BranchID);
            string branchNameFieldName = nameof(VarianceByAmountReportTable.BranchCity);
            return GetPDFReportStream(ReportData, reportDocument, BranchIDFieldName, branchNameFieldName, filteredFields, ReportFileName.VarianceByAmountReport);
        }
    }
}
