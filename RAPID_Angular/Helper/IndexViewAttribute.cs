using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Web.Http;
using System.Net;
using RAPID_Angular.Controllers;
using System.Web.Configuration;
using System.Web.Security;

namespace RAPID_Angular.Helper
{
    public class IndexViewAttribute : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Request != null) {

                string path = filterContext.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(path) && path != "/") {

                    // 2.1.5.0 (2021-8-31)   AppScan Fix:  Hidden Directory Detected
                    if (path.EndsWith("/")) {
                        filterContext.HttpContext.Response.StatusCode = 404;
                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                        return;
                    }

                    // 2.1.5.0 (2021-9-1)   AppScan Fix:   Cross-Site Request Forgery
                    string[] excl_lst = { "pdfviewer", "imageviewer" };             // excluding controller listing
                    if (!excl_lst.Any(c => path.ToLower().Contains(c))) {

                        // Check index page if already login
                        var cookie = filterContext.HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName];
                        if (cookie != null) {
                            var url = new UrlHelper(filterContext.RequestContext);
                            string app_path = url.Content("~");
                            if (app_path.EndsWith("/")) {
                                app_path = app_path.Substring(0, app_path.Length - 1);
                            }
                            if (path != app_path) {

                                string token = filterContext.HttpContext.Request.QueryString["t"];
                                var result = PathToken.Verify(token, filterContext.HttpContext.Request, path);

                                // Redirect Error Message
                                if (!result.is_ok) {

                                    var cjs = new CryptoJS();                                                                               // 2.1.5.0 (2021-8-19)  
                                    string text = "Token" + "|" + filterContext.HttpContext.Request.Path + "|" + ((int)(result.code)).ToString();
                                    string param = cjs.OpenSSLEncrypt(text, CJS.pass_code);
                                    var url2 = new UrlHelper(filterContext.RequestContext);
                                    var invalidAccessUrl = url2.Content("~/invalidaccess?param=" + HttpUtility.UrlEncode(param));             // 2.1.5.0 (2021-8-19)
                                    SetResponseCache(filterContext.HttpContext.Response);                                                     // 2.2.0.0 (2021-9-24)
                                    filterContext.HttpContext.Response.Redirect(invalidAccessUrl, true);
                                 
                                }
                            }
                        }
                        
                    }

                }

            }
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