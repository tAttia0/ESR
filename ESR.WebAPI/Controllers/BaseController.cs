using ESR.BOL.AccountModels;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    public class BaseController<TEntity, TKeyType> : BaseUserManagerController where TEntity : class
    {
        public string CurrentUserScreenName { get; set; }
        public virtual dynamic TableDAL { get; set; }
        public UserScreen CurrentUserScreen
        {
            get
            {
                return UserManager.Users
                    .Include(x => x.UserScreens)
                    .Where(x => x.UserName == Username)
                    .SelectMany(x => x.UserScreens)
                    .Where(x => x.ScreenName == CurrentUserScreenName)
                    .FirstOrDefault();
            }
        }
        public bool IsAdminUser => UserManager.FindByNameAsync(Username).Result.AppAdmin;

        public List<string> CurrentUserBranchs
        {
            get
            {
                return UserManager.Users
                    .Include(x => x.UserBranchs)
                    .Where(x => x.UserName == Username)
                    .SelectMany(x => x.UserBranchs)
                    .Select(x => x.BranchID)
                    .ToList();
            }
        }

        public BaseController()
        {

        }

        public IHttpActionResult GetAll()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                IEnumerable<TEntity> rows = TableDAL.GetAll();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        public IHttpActionResult GetByID(TKeyType ID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                var tempCurrentUserScreen = CurrentUserScreen;
                if (tempCurrentUserScreen == null) return Unauthorized();
                if (!tempCurrentUserScreen.CanViewList || !tempCurrentUserScreen.CanAdd || !tempCurrentUserScreen.CanUpdate || !tempCurrentUserScreen.CanDelete)
                    return Unauthorized();

                TEntity row = TableDAL.GetByID(ID);
                if (row == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(row);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        public IHttpActionResult Post(TEntity row)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (CurrentUserScreenName == "ATM Daily Activity" || CurrentUserScreenName == "Vault Recap Summary")
                {
                    if (!CurrentUserCanViewList()) return Unauthorized();
                }
                else
                {
                    var tempCurrentUserScreen = CurrentUserScreen;
                    if (tempCurrentUserScreen == null || !tempCurrentUserScreen.CanAdd) return Unauthorized();
                }

                if (ModelState.IsValid)
                {
                    TableDAL.Insert(row);
                    return Ok(row);
                }
                else
                {
                    return BadRequest(G_Functions.GetModelStateError(ModelState));
                }
            }
            catch (System.Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else

                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        public IHttpActionResult Put(TEntity row)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (CurrentUserScreenName == "ATM Daily Activity" || CurrentUserScreenName == "Vault Recap Summary")
                {
                    if (!CurrentUserCanViewList()) return Unauthorized();
                }
                else
                {
                    var tempCurrentUserScreen = CurrentUserScreen;
                    if (tempCurrentUserScreen == null || !tempCurrentUserScreen.CanUpdate) return Unauthorized();
                }

                if (ModelState.IsValid)
                {
                    TableDAL.Update(row);
                    return Ok(row);
                }
                else
                {
                    return BadRequest(G_Functions.GetModelStateError(ModelState));
                }
            }
            catch (System.Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

        public IHttpActionResult Delete(TKeyType ID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (CurrentUserScreenName == "ATM Daily Activity" || CurrentUserScreenName == "Vault Recap Summary")
                {
                    if (!CurrentUserCanViewList()) return Unauthorized();
                }
                else
                {
                    var tempCurrentUserScreen = CurrentUserScreen;

                    if (tempCurrentUserScreen == null || !tempCurrentUserScreen.CanDelete) return Unauthorized();
                }

                TEntity row = TableDAL.GetByID(ID);
                if (row == null)
                {
                    return StatusCode(System.Net.HttpStatusCode.NoContent);
                }
                else
                {
                    TableDAL.Delete(ID);
                    return Ok(row);
                }
            }
            catch (System.Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [NonAction]
        public bool CurrentUserCanViewList()
        {
            var tempCurrentUserScreen = CurrentUserScreen;
            if (tempCurrentUserScreen == null || !tempCurrentUserScreen.CanViewList)
                return false;

            return true;
        }

        [NonAction]
        public bool CurrentUserCanUploadFile()
        {
            var tempCurrentUserScreen = CurrentUserScreen;
            if (tempCurrentUserScreen == null) return false;
            if (!tempCurrentUserScreen.CanAdd && !tempCurrentUserScreen.CanUpdate && !tempCurrentUserScreen.CanDelete)
                return false;

            return true;
        }

    }
}
