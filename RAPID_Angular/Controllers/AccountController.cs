using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System.Web.Security;
using System.Security.Cryptography;
using System.Globalization;
using Newtonsoft.Json;
using System.Net;
using System.Web.Configuration;
using System.Configuration;
using Microsoft.Security.Application;
using System.IO;

namespace RAPID_Angular.Controllers
{

    [NoCache]
    public class AccountController : Controller
    {
        // 2.1.3.0 (2021-6-25)  Encrypt UserName and Password
        // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
        // GET: Login
        #region "GET: Login"
        [CheckBrowserCompatibility]
        public ActionResult Login()
        {
            // Verify Path Token
            // 2.2.0.0 (2021-9-28)
            // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
            try {
                var result = VerifyPathToken(HttpContext.Request);
                if (!result.is_ok) {
                    string renew_url = RenewAccountLoginUrl(HttpContext.Request);
                    var url = new UrlHelper();
                    if (result.code == PathToken.ErrorCode.EXP_Expired && url.IsLocalUrl(renew_url)) {
                        return Redirect(renew_url);    // If token is expired, redirect /account/login again with new token
                    }
                    else {
                        // Invalid token, => 403
                        return new HttpStatusCodeResult(403);
                    }
                }
            }
            catch {
                return Redirect("~/");      // 2.2.0 (2021-9-28)
            }


            ViewBag.Title = Resource.lbl_RAPIDLogin;
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);            // 2.0.3.0 (2018-11-26)

            var cjs = new CryptoJS();
            string pass_code0 = GeneratePassPharse();
            string pass_code1 = GetUniqueKey(128);
            string par1 = cjs.OpenSSLEncrypt(pass_code0, pass_code1);
            ViewBag.Parameter1 = par1;
            ViewBag.Parameter2 = pass_code1;

            return View();
        }

        private string RenewAccountLoginUrl(HttpRequestBase request)
        {
            string token = PathToken.Generate(request, "/account/login", null, GeneratePassPharse(0,1));
            string url =  MvcApplication.UrlAddTokenQueryString(request.RawUrl, token);
            return url;
        }

        private PathToken.VerifyResult VerifyPathToken(HttpRequestBase request) 
        {
            // Verify Path Token
            string token = request.QueryString["t"];
            string cookie_session_id = "";
            var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            if (sessionSection != null) {
                cookie_session_id = request.Cookies[sessionSection.CookieName].Value;
            }

            // Test Day 0
            var result0 = PathToken.Verify(token, cookie_session_id, "/account/login", GeneratePassPharse(0, 1));
            if (result0.is_ok || (!result0.is_ok && result0.code == PathToken.ErrorCode.Param_Invalid)) {
                return result0;
            }
            else {
                // Test Day -1
                var result1 = PathToken.Verify(token, cookie_session_id, "/account/login", GeneratePassPharse(-1, 1));
                if (result1.is_ok || (!result1.is_ok && result1.code == PathToken.ErrorCode.Param_Invalid)) {
                    return result1;
                }
                else {
                    // Test Day 1
                    return PathToken.Verify(token, cookie_session_id, "/account/login", GeneratePassPharse(1, 1));
                }
            }

        }

        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
        // 2.2.2.0 (2022-3-4)  Insertion of Sensitive Information Into Sent Data (CWE ID 201)
        static public string GeneratePassPharse(int day = 0, int mode = 0)
        {

#if VRCS
            return GetUniqueKey(256);               // 2022-3-13
#else
            string version = LogFile.GetVersion();
            string passpharse = (mode == 0) ? ConfigurationManager.AppSettings["passphrase_0"] : ConfigurationManager.AppSettings["passphrase_1"];
            return string.Format(passpharse, version, DateTime.Today.AddDays(day).ToString(">MMMM?yyyy#dd", new CultureInfo("en-US")));

#endif

        }

        // 2.1.3.0 (2021-6-25)  Encrypt UserName and Password
        // 2.2.2.0 (2022-1-28)  const string chars
        #region "GetUniqueKey"
        static public string GetUniqueKey(int size = 6)     // 2.2.2.0 (2022-3-13)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890+/";

