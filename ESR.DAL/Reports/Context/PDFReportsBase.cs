using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
        public Stream GenerateReport(ReportDocument reportDocument, DataTable reportDataTable, CrystalDecisions.Shared.ExportFormatType exportFormatType)
        {
            //reportDocument.Database.Tables[0].SetDataSource(reportDataTable);
            reportDocument.SetDataSource(reportDataTable);
            reportDocument.Refresh();
            
            return reportDocument.ExportToStream(exportFormatType);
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

        public FileStreamModel GetPDFReportStream<T>(ICollection<T> ReportData, ReportDocument reportDocument, string branchNmeFieldName, string branchNameFieldName, FilteredFields filteredFields, string reportFileName, CrystalDecisions.Shared.ExportFormatType exportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        {
            DataTable reportDataTable = GetReportDataTable(ReportData);
            string fileExtension = getFileExtension(exportFormatType);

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

                        var reportStream = GenerateReport(reportDocument, tempReportDataTable, exportFormatType);
                        string tempFileName = BranchName + "-" + reportFileName + "-" + reportFileNameDatePart + "." + fileExtension;

                        FileStreamModel tempFileStream = new FileStreamModel() { stream = reportStream, fileName = tempFileName };
                        fileStreams.Add(tempFileStream);
                    }
                }
                return CreateZipFile(fileStreams, reportFileName);
            }
            else
            {
                var reportStream = GenerateReport(reportDocument, reportDataTable, exportFormatType);
                return new FileStreamModel() { stream = reportStream, fileName = reportFileName + "-" + reportFileNameDatePart + "." + fileExtension };
            }
        }

        private string getFileExtension(ExportFormatType exportFormatType)
        {
            string fileExtension = "";
            if (exportFormatType == ExportFormatType.PortableDocFormat) fileExtension = "pdf";
            
            if (exportFormatType == ExportFormatType.CharacterSeparatedValues) fileExtension = "csv";
            if (exportFormatType == ExportFormatType.EditableRTF) fileExtension = "rtf";
            if (exportFormatType == ExportFormatType.Excel || exportFormatType == ExportFormatType.ExcelRecord) fileExtension = "xls";
            if (exportFormatType == ExportFormatType.HTML32 || exportFormatType == ExportFormatType.HTML40) fileExtension = "HTML";
            if (exportFormatType == ExportFormatType.RichText) fileExtension = "rtf";
            if (exportFormatType == ExportFormatType.TabSeperatedText || exportFormatType == ExportFormatType.Text) fileExtension = "txt";
            if (exportFormatType == ExportFormatType.WordForWindows) fileExtension = "doc";
            if (exportFormatType == ExportFormatType.XLSXPagebased || exportFormatType == ExportFormatType.XLSXRecord || exportFormatType == ExportFormatType.ExcelWorkbook) fileExtension = "xlsx";
            if (exportFormatType == ExportFormatType.Xml) fileExtension = "xml";            

            return fileExtension;
        }

        public static string SplitCamelCase(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input, "([A-Z])", " $1", System.Text.RegularExpressions.RegexOptions.Compiled).Trim();
        }
    }
}
