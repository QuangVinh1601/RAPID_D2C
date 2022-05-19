using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{
    public class RapidHelper
    {
        public static bool IsDebug() 
        {
#if DEBUG
            return true;
#else
            return false;
#endif
        }

        public static string GetController()
        {
            var routeValues = HttpContext.Current.Request.RequestContext.RouteData.Values;

            if (routeValues.ContainsKey("controller"))
                return (string)routeValues["controller"];

            return string.Empty;
        }

        // 2.2.2.0 (2022-5-18)
        public static string GetClient() 
        {
            string client = "";
            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    client = rs._OperatingClient;
                }
            } catch(Exception ex) {

            }
            return client;
        }

    }
}