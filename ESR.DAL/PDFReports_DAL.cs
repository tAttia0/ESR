using CrystalDecisions.CrystalReports.Engine;
using ESR.BOL;
using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ESR.DAL
{
    public class PDFReports_DAL
    {
        Reports_DAL ReportsObj = new Reports_DAL();

        //public void TempForTest(FilteredFields filteredFields)
        //{
        //    //MakeTTXFile<VaultRecapReportTable>();
        //    //return;
        //    GetVaultRecapReportPDF(filteredFields);

        //}

        public Stream GetVaultRecapReportPDF(FilteredFields filteredFields)
        {
            try
            {
                filteredFields.BankID = "27854";

                var ReportData = ReportsObj.GetVaultRecapReport(filteredFields);
                DataTable reportDataTable = GetReportDataTable(ReportData);

                var reportDocument = new Reports.Documents.VaultRecapReport();

                return GenerateReport(reportDocument, reportDataTable, filteredFields);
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

        public Stream GetAdjustmentsReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetAdjustmentsReport(filteredFields);
            
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.AdjustmentsReport();
            
            return GenerateReport(reportDocument, reportDataTable, filteredFields);

        }

        public Stream GetBulkAcknowledgmentReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetBulkAcknowledgmentReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.BulkAcknowledgmentReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.SettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetOutOfBalanceReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetOutOfBalanceReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.OutOfBalanceReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);

        }

        public Stream GetEarlyLateSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetEarlyLateSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.EarlyLateSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetMissingSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetMissingSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.MissingSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetReplenishmentScheduledReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetReplenishmentScheduledReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.ReplenishmentScheduledReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetUnmatchedSettlementReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetUnmatchedSettlementReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.UnmatchedSettlementReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        public Stream GetVarianceByAmountReportPDF(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            var ReportData = ReportsObj.GetVarianceByAmountReport(filteredFields);
            DataTable reportDataTable = GetReportDataTable(ReportData);

            var reportDocument = new Reports.Documents.VarianceByAmountReport();

            return GenerateReport(reportDocument, reportDataTable, filteredFields);
        }

        private Stream GenerateReport(ReportDocument reportDocument, DataTable reportDataTable, FilteredFields filteredFields)
        {
            if (reportDataTable.Rows.Count <= 0) throw new ArgumentException("No Data are available to generate the report.");

            reportDocument.SetDataSource(reportDataTable);
            reportDocument.Refresh();

            return reportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        }

        private DataTable GetReportDataTable<T>(ICollection<T> ReportDataTable) 
        {
            DataTable reportDataTable = new DataTable();
            int index = 0;
            foreach (var row in ReportDataTable)
            {
                DataRow reportDataRow = reportDataTable.NewRow();
                foreach (var col in row.GetType().GetProperties())
                {
                    if (index == 0)
                    {
                        DataColumn reportDatacolumn = new DataColumn();
                        reportDatacolumn.ColumnName = col.Name;
                        if(col.GetValue(row) != null) reportDatacolumn.DataType = col.GetValue(row).GetType();
                        reportDataTable.Columns.Add(reportDatacolumn);
                    }

                    reportDataRow[col.Name] = col.GetValue(row) ?? DBNull.Value;
                }
                reportDataTable.Rows.Add(reportDataRow);
                index++;
            }
            return reportDataTable;
        }

        private void MakeTTXFile<ReportName>() where ReportName: class
        {
            string FilePath = @"D:\NewProjects\Projects\ESR\Middleware\ESR.DAL\Reports\Tables\" + typeof(ReportName).Name + @".ttx";
            if (File.Exists(FilePath)) File.Delete(FilePath);
            
            var PropertiesList = typeof(ReportName).GetProperties();

            StreamWriter sw = File.CreateText(FilePath);
            foreach (var item in PropertiesList)
            {
                sw.WriteLine(item.Name + "\t" + "string" + "\t" + "100");                
            }
            sw.Close();
        }
    }
}
