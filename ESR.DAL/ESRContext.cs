using ESR.BOL.Tables;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.EntityFramework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity.Validation;
using System.Linq;

namespace ESR.DAL
{
    public class MyDbConfiguration : DbConfiguration
    {
        public static bool isOracleDB => bool.Parse(ConfigurationManager.AppSettings["isOracleDB"]);

        public MyDbConfiguration()
        {
            if (isOracleDB)
            {
                SetDefaultConnectionFactory(new OracleConnectionFactory());
                SetProviderServices("Oracle.ManagedDataAccess.Client", EFOracleProviderServices.Instance);
                SetProviderFactory("Oracle.ManagedDataAccess.Client", new OracleClientFactory());
            }
        }
    }

    [DbConfigurationType(typeof(MyDbConfiguration))]
    public partial class ESRContext : DbContext
    {
        public static bool isOracleDB => bool.Parse(ConfigurationManager.AppSettings["isOracleDB"]);
        public static string ESRDatabase
        {
            get
            {
                string DatabaseServerName = ConfigurationManager.AppSettings["DatabaseServerName"];
                if (isOracleDB)
                    //to be used with live server or production
                    //return "DATA SOURCE=" + DatabaseServerName + ":1521/ESRT_NEW;PERSIST SECURITY INFO=True;USER ID=ESR;PASSWORD=ESRNCRDev$202106"; old server is not used
                    //return "DATA SOURCE=" + DatabaseServerName + ":1521/ESR;PERSIST SECURITY INFO=True;USER ID=ESR;PASSWORD=ESRNCRDev$202106";

                    //to be used with development
                    return "DATA SOURCE=localhost:1521/ORCLPDB;PERSIST SECURITY INFO=True;USER ID=ESR;PASSWORD=esr";
                else
                    return "data source=" + DatabaseServerName + ";initial catalog=ESR;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework";
            }
        }

        public ESRContext() : base(ESRDatabase)
        {
            //Database.SetInitializer(new MigrateDatabaseToLatestVersion<DBModel, ESR.DAL.Migrations.Configuration>());
            Configuration.ProxyCreationEnabled = false;
            //Database.SetInitializer<ESRContext>(new ContextInitializer());
            Database.SetInitializer<ESRContext>(null);
            //if (isOracleDB)
            //{
            //}
        }

        //tables
        public virtual DbSet<ATM> ATM_DAL { get; set; }

        public virtual DbSet<Bank> Bank_DAL { get; set; }
        public virtual DbSet<Branch> Branch_DAL { get; set; }
        public virtual DbSet<BulkCash> BulkCash_DAL { get; set; }
        public virtual DbSet<BulkCashMediaType> BulkCashMediaType_DAL { get; set; }
        public virtual DbSet<CIT> CIT_DAL { get; set; }
        public virtual DbSet<ReplenishmentControl> ReplenishmentControl_DAL { get; set; }
        public virtual DbSet<Replenishment> Replenishment_DAL { get; set; }
        public virtual DbSet<ReplenishmentCassette> ReplenishmentCassette_DAL { get; set; }
        public virtual DbSet<ReplenishmentType> ReplenishmentType_DAL { get; set; }

        public virtual DbSet<VaultRecapSummary> VaultRecapSummary_DAL { get; set; }
        public virtual DbSet<VaultRecapSummaryValues> VaultRecapSummaryValues_DAL { get; set; }

        public virtual DbSet<TransferCategory> TransferCategory_DAL { get; set; }

        public virtual DbSet<MediaTypeValue> MediaTypeValue_DAL { get; set; }

        public virtual DbSet<ATMDeposit> ATMDeposit_DAL { get; set; }        
        public virtual DbSet<ATMDepositMediaType> ATMDepositMediaType_DAL { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            if (isOracleDB)
            {
                modelBuilder.HasDefaultSchema("ESR");
                
                modelBuilder.Types().Configure(c => c.ToTable(c.ClrType.Name.ToUpper()));
                modelBuilder.Properties().Configure(c => c.HasColumnName(c.ClrPropertyInfo.Name.ToUpper()));
            }
        }

        //public class ContextInitializer: DropCreateDatabaseIfModelChanges<ESRContext>
        //{
        //    protected override void Seed(ESRContext context)
        //    {
        //        context.ATMBrand_DAL.AddRange(InitialData.ATMBrandData());                
        //        context.ATMType_DAL.AddRange(InitialData.ATMTypeData());
        //        context.Bank_DAL.AddRange(InitialData.BankData());
        //        context.ATM_DAL.AddRange(InitialData.ATMData());

