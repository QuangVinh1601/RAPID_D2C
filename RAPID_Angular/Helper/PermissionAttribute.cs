using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Web.Http;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Data.Entity.Core.Objects;
using System.Web.Configuration;
using System.Web.Security;
using RAPID_Angular.Resources;
using System.Configuration;
using RAPID_Angular.Controllers;

namespace RAPID_Angular.Helper
{
    public partial class PermissionAttribute : ActionFilterAttribute
    {
        // Custom Property
        public string form_name { get; set; }                   // Check for View Permission (Main Controller)

        public string form_name2 { get; set; }                  // Check for View/Edit/Add/Delete Permission (Main, Sub Controller)

        public bool internal_access { get; set; } = false;      // Currently, only SystemSettingController set true.

        // 2.1.4.0 (2021-8-9)       Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
        // 2.1.5.0 (2021-8-19)      Pen Test Fix: INFORMATION DISCLOSURE
        // 2.1.5.0 (2021-8-31)      AppScan Fix:  CHECK REFERER
        // 2.2.2.0 (2022-1-21)      Veracode Fix: Use of Hard-coded Password (CWE ID 259)
        // 2.2.2.0 (2022-1-22)      Veracode Fix: URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
        // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS
        // 2.2.3.0 (2022-9-1)       CheckURI
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            // 2.2.0.0 (2021-10-5)
            // 2.1.5.0 (2021-8-31)   AppScan Fix:  Hidden Directory Detected
            if (filterContext.HttpContext.Request != null) {
                string path = filterContext.HttpContext.Request.Path;
                if (path.EndsWith("/")) {
                    filterContext.HttpContext.Response.StatusCode = 404;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                    return;
                }
            }

            // CHECK REFERER 
            // If Referer URL is null, OK ? (No referer which is input URL from Address bar of browser directly)
            // If Referer URL is not null, then validate URL whenever is RaPID URL
            string refer_url = filterContext.HttpContext.Request.Headers["Referer"];
            if (refer_url != null) {
                var uri = new Uri(refer_url);
                if (!IPAddressHelper.CheckURI(uri, "PermissionAttribute:OnActionExecuting()")) {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }


            // Check HEADER Host IP Address
            string host = filterContext.HttpContext.Request.Headers["Host"];
            if (!string.IsNullOrEmpty(host)) {
                if (!IPAddressHelper.CheckIPAddress(host, "PermissionAttribute:OnActionExecuting()")) {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }
            


            // 2.2.0.0 (2021-10-16)
            // Check Session Id 
            string session_id = GetSessionId(filterContext.HttpContext.Request);
            if (string.IsNullOrEmpty(session_id)) {
                LogFile.WriteSearchQuery(null, null, Resource.str_Invalid_ASPNET_SessionId, 
                                         string.Format(Resource.str_PermissionAttribute_Null_SessionId, GetProcDesc_V2()));
                filterContext.HttpContext.Response.StatusCode = 400;
                filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return;
            } else {
                // If Existing SessionId, check whenever is LogOut 
                if (MvcApplication.checkSameUserLogin) {
                    var users = MvcApplication.concurrentUsers.GetActiveUsers();
                    if(!users.Any(c => c.SessionId == session_id && !c.IsLogOut)) {
                        LogFile.WriteSearchQuery(null, null, Resource.str_Invalid_ASPNET_SessionId,
                                                string.Format(Resource.str_PermissionAttribute_Logout_SessionId, session_id, GetProcDesc_V2()));
                        filterContext.HttpContext.Response.StatusCode = 400;
                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                        return;
                    }
                }
            }

            //// 2.2.0.0 (2021-10-16)  Not Check FormAuthenication Ticket due to some technical issue
            //// 2.2.0.0 (2021-10-11)
            //// Check FormsAuthentication Ticket
            //var authCookie = GetFormAuthCookie(filterContext.HttpContext.Request);
            //if (authCookie == null) {
            //    filterContext.HttpContext.Response.StatusCode = 400;
            //    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //    return;
            //}
            //else {
            //    bool isValidTicket = true;
            //    FormsAuthenticationTicket ticket = null;
            //    try {
            //        ticket = FormsAuthentication.Decrypt(authCookie.Value);
            //    }
            //    catch (Exception ex) {
            //        isValidTicket = false;
            //    }

            //    // If Expired...
            //    isValidTicket = !ticket.Expired;

            //    // Check username whenever logout
            //    if (MvcApplication.checkSameUserLogin && isValidTicket) {
            //        var users = MvcApplication.concurrentUsers.GetActiveUsers();
            //        isValidTicket = users.Any(c => c.UserName == ticket.Name && !c.IsLogOut);
            //    }

            //    if (!isValidTicket) {
            //        filterContext.HttpContext.Response.StatusCode = 400;
            //        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //        return;
            //    }
            //}


            // Check whenever the user has Rapid Session
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs == null) {
                //send them off to the login page
                var url1 = new UrlHelper(filterContext.RequestContext);
                string returnUrl = "?ReturnUrl=" + HttpUtility.UrlEncode(filterContext.HttpContext.Request.RawUrl);
                var loginUrl = url1.Content("~/account/login" + returnUrl);

                // 2.2.2.0 (2022-1-22)  Veracode Fix: URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                if (url1.IsLocalUrl(loginUrl)) {
                    SetResponseCache(filterContext.HttpContext.Response);                                                       // 2.2.0.0 (2021-9-24)
                    filterContext.HttpContext.Response.Redirect(loginUrl, true);
                    return;                                                                                                     // 2.2.0.0 (2021-10-8)
                } else {
                    filterContext.HttpContext.Response.StatusCode = 400;
                    filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                    return;
                }
            }
            else {

                // 2.1.5.0 (2021-8-19)  check Web Page only availble if access with localhost URL.
                if (internal_access && !IPAddressHelper.CheckIPLocalHost(filterContext.HttpContext.Request.Url.Host)) {
                    // send them to internal access page
                    var cjs = new CryptoJS();                                                                               // 2.1.5.0 (2021-8-19)  
                    string param = cjs.OpenSSLEncrypt(filterContext.HttpContext.Request.Path, ConfigurationManager.AppSettings["cjs_pass_code"]);   // 2.2.2.0 (2022-1-21)
                    var url2 = new UrlHelper(filterContext.RequestContext);
                    var internalAccessUrl = url2.Content("~/internalaccess?param=" + HttpUtility.UrlEncode(param));         // 2.1.5.0 (2021-8-19)

                    // 2.2.2.0 (2022-1-22)  Veracode Fix: URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                    if (url2.IsLocalUrl(internalAccessUrl)) {
                        SetResponseCache(filterContext.HttpContext.Response);                                                   // 2.2.0.0 (2021-9-24)
                        filterContext.HttpContext.Response.Redirect(internalAccessUrl, true);
                        return;                                                                                                 // 2.2.0.0 (2021-10-8)
                    }
                    else {
                        filterContext.HttpContext.Response.StatusCode = 400;
                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                        return;
                    }
                }


