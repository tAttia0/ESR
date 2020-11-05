
using ESR.BAL.Tables;
using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class HomeController: ApiController
    {
        Home_BAL Obj_BAL;
        string CurrentUserScreenName = "";

        public HomeController()
        {
            Obj_BAL = new Home_BAL();
        }

        [ResponseType(typeof(IEnumerable<CountOfReplenishment>))]
        [Route(ControllerName.Home + "/GetCountOfNonReplenishedByMonth")]
        public IHttpActionResult GetCountOfReplenishmentByMonth()
        {
            try
            {
                IEnumerable<CountOfReplenishment> rows = Obj_BAL.GetCountOfNonReplenishedByMonth();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [ResponseType(typeof(IEnumerable<CountOfReplenishment>))]
        [Route(ControllerName.Home + "/GetCountOfNonReplenishedByCIT")]
        public IHttpActionResult GetCountOfNonReplenishedByCIT()
        {
            try
            {
                IEnumerable<CountOfReplenishment> rows = Obj_BAL.GetCountOfNonReplenishedByCIT();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [ResponseType(typeof(IEnumerable<CountOfReplenishment>))]
        [Route(ControllerName.Home + "/GetCountOfNonReplenishedByBranch")]
        public IHttpActionResult GetCountOfNonReplenishedByBranch()
        {
            try
            {
                IEnumerable<CountOfReplenishment> rows = Obj_BAL.GetCountOfNonReplenishedByBranch();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

    }
}
