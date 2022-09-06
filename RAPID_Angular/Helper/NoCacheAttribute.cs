using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Controllers;

// Set No Cache for Controller without PermissionAttribute
namespace RAPID_Angular.Helper
{
    public class NoCacheAttribute : ActionFilterAttribute
    {
        // 2.1.5.0 (2021-8-31)      AppScan Fix: Validate Referer
        // 2.2.3.0 (2022-9-1)       CheckURI
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // If Referer URL is null, OK ? (No referer which is input URL from Address bar of browser directly)
            // If Referer URL is not null, then validate URL whenever is RaPID URL
            string refer_url = filterContext.HttpContext.Request.Headers["Referer"];
            if (refer_url != null) {
                var uri = new Uri(refer_url);
                if (!IPAddressHelper.CheckURI(uri, "NoCacheAttribute:OnActionExecuting")) {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }

        }

        // 2.1.4.0 (2021-7-14)
        // 2.1.4.0 (2021-8-9)       Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
        // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {

            SetResponseCache(filterContext.HttpContext.Response);

            // Check HEADER Host IP Address
            string host = filterContext.HttpContext.Request.Headers["Host"];
            if (!string.IsNullOrEmpty(host)) {
                if (!IPAddressHelper.CheckIPAddress(host, "NoCacheAttribute:OnActionExecuted()")) {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }
            

            base.OnActionExecuted(filterContext);
        }

        // 2.2.0.0 (2021-9-24)
        private void SetResponseCache(HttpResponseBase response)
        {
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            //response.Cache.AppendCacheExtension("no-store, must-revalidate");
            //response.AppendHeader("Pragma", "no-cache");
            //response.AppendHeader("Expires", "0");
        }
    }
}