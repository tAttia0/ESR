
using ESR.BAL.Tables;
using ESR.BOL.Tables;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ReplenishmentTypeController : BaseController<ReplenishmentType, byte>
    {
        public override dynamic TableBAL { get => new ReplenishmentType_BAL(); set => base.TableBAL = value; }

        public ReplenishmentTypeController()
        {
            CurrentUserScreenName = "Replenishment Type";
        }

        [HttpGet]
        [Route(ControllerName.ReplenishmentType + "/max")]
        [ResponseType(typeof(byte))]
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

