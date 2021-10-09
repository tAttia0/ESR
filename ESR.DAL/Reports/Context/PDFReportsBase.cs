using CrystalDecisions.CrystalReports.Engine;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class PDFReportsBase: ZipFileBase
    {
        public Stream GenerateReport(ReportDocument reportDocument, DataTable reportDataTable, FilteredFields filteredFields)
        {
            if (reportDataTable.Rows.Count <= 0) throw new ArgumentException("No Data are available to generate the report.");

            reportDocument.SetDataSource(reportDataTable);
            reportDocument.Refresh();

            return reportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        }

        public DataTable GetReportDataTable<T>(ICollection<T> ReportDataTable)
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

    }
}
