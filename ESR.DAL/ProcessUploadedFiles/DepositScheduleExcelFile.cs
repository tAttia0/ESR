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

                    if (row is null) continue;

                    string ATMID = row.GetCell(7)?.ToString();

                    if (string.IsNullOrEmpty(ATMID)) continue;

                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();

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
                    RejectedATMRow.RowNumber = RowNumber + 1;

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
                        RejectedATMRow.Reason.Add("unable to find equal(=) character in the Frequency column.");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    ATM ATMRow = new ATM() { ATMID = ATMID, BranchID = excelFileColumns.BranchID, Address = excelFileColumns.Address };

                    int NumberOfscheduledDays = 0;
                    string FrequencyLeftPart = excelFileColumns.Frequency.Split('=')[0].Trim().ToLower();
                    string FrequencyRightPart = excelFileColumns.Frequency.Split('=')[1].Trim().ToLower();

                    if (FrequencyLeftPart.StartsWith("even"))
                    {
                        SetEvenScheduler(FrequencyRightPart, ref ATMRow, ref RejectedATMRow);
                    }
                    else if (FrequencyLeftPart.StartsWith("odd"))
                    {
                        SetOddScheduler(FrequencyRightPart, ref ATMRow, ref RejectedATMRow);
                    }
                    else if (FrequencyLeftPart.StartsWith("mthly"))
                    {
                        if (SetMonthlyScheduler(FrequencyRightPart, ref ATMRow, ref RejectedATMRow, ref RejectedATMList)) continue;
                    }
                    else if (int.TryParse(FrequencyLeftPart.Substring(0, 1), out NumberOfscheduledDays))
                    {
                        SetWeeklyScheduler(FrequencyRightPart, NumberOfscheduledDays, ref ATMRow, ref RejectedATMRow);
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Frequency column is not in the correct format example: (2 x wk = M-F), (Even (A) = T), (Odd (B) = Th) or (Mthly = Last Thu of Month)");
                    }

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

        private void SetEvenScheduler(string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow)
        {
            var tempEveryOtherWeekDayNo = GetEveryOtherWeekDayNo(FrequencyRightPart);
            if (tempEveryOtherWeekDayNo >= 0)
            {
                ATMRow.DepositSchedulerTypeNo = 2;
                ATMRow.DepositEveryOtherWeekTypeNo = 0;
                ATMRow.DepositEveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday)");
        }

        private void SetWeeklyScheduler(string FrequencyRightPart, int NumberOfscheduledDays, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow)
        {
            var scheduledDayList = FrequencyRightPart.Split('-').ToList();
            if (NumberOfscheduledDays == scheduledDayList.Count())
            {
                //Weekly
                ATMRow.DepositSchedulerTypeNo = 1;

                ATMRow.DepositMonday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Monday);
                ATMRow.DepositTuesday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Tuesday);
                ATMRow.DepositWednesday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Wednesday);
                ATMRow.DepositThursday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Thursday);
                ATMRow.DepositFriday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Friday);
                ATMRow.DepositSaturday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Saturday);
                ATMRow.DepositSunday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Sunday);
                if (!ATMRow.DepositMonday && !ATMRow.DepositTuesday && !ATMRow.DepositWednesday && !ATMRow.DepositThursday &&
                    !ATMRow.DepositFriday && !ATMRow.DepositSaturday && !ATMRow.DepositSunday)
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday)");

            }
            else
            {
                RejectedATMRow.Reason.Add("Number Of scheduled Days is not the same as scheduled Days (Frequency column)");
            }
        }

        private bool SetMonthlyScheduler(string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            List<string> FrequencyRightPartList = new List<string>();
            FrequencyRightPartList = FrequencyRightPart.Split(' ').ToList();
            ATMRow.SchedulerTypeNo = 3;
            if (FrequencyRightPartList.Count() == 0)
            {
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format example: (Mthly = every 4th Thu) or (Mthly = Last Thu of Month) or (Mthly = First Thu)");
            }
            else if (FrequencyRightPartList[0].StartsWith("every"))
            {
                if (FrequencyRightPartList.Count() < 3)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu)");
                    RejectedATMList.Add(RejectedATMRow);
                    return true;
                }
                FrequencyRightPartList[1] = FrequencyRightPartList[1].Trim();

                byte tempMonthlyRepeaterNo = 0;
                if (byte.TryParse(FrequencyRightPartList[1].Substring(0, 1), out tempMonthlyRepeaterNo))
                {
                    if (tempMonthlyRepeaterNo >= 0 || tempMonthlyRepeaterNo <= 4)
                    {
                        FrequencyRightPartList[2] = FrequencyRightPartList[2].Trim();
                        int tempMonthlyRepeaterDayNo = GetMonthlyRepeaterDayNo(FrequencyRightPartList[2]);
                        if (tempMonthlyRepeaterDayNo >= 0)
                        {
                            ATMRow.DepositMonthlyRepeaterTypeNo = 0;
                            ATMRow.DepositMonthlyRepeaterNo = tempMonthlyRepeaterNo;
                            ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                        }
                        else
                            RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu)");
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu)");
                    }
                }
                else
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu)");
                }
            }
            else if (FrequencyRightPartList[0].StartsWith("first"))
            {
                if (FrequencyRightPartList.Count() < 2)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = First Thu)");
                    RejectedATMList.Add(RejectedATMRow);
                    return true;
                }

                FrequencyRightPartList[1] = FrequencyRightPartList[1].Trim();
                int tempMonthlyRepeaterDayNo = GetMonthlyRepeaterDayNo(FrequencyRightPartList[1]);
                if (tempMonthlyRepeaterDayNo >= 0)
                {
                    ATMRow.DepositMonthlyRepeaterTypeNo = 0;
                    ATMRow.DepositMonthlyRepeaterNo = 0;
                    ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                }
                else
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = First Thu)");

            }
            else if (FrequencyRightPartList[0].StartsWith("last"))
            {
                if (FrequencyRightPartList.Count() < 1)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (Mthly = Last Wed of Month)");
                    RejectedATMList.Add(RejectedATMRow);
                    return true;
                }
                FrequencyRightPartList[1] = FrequencyRightPartList[1].Trim();
                int tempMonthlyRepeaterDayNo = GetMonthlyRepeaterDayNo(FrequencyRightPartList[1]);
                if (tempMonthlyRepeaterDayNo >= 0)
                {
                    ATMRow.DepositMonthlyRepeaterTypeNo = 1;
                    ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                }
                else
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = Last Wed of Month)");
            }
            else
                RejectedATMRow.Reason.Add("can not find one of the (every or first or last) in the Frequency column.");
            return false;
        }

        private void SetOddScheduler(string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow)
        {
            var tempEveryOtherWeekDayNo = GetEveryOtherWeekDayNo(FrequencyRightPart);
            if (tempEveryOtherWeekDayNo >= 0)
            {
                ATMRow.DepositSchedulerTypeNo = 2;
                ATMRow.DepositEveryOtherWeekTypeNo = 1;
                ATMRow.DepositEveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday)");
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
