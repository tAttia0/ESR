using ESR.BOL.Tables;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ESR.DAL.ProcessUploadedFiles
{
    public class DepositScheduleExcelFile : BaseScheduleExcelFile
    {
        public DepositScheduleExcelFile(List<string> branches, bool isAdminUser) : base(branches, isAdminUser)
        {

        }

        public List<RejectedExcelSheetRow> ProcessDepositScheduleExcelFile(string FilePath)
        {
            var Transaction = db.Database.BeginTransaction();

            try
            {
                List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
                List<string> ATMIDs = new List<string>();
                HSSFWorkbook book1 = new HSSFWorkbook(new FileStream(FilePath, FileMode.Open));

                HSSFSheet sheet1 = book1.GetSheetAt(0) as HSSFSheet;


                for (int RowNumber = 5; RowNumber < sheet1.PhysicalNumberOfRows; RowNumber++)
                {
                    IRow row = sheet1.GetRow(RowNumber);

                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();
                    RejectedATMRow.RowNumber = RowNumber + 1;

                    if (row is null)
                    {
                        RejectedATMRow.Reason.Add("the row is empty.");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    string ATMID = row.GetCell(7)?.ToString();

                    if (string.IsNullOrEmpty(ATMID)) continue;

                    if (string.IsNullOrEmpty(ATMID))
                    {
                        RejectedATMRow.Reason.Add("The ATM cell is empty.");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    ExcelFileColumns excelFileColumns = new ExcelFileColumns()
                    {
                        BankID = row.GetCell(1)?.ToString(),
                        Vendor = row.GetCell(2)?.ToString(),
                        Address = row.GetCell(3)?.ToString(),
                        BranchID = row.GetCell(4)?.ToString(),
                        ControlID = row.GetCell(5)?.ToString(),
                        Frequency = row.GetCell(15)?.ToString(),

                    };


                    RejectedATMRow.ATMID = ATMID;

                    CheckFields(excelFileColumns, ref RejectedATMRow);

                    if (db.Set<Branch>().Find(excelFileColumns.BranchID) is null)
                    {
                        RejectedATMRow.Reason.Add("cannot find Branch ID " + excelFileColumns.BranchID + " in the database");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }
                    else if (!branches.Any(x => x == excelFileColumns.BranchID))
                    {
                        if (!IsAdminUser)
                        {
                            RejectedATMRow.Reason.Add("You Unauthorized to update The branch ID (" + excelFileColumns.BranchID + ")");
                            RejectedATMList.Add(RejectedATMRow);
                            continue;
                        }
                    }

                    ATM ATMDbRow = db.Set<ATM>()
                        .AsNoTracking()
                        .FirstOrDefault(x => x.ATMID == ATMID);

                    if (ATMDbRow != null && ATMDbRow.BranchID != excelFileColumns.BranchID)
                    {
                        RejectedATMRow.Reason.Add("The branch ID (" + ATMDbRow.BranchID + ") of the ATM in the database is not the same as the branch ID (" + excelFileColumns.BranchID + ") of the excel file");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    if (!excelFileColumns.Frequency.Contains("="))
                    {
                        RejectedATMRow.Reason.Add("unable to find equal(=) character in the Frequency column (" + excelFileColumns.Frequency + ").");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    ATM ATMRow = new ATM() { ATMID = ATMID, BranchID = excelFileColumns.BranchID, Address = excelFileColumns.Address };

                    if (setATMScheduler(excelFileColumns, ref ATMRow, ref RejectedATMRow, ref RejectedATMList, true)) continue;

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    if (!ATMIDs.Exists(x => x == ATMID))
                        UpdateATMDatabase(ATMDbRow, ATMRow);

                    ATMIDs.Add(ATMID);


                    if (RejectedATMRow.Reason.Count > 0)
                        RejectedATMList.Add(RejectedATMRow);

                    Save();
                }

                book1.Close();
                Transaction.Commit();
                return RejectedATMList;
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
        }
   
        private void UpdateATMDatabase(ATM ATMDbRow, ATM ATMRow)
        {
            if (ATMDbRow is null)
            {
                db.Set<ATM>().Add(ATMRow);
            }
            else
            {
                db.Entry<ATM>(ATMRow).State = System.Data.Entity.EntityState.Modified;
            }
        }

    }
}
