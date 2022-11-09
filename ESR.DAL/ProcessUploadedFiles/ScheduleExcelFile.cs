using ESR.BOL.Tables;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ESR.DAL.ProcessUploadedFiles
{

    public class ScheduleExcelFile : BaseScheduleExcelFile
    {
        public ScheduleExcelFile(List<string> branches, bool IsAdminUser) : base(branches, IsAdminUser)
        {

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

                        NoOfMediaType = row.GetCell(22)?.ToString(),
                        MediaType = new List<ExcelFileMediaType>()
                        {
                            new ExcelFileMediaType() { MediaTypeValueText = row.GetCell(23)?.ToString(), ScheduledValueText = row.GetCell(24)?.ToString(), ProceedMediaType = false, CurrencyNote = 0, ScheduledValue = 0 },
                            new ExcelFileMediaType() { MediaTypeValueText = row.GetCell(25)?.ToString(), ScheduledValueText = row.GetCell(26)?.ToString(), ProceedMediaType = false, CurrencyNote = 0, ScheduledValue = 0 },
                            new ExcelFileMediaType() { MediaTypeValueText = row.GetCell(27)?.ToString(), ScheduledValueText = row.GetCell(28)?.ToString(), ProceedMediaType = false, CurrencyNote = 0, ScheduledValue = 0 },
                            new ExcelFileMediaType() { MediaTypeValueText = row.GetCell(29)?.ToString(), ScheduledValueText = row.GetCell(30)?.ToString(), ProceedMediaType = false, CurrencyNote = 0, ScheduledValue = 0 }
                        }
                    };

                    RejectedATMRow.ATMID = ATMID;

                    CheckFields(excelFileColumns, ref RejectedATMRow);

                    if (db.Set<Branch>().Find(excelFileColumns.BranchID) is null)
                    {
                        RejectedATMRow.Reason.Add("cannot find Branch ID " + excelFileColumns.BranchID + " in the database.");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }
                    else if (!branches.Any(x => x == excelFileColumns.BranchID))
                    {
                        if (!IsAdminUser)
                        {
                            RejectedATMRow.Reason.Add("You Unauthorized to update The branch ID (" + excelFileColumns.BranchID + ").");
                            RejectedATMList.Add(RejectedATMRow);
                            continue;
                        }
                    }

                    ATM ATMDbRow = db.Set<ATM>()
                        .Include(nameof(ATMscheduledCassette))
                        .AsNoTracking()
                        .FirstOrDefault(x => x.ATMID == ATMID);

                    if (ATMDbRow != null)
                    {
                        if(ATMDbRow.BranchID != excelFileColumns.BranchID)
                        {
                            RejectedATMRow.Reason.Add("The branch ID (" + ATMDbRow.BranchID + ") of the ATM in the database is not the same as the branch ID (" + excelFileColumns.BranchID + ") of the excel file.");
                            RejectedATMList.Add(RejectedATMRow);
                            continue;
                        }
                        if (!ATMDbRow.Active)
                        {
                            RejectedATMRow.Reason.Add("The ATM ID (" + ATMDbRow.ATMID + ") is not active in database.");
                            RejectedATMList.Add(RejectedATMRow);
                            continue;

                        }
                    }


                    if (!excelFileColumns.Frequency.Contains("="))
                    {
                        RejectedATMRow.Reason.Add("unable to find equal(=) character in the Frequency column (" + excelFileColumns.Frequency + ").");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    ATM ATMRow = new ATM() { ATMID = ATMID, BranchID = excelFileColumns.BranchID, Address = excelFileColumns.Address,Active =true };


                    if (setATMScheduler(excelFileColumns, ref ATMRow, ref RejectedATMRow, ref RejectedATMList,false)) continue;


                    int NoOfMediaType = 0;
                    int.TryParse(excelFileColumns.NoOfMediaType, out NoOfMediaType);

                    if (NoOfMediaType == 1)
                    {
                        excelFileColumns.MediaType[0].ProceedMediaType = true;
                    }
                    else if (NoOfMediaType == 2)
                    {
                        excelFileColumns.MediaType[0].ProceedMediaType = true;
                        excelFileColumns.MediaType[1].ProceedMediaType = true;
                    }
                    else if (NoOfMediaType == 3)
                    {
                        excelFileColumns.MediaType[0].ProceedMediaType = true;
                        excelFileColumns.MediaType[1].ProceedMediaType = true;
                        excelFileColumns.MediaType[2].ProceedMediaType = true;
                    }
                    else if (NoOfMediaType == 4)
                    {
                        excelFileColumns.MediaType[0].ProceedMediaType = true;
                        excelFileColumns.MediaType[1].ProceedMediaType = true;
                        excelFileColumns.MediaType[2].ProceedMediaType = true;
                        excelFileColumns.MediaType[3].ProceedMediaType = true;
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Unable to determine the number of Media Type (Number of media in excel sheet " + NoOfMediaType + ").");
                    }


                    if (excelFileColumns.MediaType[0].ProceedMediaType)
                    {
                        ExcelFileMediaType excelFileMediaType = excelFileColumns.MediaType[0];
                        ProceedMediaTypeFunction(ref excelFileMediaType, "First", ref RejectedATMRow);
                    }

                    if (excelFileColumns.MediaType[1].ProceedMediaType)
                    {
                        ExcelFileMediaType excelFileMediaType = excelFileColumns.MediaType[1];
                        ProceedMediaTypeFunction(ref excelFileMediaType, "Second", ref RejectedATMRow);
                    }

                    if (excelFileColumns.MediaType[2].ProceedMediaType)
                    {
                        ExcelFileMediaType excelFileMediaType = excelFileColumns.MediaType[2];
                        ProceedMediaTypeFunction(ref excelFileMediaType, "Third", ref RejectedATMRow);
                    }

                    if (excelFileColumns.MediaType[3].ProceedMediaType)
                    {
                        ExcelFileMediaType excelFileMediaType = excelFileColumns.MediaType[3];
                        ProceedMediaTypeFunction(ref excelFileMediaType, "Fourth", ref RejectedATMRow);
                    }

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    if (!ATMIDs.Exists(x => x == ATMID))
                        UpdateATMDatabase(ATMDbRow, ATMRow, excelFileColumns.MediaType);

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

        private void ProceedMediaTypeFunction(ref ExcelFileMediaType mediaType, string MediaNumber, ref RejectedExcelSheetRow rejectedATMRow)
        {
            const byte MediaTypeVaueTextLength = 4;
            byte mediaTypeValue = 0;
            decimal scheduledValue = 0;
            if (string.IsNullOrEmpty(mediaType.MediaTypeValueText))
                rejectedATMRow.Reason.Add(MediaNumber + " media Type column is empty");
            else if (mediaType.MediaTypeValueText.Length < MediaTypeVaueTextLength)
                rejectedATMRow.Reason.Add(MediaNumber + " media Type column width is less than 4 character");
            else if (!byte.TryParse(mediaType.MediaTypeValueText.Substring(MediaTypeVaueTextLength - 1), out mediaTypeValue))
                rejectedATMRow.Reason.Add(MediaNumber + " media Type column is not valid number (after removing the first three character)");
            else if (mediaTypeValue == 0)
                rejectedATMRow.Reason.Add(MediaNumber + " media Type column is equal to zero");
            else if (string.IsNullOrEmpty(mediaType.ScheduledValueText))
                rejectedATMRow.Reason.Add(MediaNumber + " media Type value column is empty");
            else if (!decimal.TryParse(mediaType.ScheduledValueText, out scheduledValue))
                rejectedATMRow.Reason.Add(MediaNumber + " media Type value column is not valid number");
            else if (scheduledValue == 0)
                rejectedATMRow.Reason.Add(MediaNumber + " media Type value column is equal to zero");

            mediaType.CurrencyNote = mediaTypeValue;
            mediaType.ScheduledValue = scheduledValue;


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

            if (ATMscheduledCassetteRows != null)
            {
                foreach (var ATMscheduledCassetteItem in ATMscheduledCassetteRows)
                {
                    ReplenishmentCassetteRows.Add(new ReplenishmentCassette()
                    {
                        ReplenishmentNo = ReplenishmentNo,
                        CurrencyNote = ATMscheduledCassetteItem.CurrencyNote,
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
            if (ReplenishmentCassetteRows != null) db.Set<ReplenishmentCassette>().AddRange(ReplenishmentCassetteRows);

        }

        private bool UpdateReplenishmentControlDatabase(ExcelFileColumns excelFileColumns, ref RejectedExcelSheetRow RejectedATMRow)
        {
            ReplenishmentControl replenishmentControlDB = db.Set<ReplenishmentControl>()
                .AsNoTracking()
                .FirstOrDefault(x => x.ControlID == excelFileColumns.ControlID && x.BranchID == excelFileColumns.BranchID);

            if (replenishmentControlDB == null)
            {
                string ControlIDErrorString = "Control ID date is not in correct format (" + excelFileColumns.ControlID + ").";
                string[] DateParts = excelFileColumns.ControlID.Split('-');

                if (DateParts.Length != 3)
                {
                    RejectedATMRow.Reason.Add(ControlIDErrorString);
                    return false;
                }

                int dd = 0, mm = 0, yy = 0;
                if (!int.TryParse(DateParts[0], out mm) || !int.TryParse(DateParts[1], out dd) || !int.TryParse(DateParts[2], out yy))
                {
                    RejectedATMRow.Reason.Add(ControlIDErrorString);
                    return false;
                }

                yy = yy + 2000;
                DateTime ScheduledDate;
                if (!DateTime.TryParse(yy + "-" + mm + "-" + dd, out ScheduledDate))
                {
                    RejectedATMRow.Reason.Add(ControlIDErrorString);
                    return false;
                }

                db.Set<ReplenishmentControl>().Add(new ReplenishmentControl()
                {
                    ControlID = excelFileColumns.ControlID,
                    BranchID = excelFileColumns.BranchID,
                    ScheduledDate = ScheduledDate
                });
            }
            return true;
        }

        private void UpdateATMDatabase(ATM ATMDbRow, ATM ATMRow, List<ExcelFileMediaType> mediaTypes)
        {
            List<ATMscheduledCassette> ATMscheduledCassettes = new List<ATMscheduledCassette>();
            foreach (var mediaType in mediaTypes)
            {
                if (mediaType.CurrencyNote != 0 && mediaType.ScheduledValue != 0)
                {
                    ATMscheduledCassettes.Add(new ATMscheduledCassette()
                    {
                        ATMID = ATMRow.ATMID,
                        CurrencyNote = mediaType.CurrencyNote,
                        ScheduledValue = mediaType.ScheduledValue
                    });
                }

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

    }
}
