using CrystalDecisions.CrystalReports.Engine;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ESR.DAL.Reports.Context
{
    public class PDFReportsBase : ZipFileBase
    {
        public Stream GenerateReport(ReportDocument reportDocument, DataTable reportDataTable)
        {
            reportDocument.SetDataSource(reportDataTable);
            reportDocument.Refresh();

            return reportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        }

        public DataTable GetReportDataTable<T>(ICollection<T> ReportDataTable)
        {
            if (ReportDataTable.Count <= 0)
                throw new ArgumentException("No Data are available to generate the report.");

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
                        if (col.GetValue(row) != null) reportDatacolumn.DataType = col.GetValue(row).GetType();
                        reportDataTable.Columns.Add(reportDatacolumn);
                    }

                    reportDataRow[col.Name] = col.GetValue(row) ?? DBNull.Value;
                }
                reportDataTable.Rows.Add(reportDataRow);
                index++;
            }


            return reportDataTable;
        }

        public FileStreamModel GetPDFReportStream<T>(ICollection<T> ReportData, ReportDocument reportDocument, string branchNmeFieldName, string branchNameFieldName, FilteredFields filteredFields, string reportFileName)
        {
            DataTable reportDataTable = GetReportDataTable(ReportData);

            string reportFileNameDatePart;
            if (reportFileName == ReportFileName.VaultRecapReport 
                || reportFileName == ReportFileName.SettlementReport
                || reportFileName == ReportFileName.BulkAcknowledgmentReport)
            {
                if (filteredFields.WorkingDay == default)
                    reportFileNameDatePart = DateTime.Now.ToString("MM-dd-yyyy");
                else
                    reportFileNameDatePart = filteredFields.WorkingDay.ToString("MM-dd-yyyy");
            }
            else
                reportFileNameDatePart = DateTime.Now.ToString("MM-dd-yyyy");

            if (filteredFields.ReportForEachBranch)
            {
                List<FileStreamModel> fileStreams = new List<FileStreamModel>();
                reportFileName = SplitCamelCase(reportFileName.Replace("Report", ""));

                foreach (var BranchItem in filteredFields.BranchIDs)
                {
                    var tempReportDataRow = reportDataTable
                        .AsEnumerable()
                        .Where(x => x.Field<string>(branchNmeFieldName) == BranchItem);

                    if (tempReportDataRow.Count() > 0)
                    {
                        string BranchName = tempReportDataRow
                            .FirstOrDefault().Field<string>(branchNameFieldName);
                        if (string.IsNullOrEmpty(BranchName)) BranchName = BranchItem;
                        BranchName = BranchName.Replace(',', ' ').Replace('/', ' ').Replace('\\', ' ');
                        DataTable tempReportDataTable = tempReportDataRow.CopyToDataTable();

                        var reportStream = GenerateReport(reportDocument, tempReportDataTable);
                        string tempFileName = BranchName + "-" + reportFileName + "-" + reportFileNameDatePart + ".pdf";

                        FileStreamModel tempFileStream = new FileStreamModel() { stream = reportStream, fileName = tempFileName };
                        fileStreams.Add(tempFileStream);
                    }
                }
                return CreateZipFile(fileStreams, reportFileName);
            }
            else
            {
                var reportStream = GenerateReport(reportDocument, reportDataTable);
                return new FileStreamModel() { stream = reportStream, fileName = reportFileName + "-" + reportFileNameDatePart + ".pdf" };
            }
        }

        public static string SplitCamelCase(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input, "([A-Z])", " $1", System.Text.RegularExpressions.RegexOptions.Compiled).Trim();
        }
    }
}
