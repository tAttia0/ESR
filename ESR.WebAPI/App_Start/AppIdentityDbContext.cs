using ESR.BOL.AccountModels;
using ESR.DWH;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using System.Collections.Generic;
using System.Data.Entity;
using System.Web;

namespace ESR.WebApi
{

    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<ScreenCategory> ScreenCategorys { get; set; }
        public DbSet<Screen> Screens { get; set; }
        public DbSet<UserScreen> UserScreens { get; set; }
        public DbSet<UserBranch> UserBranches { get; set; }

        public AppIdentityDbContext()
            : base("IdentityConnection", throwIfV1Schema: false)
        {
            Configuration.ProxyCreationEnabled = false;
            //Database.SetInitializer(new ContextInitializer());
        }

        public static AppIdentityDbContext Create()
        {
            return new AppIdentityDbContext();
        }
    }
    //system.data.sqlite does not support create database
    //public class ContextInitializer : CreateDatabaseIfNotExists<AppIdentityDbContext>
    //{
    //    protected override void Seed(AppIdentityDbContext context)
    //    {
    //        context.Set<ScreenCategory>().AddRange(InitialData.ScreenCategoryData());

    //        var screenList = InitialData.ScreenData();
    //        context.Set<Screen>().AddRange(screenList);
    //        context.SaveChanges();

    //        ApplicationUser AdminUser = new ApplicationUser() { UserName = "Admin", AppAdmin = true, Disabled = false };

    //        AdminUser.UserScreens = new List<UserScreen>();
            
    //        foreach (var item in screenList)
    //        {
    //            AdminUser.UserScreens.Add(new UserScreen {
    //                Id = AdminUser.Id,
    //                ScreenName = item.ScreenName,
    //                CanViewList = true,
    //                CanAdd = true,
    //                CanUpdate = true,
    //                CanDelete = true
    //            });
    //        }

    //        AdminUser.UserBranchs = new List<UserBranch>();
    //        var ATMList = InitialData.BranchData();

    //        foreach (var item in ATMList)
    //        {
    //            AdminUser.UserBranchs.Add(new UserBranch
    //            {
    //                Id = AdminUser.Id,
    //                BranchID = item.BranchID
    //            });
    //        }

    //        var UserManager = HttpContext.Current.GetOwinContext().GetUserManager<ApplicationUserManager>();
    //        //var UserValidator = new UserValidator<ApplicationUser>(UserManager)
    //        //{
    //        //    RequireUniqueEmail = false
    //        //};
    //        //UserManager.UserValidator = UserValidator;

    //        //TODO: change password from "Admin" to "Administrator12."
    //        UserManager.Create(AdminUser, "Admin");

    //        //UserValidator.RequireUniqueEmail = true;
    //        //UserManager.UserValidator = UserValidator;
    //        //EF will call SaveChanges itself
    //    }
    //}

}