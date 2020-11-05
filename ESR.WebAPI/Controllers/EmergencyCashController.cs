
using ESR.BAL.Tables;
using ESR.BOL.Tables;
using ESR.WebAPI;
using ESR.WebAPI.Controllers;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.API.Controllers
{
    [Authorize]
    public class EmergencyCashController : BaseController<EmergencyCash, int>
    {
        public override dynamic TableBAL { get => new EmergencyCash_BAL(CurrentUserBranchs); set => base.TableBAL = value; }

        public EmergencyCashController()
        {
            CurrentUserScreenName = "Emergency Cash";
        }

        [HttpGet]
        [Route(ControllerName.EmergencyCash + "/max")]
        [ResponseType(typeof(short))]
        public IHttpActionResult GetMaxID()
        {
            try
            {
                return Ok(TableBAL.GetMaxID());
            }
            catch (System.Exception e)
            {

                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

    }
}
