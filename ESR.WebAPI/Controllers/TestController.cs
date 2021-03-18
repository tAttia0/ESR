using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    //[Authorize]
    public class TestController : ApiController
    {
        public string GetAsync()
        {
            return "test is working";
        }
    }
}
