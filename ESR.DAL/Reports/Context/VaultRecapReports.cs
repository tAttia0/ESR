using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Reports.Context
{
    class VaultRecapReports : ReportBase
    {
        private List<VaultRecapSummary> getfilteredVaultRecapSummaryTable(List<VaultRecapSummary> vaultRecapSummary, FilteredFields filteredFields)
        {
            vaultRecapSummary = vaultRecapSummary
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .ToList();

            if (filteredFields.WorkingDay == default)
            {
                if (filteredFields.FromDate != default)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate.Date.Date >= filteredFields.FromDate).ToList();

                if (filteredFields.ToDate != default)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate.Date.Date <= filteredFields.ToDate).ToList();
            }
            else
                vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate.ToString("yyyyMMdd") == filteredFields.WorkingDay.ToString("yyyyMMdd")).ToList();

            return vaultRecapSummary;
        }

        public ICollection<VaultRecapReportTable> GetVaultRecapReport(FilteredFields filteredFields)
        {            
            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummaryValues))
                .Include(nameof(Branch) + "." + nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList();

            vaultRecapSummary = getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields);

            List<VaultRecapReportTable> VaultRecapReportRows = vaultRecapSummary
                .SelectMany(ParentRow => ParentRow.vaultRecapSummaryValues, (ParentRow, ChiledRow) => new VaultRecapReportTable
                {
                    BankID = ParentRow.branch.BankID,
                    BankName = ParentRow.branch.Bank.BankName,
                    CITName = ParentRow.branch.CIT.CITName,
                    BranchID = ParentRow.BranchID,
                    BranchCity = ParentRow.branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.VaultRecapSummaryDate),

                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    BeginBalanceValue = ChiledRow.BeginningBulkCashPositionValue,
                    CashIn = ChiledRow.InboundBulkPlusValue,
                    CashOut = ChiledRow.OutboundBulkMinusValue,
                    CashDepositIn = ChiledRow.CashDepositPlusValue,
                    AdjustmentValuePlus = ChiledRow.AdjustmentPlusValue,
                    AdjustmentValueMinus = ChiledRow.AdjustmentMinusValue,
                    ResidualValue = ChiledRow.InboundResidualPlusValue,
                    ReplenishmentValue = ChiledRow.OutboundReplenishmentMinusValue,
                    EndingBalanceValue = ChiledRow.ExpectedPhysicalCountValue,
                    EmergencyCashValue = ChiledRow.EmergencyCashMinusValue,
                    StageCashValue = ChiledRow.StageCashMinusValue,
                    CashAvailableValue = ChiledRow.ExpectedPhysicalCountValue - ChiledRow.EmergencyCashMinusValue - ChiledRow.StageCashMinusValue
                })
                .ToList();

            return VaultRecapReportRows;
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummary.vaultRecapSummaryValues))
                .ToList();

            vaultRecapSummary = getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields);

            return vaultRecapSummary
                .SelectMany(x => x.vaultRecapSummaryValues)
                .GroupBy(x => true)
                .Select(SelectRow => new VaultRecapSummaryValues
                {
                    //VaultRecapSummaryNo = SelectRow.Key,
                    BeginningBulkCashPositionValue = SelectRow.Sum(x => x.BeginningBulkCashPositionValue),
                    InboundBulkPlusValue = SelectRow.Sum(x => x.InboundBulkPlusValue),
                    InboundResidualPlusValue = SelectRow.Sum(x => x.InboundResidualPlusValue),
                    CashDepositPlusValue = SelectRow.Sum(x => x.CashDepositPlusValue),
                    AdjustmentPlusValue = SelectRow.Sum(x => x.AdjustmentPlusValue),
                    AdjustmentMinusValue = SelectRow.Sum(x => x.AdjustmentMinusValue),
                    OutboundReplenishmentMinusValue = SelectRow.Sum(x => x.OutboundReplenishmentMinusValue),
                    OutboundBulkMinusValue = SelectRow.Sum(x => x.OutboundBulkMinusValue),
                    EmergencyCashMinusValue = SelectRow.Sum(x => x.EmergencyCashMinusValue),
                    StageCashMinusValue = SelectRow.Sum(x => x.StageCashMinusValue),
                    ExpectedPhysicalCountValue = SelectRow.Sum(x => x.ExpectedPhysicalCountValue)
                })
                .FirstOrDefault();
        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummary.vaultRecapSummaryValues))
                .Include(nameof(VaultRecapSummary.branch) + "." + nameof(VaultRecapSummary.branch.CIT))
                .ToList();

            return getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields).ToList();
        }

        public XMLVaultRecapReportRoot GetVaultRecapXMLReport(FilteredFields filteredFields)
        {
            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummaryValues))
                .Include(nameof(Branch) + "." + nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID));

            if (filteredFields.FromDate != default)
                vaultRecapSummary = vaultRecapSummary.Where(x => x.SavedDate.GetValueOrDefault().Date >= filteredFields.FromDate).ToList();

            if (filteredFields.ToDate != default)
                vaultRecapSummary = vaultRecapSummary.Where(x => x.SavedDate.GetValueOrDefault().Date <= filteredFields.ToDate).ToList();

            foreach (var vaultRecapSummaryItem in vaultRecapSummary)
            {
                vaultRecapSummaryItem.vaultRecapSummaryValues = vaultRecapSummaryItem.vaultRecapSummaryValues.OrderBy(x => x.CurrencyNote).ToList();
            }

            List<XMLVaultRecapReportTable> XMLVaultRecapReportList = vaultRecapSummary
                .SelectMany(ParentRow => ParentRow.vaultRecapSummaryValues, (ParentRow, ChiledRow) => new XMLVaultRecapReportTable
                {
                    CashVendorName = ParentRow.branch.CIT.CITName,
                    BankID = ParentRow.branch.BankID,
                    CashVendorBranch = ParentRow.branch.BranchName,
                    VaultRecapID = ParentRow.VaultRecapSummaryNo.ToString(),
                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.VaultRecapSummaryDate),
                    AdjNotification = "",
                    MediaType = MediaTypeSymbol + ChiledRow.CurrencyNote,
                    BeginningCash = GetFormatedValueNumber(ChiledRow.BeginningBulkCashPositionValue, false),
                    AdjustmentPlus = GetFormatedValueNumber(ChiledRow.AdjustmentPlusValue, false),
                    AdjustmentMinus = GetFormatedValueNumber(ChiledRow.AdjustmentMinusValue, false),
                    //
                    OutToATM = GetFormatedValueNumber(ChiledRow.OutboundReplenishmentMinusValue, false),
                    InFromATM = GetFormatedValueNumber(ChiledRow.InboundResidualPlusValue, false),
                    //
                    EndingCash = GetFormatedValueNumber(ChiledRow.ExpectedPhysicalCountValue, false),
                    EmergencyCash = GetFormatedValueNumber(ChiledRow.EmergencyCashMinusValue, false),
                    Comments = "",
                    CashDeposit = GetFormatedValueNumber(ChiledRow.CashDepositPlusValue, false),
                    InboundTransfers = new InboundTransfers()
                    {
                        Transfer = getTransfer(ParentRow.InboundBulkTransferCategoryNo, ParentRow.InboundBulkSourceDestination, ChiledRow.InboundBulkPlusValue)
                    },
                    OutboundTransfers = new OutboundTransfers()
                    {
                        Transfer = getTransfer(ParentRow.OutboundBulkTransferCategoryNo, ParentRow.OutboundBulkSourceDestination, ChiledRow.OutboundBulkMinusValue)
                    }
                })
                .ToList();


            XMLVaultRecapReportRoot reportRoot = new XMLVaultRecapReportRoot() { VR = XMLVaultRecapReportList };
            return reportRoot;

        }

        private Transfer getTransfer(byte? TransferCategoryNo, string SourceDestination, decimal BulkPlusValue)
        {
            if (BulkPlusValue == 0) return null;
            var Transfer = new Transfer()
            {
                Category = TransferCategoryNo.ToString(),
                Location = GetValueOrEmptyString(SourceDestination),
                Text = GetFormatedValueNumber(BulkPlusValue, false),
            };

            return Transfer;
        }
    }
}