        //        context.Branch_DAL.AddRange(InitialData.BranchData());
        //        context.CIT_DAL.AddRange(InitialData.CITData());
        //        context.CITTeam_DAL.AddRange(InitialData.CITTeamData());

        //        context.CountyState_DAL.AddRange(InitialData.CountyStateData());
        //        context.CountyCity_DAL.AddRange(InitialData.CountyCityData());

        //        context.MediaType_DAL.AddRange(InitialData.MediaTypeData());
        //        context.ReplenishmentType_DAL.AddRange(InitialData.ReplenishmentTypeData());
        //        context.TransferCategory_DAL.AddRange(InitialData.TransferCategoryData());

        //        //EF will call SaveChanges itself
        //    }
        //}

        public override int SaveChanges()
        {
            ChangeTracker.DetectChanges();
            //var addedEntries = ChangeTracker.Entries()
            //    .Where(WhereRow => WhereRow.State == EntityState.Added)
            //    .ToList();            

            var ReplenishmentRows = ChangeTracker.Entries()
                .Where(WhereRow => WhereRow.State == EntityState.Added || WhereRow.State == EntityState.Modified)
                .Where(WhereRow => WhereRow.Entity is Replenishment)
                .ToList();


            if (ReplenishmentRows != default)
            {
                var tempReplenishment = ChangeTracker.Entries<Replenishment>()
                    .Where(WhereRow => WhereRow.State == EntityState.Added || WhereRow.State == EntityState.Modified);
                foreach (var item in tempReplenishment)
                {
                    
                    if (item.State == EntityState.Added)
                    {
                        item.Entity.CreatedDate = DateTime.Now;
                        item.Entity.UpdatedDate = DateTime.Now;
                    }
                    else if (item.State == EntityState.Modified)
                        item.Entity.UpdatedDate = DateTime.Now;

                    //if (item.State == EntityState.Modified)
                    //{
                    //    item.Entity.CreatedDate = item.GetDatabaseValues().GetValue<DateTime?>(nameof(Replenishment.CreatedDate));
                    //    DateTime? ReplenishedDate = item.GetDatabaseValues().GetValue<DateTime?>(nameof(Replenishment.ReplenishedDate));
                    //    if (ReplenishedDate.HasValue)
                    //    {
                    //        item.Entity.ReplenishedDate = ReplenishedDate;
                    //        item.Entity.AdjustmentDate = DateTime.Now;
                    //    }
                    //}
                }
            }

            //var modifiedEntries = ChangeTracker.Entries()
            //    .Where(WhereRow => WhereRow.State == EntityState.Modified)
            //    .Select(SelectRow => SelectRow.Entity)
            //    .ToArray();

            //var deletedEntries = ChangeTracker.Entries()
            //    .Where(WhereRow => WhereRow.State == EntityState.Deleted)
            //    .Select(SelectRow => SelectRow.Entity)
            //    .ToArray();

            return base.SaveChanges();
        }


