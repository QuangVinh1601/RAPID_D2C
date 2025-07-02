using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Web.Helpers;
using RAPID_Angular.Models;
using System.Globalization;
using System.Web.Security;

namespace RAPID_Angular.Helper
{
    // 1.9.9.0 (2018-8-7)  
    // 1)  Check TimeStamp in Cookies
    // 2)  Renew Form Authenication Ticket
    public class ValidateFormToken : FilterAttribute, IAuthorizationFilter
    {
        private const string KEY_NAME = "__RequestVerificationToken";

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            try {
                // 2.1.4.0 (2021-8-9)       Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
                // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS
                // Check HEADER Host IP Address
                string host = filterContext.HttpContext.Request.Headers["Host"];
                if (!string.IsNullOrEmpty(host)) {
                    if (!IPAddressHelper.CheckIPAddress(host, "ValidateFormToken:OnAuthorization()")) {
                        throw new HttpAntiForgeryException("Arbitrary Host Header Found");
                    }
                }
                

                // --------------------------------------------------------------------------------------------------------------
                // Get Cookies
                var cookies = filterContext.HttpContext.Request.Cookies;
                if (cookies == null) {
                    throw new HttpAntiForgeryException("Cookies do not exist.");
                }


                //// --------------------------------------------------------------------------------------------------------------
                //// TimeStamp Validate   (if Form authenication Ticket and Timestamp co-exist )
                //if (cookies.AllKeys.Any(c => c.Contains(FormsAuthentication.FormsCookieName))) {
                //    if (!cookies.AllKeys.Any(c => c.Contains(RapidConst.COOKIES_TIME_STAMP))) {
                //        throw new HttpAntiForgeryException(string.Format("Cookies do not contain {0}", RapidConst.COOKIES_TIME_STAMP));
                //    }
                //    else {
                //        string cookieTimeStamp = cookies.Get(RapidConst.COOKIES_TIME_STAMP).Value;
                //        if (!string.IsNullOrEmpty(cookieTimeStamp)) {

                //            DateTime utc_date = DateTime.ParseExact(RapidEncrypt.DecryptKey(cookieTimeStamp),
                //                                           "yyyy-MM-ddTHH:mm:ss.fffZ",
                //                                           CultureInfo.InvariantCulture).ToUniversalTime();
                //            DateTime utc_now = DateTime.UtcNow;
                //            TimeSpan diff = utc_now.Subtract(utc_date);
                //            if (diff.TotalHours >= 24.0) {
                //                throw new HttpAntiForgeryException(string.Format("Cookie '{0}' value is expired.", RapidConst.COOKIES_TIME_STAMP));
                //            }

                //        }
                //        else {
                //            throw new HttpAntiForgeryException(string.Format("Cookie '{0}' value is null.", RapidConst.COOKIES_TIME_STAMP));
                //        }
                //    }
                //}


                // -----------------------------------------------------------------------------------------------------------------
                // AntiForgery Validate

                // Get Cookie Token
                string COOKIES_KEY_NAME = cookies.AllKeys.Where(c => c.Contains(AntiForgeryConfig.CookieName)).FirstOrDefault(); // 1.9.50 (2018-6-12)
                if (string.IsNullOrEmpty(COOKIES_KEY_NAME)) {
                    throw new HttpAntiForgeryException(string.Format("Cookies do not contain {0}", COOKIES_KEY_NAME));
                }
                string cookieToken = cookies.Get(COOKIES_KEY_NAME).Value;

                // Get Form Token
                string formToken = filterContext.RequestContext.HttpContext.Request.Headers.Get(KEY_NAME);
                if (formToken == null) {
                    throw new HttpAntiForgeryException(string.Format("Header does not contain {0}", KEY_NAME));
                }

                AntiForgery.Validate(cookieToken, formToken);

                // 2.0.0.0 (2018-8-9)   No Form Authenication Ticket Renewal
                // -----------------------------------------------------------------------------------------------------------------
                // If Pass all Validations, check whenever Form Authenication Ticket should be renewed expect / Account / CheckAuthTicket
                if (!filterContext.HttpContext.Request.CurrentExecutionFilePath.Contains("/Account/CheckAuthTicket")) {
                    RapidCookie.RenewAuthTicket(filterContext.HttpContext);
                }


                //Debug.WriteLine("Action: " + filterContext.HttpContext.Request.CurrentExecutionFilePath);

            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                filterContext.Result = new HttpStatusCodeResult(403);
            }
            

        }



    }
}