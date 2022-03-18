using Microsoft.Owin.Security.OAuth;
using Swashbuckle.Application;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;

namespace ESR.WebAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            // Configure Web API to use only bearer token authentication.
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Web API configuration and services
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(
               new MediaTypeHeaderValue("text/html"));

            config.EnableCors(new EnableCorsAttribute("*", "*", "*"));
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;
            

            // Web API routes
            config.MapHttpAttributeRoutes();

            List<string> SingleIDControllerName = new List<string>();

            SingleIDControllerName.Add(ControllerName.ATM);
            SingleIDControllerName.Add(ControllerName.MediaTypeValue);
            SingleIDControllerName.Add(ControllerName.Bank);
            SingleIDControllerName.Add(ControllerName.Branch);
            SingleIDControllerName.Add(ControllerName.BulkCash);
            SingleIDControllerName.Add(ControllerName.CIT);
            SingleIDControllerName.Add(ControllerName.Replenishment);
            //SingleIDControllerName.Add(ControllerName.ReplenishmentControl);
            SingleIDControllerName.Add(ControllerName.ReplenishmentType);
            SingleIDControllerName.Add(ControllerName.TransferCategory);
            SingleIDControllerName.Add(ControllerName.UserAdmin);

            SingleIDControllerName.Add(ControllerName.Coding);
            SingleIDControllerName.Add(ControllerName.VaultRecapSummary);
            SingleIDControllerName.Add(ControllerName.Test);
            SingleIDControllerName.Add(ControllerName.ATMDeposit);

            foreach (var item in SingleIDControllerName)
            {
                config.Routes.MapHttpRoute(
                    name: item,
                    routeTemplate: item + "/{ID}",
                    defaults: new { controller = item, ID = RouteParameter.Optional }
                );

            }

            config.Routes.MapHttpRoute(
                name: ControllerName.ReplenishmentControl,
                routeTemplate: ControllerName.ReplenishmentControl + "/{ControlID}/{BranchID}",
                defaults: new { controller = ControllerName.ReplenishmentControl, ControlID = RouteParameter.Optional, BranchID = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
                name: ControllerName.Home,
                routeTemplate: ControllerName.Home,
                defaults: new { controller = ControllerName.Home }
            );

            config.Routes.MapHttpRoute(
                name: ControllerName.ReportsPDF,
                routeTemplate: ControllerName.ReportsPDF,
                defaults: new { controller = ControllerName.ReportsPDF }
            );

            //config.Routes.MapHttpRoute(
            //    name: "DefaultApi",
            //    routeTemplate: "{controller}/{id}",
            //    defaults: new { id = RouteParameter.Optional }
            //);

            //config.Routes.MapHttpRoute(
            //          name: "swagger_root",
            //          routeTemplate: "",                      
            //          defaults: null,
            //          constraints: null,
            //          handler: new RedirectHandler((message => message.RequestUri.ToString()), "swagger"));
        }
    }
}
