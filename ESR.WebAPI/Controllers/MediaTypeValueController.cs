using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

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
