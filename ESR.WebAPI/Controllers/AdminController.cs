using ESR.BOL.AccountModels;
using ESR.BOL.Tables;
using ESR.DAL;
using ESR.DAL.Tables;
using ESR.WebApi;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    class UserPrivileges
    {
        public virtual ICollection<ScreenCategory> UserScreenCategories { get; set; }
        public virtual ICollection<UserScreen> UserScreens { get; set; }

        public virtual ICollection<Bank> Banks { get; set; }
    }

    [Authorize]
    public class AdminController : BaseUserManagerController
    {
        AppIdentityDbContext identityDbContext = new AppIdentityDbContext();
        ESRContext ESRdb = new ESRContext();
        public ApplicationUser CurrentUser
        {
            get
            {
                return UserManager.Users
                    .Where(x => x.UserName == this.Username)
                    .FirstOrDefault();
            }
        }

        [ResponseType(typeof(IEnumerable<ApplicationUser>))]
        public IHttpActionResult Get()
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            if (!CurrentUser.AppAdmin) return Unauthorized();
            try
            {
                var rows = UserManager
                    .Users
                    .Include(x => x.UserBranchs)
                    .ToList()
                    .OrderBy(x => x.UserName);
                if (rows == null || !rows.Any()) return NotFound(); else return Ok(rows);
            }
            catch (Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [ResponseType(typeof(ApplicationUser))]
        public IHttpActionResult Get(string ID)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            if (!CurrentUser.AppAdmin) return Unauthorized();

            try
            {
                ApplicationUser row = UserManager.Users
                    .Include(x => x.UserScreens)
                    .Include(x => x.UserBranchs)
                    .FirstOrDefault(x => x.Id == ID);

                if (row == null) return NotFound(); else return Ok(row);
            }
            catch (Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

        [ResponseType(typeof(ApplicationUser))]
        public IHttpActionResult Post(ApplicationUser row)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            if (!CurrentUser.AppAdmin) return Unauthorized();

            try
            {
                if (ModelState.IsValid)
                {
                    UserManager.Create(row);
                    //return CreatedAtRoute("DefaultApi", new { id = row.Username }, row);
                    if (row.AppAdmin)
                        UserManager.AddToRole(row.Id, "Admin");
                    else
                        UserManager.RemoveFromRole(row.Id, "Admin");

                    return Ok(row);
                }
                else
                {
                    return BadRequest(G_Functions.GetModelStateError(ModelState));
                }
            }
            catch (Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [ResponseType(typeof(ApplicationUser))]
        public IHttpActionResult Put(ApplicationUser row)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            if (!CurrentUser.AppAdmin) return Unauthorized();

            if (!row.UserBranchs.Any()) return BadRequest("Please select at leat one branch.");

            if (!row.UserScreens.Any()) return BadRequest("Please select at leat one Menu.");

            var tempUserScreens = false;
            foreach (var item in row.UserScreens)
            {
                if(item.CanAdd || item.CanDelete || item.CanUpdate || item.CanViewList)
                {
                    tempUserScreens = true;
                    break;
                }
            }

            if (!tempUserScreens) return BadRequest("Please select at leat one Menu.");

            DbContextTransaction Transaction = identityDbContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            
            try
            {
                if (ModelState.IsValid)
                {
                    var tempUser = UserManager.FindById(row.Id);
                    tempUser.AppAdmin = row.AppAdmin;
                    tempUser.Disabled = row.Disabled;
                    //tempUser.Roles.Clear();
                    //var adminRole = UserManager.GetRoles(row.Id).Where(x => x == "Admin").FirstOrDefault();
                    //if (row.AppAdmin)
                    //{
                    //    if (adminRole == null) UserManager.AddToRole(row.Id, "Admin");
                    //}
                    //else
                    //    if (adminRole != null) UserManager.RemoveFromRole(row.Id, "Admin");


                    var result = UserManager.Update(tempUser);
                    if (!result.Succeeded)
                    {
                        Transaction.Rollback();
                        return BadRequest();
                    }
                    UpdateUserScreens(row.UserScreens);
                    UpdateUserBranches(row.UserBranchs);
                    Transaction.Commit();
                    return Ok(row);
                }
                else
                {                    
                    return BadRequest(G_Functions.GetModelStateError(ModelState));
                }
            }
            catch (Exception e)
            {
                Transaction.Rollback();

                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

        [NonAction]
        private void UpdateUserBranches(IEnumerable<UserBranch> userBranches)
        {
            try
            {
                var userID = userBranches.FirstOrDefault().Id;
                var itemsToDelete = identityDbContext.UserBranches.Where(x => x.Id == userID).ToList();
                identityDbContext.Set<UserBranch>().RemoveRange(itemsToDelete);
                //identityDbContext.SaveChanges();

                identityDbContext.Set<UserBranch>().AddRange(userBranches);
                identityDbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [ResponseType(typeof(ApplicationUser))]
        public IHttpActionResult Delete(string ID)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            if (!CurrentUser.AppAdmin) return Unauthorized();

            try
            {
                ApplicationUser row = UserManager.FindById(ID);
                if (row != null)
                {
                    UserManager.Delete(row);
                    return Ok(row);
                }
                else
                {
                    return NotFound();
                }

            }
            catch (Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.UserAdmin + "/GetScreenCategory")]
        [ResponseType(typeof(IEnumerable<ScreenCategory>))]
        public IHttpActionResult GetScreenCategory()
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            try
            {
                IEnumerable<ScreenCategory> rows = identityDbContext
                    .Set<ScreenCategory>()
                    .Include(x => x.Screens)
                    .ToList();

                foreach (var item in rows)
                    item.Screens = item.Screens.OrderBy(x => x.OrderNumber).ToList();

                if (rows == null || !rows.Any()) return NotFound(); else return Ok(rows);
            }
            catch (Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.UserAdmin + "/GetUserPrivileges")]
        [ResponseType(typeof(IEnumerable<UserScreen>))]
        public IHttpActionResult GetUserPrivileges()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                var userId = this.User.Identity.GetUserId();
                var rows = identityDbContext
                    .Set<UserScreen>()
                    .Include(x => x.Screens)
                    .Include(x => x.Screens.ScreenCategory)
                    .Where(x => x.Id == userId)
                    .ToList();

                var UserScreenCategory = rows
                    .Where(x => x.CanAdd || x.CanUpdate || x.CanDelete || x.CanViewList)
                    .Select(x => x.Screens.ScreenCategory)
                    .Distinct()
                    .ToList();

                var userBranch = UserManager.Users
                    .Include(x => x.UserBranchs)
                    .Where(x => x.UserName == Username)
                    .SelectMany(x => x.UserBranchs)
                    .Select(x => x.BranchID)
                    .ToList();

                var banks = new Bank_DAL(userBranch,IsAdminUser).GetAll().ToList();

                UserPrivileges userPrivileges = new UserPrivileges
                {
                    UserScreenCategories = UserScreenCategory,
                    UserScreens = rows,
                    Banks = banks
                };

                if (rows == null || !rows.Any()) return NotFound(); 
                if (UserScreenCategory == null || !UserScreenCategory.Any()) return NotFound();
                if (userPrivileges == null) return NotFound();
                return Ok(userPrivileges);

            }
            catch (Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        //[Route(ControllerName.UserAdmin + "/GetUserScreenCategory")]
        //[ResponseType(typeof(IEnumerable<UserScreenCategory>))]
        //public IHttpActionResult GetUserScreenCategory()
        //{
        //    try
        //    {
        //        var userId = this.User.Identity.GetUserId();
        //        var rows = identityDbContext
        //            .Set<UserScreen>()
        //            .Include(x => x.Screens)
        //            .Include(x => x.Screens.ScreenCategory)
        //            .Where(x => x.Id == userId)
        //            .OrderBy(x => x.Screens.OrderNumber)
        //            .ToList();

        //        IEnumerable<UserScreenCategory> returnedRows = rows
        //            .GroupBy(x => x.Screens.ScreenCategory.Description)
        //            .Select(x => new UserScreenCategory { Description = x.Key, UserScreens = x.ToList() })
        //            .ToList();

        //        if (rows == null || !rows.Any()) return NotFound(); else return Ok(returnedRows);
        //    }
        //    catch (Exception e)
        //    {
        //        return this.InternalServerError(G_Functions.GetExceptionError(e));
        //    }
        //}

        public void UpdateUserScreens(IEnumerable<UserScreen> UserScreens)
        {
            try
            {

                foreach (var item in UserScreens)
                {
                    var userScreen = identityDbContext.Set<UserScreen>().Find(item.Id, item.ScreenName);
                    if (userScreen is null)
                        identityDbContext.Entry(item).State = EntityState.Added;
                    else
                    {
                        identityDbContext.Entry(userScreen).State = EntityState.Detached;
                        identityDbContext.Entry(item).State = EntityState.Modified;
                    }
                }

                string UserID = "";
                if(UserScreens.Any()) UserID = UserScreens.FirstOrDefault().Id;

                var userScreens = identityDbContext.Set<UserScreen>().Where(whereRow => whereRow.Id == UserID);
                foreach (var item in userScreens)
                {
                    var dbUserScreen = UserScreens.FirstOrDefault(FirstWhere => FirstWhere.ScreenName == item.ScreenName);
                    if (dbUserScreen is null)
                        identityDbContext.Entry(item).State = EntityState.Modified;

                }
                identityDbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        //[Route(ControllerName.UserAdmin + "/GetBranch")]
        //[ResponseType(typeof(IEnumerable<CIT>))]
        //public IHttpActionResult GetBranch()
        //{
        //    try
        //    {
        //        if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

        //        var rows = ESRdb
        //            .Set <CIT>()
        //            .Include(x => x.Branch)
        //            .ToList();

        //        if (rows == null || !rows.Any()) return NotFound(); else return Ok(rows);
        //    }
        //    catch (Exception e)
        //    {
        //        return this.InternalServerError(G_Functions.GetExceptionError(e));
        //    }
        //}
    }
}
