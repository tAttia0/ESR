using ESR.BOL.AccountModels;
using ESR.WebApi;
using Microsoft.AspNet.Identity.Owin;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net.Http;
using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    public class BaseController<TEntity, TKeyType> : BaseUserManagerController where TEntity : class
    {
        public string CurrentUserScreenName { get; set; }
        public virtual dynamic TableBAL { get; set; }        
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
                if(CurrentUserScreenName != "Replenishment Controller")
                    if (CurrentUserScreen == null || !CurrentUserScreen.CanViewList) 
                        return Unauthorized();

                IEnumerable<TEntity> rows = TableBAL.GetAll();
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
                if (CurrentUserScreenName != "Replenishment Controller")
                {
                    if (CurrentUserScreen == null) return Unauthorized();
                    if (!CurrentUserScreen.CanAdd && !CurrentUserScreen.CanUpdate && !CurrentUserScreen.CanDelete) return Unauthorized();
                }
                TEntity row = TableBAL.GetByID(ID);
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
                if (CurrentUserScreenName != "Replenishment Controller")

                    if (CurrentUserScreen == null || !CurrentUserScreen.CanAdd) return Unauthorized();

                if (ModelState.IsValid)
                {
                    TableBAL.Insert(row);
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

        //[ResponseType(typeof(TEntity))]
        public IHttpActionResult Put(TEntity row)
        {
            try
            {
                if (CurrentUserScreen == null || !CurrentUserScreen.CanUpdate) return Unauthorized();

                if (ModelState.IsValid)
                {
                    TableBAL.Update(row);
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
        //[ResponseType(typeof(TEntity))]
        public IHttpActionResult Delete(TKeyType ID)
        {
            try
            {
                if (CurrentUserScreen == null || !CurrentUserScreen.CanDelete) return Unauthorized();

                TEntity row = TableBAL.GetByID(ID);
                if (row == null)
                {
                    return StatusCode(System.Net.HttpStatusCode.NoContent);
                }
                else
                {
                    TableBAL.Delete(ID);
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


    }
}
