using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace RAPID_Angular.Helper
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class SessionExpireAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext context = HttpContext.Current;

            // check if session is supported
            if (context.Session != null) {

                // check if a new session id was generated
                if (context.Session.IsNewSession) {

                    // 2.2.0.0 (2021-9-23)
                    // If it says it is a new session, but an existing cookie exists, then it must
                    // have timed out
                    try {
                        var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                        string sessionCookie = context.Request.Headers["Cookie"];
                        if (sessionCookie != null && sessionSection != null) {
                            if(sessionCookie.IndexOf(sessionSection.CookieName) >= 0) {
                                SetResponseCache(context.Response);                                                     // 2.2.0.0 (2021-9-24)
                                context.Response.Redirect("~/Account/Login");
                            }
                        }
                    } catch {

                    }
          
                }
            }


            base.OnActionExecuting(filterContext);
        }


        // 2.2.0.0 (2021-9-24)
        private void SetResponseCache(HttpResponse response)
        {
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            //response.Cache.AppendCacheExtension("no-store, must-revalidate");
            //response.AppendHeader("Pragma", "no-cache");
            //response.AppendHeader("Expires", "0");
        }
    }
}
