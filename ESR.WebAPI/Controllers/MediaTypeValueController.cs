using ESR.BOL.Tables;
using ESR.DAL.Tables;

namespace ESR.WebAPI.Controllers
{
    public class MediaTypeValueController : BaseController<MediaTypeValue, int>
    {
        public override dynamic TableDAL { get => new MediaTypeValue_DAL(); set => base.TableDAL = value; }

        public MediaTypeValueController()
        {
            CurrentUserScreenName = "Media Value";
        }
    }
}
