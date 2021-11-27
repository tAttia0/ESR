
using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ReplenishmentTypeController : BaseController<ReplenishmentType, byte>
    {
        public override dynamic TableDAL { get => new ReplenishmentType_DAL(); set => base.TableDAL = value; }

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
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                return Ok(TableDAL.GetMaxID());
            }
            catch (System.Exception e)
            {

                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }
    }
}

