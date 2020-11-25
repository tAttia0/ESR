using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SAMP_ASPNet
{
    public class AppSettings
    {
        //Consumer URL- should be similar to what is provided for Application Azure Registration
        public string assertionConsumerServiceUrl = "https://WINHG185024-833.corp.ncr.com/SAMP_ASPNet/Consume.aspx";

        //Issuer URL - should be similar to what is provided for Application Azure Registration
        public string issuer = "https://WINHG185024-833.corp.ncr.com/SAMP_ASPNet/";
    }
}