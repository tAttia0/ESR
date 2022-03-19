using ESR.BOL.Tables;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ESR.DAL.ProcessUploadedFiles
{

    static class DaySymbol
    {
        public static string Monday = "M";
        public static string Tuesday = "T";
        public static string Wednesday = "W";
        public static string Thursday = "TH";
        public static string Friday = "F";
        public static string Saturday = "ST";
        public static string Sunday = "SN";
    }

    static class DayShortName
    {
        public static string Monday = "mon";
        public static string Tuesday = "tue";
        public static string Wednesday = "wed";
        public static string Thursday = "thu";
        public static string Friday = "fri";
        public static string Saturday = "sat";
        public static string Sunday = "sun";
    }

    public class RejectedExcelSheetRow
    {
        public string ATMID { get; set; }
        public List<string> Reason { get; set; }
        public int RowNumber { get; set; }
    }

    class ExcelFileColumns
    {
        public string BankID { get; set; }
        public string Vendor { get; set; }
        public string Address { get; set; }
        public string BranchID { get; set; }
        public string ControlID { get; set; }
        public string Frequency { get; set; }
        public string NoOfMediaType { get; set; }
        public string MediaTypeValueText1 { get; set; }
        public string ScheduledValueText1 { get; set; }
        public string MediaTypeValueText2 { get; set; }
        public string ScheduledValueText2 { get; set; }
    }

    public class ScheduleExcelFile : ContextBase
    {
        private readonly List<string> branches;
        private readonly bool IsAdminUser;

        public ScheduleExcelFile(List<string> branches, bool IsAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = IsAdminUser;
        }

        public List<RejectedExcelSheetRow> ProcessScheduleExcelFile(string FilePath)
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

                        NoOfMediaType = row.GetCell(22)?.ToString(),
                        MediaTypeValueText1 = row.GetCell(23)?.ToString(),
                        ScheduledValueText1 = row.GetCell(24)?.ToString(),
                        MediaTypeValueText2 = row.GetCell(25)?.ToString(),
                        ScheduledValueText2 = row.GetCell(26)?.ToString()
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
                        .Include(nameof(ATMscheduledCassette))
                        .AsNoTracking()
                        .FirstOrDefault(x => x.ATMID == ATMID);

                    if(ATMDbRow != null && ATMDbRow.BranchID != excelFileColumns.BranchID)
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
                        if(SetMonthlyScheduler(FrequencyRightPart, ref ATMRow, ref RejectedATMRow, ref RejectedATMList)) continue;
                    }
                    else if (int.TryParse(FrequencyLeftPart.Substring(0, 1), out NumberOfscheduledDays))
                    {
                        SetWeeklyScheduler(FrequencyRightPart, NumberOfscheduledDays, ref ATMRow, ref RejectedATMRow);
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Frequency column is not in the correct format example: (2 x wk = M-F), (Even (A) = T), (Odd (B) = Th) or (Mthly = Last Thu of Month)");
                    }



                    const byte MediaTypeVaueTextLength = 4;
                    byte MediaTypeValue1 = 0, MediaTypeValue2 = 0;
                    decimal ScheduledValue1 = 0, ScheduledValue2 = 0;
                    bool ProceedMediaType1 = false;
                    bool ProceedMediaType2 = false;
                    int NoOfMediaType = 0;
                    int.TryParse(excelFileColumns.NoOfMediaType, out NoOfMediaType);

                    if (NoOfMediaType == 1)
                    {
                        ProceedMediaType1 = true;
                    }
                    else if (NoOfMediaType == 2)
                    {
                        ProceedMediaType1 = true;
                        ProceedMediaType2 = true;
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Unable to determine the number of Media Type");
                    }


                    if (ProceedMediaType1)
                    {
                        if (string.IsNullOrEmpty(excelFileColumns.MediaTypeValueText1)) 
                            RejectedATMRow.Reason.Add("First media Type column is empty");
                        else if (excelFileColumns.MediaTypeValueText1.Length < MediaTypeVaueTextLength)
                            RejectedATMRow.Reason.Add("First media Type column width is less than 4 character");
                        else if (!byte.TryParse(excelFileColumns.MediaTypeValueText1.Substring(MediaTypeVaueTextLength - 1), out MediaTypeValue1))
                            RejectedATMRow.Reason.Add("First media Type column is not valid number (after removing the first three character)");
                        else if (MediaTypeValue1 == 0)
                            RejectedATMRow.Reason.Add("First media Type column is equal to zero");
                        else if (string.IsNullOrEmpty(excelFileColumns.ScheduledValueText1))
                            RejectedATMRow.Reason.Add("First media Type value column is empty");
                        else if (!decimal.TryParse(excelFileColumns.ScheduledValueText1, out ScheduledValue1))
                            RejectedATMRow.Reason.Add("First media Type value column is not valid number");
                        else if (ScheduledValue1 == 0)
                            RejectedATMRow.Reason.Add("First media Type value column is equal to zero");

                    }

                    if (ProceedMediaType2)
                    {
                        if (string.IsNullOrEmpty(excelFileColumns.MediaTypeValueText2)) 
                            RejectedATMRow.Reason.Add("Second media Type column is empty");
                        else if (excelFileColumns.MediaTypeValueText2.Length < MediaTypeVaueTextLength)
                            RejectedATMRow.Reason.Add("Second media Type column width is less than 4 character");
                        else if (!byte.TryParse(excelFileColumns.MediaTypeValueText2.Substring(MediaTypeVaueTextLength - 1), out MediaTypeValue2))
                            RejectedATMRow.Reason.Add("Second media Type column is not valid number (after removing the first three character)");
                        else if (MediaTypeValue2 == 0)
                            RejectedATMRow.Reason.Add("Second media Type column is equal to zero");
                        else if (string.IsNullOrEmpty(excelFileColumns.ScheduledValueText2))
                            RejectedATMRow.Reason.Add("Second media Type value column is empty");
                        else if (!decimal.TryParse(excelFileColumns.ScheduledValueText2, out ScheduledValue2))
                            RejectedATMRow.Reason.Add("Second media Type value column is not valid number");
                        else if (ScheduledValue2 == 0)
                            RejectedATMRow.Reason.Add("Second media Type value column is equal to zero");
                    }

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    if (!ATMIDs.Exists(x => x == ATMID))
                        UpdateATMDatabase(ATMDbRow, ATMRow, MediaTypeValue1, ScheduledValue1, MediaTypeValue2, ScheduledValue2);

                    ATMIDs.Add(ATMID);

                    if (UpdateReplenishmentControlDatabase(excelFileColumns, ref RejectedATMRow))
                        UpdateReplenishmentDatabase(ATMRow, excelFileColumns.ControlID, ref RejectedATMRow);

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

        private void UpdateReplenishmentDatabase(ATM ATMRow, string ControlID, ref RejectedExcelSheetRow RejectedATMRow)
        {
            Replenishment replenishmentDB = db.Set<Replenishment>()
                .AsNoTracking()
                .FirstOrDefault(x => x.ControlID == ControlID && x.ATMID == ATMRow.ATMID);

            if (replenishmentDB != null)
            {
                RejectedATMRow.Reason.Add("The ATM already added to control ID " + replenishmentDB.ControlID);
                return;
            }

            short ReplenishmentNo = db.Set<Replenishment>()
            .Max(p => (short?)p.ReplenishmentNo) ?? 0;

            ReplenishmentNo++;

            List<ReplenishmentCassette> ReplenishmentCassetteRows = new List<ReplenishmentCassette>();

            var ATMscheduledCassetteRows = new List<ATMscheduledCassette>();

            if (ATMRow.ATMscheduledCassette == null)            
                ATMscheduledCassetteRows = db.Set<ATMscheduledCassette>()
                    .Where(x => x.ATMID == ATMRow.ATMID)
                    .ToList();            
            else            
                ATMscheduledCassetteRows = ATMRow.ATMscheduledCassette.ToList();          

            if(ATMscheduledCassetteRows != null)
            {
                foreach (var ATMscheduledCassetteItem in ATMscheduledCassetteRows)
                {
                    ReplenishmentCassetteRows.Add(new ReplenishmentCassette()
                    {
                        ReplenishmentNo = ReplenishmentNo,
                        MediaTypeValue = ATMscheduledCassetteItem.MediaTypeValue,
                        RequestedValue = ATMscheduledCassetteItem.ScheduledValue
                    });
                }
            }

            Replenishment replenishmentRow = new Replenishment()
            {
                ReplenishmentNo = ReplenishmentNo,
                ATMID = ATMRow.ATMID,
                ControlID = ControlID,
                BranchID = ATMRow.BranchID,
                ReplenishmentTypeNo = 1,
                //ReplenishmentCassette = ReplenishmentCassetteRows
            };
            db.Set<Replenishment>().Add(replenishmentRow);
            if(ReplenishmentCassetteRows != null) db.Set<ReplenishmentCassette>().AddRange(ReplenishmentCassetteRows);

        }

        private bool UpdateReplenishmentControlDatabase(ExcelFileColumns excelFileColumns, ref RejectedExcelSheetRow RejectedATMRow)
        {
            ReplenishmentControl replenishmentControlDB = db.Set<ReplenishmentControl>()
                .AsNoTracking()
                .FirstOrDefault(x => x.ControlID == excelFileColumns.ControlID && x.BranchID == excelFileColumns.BranchID);
            
            if(replenishmentControlDB == null)
            {
                string ErrorString = "Control ID date is not in correct format.";
                string[] DateParts = excelFileColumns.ControlID.Split('-');

                if (DateParts.Length != 3)
                {
                    RejectedATMRow.Reason.Add(ErrorString);
                    return false;
                }

                int dd = 0, mm = 0, yy = 0;
                if(!int.TryParse(DateParts[0], out mm) || !int.TryParse(DateParts[1], out dd) || !int.TryParse(DateParts[2], out yy))
                {
                    RejectedATMRow.Reason.Add(ErrorString);
                    return false;
                }

                yy = yy + 2000;
                DateTime ScheduledDate;
                if(!DateTime.TryParse(yy + "-" + mm + "-" + dd, out ScheduledDate))
                {
                    RejectedATMRow.Reason.Add(ErrorString);
                    return false;
                }

                db.Set<ReplenishmentControl>().Add(new ReplenishmentControl() { 
                    ControlID = excelFileColumns.ControlID,
                    BranchID = excelFileColumns.BranchID,
                    ScheduledDate = ScheduledDate
                });
            }
            return true;
        }

        private void UpdateATMDatabase(ATM ATMDbRow, ATM ATMRow, byte MediaTypeValue1, decimal ScheduledValue1, byte MediaTypeValue2, decimal ScheduledValue2)
        {
            List<ATMscheduledCassette> ATMscheduledCassettes = new List<ATMscheduledCassette>();

            if (MediaTypeValue1 != 0 && ScheduledValue1 != 0)
            {
                ATMscheduledCassettes.Add(new ATMscheduledCassette()
                {
                    ATMID = ATMRow.ATMID,
                    MediaTypeValue = MediaTypeValue1,
                    ScheduledValue = ScheduledValue1
                });
            }

            if (MediaTypeValue2 != 0 && ScheduledValue2 != 0)
            {
                ATMscheduledCassettes.Add(new ATMscheduledCassette()
                {
                    ATMID = ATMRow.ATMID,
                    MediaTypeValue = MediaTypeValue2,
                    ScheduledValue = ScheduledValue2
                });
            }

            if (ATMDbRow is null)
            {
                ATMRow.ATMscheduledCassette = ATMscheduledCassettes;
                db.Set<ATM>().Add(ATMRow);
            }
            else
            {
                if (ATMDbRow.ATMscheduledCassette.Count() > 0)
                {
                    foreach (var item in ATMDbRow.ATMscheduledCassette)
                        db.Entry<ATMscheduledCassette>(item).State = System.Data.Entity.EntityState.Deleted;
                }

                if (ATMscheduledCassettes.Count() > 0)
                    db.Set<ATMscheduledCassette>().AddRange(ATMscheduledCassettes);
                ATMRow.ATMscheduledCassette = ATMscheduledCassettes;
                db.Entry<ATM>(ATMRow).State = System.Data.Entity.EntityState.Modified;
            }
        }

        private void SetWeeklyScheduler(string FrequencyRightPart, int NumberOfscheduledDays, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow)
        {
            var scheduledDayList = FrequencyRightPart.Split('-').ToList();
            if (NumberOfscheduledDays == scheduledDayList.Count())
            {
                //Weekly
                ATMRow.SchedulerTypeNo = 1;

                ATMRow.Monday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Monday);
                ATMRow.Tuesday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Tuesday);
                ATMRow.Wednesday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Wednesday);
                ATMRow.Thursday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Thursday);
                ATMRow.Friday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Friday);
                ATMRow.Saturday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Saturday);
                ATMRow.Sunday = scheduledDayList.Exists(x => x.ToUpper() == DaySymbol.Sunday);
                if (!ATMRow.Monday && !ATMRow.Tuesday && !ATMRow.Wednesday && !ATMRow.Thursday &&
                    !ATMRow.Friday && !ATMRow.Saturday && !ATMRow.Sunday)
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
                            ATMRow.MonthlyRepeaterTypeNo = 0;
                            ATMRow.MonthlyRepeaterNo = tempMonthlyRepeaterNo;
                            ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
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
                    ATMRow.MonthlyRepeaterTypeNo = 0;
                    ATMRow.MonthlyRepeaterNo = 0;
                    ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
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
                    ATMRow.MonthlyRepeaterTypeNo = 1;
                    ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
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
                ATMRow.SchedulerTypeNo = 2;
                ATMRow.EveryOtherWeekTypeNo = 1;
                ATMRow.EveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday)");
        }

        private void SetEvenScheduler(string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow)
        {
            var tempEveryOtherWeekDayNo = GetEveryOtherWeekDayNo(FrequencyRightPart);
            if (tempEveryOtherWeekDayNo >= 0)
            {
                ATMRow.SchedulerTypeNo = 2;
                ATMRow.EveryOtherWeekTypeNo = 0;
                ATMRow.EveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday)");
        }

        private void CheckFields(ExcelFileColumns excelFileColumns, ref RejectedExcelSheetRow rejectedATMRow)
        {
            if (string.IsNullOrEmpty(excelFileColumns.Vendor)) rejectedATMRow.Reason.Add("Vendor column is empty");

            if (string.IsNullOrEmpty(excelFileColumns.BankID)) rejectedATMRow.Reason.Add("Bank ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.BranchID)) rejectedATMRow.Reason.Add("Branch ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.Frequency)) rejectedATMRow.Reason.Add("Frequency column is empty");

            if (db.Set<Bank>().Find(excelFileColumns.BankID) is null)
                rejectedATMRow.Reason.Add("cannot find Bank ID " + excelFileColumns.BankID + " in the database");
        }

        private int GetMonthlyRepeaterDayNo(string WeekDayString)
        {
            if (WeekDayString.StartsWith(DayShortName.Monday)) return 0;
            if (WeekDayString.StartsWith(DayShortName.Tuesday)) return 1;
            if (WeekDayString.StartsWith(DayShortName.Wednesday)) return 2;
            if (WeekDayString.StartsWith(DayShortName.Thursday)) return 3;
            if (WeekDayString.StartsWith(DayShortName.Friday)) return 4;
            if (WeekDayString.StartsWith(DayShortName.Saturday)) return 5;
            if (WeekDayString.StartsWith(DayShortName.Sunday)) return 6;
            return -1;
        }

        private int GetEveryOtherWeekDayNo(string WeekDayString)
        {
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Monday)) return 0;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Tuesday)) return 1;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Wednesday)) return 2;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Thursday)) return 3;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Friday)) return 4;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Saturday)) return 5;
            if (WeekDayString.ToUpper().StartsWith(DaySymbol.Sunday)) return 6;
            return -1;
        }

    }
}
