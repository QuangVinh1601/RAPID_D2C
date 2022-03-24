using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Hubs;
using System.Diagnostics;

using RAPID_Angular.Helper;
using System.Web.Security;
using System.Reflection;
using RAPID_Angular.Models;
using JWT.Builder;
using JWT.Algorithms;
using System.Configuration;

namespace RAPID_Angular.Hubs
{
    [HubName("rapidTaskHub")]
    [RapidHubAuthorize]
    public class RapidTaskHub : Hub
    {
        private readonly static ConnectionMapping<Guid> Connections = new ConnectionMapping<Guid>();

        public override Task OnConnected()
        {

            //RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext(), true, true);      // 1.9.9.0 (2018-8-8)  Set Longer expiry date
            RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext());      // 2.0.1.0 (2018-8-16)  Renew ticket in normal way.

            Guid taskid = GetTaskId();
            Connections.Add(taskid, Context.ConnectionId);
            Debug.WriteLine("*Hub Connected: C: {0}; Task: {1}", Context.ConnectionId, taskid.ToString());
            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {

            // RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext(), false, true);     // 1.9.9.0 (2018-8-8)  Set Normal expiry date
            RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext());      // 2.0.1.0 (2018-8-16)  Renew ticket in normal way.

            Guid taskid = GetTaskId();
            Connections.Remove(taskid, Context.ConnectionId);
            Debug.WriteLine("*Hub Disconnected: C: {0}; Task: {1}", Context.ConnectionId, taskid.ToString());
            return base.OnDisconnected(stopCalled);
        }

        public override Task OnReconnected()
        {
            //RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext(), true, true);      // 1.9.9.0 (2018-8-8)  Set Longer expiry date
            RapidCookie.RenewAuthTicket(Context.Request.GetHttpContext());      // 2.0.1.0 (2018-8-16)  Renew ticket in normal way.
            
            Guid taskid = GetTaskId();
            if (!Connections.GetConnections(taskid).Contains(Context.ConnectionId)) {
                Debug.WriteLine("*Hub Reconnected: C: {0}; Task: {1}", Context.ConnectionId, taskid.ToString());
                Connections.Add(taskid, Context.ConnectionId);
            }
            return base.OnReconnected();
        }

        // 2.1.4.0 (2021-7-14)
        private Guid GetTaskId()
        {
            string taskid = null; 
            string jwt = Context.QueryString["jwt"];
            if (!string.IsNullOrEmpty(jwt)) {
                var result = Verify_SignalR_JWT(jwt);
                if (result.isOK) {
                    taskid = result.task_id;
                }
            } else {
                taskid = Context.QueryString["taskid"];
            }
            return new Guid(taskid);        // Assert taskid is not null
        }

        static public JWTResult Verify_SignalR_JWT(string jwt) 
        {
            var result = new JWTResult();

            // ---------------------------------------------------------------------------
            // Verify (exp), Token correctness.....
            try {

                // -------------------------------------------------------------------
                // Decode JWT

                // Secret
                string secret = ConfigurationManager.AppSettings["signal_r_hub_jwt_secret"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)

                var builder = new JwtBuilder()
                                .WithAlgorithm(new HMACSHA256Algorithm()) // symmetric
                                .WithSecret(secret)
                                .MustVerifySignature();


                // Get Payload
                var payload = builder.Decode<IDictionary<string, object>>(jwt);
                if (payload != null) {
                    result.session_id = payload["session_id"].ToString();
                    result.task_id = payload["task_id"].ToString();
                }


            }
            catch (Exception ex) {
                result.isOK = false;
                result.err_msg = ex.Message;
            }


            return result;
        
        }


        public class JWTResult 
        {
            public bool isOK { get; set; } = true;
            public string err_msg { get; set; } 
            public string session_id { get; set; }
            public string task_id { get; set; }
        }



        public static IEnumerable<string> GetUserConnections(Guid taskid)
        {
            return Connections.GetConnections(taskid);
        }

        public static IEnumerable<Guid> GetTaskIds()
        {
            return Connections.GetKeys();
        }


    }
}