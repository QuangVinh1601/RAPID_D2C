using Microsoft.ApplicationInsights.Extensibility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

using RAPID_Angular.Helper;
using System.Web.Http;
using System.Web.Security;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Configuration;
using RAPID_Angular.Models;
using System.Web.Helpers;
using System.Web.SessionState;
using System.Web.Configuration;
using RAPID_Angular.Controllers;

namespace RAPID_Angular
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private RapidTimer timer;

        public static bool checkSameUserLogin = false;                                       // 2.1.4.0 (2012-6-7)  
        public static ConcurrentUsersCache concurrentUsers = new ConcurrentUsersCache();     // 2.1.4.0 (2012-6-7)  
        public static List<PermissionData> perm_lst = new List<PermissionData>();            //  2.1.4.0 (2021-7-22)

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            PermissionConfig.LoadData(perm_lst);                                                 // 2.1.4.0 (2021-7-22)

            timer = new RapidTimer();

            // I set it true because there are so many unwanted Telemetry log prompt to Debug Output Screen
            TelemetryConfiguration.Active.DisableTelemetry = true;

            // 2.1.1.0 (2021-2-9)   Remove Unwanted Responder Header information
            MvcHandler.DisableMvcResponseHeader = true;

            // 2.1.4.0 (2021-6-7)
            var lv = new LOV_Entities();
            checkSameUserLogin = lv.LOV_SystemConfiguration.Any(c => c.Argument == "SecurityUserSameLogin" && c.ControlValue == "0");
          //  Debug.WriteLine("checkSameUserLogin: " + checkSameUserLogin.ToString());

        }

        protected void Session_Start(Object sender, EventArgs e)
        {
            //if (HttpContext.Current.Request.IsAuthenticated) {

            //    //old authentication, kill it
            //    FormsAuthentication.SignOut();
            //    //or use Response.Redirect to go to a different page
            //    FormsAuthentication.RedirectToLoginPage();
            //    HttpContext.Current.Response.End();
            //}


            //// 2.1.3.0 (2021-6-3)
            //var lv = new LOV_Entities();
            //bool r = lv.LOV_SystemConfiguration.Any(c => c.Argument == "SecurityUserSameLogin" && c.ControlValue == "0");
            //Debug.WriteLine("r: " + r.ToString());

        }

        // 2.1.3 (2021-6-2)     Logging Concurrent Users
        protected void Session_End(Object sender, EventArgs e)
        {
            //HttpCookie authenticationCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            //if (authenticationCookie != null) {
            //    FormsAuthenticationTicket authenticationTicket = FormsAuthentication.Decrypt(authenticationCookie.Value);
            //    if (!authenticationTicket.Expired) {
            //        FormsAuthentication.SignOut();
            //    }
            //}

            //try {

            //    if(Session.SessionID == null) {
            //        FormsAuthentication.SignOut();
            //    }



            //} catch (Exception ex) {
            //    Debug.WriteLine("Session_End: " + ex.Message);

            //}

           

            // 2.1.4.0 (2012-6-7)       Logging Concurrent Users
            
            if (Session.SessionID != null && checkSameUserLogin) {
                concurrentUsers.Remove(Session.SessionID);
            }

            Session.Clear();
        }

        // 2.1.0.0 (2020-7-28)    Change date format and time format based on web.config
        // 2.1.4.0 (2021-6-7)     Logging Concurrent Users
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            //// 2.1.4.0 (2012-6-7)       Logging Concurrent Users
            //if (checkSameUserLogin) {
            //    if (User != null && User.Identity.IsAuthenticated) {
            //        if (Context.Handler is MvcHandler) {
            //            if (HttpContext.Current.Session != null) {
            //                concurrentUsers.AddOrUpdate(HttpContext.Current.Session.SessionID, User.Identity.Name.ToLower().Trim());
            //            }
            //        }
            //    }
            //}
           

            if (HttpContext.Current.Session != null) {

                CultureInfo ci = (CultureInfo)this.Session["Culture"];
                CultureInfo ui_ci = (CultureInfo)this.Session["UIculture"];
                if (ci == null &&  ui_ci == null) {

                    ui_ci = (CultureInfo) Thread.CurrentThread.CurrentUICulture.Clone();
                    ci = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();

                    // Date Format from web.config
                    string date_format = ConfigurationManager.AppSettings["date_format"];
                    if (!string.IsNullOrEmpty(date_format)) {
                        ui_ci.DateTimeFormat.ShortDatePattern = date_format;
                        ci.DateTimeFormat.ShortDatePattern = date_format;
                    }

                    // Time Format from web.config
                    string time_format = ConfigurationManager.AppSettings["time_format"];
                    if (!string.IsNullOrEmpty(time_format)) {
                        ui_ci.DateTimeFormat.LongTimePattern = time_format;
                        ci.DateTimeFormat.LongTimePattern = time_format;
                    }

                    this.Session["UIculture"] = ui_ci;
                    this.Session["Culture"] = ci;

                }

                //Finally setting culture for each request
                Thread.CurrentThread.CurrentUICulture = ui_ci;
                Thread.CurrentThread.CurrentCulture = ci;

                //Debug.WriteLine(CultureInfo.DefaultThreadCurrentCulture.DateTimeFormat.ShortDatePattern);


               // Debug.WriteLine("Date = {0:d}; Date and Time: {0:G}.", DateTime.Now);

            }
        }

        // 2.1.1.0 (2021-2-9)   Remove Unwanted Responder Header information
        // 2.1.4.0 (2021-7-15)  Pen Test:      COOKIE WITHOUT SAMESITE FLAG SET
        // 2.1.5.0 (2021-9-4)   AppScan Fix:   Cross-Site Request Forgery
        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            if (sender is HttpApplication app) {
                var response = app.Response;
                var request = app.Request;

                // 2.1.1.0 (2021-2-9)   Remove Unwanted Responder Header information
                RemoveUnwantHeaders(response);

                // 2.1.4.0 (2021-7-15)
                // This code will mark the __RequestVerificationToken cookie SameSite=Strict 
                // Set Expired when LogOff
                AntiForgerySetCookies(request);

                // 2.1.5.0 (2021-9-3)  Add PathToken to LoginUrl
                RedirectLoginUrl_AddToken(request, response);

                //2.2.0.0 (2021-9-24)  Set Cache-Contol, Prama, Expires for non-static content
                if (!string.IsNullOrEmpty(app.Context.Request.Path)) {
                    //Debug.WriteLine("url:" + app.Context.Request.Path);
                    SetResponseCache(response);
                }


            }
        }

        


        private void SetResponseCache(HttpResponse response) 
        {
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            //response.Cache.AppendCacheExtension("no-store, must-revalidate");
            //response.AppendHeader("Pragma", "no-cache");
            //response.AppendHeader("Expires", "0");
        }

        private void AntiForgerySetCookies(HttpRequest request)
        {
            string COOKIES_KEY_NAME = request.Cookies.AllKeys.Where(c => c.Contains(AntiForgeryConfig.CookieName)).FirstOrDefault();
            if (!string.IsNullOrEmpty(COOKIES_KEY_NAME)) {
                HttpCookie c = request.Cookies[COOKIES_KEY_NAME];
                if (!request.CurrentExecutionFilePath.Contains("/Account/LogOff")) {
                    c.HttpOnly = true;
                    c.SameSite = SameSiteMode.Strict;
                }
                else {
                    c.Value = null;
                    c.Expires = DateTime.Now.AddYears(-1);
                }
                // response.Cookies.Set(c);
            }
        }

        // 2.3.0 (20024-10-23)
        private void RemoveUnwantHeaders(HttpResponse response) 
        {
            response.Headers.Remove("Server");
            response.Headers.Remove("X-AspNet-Version");
            response.Headers.Remove("X-AspNetMvc-Version");

            // 2.3.0 (2024-10-23)
            response.Headers.Remove("X-Frame-Options");
            response.Headers.Remove("X-Xss-Protection");
            //response.Headers.Remove("Expires");
            //response.Headers.Remove("Pragma");

        }

        // 2.2.1.0 (2021-11-9)      AppScan Fix:  Hidden Directory Detected ..home/
        private void RedirectLoginUrl_AddToken(HttpRequest request, HttpResponse response)
        {
            string redirectUrl = response.RedirectLocation;
            if (!string.IsNullOrEmpty(redirectUrl)) {

                // 2.2.1.0 (2021-11-9)      AppScan Fix:  Hidden Directory Detected ..home/
                if (!string.IsNullOrEmpty(request.AppRelativeCurrentExecutionFilePath)) {
                    if (request.AppRelativeCurrentExecutionFilePath.ToLower().EndsWith("/home/")) {
                        response.RedirectLocation = null;
                        response.StatusCode = 404;
                        response.ClearContent();
                        return;
                    }
                }


                if (redirectUrl.ToLower().Contains("/account/login")) {
                    var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                    if (sessionSection != null) {

                        // 2.2.0.0 (2021-9-28)  Fix Bug
                        string aspnet_sessionid = null;
                        try {
                            aspnet_sessionid = request.Cookies[sessionSection.CookieName].Value;         // Copy Request.Cookies
                        } catch  {
                        }
                       
                        if (!string.IsNullOrEmpty(aspnet_sessionid)) {
                            string token = PathToken.Generate(aspnet_sessionid, "/account/login", null, AccountController.GeneratePassPharse(0, 1));  
                            response.RedirectLocation = UrlAddTokenQueryString(redirectUrl, token);

                            // 2.2.0.0 (2021-9-24)  Set Cache-Contol, Prama, Expires for non-static content
                            SetResponseCache(response);

                            // For some case, .ASPNET_SessionId response cookies is null if do Redirect
                            // And hence, fill back the original .ASPNET_SessionId
                            var c = response.Cookies[sessionSection.CookieName];                            
                            if (c != null) {
                                if(c.Value == null) {
                                    c.HttpOnly = true;
                                    c.SameSite = SameSiteMode.Strict;
                                    c.Value = aspnet_sessionid;
                                }
                            }
                        }
                    }
                }
            }
        }

        static public string UrlAddTokenQueryString(string url, string token) 
        {
            string ret = url;

            int idx = url.IndexOf('?');
            string o_query = idx >= 0 ? url.Substring(idx) : "";
            if (!string.IsNullOrEmpty(o_query)) {
                string n_url = idx >= 0 ? url.Substring(0, idx) : url;
                var qs = HttpUtility.ParseQueryString(o_query);
                if (qs != null) {

                    // Append all Original Query String expect (Token)
                    string n_query = "";
                    foreach(string key in qs.AllKeys) {
                        if(key != "t") {
                            string value = (key.ToLower() == "returnurl") ? ReturnUrlRemoveToken(qs[key]) : HttpUtility.UrlEncode(qs[key]);
                            n_query = n_query + key + "=" + value + "&";
                        }
                    }
                    // Append Token Query String at last
                    n_query = n_query + "t=" + HttpUtility.UrlEncode(token);

                    ret = n_url + "?" + n_query;
                }
            } else {
                // No Original Query String, Add Token (t=) directly
                ret =  url + "&t=" + HttpUtility.UrlEncode(token);
            }

            return ret;
        }

        static public string ReturnUrlRemoveToken(string url) 
        {
            string ret = url;

            int idx = url.IndexOf('?');
            string o_query = idx >= 0 ? url.Substring(idx) : "";
            if (!string.IsNullOrEmpty(o_query)) {
                string n_url = idx >= 0 ? url.Substring(0, idx) : url;
                var qs = HttpUtility.ParseQueryString(o_query);
                if (qs != null) {

                    // Append all Original Query String expect (Token)
                    string n_query = "";
                    foreach (string key in qs.AllKeys) {
                        if (key != "t") {
                            n_query = n_query + key + "=" + qs[key] + "&";
                        }
                    }
                    if (n_query.Length > 0) {
                        n_query = n_query.Substring(0, n_query.Length - 1);
                    }

                    ret = HttpUtility.UrlEncode(n_url + "?" + n_query);
                }
            }
            

            return ret;
        }


        // 2.1.4.0 (2021-7-22)   Set webapi with session
        protected void Application_PostAuthorizeRequest()
        {
            if (IsWebApiRequest()) {
                HttpContext.Current.SetSessionStateBehavior(SessionStateBehavior.Required);
            }
        }

        private bool IsWebApiRequest()
        {
            // only api/uploadfile as WebAPI 
            return HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath.Contains("api/uploadfile");
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
           

        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            //if (sender is HttpApplication application) {
            //    var response = application.Response;
            //    if (response != null) {
            //        RedirectLoginUrl_AddToken(response);
            //    }
            //}


        }

        

    }
}