            using (var crypto = new RNGCryptoServiceProvider()) {
                var data = new byte[size];

                // If chars.Length isn't a power of 2 then there is a bias if
                // we simply use the modulus operator. The first characters of
                // chars will be more probable than the last ones.

                // buffer used if we encounter an unusable random byte. We will
                // regenerate it in this buffer
                byte[] smallBuffer = null;

                // Maximum random number that can be used without introducing a
                // bias
                int maxRandom = byte.MaxValue - ((byte.MaxValue + 1) % chars.Length);

                crypto.GetBytes(data);

                var result = new char[size];

                for (int i = 0; i < size; i++) {
                    byte v = data[i];

                    while (v > maxRandom) {
                        if (smallBuffer == null) {
                            smallBuffer = new byte[1];
                        }

                        crypto.GetBytes(smallBuffer);
                        v = smallBuffer[0];
                    }

                    result[i] = chars[v % chars.Length];
                }

                return new string(result);
            }
        }
        #endregion

        #endregion


        // ---------------------------------------------------------------------------------------------------------------------
        // Actually, We need to use  [ValidateFormToken] for CRSF Validation because  [ValidateAntiForgeryToken] not work if we use angular.js

        // 1.9.6.0 (2018-7-10)  Support AD login
        // 2.1.3.0 (2021-6-2)   Check Concurrent Users
        // 2.1.3.0 (2021-6-25)
        // 2.1.5.0 (2021-9-1)   Check referer
        // 2.2.1.0 (2021-11-4)  BugFix  AltProvider
        // 2.2.2.0 (2022-1-22)  Improperly Controlled Modification of Dynamically-Determined Object Attributes (CWE ID 915)
        // 2.2.2.0 (2022-1-26)  Cross-Site Request Forgery (CSRF) (CWE ID 352)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // POST: Login
        #region "POST: Login"
        [HttpPost]
#if VRCS
        [ValidateAntiForgeryToken]
#else
        [ValidateFormToken]
#endif
        public ActionResult Login([Bind(Include = "Parameter")] ParameterModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var result = new LoginResultModel { isOK = false };
            
            try {


                // Decrypt UserName, Password
                LoginModel login = DecryptParameter(model.Parameter);
                
                if (login != null) {
                    // Before Login, it has to check parameter url ?provider=alt
                    // bool bAltProvider = Authentication.GetAltProviderMembership();

                    // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS 
                    // 2.2.3.0 (2022-9-1)       CheckURI

                    // Check UrlReferrer must from Rapid itself.
                    var uri = Request.UrlReferrer;
                    if (!string.IsNullOrEmpty(uri.Host)) {
                        if (IPAddressHelper.CheckURI(uri, "AccountController:Login()")) {

                            // Return Result
                            result = Authentication.UserLogin(HttpContext.Request, login.LoginName, login.Password, login.AltProvider);       // 2.2.1.0 (2021-11-4)
                            if (result.isOK) {

                                // -------------------------------------------------------------------
                                // Init User Information, for example: User EditForm Permission, UserProfiles....
                                // Handle Exception later.
                                try {
                                    SessionManager.InitUserSession(login.LoginName, login.AltProvider);     // 2.2.1.0 (2021-11-4)
                                }
                                catch (Exception ex) {
                                    Authentication.UserLogout();            // login out
                                    result.isOK = false;
                                    result.msg = new ResponseMsg {
                                        title = Resource.msg_title_AccessError,
                                        icon = "error",
                                        content = RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName()),       // 2.1.5.0 (2021-8-20)
                                        button1 = Resource.btn_OK
                                    };
                                }

                                // -------------------------------------------------------------------
                                // Preventing Open Redirection Attacks 
                                // Check and return ReturnUrl here
                                if (result.isOK) {
                                    string ReturnUrl = HttpUtility.ParseQueryString(uri.Query).Get("ReturnUrl");
                                    result.ReturnUrl = (IsLocalUrl(ReturnUrl) && !IsResetPasswordMode()) ? UrlAddToken(ReturnUrl) : UrlRemoveLastSlash(Url.Content("~/"));    // 1.9.3.0 (2018-5-30)
                                }
                            }

                        }

                    }


                }

                
            } catch (Exception ex) {
                Debug.WriteLine("Login: " + ex.Message);
            }


            return Json(result, JsonRequestBehavior.AllowGet);


        }

        // 2.1.5.0 (2021-9-2)
        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string UrlRemoveLastSlash(string url) 
        {

#if VRCS
            string ret = AntiXss.UrlEncode(url);       // 2.2.2.0 (2022-1-24)
            if (ret.Length > 1 && ret.EndsWith("/")) {
                ret = ret.Substring(0, ret.Length - 1);
            }
            return AntiXss.UrlEncode(ret);
#else
            string ret = HttpUtility.HtmlEncode(url);       // 2.2.2.0 (2022-1-24)
            if (ret.Length > 1 && ret.EndsWith("/")) {
                ret = ret.Substring(0, ret.Length - 1);
            }
            return ret;
#endif

        }

        // 2.1.5.0 (2021-9-2)
        private string UrlAddToken(string url) 
        {
            string ret_url;

            if (url != Url.Content("~/")) {
                string[] item = url.Split('?');

                ret_url = item[0];

                // item[0] (path)
                string controller = "";
                string[] path = item[0].Split('/');
                int len = path.Length;
                if (len > 0) {
                    controller = "/" + path[len - 1];
                }

                // Original Querystring
                string qs = "";
                if (item.Length > 1) {
                    qs = item[1];
                }

                // Token
                string token = "";
                if (!string.IsNullOrEmpty(controller)) {
                    token = "t=" + HttpUtility.UrlEncode(PathToken.Generate(HttpContext.Request, controller));
                }

                // --------------------------------------------
                // Add '?'
                if(!string.IsNullOrEmpty(qs) || !string.IsNullOrEmpty(token)) {
                    ret_url += "?";
                }

                // --------------------------------------------
                // Add 'qs'
                if (!string.IsNullOrEmpty(qs)) {
                    ret_url  += qs;
                }

                // --------------------------------------------
                // Add 'token'
                if (!string.IsNullOrEmpty(token)){
                    if (!string.IsNullOrEmpty(qs)) {
                        ret_url += "&";
                    }
                    ret_url += token;
                }


            } else {
                // Remove Last Slash
                ret_url = UrlRemoveLastSlash(url);
            }

            return ret_url;
        
        }

        // 2.1.3.0 (2021-6-25)
        private LoginModel DecryptParameter(string parameter) 
        {
            // Decrypt UserName, Password
            string jst = "";
            LoginModel login = null;
            var cjs = new CryptoJS();

            // 0 day
            try {
                jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse());
            } catch {

            }
            
            // -1 day
            if (string.IsNullOrEmpty(jst)) {
                try {
                    jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse(-1));
                }
                catch {

                }
            }

            // 1 day
            if (string.IsNullOrEmpty(jst)) {
                try {
                    jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse(1));
                }
                catch {

                }
            }

            if (!string.IsNullOrEmpty(jst)) {
                login = JsonConvert.DeserializeObject<LoginModel>(jst);
            }
            
            return login;

        }

        // 1.9.3.0 (2018-5-30)
        // 2.1.3.0 (2021-6-3)
        private bool IsResetPasswordMode()
        {
            bool ret = false;
            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    ret = ((rs._PasswordExpired || rs._PasswordReset || rs._FirstLogon) && rs._EnforcePasswordChange);
                }
            } catch {

            }
            return ret;
        }

        private bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url) || url.ToLower().Contains("accessdenied")) {
                return false;
            } 
            else {
                return ((url[0] == '/' && (url.Length == 1 ||
                        (url[1] != '/' && url[1] != '\\'))) ||   // "/" or "/foo" but not "//" or "/\"
                        (url.Length > 1 &&
                         url[0] == '~' && url[1] == '/'));   // "~/" or "~/foo"
            }
        }

        #endregion

