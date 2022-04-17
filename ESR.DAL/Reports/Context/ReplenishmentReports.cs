using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ESR.DAL.Reports.Context
{
    public class ReplenishmentReports : ReportBase
    {
        private List<Replenishment> GetBaseReplenishmentRows(FilteredFields filteredFields)
        {
            return db.Replenishment_DAL
                .Include(nameof(ATM))
                .Include(nameof(ATM) + "." + nameof(Branch) + "." + nameof(Bank))
                .Include(nameof(ReplenishmentType))
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch) + "." + nameof(CIT))
                .Include(nameof(ReplenishmentCassette))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .ToList();

        }

        private List<Replenishment> GetReplenishmentRows(FilteredFields filteredFields, bool ForXMLReport = false)
        {
            List<Replenishment> ReplenishmentRows = GetBaseReplenishmentRows(filteredFields);

            List<Replenishment> ReplenishmentRowsForReport = new List<Replenishment>();
            if (ForXMLReport)
            {
                ReplenishmentRowsForReport = ReplenishmentRows.Where(WhereRow => WhereRow.SettlementDate.GetValueOrDefault() != default).ToList();
                if (filteredFields.FromDate != default)
                    ReplenishmentRowsForReport = ReplenishmentRowsForReport.Where(WhereRow => WhereRow.ReplenishedDate.GetValueOrDefault().Date >= filteredFields.FromDate.Date).ToList();

                if (filteredFields.ToDate != default)
                    ReplenishmentRowsForReport = ReplenishmentRowsForReport.Where(WhereRow => WhereRow.ReplenishedDate.GetValueOrDefault().Date <= filteredFields.ToDate.Date).ToList();
            }
            else
            {
                if (filteredFields.FromDate != default)
                    ReplenishmentRowsForReport = ReplenishmentRows.Where(WhereRow => WhereRow.WorkingDay.GetValueOrDefault().Date >= filteredFields.FromDate.Date).ToList();

                if (filteredFields.ToDate != default)
                    ReplenishmentRowsForReport = ReplenishmentRowsForReport.Where(WhereRow => WhereRow.WorkingDay.GetValueOrDefault().Date <= filteredFields.ToDate.Date).ToList();

            }


            if (!ForXMLReport) return ReplenishmentRowsForReport;

            List<Replenishment> ReplenishmentRowsForXMLReport = new List<Replenishment>();
            if (filteredFields.FromDate != default)
                ReplenishmentRowsForXMLReport = ReplenishmentRows.Where(WhereRow => WhereRow.AdjustmentWorkingDay.GetValueOrDefault().Date >= filteredFields.FromDate.Date).ToList();

            if (filteredFields.ToDate != default)
                ReplenishmentRowsForXMLReport = ReplenishmentRowsForXMLReport.Where(WhereRow => WhereRow.AdjustmentWorkingDay.GetValueOrDefault().Date <= filteredFields.ToDate.Date).ToList();

            ReplenishmentRowsForXMLReport = ReplenishmentRowsForReport
                .Union(ReplenishmentRowsForXMLReport)
                .Distinct()
                .ToList();

            return ReplenishmentRowsForXMLReport;
        }

        public ICollection<AdjustmentsReportTable> GetAdjustmentsReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<AdjustmentsReportTable> AdjustmentsReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new AdjustmentsReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = null,

                    ReplenishmentDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    AdjustmentDate = GetValueOrDefaultDate(ParentRow.vaultRecapAdjustmentDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    Comments = ChiledRow.AdjustmentComments,
                    ReplenishmentValueAdjustment = ChiledRow.AdjustmentReplenishedValue.GetValueOrDefault(0),
                    ReplenishmentResidualAdjustment = ChiledRow.AdjustmentResidualValue.GetValueOrDefault(0)

                })
                .OrderBy(x => x.ReplenishmentDate)
                .OrderBy(x => x.ATMID)
                .ToList();

            return AdjustmentsReportRows;
        }

        public ICollection<BulkAcknowledgmentReportTable> GetBulkAcknowledgmentReport(FilteredFields filteredFields)
        {
            List<BulkCash> BulkCashRows = db.Set<BulkCash>()
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(Bank))
                .Include(nameof(TransferCategory))
                .Include(nameof(Branch) + "." + nameof(Branch.CIT))
                .Include(nameof(BulkCashMediaType))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .ToList();

            if (filteredFields.WorkingDay == default)
            {
                if (filteredFields.FromDate != default)
                    BulkCashRows = BulkCashRows.Where(WhereRow => WhereRow.BulkCashDate.Date >= filteredFields.FromDate.Date).ToList();

                if (filteredFields.ToDate != default)
                    BulkCashRows = BulkCashRows.Where(WhereRow => WhereRow.BulkCashDate.Date <= filteredFields.ToDate.Date).ToList();
            }
            else
                BulkCashRows = BulkCashRows.Where(x => x.vaultRecapDate.GetValueOrDefault().ToString("yyyyMMdd") == filteredFields.WorkingDay.ToString("yyyyMMdd")).ToList();

            List<BulkAcknowledgmentReportTable> bulkAcknowledgmentReportRows = BulkCashRows
                .SelectMany(ParentRow => ParentRow.BulkCashMediaType, (ParentRow, ChiledRow) => new BulkAcknowledgmentReportTable
                {
                    BankID = ParentRow.Branch.BankID,
                    BankName = ParentRow.Branch.Bank.BankName,
                    CITName = ParentRow.Branch.CIT.CITName,
                    BranchID = ParentRow.BranchID,
                    BranchCity = ParentRow.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    RecapDate = GetValueOrDefaultDate(ParentRow.BulkCashDate),
                    CurrencySourceOrDestination = ParentRow.SourceDestination,
                    SourceOrDestinationLocation = ParentRow.Branch.BranchName,
                    TransferCode = ParentRow.TransferCode == true ? "Out" : "In",
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    CashIn = ChiledRow.CashIn,
                    CashOut = ChiledRow.CashOut,
                    TransferCategory = ParentRow.TransferCategoryDescription
                })
                .ToList();

            return bulkAcknowledgmentReportRows;
        }

        public ICollection<DepositAcknowledgmentReportTable> GetDepositAcknowledgmentReport(FilteredFields filteredFields)
        {
            List<ATMDeposit> depositCashRows = db.Set<ATMDeposit>()
                .Include(nameof(ATMDeposit.atmDepositMediaType))
                .Include(nameof(ATMDeposit.aTM))
                .Include(nameof(ATMDeposit.aTM) + "." + nameof(ATMDeposit.aTM.Branch))
                .Include(nameof(ATMDeposit.aTM) + "." + nameof(ATMDeposit.aTM.Branch) + "." + nameof(ATMDeposit.aTM.Branch.CIT))
                .Include(nameof(ATMDeposit.aTM) + "." + nameof(ATMDeposit.aTM.Branch) + "." + nameof(ATMDeposit.aTM.Branch.Bank))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.aTM.BranchID))
                .ToList();

            if (filteredFields.WorkingDay == default)
            {
                if (filteredFields.FromDate != default)
                    depositCashRows = depositCashRows.Where(WhereRow => WhereRow.SettleDate.Date >= filteredFields.FromDate.Date).ToList();

                if (filteredFields.ToDate != default)
                    depositCashRows = depositCashRows.Where(WhereRow => WhereRow.SettleDate.Date <= filteredFields.ToDate.Date).ToList();
            }
            else
                depositCashRows = depositCashRows.Where(x => x.vaultRecapDate.GetValueOrDefault().ToString("yyyyMMdd") == filteredFields.WorkingDay.ToString("yyyyMMdd")).ToList();

            List<DepositAcknowledgmentReportTable> depositAcknowledgmentReportRows = depositCashRows
                .SelectMany(ParentRow => ParentRow.atmDepositMediaType, (ParentRow, ChiledRow) => new DepositAcknowledgmentReportTable
                {
                    BankID = ParentRow.aTM.Branch.BankID,
                    BankName = ParentRow.aTM.Branch.Bank.BankName,
                    CITName = ParentRow.aTM.Branch.CIT.CITName,
                    BranchID = ParentRow.aTM.BranchID,
                    BranchCity = ParentRow.aTM.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.vaultRecapDate.GetValueOrDefault()),

                    SettleDate = GetValueOrDefaultDate(ParentRow.SettleDate),
                    BagNumber = ParentRow.BagNumber,
                    ATMID = ParentRow.ATMID,
                    TicketAmount = ParentRow.TicketAmount,
                    DepositAmount = ParentRow.ATMDepositMediaTypeTotal,
                    AmountOver = ParentRow.AmountOver,
                    AmountShort = ParentRow.AmountShort,
                    MediaTypeCodeCurrency = ChiledRow.CurrencyNote,
                    MediaValue = ChiledRow.MediaValue,                     
                })
                .ToList();

            return depositAcknowledgmentReportRows;
        }
        private List<Replenishment> BaseGetSettlementReport(FilteredFields filteredFields, bool ForXMLReport = false)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields, ForXMLReport);
            if (!ForXMLReport)
                ReplenishmentRows = ReplenishmentRows
                    .Where(x => x.vaultRecapDate.GetValueOrDefault().Date == filteredFields.WorkingDay.Date)
                    .ToList();

            return ReplenishmentRows;

        }

        public List<ExcelSettlementReportTable> GetExcelSettlementReport(FilteredFields filteredFields)
        {
            List<Replenishment> ReplenishmentRows = GetBaseReplenishmentRows(filteredFields);
            ReplenishmentRows = ReplenishmentRows
                .Where(x => x.SettlementDate.GetValueOrDefault().Date >= filteredFields.FromDate.Date)
                .Where(x => x.SettlementDate.GetValueOrDefault().Date <= filteredFields.ToDate.Date)
                .ToList();
            
            List<ExcelSettlementReportTable> excelSettlementReportTables = ReplenishmentRows
                .Select(x => new ExcelSettlementReportTable
                {
                    BankID = x.ATM.Branch.BankID,
                    BankName = x.ATM.Branch.Bank.BankName,
                    CITName = x.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = x.ReplenishmentControl.BranchID,
                    BranchCity = x.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    SettlementDate = x.SettlementDate.GetValueOrDefault().ToString("dd-MMM-yyyy"),
                    ATMID = x.ATMID,
                    ReplenishmentValue = x.TotalReplenishedValue,
                    BeginBalanceValue = x.BeginBalanceValue.GetValueOrDefault(0),
                    DispenseValue = x.DispenseValue.GetValueOrDefault(0),
                    EndingBalanceValue = x.EndingBalanceValue.GetValueOrDefault(0),
                    ResidualValue = x.TotalResidualValue
                })
                .OrderBy(x => x.SettlementDate)
                .ToList();

            return excelSettlementReportTables;
        }

        public ICollection<SettlementReportTable> GetSettlementReport(FilteredFields filteredFields)
        {
            if (filteredFields.WorkingDay == default)
                throw new ArgumentException("Please select Vault recap Date.");

            var ReplenishmentRows = BaseGetSettlementReport(filteredFields);

            List<SettlementReportTable> SettlementReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                SettlementReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = GetValueOrDefaultDate(filteredFields.WorkingDay),
                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    AdjustmentDate = GetValueOrDefaultDate(ParentRow.vaultRecapAdjustmentDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    ReplenishmentType = ParentRow.ReplenishmentType.Description,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    BeginBalanceValue = ParentRow.BeginBalanceValue.GetValueOrDefault(0),
                    DispenseValue = ParentRow.DispenseValue.GetValueOrDefault(0),
                    EndingBalanceValue = ParentRow.EndingBalanceValue.GetValueOrDefault(0),
                    ResidualValue = ChiledRow.ResidualValue.GetValueOrDefault(0),
                    OverValue = ParentRow.OverValue,
                    ShortValue = ParentRow.ShortValue
                })
                .ToList();

            return SettlementReportRows;
        }

        public XMLSettlementReportRoot GetSettlementXMLReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = BaseGetSettlementReport(filteredFields, true);

            List<XMLSettlementReportTable> XMLSettlementReportList = new List<XMLSettlementReportTable>();

            foreach (var ReplenishmentRow in ReplenishmentRows)
            {
                ReplenishmentRow.ReplenishmentCassette = ReplenishmentRow.ReplenishmentCassette.OrderBy(x => x.CurrencyNote).ToList();

                XMLSettlementReportTable XMLSettlementReportItem = new XMLSettlementReportTable()
                {
                    CashVendorName = ReplenishmentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BankID = ReplenishmentRow.ATM.Branch.BankID,
                    ATMID = ReplenishmentRow.ATMID,
                    ControlNumber = ReplenishmentRow.ControlID,
                    ControlNumberRevision = ReplenishmentRow.ATMinSchedule? "1" : "N21",
                    CashVendorBranch = ReplenishmentRow.ReplenishmentControl.BranchID,
                    VaultRecapID = GetValueOrEmptyString(ReplenishmentRow.VaultRecapSummaryNo.ToString()),
                    VaultRecapDate = GetValueOrDefaultDate(ReplenishmentRow.vaultRecapDate),
                    SettlementDate = GetValueOrDefaultDate(ReplenishmentRow.SettlementDate),
                    ReplenishmentType = ReplenishmentRow.ReplenishmentType.XmlSymbol,
                    ActualCardCount = XmlZeroValue.ToString(),
                    TicketEnvelopeCount = XmlZeroValue.ToString(),
                    ActualEnvelopeCount = XmlZeroValue.ToString(),
                    Comments = GetValueOrEmptyString(ReplenishmentRow.Comments),
                    AdjustmentOffset = "",
                    AdjustmentComment = "",
                    AdjustmentReplenishmentMedia = "",
                    AdjustmentResidualMedia = "",
                    ReplenishmentMedia = new ReplenishmentMedia() { MEDIA = new List<Media>() },
                    ResidualMedia = new ResidualMedia() { MEDIA = new List<Media>() }
                };

                XMLSettlementReportItem.Balances = new Balances()
                {
                    TicketBalance = new TicketBalance()
                    {
                        TicketBeginBalance = new TicketBeginBalance() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(ReplenishmentRow.BeginBalanceValue,true) },
                        TicketDispenseAmt = new TicketDispenseAmt() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(ReplenishmentRow.DispenseValue, true) },
                        TicketEndBalance = new TicketEndBalance() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(ReplenishmentRow.EndingBalanceValue, true) },
                        OverAmount = new OverAmount() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(ReplenishmentRow.OverValue, true) },
                        ShortAmount = new ShortAmount() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(ReplenishmentRow.ShortValue, true) },
                        TicketDepositAmount = new TicketDepositAmount() { CUR = XMLMediaTypeSymbol, Text = GetFormatedValueNumber(XmlZeroValue,true) }
                    }
                };

                foreach (var ReplenishmentCassetteItem in ReplenishmentRow.ReplenishmentCassette)
                {
                    Media media = new Media()
                    {
                        TYPE = MediaTypeSymbol + ReplenishmentCassetteItem.CurrencyNote,
                        Text = GetFormatedValueNumber(ReplenishmentCassetteItem.ReplenishedValue, true)
                    };

                    XMLSettlementReportItem.ReplenishmentMedia.MEDIA.Add(media);
                    media = new Media()
                    {
                        TYPE = MediaTypeSymbol + ReplenishmentCassetteItem.CurrencyNote,
                        Text = GetFormatedValueNumber(ReplenishmentCassetteItem.ResidualValue, true)
                    };

                    XMLSettlementReportItem.ResidualMedia.MEDIA.Add(media);
                }

                XMLSettlementReportList.Add(XMLSettlementReportItem);

            }

            XMLSettlementReportRoot reportRoot = new XMLSettlementReportRoot() { SR = XMLSettlementReportList };
            return reportRoot;
        }

        public ICollection<OutOfBalanceReportTable> GetOutOfBalanceReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<OutOfBalanceReportTable> OutOfBalanceReportRow = ReplenishmentRows
                .Select(SelectRow => new OutOfBalanceReportTable
                {
                    BankID = SelectRow.ATM.Branch.BankID,
                    BankName = SelectRow.ATM.Branch.Bank.BankName,
                    CITName = SelectRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = SelectRow.ReplenishmentControl.BranchID,
                    BranchCity = SelectRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    CUR = "US",
                    ReplenishmentDate = GetValueOrDefaultDate(SelectRow.WorkingDay.GetValueOrDefault()),
                    ATMID = SelectRow.ATMID,
                    ControlID = SelectRow.ControlID,
                    ReplenishmentType = SelectRow.ReplenishmentType.Description,
                    EndingBalanceValue = SelectRow.EndingBalanceValue.GetValueOrDefault(0),
                    ResidualValue = SelectRow.ReplenishmentCassette.Sum(SumRow => SumRow.ResidualValue.GetValueOrDefault(0))

                })
                .Where(x => x.Difference != 0)
                .ToList();

            return OutOfBalanceReportRow;
        }

        public ICollection<EarlyLateSettlementReportTable> GetEarlyLateSettlementReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<EarlyLateSettlementReportTable> EarlyLateSettlementReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.DifferentDays != 0)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                EarlyLateSettlementReportTable
                {

                    BankID = ParentRow.ReplenishmentControl.Branch.BankID,
                    BankName = ParentRow.ReplenishmentControl.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    ScheduledDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ActualDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    DifferentDays = GetDifferentDaysString(ParentRow.DifferentDays)
                })
                .ToList();

            return EarlyLateSettlementReportRows;
        }

        public ICollection<MissingSettlementReportTable> GetMissingSettlementReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<MissingSettlementReportTable> MissingSettlementReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.vaultRecapDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new MissingSettlementReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    RequestedValue = ChiledRow.RequestedValue.GetValueOrDefault(0),
                    Dayslate = GetDifferentDaysString(ParentRow.DaysLate)
                })
                .ToList();

            return MissingSettlementReportRows;
        }

        public ICollection<ReplenishmentScheduledReportTable> GetReplenishmentScheduledReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<ReplenishmentScheduledReportTable> ReplenishmentScheduledReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new ReplenishmentScheduledReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    RequestedValue = ChiledRow.RequestedValue.GetValueOrDefault(0)
                })
                .ToList();

            return ReplenishmentScheduledReportRows;
        }

        public ICollection<UnmatchedSettlementReportTable> GetUnmatchedSettlementReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<UnmatchedSettlementReportTable> UnmatchedSettlementReportRows = ReplenishmentRows
                //.Where(WhereRow => WhereRow.SettlementDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new UnmatchedSettlementReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    VRDate = GetValueOrDefaultDate(ParentRow.vaultRecapDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    BeginBalanceValue = ParentRow.BeginBalanceValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.CurrencyNote, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.CurrencyNote)),
                    DispenseValue = ParentRow.DispenseValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.CurrencyNote, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.CurrencyNote)),
                    EndingBalanceValue = ParentRow.EndingBalanceValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.CurrencyNote, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.CurrencyNote)),
                    ResidualValue = ChiledRow.ResidualValue.GetValueOrDefault(0),
                    OverValue = ParentRow.OverValue,
                    ShortValue = ParentRow.ShortValue
                })
                .ToList();

            return UnmatchedSettlementReportRows;
        }

        public ICollection<VarianceByAmountReportTable> GetVarianceByAmountReport(FilteredFields filteredFields)
        {
            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<VarianceByAmountReportTable> VarianceByAmountReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.SettlementDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new VarianceByAmountReportTable
                {
                    BankID = ParentRow.ATM.Branch.BankID,
                    BankName = ParentRow.ATM.Branch.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    ScheduledDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    ScheduledValue = ChiledRow.RequestedValue.GetValueOrDefault(0),
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    Difference = ChiledRow.ReplenishedDifference
                })
                .Where(x => x.ScheduledValue != x.ReplenishmentValue)
                .ToList();

            return VarianceByAmountReportRows;
        }

        private string GetDifferentDaysString(int DifferentDays)
        {
            string DifferentDaysString = "-";

            if (DifferentDays == 0) DifferentDaysString = "On Time";
            if (DifferentDays == -1) DifferentDaysString = "a Day Late";
            if (DifferentDays == 1) DifferentDaysString = "a Day Earlier";

            if (DifferentDays < -1) DifferentDaysString = Math.Abs(DifferentDays) + " Days Late";
            if (DifferentDays > 1) DifferentDaysString = DifferentDays + " Days Earlier";

            return DifferentDaysString;
        }
    }
}
