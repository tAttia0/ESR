using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ESR.DAL.Functions
{
    public class ATMDepositFiles : ContextBase
    {
        private readonly List<string> branches;
        private readonly bool IsAdminUser;
        List<string> ATMIDs = new List<string>();

        public static List<byte> MediaTypeValues = new List<byte>() { 100, 50, 20, 10, 5, 2, 1 };

        public ATMDepositFiles(List<string> branches, bool isAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = isAdminUser;
        }

        public List<RejectedExcelSheetRow> ProcessRepublicBankCSVFile_ATMDepositReport(string FilePath, DateTime WorkingDay)
        {
            var Transaction = db.Database.BeginTransaction();
            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            ATMIDs.Clear();

            try
            {
                DataTable dt = CommonFunctions.ConvertFromCSVFileToDataTable(FilePath);
                int TempDataRowCounter = -1;
                if (dt == null) throw new Exception("The Republic Bank ATM deposit Report is empty");
                foreach (DataRow DataRowItem in dt.Rows)
                {
                    TempDataRowCounter++;
                    string ATMID = DataRowItem["Outsource Reference Number"]?.ToString();

                    RejectedExcelSheetRow RejectedATMRow = CreateRejectedATMRow(TempDataRowCounter);

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList)) continue;

                    string BagNumber = DataRowItem["Bag Number"]?.ToString();
                    decimal TicketAmountValue = CommonFunctions.ConvertTextToNumber(DataRowItem["Ticket Amount"].ToString(), ref RejectedATMRow, "Ticket Amount");

                    string SettleDateString = DataRowItem["Settle Date"]?.ToString();
                    DateTime SettleDate;
                    if (!DateTime.TryParse(SettleDateString, out SettleDate))
                        RejectedATMRow.Reason.Add("Settle Date is not in correct format.");

                    List<decimal> MediaValue = new List<decimal>();

                    List<string> NameOfCells = new List<string>() { "Hundred's", "Fifty's", "Twenty's", "Ten's", "Five's", "Two's", "One's" };
                    for (int i = 0; i < MediaTypeValues.Count(); i++)
                    {
                        var MediaValueText = DataRowItem[NameOfCells[i]].ToString();
                        MediaValue.Add(CommonFunctions.ConvertTextToNumber(MediaValueText, ref RejectedATMRow, "MediaTypeValues " + MediaTypeValues[i]));
                    }
                   
                    var ATMDepositNo = db.Set<ATMDeposit>().Max(p => (short?)p.ATMDepositNo) ?? 0;
                    ATMDepositNo++;
                    List<ATMDepositMediaType> atmDepositMediaTypes = new List<ATMDepositMediaType>();
                    for (int i = 0; i < MediaValue.Count(); i++)
                    {
                        if (MediaValue[i] > 0)
                        {
                            ATMDepositMediaType atmDepositMediaType = new ATMDepositMediaType()
                            {
                                ATMDepositNo = ATMDepositNo,
                                MediaTypeValue = MediaTypeValues[i],
                                MediaValue = MediaValue[i]
                            };
                            atmDepositMediaTypes.Add(atmDepositMediaType);
                        }
                    }


                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    ATMDeposit atmDeposit = new ATMDeposit()
                    {
                        ATMDepositNo = ATMDepositNo,
                        ATMID = ATMID,
                        BagNumber = BagNumber,
                        SettleDate = SettleDate,
                        TicketAmount = TicketAmountValue,
                        WorkingDay = WorkingDay,
                        atmDepositMediaType = atmDepositMediaTypes
                    };
                    db.Set<ATMDeposit>().Add(atmDeposit);                    
                    Save();
                }

                dt.Dispose();
                
                Transaction.Commit();
                return RejectedATMList;
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }

        }

        private RejectedExcelSheetRow CreateRejectedATMRow(int RowNumber)
        {
            RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
            RejectedATMRow.Reason = new List<string>();
            RejectedATMRow.RowNumber = RowNumber + 1;
            return RejectedATMRow;
        }

        private bool ValidATMID(ref string ATMID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            if (string.IsNullOrEmpty(ATMID)) return false;

            RejectedATMRow.ATMID = ATMID;
            string L_ATMID = ATMID;
            if (ATMIDs.Exists(x => x == L_ATMID))
            {
                RejectedATMRow.Reason.Add("Duplicate ATM ID");
                RejectedATMList.Add(RejectedATMRow);
                return false;
            }
            ATMIDs.Add(ATMID);

            ATM ATM = db.Set<ATM>().Find(L_ATMID);
            if (ATM == default)
            {
                RejectedATMRow.Reason.Add("cannot find ATM ID " + ATMID + " in the database");
                RejectedATMList.Add(RejectedATMRow);
                return false;
            }

            if (!IsAdminUser)
                if (!branches.Any(x => x == ATM.BranchID))
                {
                    RejectedATMRow.Reason.Add("Unauthorized to update or view the Branch ID (" + ATM.BranchID + ") for ATM ID " + ATMID + "");
                    RejectedATMList.Add(RejectedATMRow);
                    return false;
                }

            return true;

        }

    }
}