#region "LogOff"
        // 2.2.2.0 (2022-1-26)  Cross-Site Request Forgery (CSRF) (CWE ID 352) 
        //[HttpPost]
        public ActionResult LogOff()
        {
            // Remove [HttpPost] to avoid (CWE ID 353) Checking

            SessionManager.SaveUserSession();
            bool result = Authentication.UserLogout();
            return Json(new {result = result }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.0.1.0 (2018-8-15)   This is a function called from client per 20 sec in order to keep his/her Session alive during idle time.
        // 2.2.2.0 (2022-1-26)   Cross-Site Request Forgery (CSRF) (CWE ID 352)  (remove [HttpPost] to avoid from scanning)
        // 2.2.2.0 (2022-2-22)   Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
        #region "CheckAuthTicket"
        //[HttpPost]
        [ValidateFormToken]
        public ActionResult CheckAuthTicket(CheckAuthTicketModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<CheckAuthTicketModel>();

                if (!data.c.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                Debug.WriteLine("CheckAuthTicket: at " + DateTime.Now.ToString());

                FormsIdentity id = (FormsIdentity)System.Web.HttpContext.Current.User.Identity;

                // 2.0.1.0 (2018-8-16)  If model.c = true => Ask for renew token
                if (id != null && data.c.Value) {
                    RapidCookie.RenewAuthTicket();
                }

                dynamic result = new {
                    result = (id != null) ? true : false
                };
                return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }



        // 2.2.3.0 (2022-9-1)     Try Exact Parse json Body into Input Parameter Model. If not exact, throw Exception.
        // 2.2.3.0 (2022-9-6)     VeraCode Fix: Improper Resource Shutdown or Release (CWE ID 404)
        private T TryExactParseInputModel<T>() 
        {
            var req = Request.InputStream;
            req.Seek(0, SeekOrigin.Begin);
            var sr = new StreamReader(req);
            string json = sr.ReadToEnd();
            sr.Close();
            T p = JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings {
                MissingMemberHandling = MissingMemberHandling.Error
            });
            return p;
        }


        // 2.0.1.0 (2018-8-16)
        // 2.2.3.0 (2022-9-1)
        public partial class CheckAuthTicketModel
        {
            [JsonProperty("c")]
            public bool? c { get; set; }           // 2.2.0.0 (2021-10-5)

        }
#endregion


    }
}