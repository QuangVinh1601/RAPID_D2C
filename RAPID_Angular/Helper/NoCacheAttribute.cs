using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;

// Set No Cache for Controller without PermissionAttribute
namespace RAPID_Angular.Helper
{
    public class NoCacheAttribute : ActionFilterAttribute
    {
        // 2.1.5.0 (2021-8-31)  AppScan Fix: Validate Referer
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // If Referer URL is null, OK ? (No referer which is input URL from Address bar of browser directly)
            // If Referer URL is not null, then validate URL whenever is RaPID URL
            string refer_url = filterContext.HttpContext.Request.Headers["Referer"];
            if (refer_url != null) {
                var uri = new Uri(refer_url);
                if (!IPAddressHelper.CheckIPAddress(uri.Host)) {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }

        }

        // 2.1.4.0 (2021-7-14)
        // 2.1.4.0 (2021-8-9)   Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {

            // Check HEADER Host IP Address
            if (!IPAddressHelper.CheckIPAddress(filterContext.HttpContext.Request.Headers["Host"])) {
                filterContext.HttpContext.Response.StatusCode = 400;
                filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return;
            }

            HttpCachePolicyBase cache = filterContext.HttpContext.Response.Cache;
            cache.SetCacheability(HttpCacheability.NoCache);


            base.OnActionExecuted(filterContext);
        }
    }
}