                // 2.2.0.0 (2021-10-8)
                // If index view, ~/usersetup       => Length = 2  
                // If Web API, ~/usersetup/update   => Length = 3
                string[] str = filterContext.HttpContext.Request.AppRelativeCurrentExecutionFilePath.Split('/');


                if (!SessionManager.CheckPermission(form_name) && str.Length <= 2) {
                    // send them to access denied page
                    var cjs = new CryptoJS();                                                                               // 2.1.5.0 (2021-8-19)  
                    string param = cjs.OpenSSLEncrypt(filterContext.HttpContext.Request.Path, ConfigurationManager.AppSettings["cjs_pass_code"]);   // 2.2.2.0 (2022-1-21)     
                    var url3 = new UrlHelper(filterContext.RequestContext);
                    var accessDeniedUrl = url3.Content("~/accessdenied?param=" + HttpUtility.UrlEncode(param));             // 2.1.5.0 (2021-8-19)

                    // 2.2.2.0 (2022-1-22)  Veracode Fix: URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                    if (url3.IsLocalUrl(accessDeniedUrl)) {
                        SetResponseCache(filterContext.HttpContext.Response);                                                   // 2.2.0.0 (2021-9-24)
                        filterContext.HttpContext.Response.Redirect(accessDeniedUrl, true);
                        return;                                                                                                 // 2.2.0.0 (2021-10-8)
                    } else {
                        filterContext.HttpContext.Response.StatusCode = 400;
                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                        return;
                    }

                }
                else {
                    // 2.1.4.0 (2021-7-21)   Pen Test:  Missing Function Level Access Control (MFLAC)
                    if (!CheckPermission(filterContext)) {
                        filterContext.HttpContext.Response.StatusCode = 403;
                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                        SetResponseCache(filterContext.HttpContext.Response);                                                   // 2.2.0.0 (2021-9-24)
                        return;
                    } else {
                        base.OnActionExecuting(filterContext);
                    }
                }
            }

        }

        // 2.2.0.0 (2021-10-15)
        private string GetProcDesc_V2() 
        {
            var info = Authentication.GetRapidVersion();
            return string.Format(Resource.str_CommenceSession_ProcDesc_V2,
                                                                    "",
                                                                    string.IsNullOrEmpty(info.ip_address) ? "" : info.ip_address,
                                                                    string.IsNullOrEmpty(info.browser_name) ? "" : info.browser_name,
                                                                    string.IsNullOrEmpty(info.browser_ver) ? "" : info.browser_ver,
                                                                    string.IsNullOrEmpty(info.os_name) ? "" : info.os_name,
                                                                    string.IsNullOrEmpty(info.rapid_ver) ? "" : info.rapid_ver,
                                                                    string.IsNullOrEmpty(info.device_name) ? "" : info.device_name);

        }


        // 2.2.0.0 (2021-10-11)
        private HttpCookie GetFormAuthCookie(HttpRequestBase request) 
        {
            HttpCookie cookie = null;
            try {
                cookie = request.Cookies[FormsAuthentication.FormsCookieName];
            } catch (Exception ex) {
                Debug.WriteLine("PermissionAttribute::GetFormAuthCookie: " + ex.Message);
            }
            return cookie;
        }


        // 2.2.0.0 (2021-10-11)
        private string GetSessionId(HttpRequestBase request) 
        {
            // ASP.NET Session ID from Cookie
            string cookie_session_id = "";
            try {
                var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                if (sessionSection != null) {
                    cookie_session_id = request.Cookies[sessionSection.CookieName].Value;
                }
            }
            catch (Exception ex) {
                Debug.WriteLine("PermissionAttribute::GetSessionId: " + ex.Message);
            }

            return cookie_session_id;
        }


        private void SetResponseCache(HttpResponseBase response)
        {
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            //response.Cache.AppendCacheExtension("no-store, must-revalidate");
            //response.AppendHeader("Pragma", "no-cache");
            //response.AppendHeader("Expires", "0");
        }

        // 2.1.4.0 (2021-7-21)   Pen Test:  Missing Function Level Access Control (MFLAC)
        private bool CheckPermission(ActionExecutingContext filterContext) 
        {
            bool ret = false;   // 2.2.0.0 (2021-10-8)

            string exe_url = filterContext.HttpContext.Request.CurrentExecutionFilePath;
            var descriptor = filterContext.ActionDescriptor;
            var actionName = descriptor.ActionName;
            var controllerName = descriptor.ControllerDescriptor.ControllerName;

            if (!string.IsNullOrWhiteSpace(form_name2)) {

                string[] edit_urls = { 
                    "update", 
                    "validateupdate", 
                    "validateaddneworupdate", 
                    "validateuploadfile", 
                    "insertprocesslog", 
                    "download", 
                    "exportfile", 
                    "importfile" 
                };  // "gettoken"
                
                string[] add_urls = { 
                    "addnew", 
                    "copy",
                    "validateaddnew",  
                    "validatecopy", 
                    "validateuploadfile" 
                };  // "newrecord",
                
                string[] del_urls = { 
                    "delete", 
                    "validatedelete" 
                };

                if (!string.IsNullOrWhiteSpace(exe_url)) {
                    if (MvcApplication.perm_lst.Any(c => c.form_name == form_name2 && exe_url.ToLower().Contains(c.path))) {
                        var perm = MvcApplication.perm_lst.Where(c => c.form_name == form_name2 && exe_url.ToLower().Contains(c.path)).FirstOrDefault();
                        if (perm != null) {
                            ret = SessionManager.CheckPermission(perm.form_name_act, perm.crud);       // PERMISSION ON LIST
                            //ret = false;
                        }
                        else {
                            ret = false;
                        }
                        // Debug.WriteLine("Check Permission, Controller: {0}, url: {1}", controllerName, exe_url);
                    }
                    else if (edit_urls.Any(c => exe_url.ToLower().Contains(c))) {
                        ret = SessionManager.CheckPermission(form_name2, CRUD.Update);                  // EDIT
                        //perm = false;
                    }
                    else if (add_urls.Any(c => exe_url.ToLower().Contains(c))) {
                        ret = SessionManager.CheckPermission(form_name2, CRUD.Create);                  // ADD
                        //ret = false;
                    }
                    else if (del_urls.Any(c => exe_url.ToLower().Contains(c))) {
                        ret = SessionManager.CheckPermission(form_name2, CRUD.Delete);                  // DELETE
                    } 
                    else {
                        ret = SessionManager.CheckPermission(form_name2, CRUD.Read);                    // VIEW
                    }
                }
            }
            else {
                Debug.WriteLine("PermissionAttribute Missing form_name2 for Controller: {0}, url: {1}", controllerName, exe_url);
            }

            // 2.2.0.0 (2021-10-4) from SubContollers
            if(exe_url.ToLower().Contains("getdata") && !ret) {
                ret = SessionManager.CheckPermission(form_name, CRUD.Read);     // Check MainController READ right
            }

            return ret;

        }


        // 2.1.4.0 (2021-7-14)
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            //if(filterContext.HttpContext.Response != null) {

            //}
            

            HttpCachePolicyBase cache = filterContext.HttpContext.Response.Cache;
            cache.SetCacheability(HttpCacheability.NoCache);

            base.OnActionExecuted(filterContext);
        }

        // 2.1.5.0 (2021-8-29)
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            string exe_url = filterContext.HttpContext.Request.CurrentExecutionFilePath;
            if (exe_url.Contains("PolicyBilling/GetData")) {
                var response = filterContext.HttpContext.Response;
                if(response != null) {
                    var result = filterContext.Result;
                    if(result != null) {
                        
                    }
                }
            }

            base.OnResultExecuting(filterContext);
        }
    }
}