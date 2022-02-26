using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using Microsoft.Owin;
using Owin;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Timers;

[assembly: OwinStartup(typeof(ESR.WebApi.Startup))]

namespace ESR.WebApi
{
    public partial class Startup
    {
        private static System.Timers.Timer aTimer;

        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            //SetTimer();
        }
        private static void SetTimer()
        {
            // Create a timer with a two second interval.
            aTimer = new System.Timers.Timer(1000 * 60 * 30);
            // Hook up the Elapsed event for the timer. 
            aTimer.Elapsed += OnTimedEvent;
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
        }
        private static void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            List<Branch> branches = new List<Branch>();
            //branches = 
            //FilteredFields filteredFields = new FilteredFields();
            if (DateTime.Now.Hour >= 0)
            {

            }
                Console.WriteLine("The Elapsed event was raised at {0:HH:mm:ss.fff}",
                                  e.SignalTime);
        }
    }
}
