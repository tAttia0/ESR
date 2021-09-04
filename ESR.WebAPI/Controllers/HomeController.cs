
using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class HomeController: ApiController
    {
        Home_DAL Obj_DAL;
        string CurrentUserScreenName = "";

        public HomeController()
        {
            Obj_DAL = new Home_DAL();
        }

        [ResponseType(typeof(IEnumerable<CountOfReplenishment>))]
        [Route(ControllerName.Home + "/GetCountOfNonReplenishedByMonth")]
        public IHttpActionResult GetCountOfReplenishmentByMonth()
        {
            try
            {
                IEnumerable<CountOfReplenishment> rows = Obj_DAL.GetCountOfNonReplenishedByMonth();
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
                IEnumerable<CountOfReplenishment> rows = Obj_DAL.GetCountOfNonReplenishedByCIT();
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
                IEnumerable<CountOfReplenishment> rows = Obj_DAL.GetCountOfNonReplenishedByBranch();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

    }
}
