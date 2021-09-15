using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Diagnostics;

using RAPID_Angular.Hubs;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Controllers;
//using RAPID_Angular.Helper;


namespace RAPID_Angular.Helper
{
    public class RapidTimer : IRegisteredObject
    {

        private Timer taskTimer;
        private TaskProgressStatusHandler tpsHdlr;

        public RapidTimer()
        {
            HostingEnvironment.RegisterObject(this);
            tpsHdlr = new TaskProgressStatusHandler();
            taskTimer = new Timer(OnTimerElapsed, null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        }

        private void OnTimerElapsed(Object sender)
        {
            try {
                var taskids = RapidTaskHub.GetTaskIds();
                if (taskids != null) {
                    foreach (Guid taskid in taskids) {

                        // Check Taskid Status
                        Debug.WriteLine("Check Task:" + taskid.ToString());
                        var tps = CheckTaskStatus(taskid);
                        if (tps != null) {
                            // Report Status to various SignalR Connections
                            var connections = RapidTaskHub.GetUserConnections(taskid);
                            if (connections != null) {
                                foreach (string connection in connections) {
                                    var hubContext = GlobalHost.ConnectionManager.GetHubContext<RapidTaskHub>();
                                    hubContext.Clients.Clients(new[] { connection }).update_progress(connection, taskid, tps);
                                }
                            }
                        }

                    }
                }
            } catch(Exception ex) {
                Debug.WriteLine("RapidTimer:OnTimerElapsed: " + ex.Message);
            }
        }

        public void Stop(bool immediate)
        {
            HostingEnvironment.UnregisterObject(this);
        }

        private TaskProgressStatus CheckTaskStatus(Guid taskid)
        {
            TaskProgressStatus tps = null;
            if (tpsHdlr != null) {
                tps = tpsHdlr.CheckTaskStatus(taskid);
            }
            return tps;
        }


    }
}