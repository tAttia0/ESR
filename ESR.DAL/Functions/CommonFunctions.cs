using ESR.DAL.ProcessUploadedFiles;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

namespace ESR.DAL.Functions
{

    public static class CommonFunctions
    {
        public static List<byte> MediaTypeValues = new List<byte>() { 1, 5, 10, 20, 50, 100 };

        //https://stackoverflow.com/questions/35745186/c-sharp-linq-rows-to-column        

        public static dynamic[] ToPivotArray<T, TColumn, TRow, TData>(
            this IEnumerable<T> source,
            Func<T, TColumn> columnSelector,
            Expression<Func<T, TRow>> rowSelector,
            Func<IEnumerable<T>, TData> dataSelector)
            {

                var arr = new List<object>();
                var cols = new List<string>();
                String rowName = ((MemberExpression)rowSelector.Body).Member.Name;
                var columns = source.Select(columnSelector).Distinct();

                cols = (new[] { rowName }).Concat(columns.Select(x => x.ToString())).ToList();


                var rows = source.GroupBy(rowSelector.Compile())
                                 .Select(rowGroup => new
                                 {
                                     Key = rowGroup.Key,
                                     Values = columns.GroupJoin(
                                         rowGroup,
                                         c => c,
                                         r => columnSelector(r),
                                         (c, columnGroup) => dataSelector(columnGroup))
                                 }).ToArray();


                foreach (var row in rows)
                {
                    var items = row.Values.Cast<object>().ToList();
                    items.Insert(0, row.Key);
                    var obj = GetAnonymousObject(cols, items);
                    arr.Add(obj);
                }
                return arr.ToArray();
        }

        private static dynamic GetAnonymousObject(IEnumerable<string> columns, IEnumerable<object> values)
        {
            IDictionary<string, object> eo = new ExpandoObject() as IDictionary<string, object>;
            int i;
            for (i = 0; i < columns.Count(); i++)
            {
                eo.Add(columns.ElementAt<string>(i), values.ElementAt<object>(i));
            }
            return eo;
        }

        public static decimal ConvertCellToNumber(ICell CellValue, ref RejectedExcelSheetRow rejectedATMRow, string FieldDescription)
        {
            if (CellValue == null) return 0;
            return ConvertTextToNumber(CellValue.ToString(), ref rejectedATMRow, FieldDescription);
        }

        public static decimal ConvertTextToNumber(string TextValue, ref RejectedExcelSheetRow rejectedATMRow, string FieldDescription)
        {
            decimal ReturnedValue;
            if (!decimal.TryParse(TextValue, out ReturnedValue))
                rejectedATMRow.Reason.Add(FieldDescription + " is not valid number.");

            return ReturnedValue;
        }

        public static List<String> ConvertStringArrayToStringList(string stringArray)
        {
            var tempList = new List<string>();
            if(string.IsNullOrEmpty(stringArray)) return tempList;
            if (stringArray.Length == 0) return tempList;
            if (!stringArray.Any(x => x == ','))
            {
                tempList.Add(stringArray);
                return tempList;
            }
            tempList.AddRange(stringArray.Split(','));
            return tempList;

        }

        public static DataTable ConvertFromCSVFileToDataTable(string filePath)
        {
            string csvData = File.ReadAllText(filePath);
            DataTable dt = new DataTable();
            bool FirstRow = true;

            foreach (string row in csvData.Split('\n'))
            {
                if (string.IsNullOrEmpty(row)) continue;

                if (!FirstRow) dt.Rows.Add();
                int i = 0;

                foreach (string cell in row.Split(','))
                {
                    if (FirstRow)
                        dt.Columns.Add(cell, typeof(string));
                    else
                        dt.Rows[dt.Rows.Count - 1][i] = cell;

                    i++;

                }
                FirstRow = false;
            }
            return dt;
        }

    }
}
