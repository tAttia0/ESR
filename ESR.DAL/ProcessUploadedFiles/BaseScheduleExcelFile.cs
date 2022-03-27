using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    public class ExcelFileMediaType
    {
        public bool ProceedMediaType { get; set; }
        public decimal CurrencyNote { get; set; }
        public string MediaTypeValueText { get; set; }
        public string ScheduledValueText { get; set; }

        public decimal ScheduledValue { get; set; }
    }
    public class ExcelFileColumns
    {
        public string BankID { get; set; }
        public string Vendor { get; set; }
        public string Address { get; set; }
        public string BranchID { get; set; }
        public string ControlID { get; set; }
        public string Frequency { get; set; }
        public string NoOfMediaType { get; set; }
        public List<ExcelFileMediaType> MediaType { get; set; }
    }

    public class BaseScheduleExcelFile : ContextBase
    {
        public readonly List<string> branches;
        public readonly bool IsAdminUser;

        public BaseScheduleExcelFile(List<string> branches, bool isAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = isAdminUser;
        }

        public void CheckFields(ExcelFileColumns excelFileColumns, ref RejectedExcelSheetRow rejectedATMRow)
        {
            if (string.IsNullOrEmpty(excelFileColumns.Vendor)) rejectedATMRow.Reason.Add("Vendor column is empty");

            if (string.IsNullOrEmpty(excelFileColumns.BankID)) rejectedATMRow.Reason.Add("Bank ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.BranchID)) rejectedATMRow.Reason.Add("Branch ID column is empty");
            if (string.IsNullOrEmpty(excelFileColumns.Frequency)) rejectedATMRow.Reason.Add("Frequency column is empty");

            if (db.Set<Bank>().Find(excelFileColumns.BankID) is null)
                rejectedATMRow.Reason.Add("cannot find Bank ID " + excelFileColumns.BankID + " in the database");
        }

        public int GetMonthlyRepeaterDayNo(string WeekDayString)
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

        public int GetEveryOtherWeekDayNo(string WeekDayString)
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

        private void SetEvenScheduler(string Frequency, string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, bool isForDeposit)
        {
            var tempEveryOtherWeekDayNo = GetEveryOtherWeekDayNo(FrequencyRightPart);
            if (tempEveryOtherWeekDayNo >= 0)
            {
                if (isForDeposit)
                {
                    ATMRow.DepositSchedulerTypeNo = 2;
                    ATMRow.DepositEveryOtherWeekTypeNo = 0;
                    ATMRow.DepositEveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
                }
                else
                {
                    ATMRow.SchedulerTypeNo = 2;
                    ATMRow.EveryOtherWeekTypeNo = 0;
                    ATMRow.EveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
                }
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday) (" + Frequency + ").");
        }

        private void SetOddScheduler(string Frequency, string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, bool isForDeposit)
        {
            var tempEveryOtherWeekDayNo = GetEveryOtherWeekDayNo(FrequencyRightPart);
            if (tempEveryOtherWeekDayNo >= 0)
            {
                if (isForDeposit)
                {
                    ATMRow.DepositSchedulerTypeNo = 2;
                    ATMRow.DepositEveryOtherWeekTypeNo = 1;
                    ATMRow.DepositEveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
                }
                else
                {
                    ATMRow.SchedulerTypeNo = 2;
                    ATMRow.EveryOtherWeekTypeNo = 1;
                    ATMRow.EveryOtherWeekDayNo = (byte)tempEveryOtherWeekDayNo;
                }
            }
            else
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: M => Monday) (" + Frequency + ").");
        }

        private bool SetMonthlyScheduler(string Frequency, string FrequencyRightPart, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList, bool isForDeposit)
        {
            List<string> FrequencyRightPartList = new List<string>();
            FrequencyRightPartList = FrequencyRightPart.Split(' ').ToList();
            if (isForDeposit)
                ATMRow.DepositSchedulerTypeNo = 3;
            else
                ATMRow.SchedulerTypeNo = 3;

            if (FrequencyRightPartList.Count() == 0)
            {
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format example: (Mthly = every 4th Thu) or (Mthly = Last Thu of Month) or (Mthly = First Thu) (" + Frequency + ").");
            }
            else if (FrequencyRightPartList[0].StartsWith("every"))
            {
                if (FrequencyRightPartList.Count() < 3)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu) (" + Frequency + ").");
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
                            if (isForDeposit)
                            {
                                ATMRow.DepositMonthlyRepeaterTypeNo = 0;
                                ATMRow.DepositMonthlyRepeaterNo = tempMonthlyRepeaterNo;
                                ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                            }
                            else
                            {
                                ATMRow.MonthlyRepeaterTypeNo = 0;
                                ATMRow.MonthlyRepeaterNo = tempMonthlyRepeaterNo;
                                ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;       
                            }
                        }
                        else
                            RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu) (" + Frequency + ").");
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu) (" + Frequency + ").");
                    }
                }
                else
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = every 4th Thu) (" + Frequency + ").");
                }
            }
            else if (FrequencyRightPartList[0].StartsWith("first"))
            {
                if (FrequencyRightPartList.Count() < 2)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = First Thu) (" + Frequency + ").");
                    RejectedATMList.Add(RejectedATMRow);
                    return true;
                }

                FrequencyRightPartList[1] = FrequencyRightPartList[1].Trim();
                int tempMonthlyRepeaterDayNo = GetMonthlyRepeaterDayNo(FrequencyRightPartList[1]);
                if (tempMonthlyRepeaterDayNo >= 0)
                {
                    if (isForDeposit)
                    {
                        ATMRow.DepositMonthlyRepeaterTypeNo = 0;
                        ATMRow.DepositMonthlyRepeaterNo = 0;
                        ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                    }
                    else
                    {
                        ATMRow.MonthlyRepeaterTypeNo = 0;
                        ATMRow.MonthlyRepeaterNo = 0;
                        ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                    }
                }
                else
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = First Thu) (" + Frequency + ").");

            }
            else if (FrequencyRightPartList[0].StartsWith("last"))
            {
                if (FrequencyRightPartList.Count() < 1)
                {
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (Mthly = Last Wed of Month) (" + Frequency + ").");
                    RejectedATMList.Add(RejectedATMRow);
                    return true;
                }
                FrequencyRightPartList[1] = FrequencyRightPartList[1].Trim();
                int tempMonthlyRepeaterDayNo = GetMonthlyRepeaterDayNo(FrequencyRightPartList[1]);
                if (tempMonthlyRepeaterDayNo >= 0)
                {
                    if (isForDeposit)
                    {
                        ATMRow.DepositMonthlyRepeaterTypeNo = 1;
                        ATMRow.DepositMonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                    }
                    else
                    {
                        ATMRow.MonthlyRepeaterTypeNo = 1;
                        ATMRow.MonthlyRepeaterDayNo = (byte)tempMonthlyRepeaterDayNo;
                    }
                }
                else
                    RejectedATMRow.Reason.Add("Frequency column is not in the correct format (example: Mthly = Last Wed of Month) (" + Frequency + ").");
            }
            else
                RejectedATMRow.Reason.Add("can not find one of the (every or first or last) in the Frequency column (" + Frequency + ").");
            
            return false;
        }

        private void SetWeeklyScheduler(string Frequency, string FrequencyRightPart, int NumberOfscheduledDays, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, bool isForDeposit)
        {
            string errorMessage = "Frequency column is not in the correct format (example: M => Monday) (" + Frequency + ").";
            var scheduledDayList = FrequencyRightPart.Split('-').ToList();
            if (NumberOfscheduledDays == scheduledDayList.Count())
            {
                if (isForDeposit)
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
                        RejectedATMRow.Reason.Add(errorMessage);
                }
                else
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
                    RejectedATMRow.Reason.Add(errorMessage);
                }

            }
            else
            {
                RejectedATMRow.Reason.Add("Number Of scheduled Days is not the same as scheduled Days (Frequency column) (" + Frequency + ").");
            }
        }

        public bool setATMScheduler(ExcelFileColumns excelFileColumns, ref ATM ATMRow, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList, bool isForDeposit)
        {
            int NumberOfscheduledDays = 0;
            string FrequencyLeftPart = excelFileColumns.Frequency.Split('=')[0].Trim().ToLower();
            string FrequencyRightPart = excelFileColumns.Frequency.Split('=')[1].Trim().ToLower();

            if (FrequencyLeftPart.StartsWith("even"))
            {
                SetEvenScheduler(excelFileColumns.Frequency, FrequencyRightPart, ref ATMRow, ref RejectedATMRow, isForDeposit);
            }
            else if (FrequencyLeftPart.StartsWith("odd"))
            {
                SetOddScheduler(excelFileColumns.Frequency, FrequencyRightPart, ref ATMRow, ref RejectedATMRow, isForDeposit);
            }
            else if (FrequencyLeftPart.StartsWith("mthly"))
            {
                if (SetMonthlyScheduler(excelFileColumns.Frequency, FrequencyRightPart, ref ATMRow, ref RejectedATMRow, ref RejectedATMList, isForDeposit)) return true;
            }
            else if (int.TryParse(FrequencyLeftPart.Substring(0, 1), out NumberOfscheduledDays))
            {
                SetWeeklyScheduler(excelFileColumns.Frequency, FrequencyRightPart, NumberOfscheduledDays, ref ATMRow, ref RejectedATMRow, isForDeposit);
            }
            else
            {
                RejectedATMRow.Reason.Add("Frequency column is not in the correct format example: (2 x wk = M-F), (Even (A) = T), (Odd (B) = Th) or (Mthly = Last Thu of Month) (" + excelFileColumns.Frequency + ").");
            }

            return false;
        }

    }
}
