using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Reports.Context
{
    class VaultRecapReports : ReportBase
    {
        private void CheckfilteredFieldsForVaultRecap(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            if (filteredFields.WorkingDay == default) CheckfilteredFieldsDateRange(filteredFields);
        }

        private List<VaultRecapSummary> getfilteredVaultRecapSummaryTable(List<VaultRecapSummary> vaultRecapSummary, FilteredFields filteredFields)
        {
            vaultRecapSummary = vaultRecapSummary
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .Where(x => x.BankID == filteredFields.BankID)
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
            CheckfilteredFieldsForVaultRecap(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummaryValues))
                .Include(nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList();

            vaultRecapSummary = getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields);

            List<VaultRecapReportTable> VaultRecapReportRows = vaultRecapSummary
                .SelectMany(ParentRow => ParentRow.vaultRecapSummaryValues, (ParentRow, ChiledRow) => new VaultRecapReportTable
                {
                    BankID = ParentRow.BankID,
                    BankName = ParentRow.Bank.BankName,
                    CITName = ParentRow.branch.CIT.CITName,
                    BranchID = ParentRow.BranchID,
                    BranchCity = ParentRow.branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.VaultRecapSummaryDate),

                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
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
            CheckfilteredFieldsForVaultRecap(filteredFields);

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
            CheckfilteredFieldsForVaultRecap(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummary.vaultRecapSummaryValues))
                .Include(nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList();

            return getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields).ToList();


        }

        public XMLVaultRecapReportRoot GetVaultRecapXMLReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummaryValues))
                .Include(nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .Where(x => x.BankID == filteredFields.BankID);

            if (filteredFields.FromDate != default)
                vaultRecapSummary = vaultRecapSummary.Where(x => x.SavedDate.GetValueOrDefault().Date >= filteredFields.FromDate).ToList();

            if (filteredFields.ToDate != default)
                vaultRecapSummary = vaultRecapSummary.Where(x => x.SavedDate.GetValueOrDefault().Date <= filteredFields.ToDate).ToList();

            List<XMLVaultRecapReportTable> XMLVaultRecapReportList = vaultRecapSummary
                .SelectMany(ParentRow => ParentRow.vaultRecapSummaryValues, (ParentRow, ChiledRow) => new XMLVaultRecapReportTable
                {
                    CashVendorName = ParentRow.branch.CIT.CITName,
                    BankID = ParentRow.BankID,
                    CashVendorBranch = ParentRow.branch.BranchName,
                    VaultRecapID = "",
                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.VaultRecapSummaryDate),
                    AdjNotification = "",
                    MediaType = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    BeginningCash = ChiledRow.BeginningBulkCashPositionValue.ToString(),
                    AdjustmentPlus = ChiledRow.AdjustmentPlusValue.ToString(),
                    AdjustmentMinus = ChiledRow.AdjustmentMinusValue.ToString(),
                    OutToATM = ChiledRow.OutboundBulkMinusValue.ToString(),
                    InFromATM = ChiledRow.InboundBulkPlusValue.ToString(),
                    EndingCash = ChiledRow.ExpectedPhysicalCountValue.ToString(),
                    EmergencyCash = ChiledRow.EmergencyCashMinusValue.ToString(),
                    Comments = ParentRow.Comments,
                    CashDeposit = ChiledRow.CashDepositPlusValue.ToString(),
                    InboundTransfers = new InboundTransfers()
                    {
                        Transfer = new Transfer()
                        {
                            Category = "2",
                            Location = ParentRow.Comments,
                            Text = ChiledRow.InboundResidualPlusValue.ToString()
                        }
                    },
                    OutboundTransfers = new OutboundTransfers()
                    {
                        Transfer = new Transfer()
                        {
                            Category = "4",
                            Location = ParentRow.Comments,
                            Text = ChiledRow.OutboundReplenishmentMinusValue.ToString()
                        }
                    }
                })
                .ToList();


            XMLVaultRecapReportRoot reportRoot = new XMLVaultRecapReportRoot() { VR = XMLVaultRecapReportList };
            return reportRoot;

        }

    }
}