        protected override DbEntityValidationResult ValidateEntity(DbEntityEntry entityEntry, IDictionary<object, object> items)
        {
            var ValidationErrorlist = new List<DbValidationError>();

            if (entityEntry.Entity is Replenishment && entityEntry.State != EntityState.Added)
            {
                //DateTime? ReplenishedDate = entityEntry.GetDatabaseValues().GetValue<DateTime?>(nameof(Replenishment.ReplenishedDate));

                //if (ReplenishedDate.HasValue)
                //{
                //    bool canUpdate = true;
                //    if (entityEntry.State == EntityState.Deleted) canUpdate = false;

                //    if (entityEntry.State == EntityState.Modified)
                //    {
                //        if (entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.ControlID))
                //            != entityEntry.GetDatabaseValues().GetValue<string>(nameof(Replenishment.ControlID)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.ATMID))
                //            != entityEntry.GetDatabaseValues().GetValue<string>(nameof(Replenishment.ATMID)))
                //            canUpdate = false;

                //        //if (entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.CITID))
                //        //    != entityEntry.GetDatabaseValues().GetValue<string>(nameof(Replenishment.CITID)))
                //        //    canUpdate = false;

                //        //if (entityEntry.CurrentValues.GetValue<byte>(nameof(Replenishment.CITTeamNo))
                //        //    != entityEntry.GetDatabaseValues().GetValue<byte>(nameof(Replenishment.CITTeamNo)))
                //        //    canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<byte>(nameof(Replenishment.ReplenishmentTypeNo))
                //            != entityEntry.GetDatabaseValues().GetValue<byte>(nameof(Replenishment.ReplenishmentTypeNo)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<DateTime>(nameof(Replenishment.ScheduledDate))
                //            != entityEntry.GetDatabaseValues().GetValue<DateTime>(nameof(Replenishment.ScheduledDate)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<DateTime?>(nameof(Replenishment.SettlementDate))
                //            != entityEntry.GetDatabaseValues().GetValue<DateTime?>(nameof(Replenishment.SettlementDate)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<decimal?>(nameof(Replenishment.BeginBalanceValue))
                //            != entityEntry.GetDatabaseValues().GetValue<decimal?>(nameof(Replenishment.BeginBalanceValue)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<decimal?>(nameof(Replenishment.DispenseValue))
                //            != entityEntry.GetDatabaseValues().GetValue<decimal?>(nameof(Replenishment.DispenseValue)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.Comments))
                //            != entityEntry.GetDatabaseValues().GetValue<string>(nameof(Replenishment.Comments)))
                //            canUpdate = false;

                //        if (!canUpdate) ValidationErrorlist.Add(new DbValidationError(nameof(Replenishment.ReplenishmentNo), "Unable to update of delete any Replenishment Schedule row after the Replenishment"));

                //    }
                //}

                //string ATMID = entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.ATMID));
                //string ControlID = entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.ControlID));
                ////string CITID = entityEntry.CurrentValues.GetValue<string>(nameof(Replenishment.CITID));
                //ATM ATMRow = this.ATM_DAL.Find(ATMID);
                //ReplenishmentControl ReplenishmentControlRow = this.ReplenishmentControl_DAL.Find(ControlID);

                //if (ATMRow.BankID != ReplenishmentControlRow.BankID)
                //    ValidationErrorlist.Add(new DbValidationError(nameof(Replenishment.ATMID), "Bank of control ID should be the same as the Bank of the ATM of Replenishment row"));

                //if (ATMRow.BranchID != ReplenishmentControlRow.BranchID)
                //    ValidationErrorlist.Add(new DbValidationError(nameof(Replenishment.ATMID), "Branch of control ID should be the same as the Branch of the ATM of Replenishment row"));

                //if (CITID != ReplenishmentControlRow.Branch.CITID)
                //    ValidationErrorlist.Add(new DbValidationError(nameof(Replenishment.CITID), "CIT of control ID should be the same as the CIT of Replenishment row"));

            }


            if (entityEntry.Entity is ReplenishmentCassette)
            {
                
                //short ReplenishmentNo = entityEntry.CurrentValues.GetValue<short>(nameof(ReplenishmentCassette.ReplenishmentNo));
                //DateTime? ReplenishedDate = this.Replenishment_DAL.Find(ReplenishmentNo).ReplenishedDate;
                //if (ReplenishedDate.HasValue)
                //{
                //    bool canUpdate = true;
                //    if (entityEntry.State == EntityState.Added || entityEntry.State == EntityState.Deleted)
                //        canUpdate = false;

                //    if (entityEntry.State == EntityState.Modified)
                //    {
                //        if (entityEntry.CurrentValues.GetValue<byte>(nameof(ReplenishmentCassette.MediaTypeNo))
                //            != entityEntry.GetDatabaseValues().GetValue<byte>(nameof(ReplenishmentCassette.MediaTypeNo)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<decimal>(nameof(ReplenishmentCassette.RequestedValue))
                //            != entityEntry.GetDatabaseValues().GetValue<decimal>(nameof(ReplenishmentCassette.RequestedValue)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<decimal?>(nameof(ReplenishmentCassette.ReplenishedValue))
                //            != entityEntry.GetDatabaseValues().GetValue<decimal?>(nameof(ReplenishmentCassette.ReplenishedValue)))
                //            canUpdate = false;

                //        if (entityEntry.CurrentValues.GetValue<decimal?>(nameof(ReplenishmentCassette.ResidualValue))
                //            != entityEntry.GetDatabaseValues().GetValue<decimal?>(nameof(ReplenishmentCassette.ResidualValue)))
                //            canUpdate = false;


                //        if (!canUpdate) ValidationErrorlist.Add(new DbValidationError(nameof(ReplenishmentCassette.ReplenishmentNo), "Unable to update of delete any Replenishment Schedule row after the Replenishment"));
                //    }
                //}
            }

            if (ValidationErrorlist.Count() == 0)
                return base.ValidateEntity(entityEntry, items);
            else
                return new DbEntityValidationResult(entityEntry, ValidationErrorlist);
        }
    }
}
