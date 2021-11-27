
using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class HomeController: BaseController<ATM, string>
    {
        //Home_DAL Obj_DAL;
        public override dynamic TableDAL { get => new Home_DAL(CurrentUserBranchs); set => base.TableDAL = value; }

        public HomeController()
        {
            CurrentUserScreenName = "";
        }

        [ResponseType(typeof(IEnumerable<CountOfRowsByGroup>))]
        [Route(ControllerName.Home + "/GetCountOfATMByBranch")]
        public IHttpActionResult GetCountOfReplenishmentByMonth()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<CountOfRowsByGroup> rows = TableDAL.GetCountOfATMByBranch();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }
    }
}
