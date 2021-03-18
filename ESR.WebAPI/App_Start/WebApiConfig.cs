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
            SingleIDControllerName.Add(ControllerName.ATMType);
            SingleIDControllerName.Add(ControllerName.ATMBrand);
            SingleIDControllerName.Add(ControllerName.Bank);
            SingleIDControllerName.Add(ControllerName.Branch);
            SingleIDControllerName.Add(ControllerName.BulkCash);
            SingleIDControllerName.Add(ControllerName.EmergencyCash);
            SingleIDControllerName.Add(ControllerName.StageCash);
            SingleIDControllerName.Add(ControllerName.CIT);
            SingleIDControllerName.Add(ControllerName.MediaType);
            SingleIDControllerName.Add(ControllerName.Replenishment);
            SingleIDControllerName.Add(ControllerName.ReplenishmentControl);
            SingleIDControllerName.Add(ControllerName.ReplenishmentType);
            SingleIDControllerName.Add(ControllerName.TransferCategory);
            SingleIDControllerName.Add(ControllerName.CountyCity);
            SingleIDControllerName.Add(ControllerName.CountyState);
            SingleIDControllerName.Add(ControllerName.UserAdmin);

            SingleIDControllerName.Add(ControllerName.Test);

            foreach (var item in SingleIDControllerName)
            {
                config.Routes.MapHttpRoute(
                    name: item,
                    routeTemplate: item + "/{ID}",
                    defaults: new { controller = item, ID = RouteParameter.Optional }
                );

            }

            config.Routes.MapHttpRoute(
                name: ControllerName.Home,
                routeTemplate: ControllerName.Home,
                defaults: new { controller = ControllerName.Home }
            );

            config.Routes.MapHttpRoute(
                name: ControllerName.Reports,
                routeTemplate: ControllerName.Reports,
                defaults: new { controller = ControllerName.Reports }
            );

            config.Routes.MapHttpRoute(
                name: ControllerName.ReportsPDF,
                routeTemplate: ControllerName.ReportsPDF,
                defaults: new { controller = ControllerName.ReportsPDF }
            );

            config.Routes.MapHttpRoute(
                name: ControllerName.CITTeam,
                routeTemplate: ControllerName.CITTeam + "/{CITID}/{CITTeamNo}",
                defaults: new { controller = ControllerName.CITTeam, CITID = RouteParameter.Optional, CITTeamNo = RouteParameter.Optional }
            );

            //config.Routes.MapHttpRoute(
            //    name: "DefaultApi",
            //    routeTemplate: "{controller}/{id}",
            //    defaults: new { id = RouteParameter.Optional }
            //);

            config.Routes.MapHttpRoute(
                      name: "swagger_root",
                      routeTemplate: "",
                      defaults: null,
                      constraints: null,
                      handler: new RedirectHandler((message => message.RequestUri.ToString()), "swagger"));
        }
    }
}
