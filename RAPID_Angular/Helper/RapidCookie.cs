using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Security;
using System.Web.Configuration;

namespace RAPID_Angular.Helper
{
    // 1.9.9.0  (2018-8-8)  Handle Cookies for Rapid Application
    public partial class RapidCookie
    {

        // 2.0.1.0 (2018-8-14)  Set Cookie Time Stamp for Form Authenication Sliding Expiration = false
        public static void SetTimeStamp(HttpContextBase httpContext = null, DateTime ? utc_date = null)
        {

            try {

                HttpResponseBase response = (httpContext == null) ? new HttpResponseWrapper(HttpContext.Current.Response) : httpContext.Response;
                if (response != null && !FormsAuthentication.SlidingExpiration) {


                    if (!utc_date.HasValue)
                        utc_date = DateTime.Now.ToUniversalTime();

                    // Remove Old Cookie if exists
                    if (response.Cookies.AllKeys.Contains(RapidConst.COOKIES_TIME_STAMP)) {
                        response.Cookies.Remove(RapidConst.COOKIES_TIME_STAMP);
                    }

                    // Add New Cookie
                    string pwd = null;
                    //var sessionStateSection = new SessionStateSection();
                    //if (!string.IsNullOrWhiteSpace(sessionStateSection.CookieName)) {
                    //    if (response.Cookies.AllKeys.Contains(sessionStateSection.CookieName)) {
                    //        pwd = response.Cookies.Get(sessionStateSection.CookieName).Value;
                    //    }
                    //}

                    var cookie = new HttpCookie(RapidConst.COOKIES_TIME_STAMP);
                    cookie.Value = RapidEncrypt.EncryptKey(utc_date.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"), pwd);
                    cookie.HttpOnly = true;                             // 2.2.0.0 (2021-9-18)  
                    cookie.SameSite = SameSiteMode.Strict;              // 2.2.0.0 (2021-9-18)

                    //if (httpContext != null)
                    //    Debug.WriteLine("*TimeStampCookie: " + cookie.Value);

                    response.Cookies.Add(cookie);

                }

            } catch (Exception ex) {
                Debug.WriteLine("RapidCookie.SetTimeStamp:" +  ex.Message);

            }

          

        }

        public static DateTime? GetTimeStamp(HttpContextBase httpContext = null)
        {
            DateTime? utc_date = null;

            try {

                HttpRequestBase request = (httpContext == null) ? new HttpRequestWrapper(HttpContext.Current.Request) : httpContext.Request;
                if (request != null) {
                    var cookie = request.Cookies[RapidConst.COOKIES_TIME_STAMP];
                    if (cookie != null) {
                        string value = cookie.Value;
                        if (!string.IsNullOrEmpty(value)) {
                            utc_date = DateTime.ParseExact(RapidEncrypt.DecryptKey(value), 
                                                           "yyyy-MM-ddTHH:mm:ss.fffZ", 
                                                           CultureInfo.InvariantCulture).ToUniversalTime();
                        }
                    }
                }

            }
            catch (Exception ex) {
                Debug.WriteLine("RapidCookie.GetTimeStamp:" + ex.Message);

            }

            return utc_date;

        }


        // As it cannot access Current User Session by SignalR, we have to set Extra Timeout as silverlight version for doing Task 
        // 2.0.1.0 (2018-8-12) Check Time stamp from Form Authenication Ticket and renew ticket if Form Authenication slidingExpiration = false
        public static void RenewAuthTicket(HttpContextBase httpContext = null, bool isExtendExpire = false, bool isForcedRenew = false)
        {

            try {

                // Renew ticket if Form Authenication slidingExpiration = false
                if (!FormsAuthentication.SlidingExpiration) {

                    // Get Current HttpContext if not pass
                    if (httpContext == null) {
                        httpContext = new HttpContextWrapper(HttpContext.Current);
                    }

                    if (httpContext != null) {

                        // 2.0.1.0 (2018-8-12) Check Time stamp from Form Authenication Ticket
                        HttpCookie cookie = httpContext.Request.Cookies[FormsAuthentication.FormsCookieName];
                        if (cookie != null) {

                            var ticket = FormsAuthentication.Decrypt(cookie.Value);

                            DateTime? time_stamp = ticket.IssueDate;
                            DateTime? curr_date = DateTime.Now;

                            bool isTimeOut = false;
                            if (time_stamp.HasValue) {
                                TimeSpan diff = curr_date.Value.Subtract(time_stamp.Value);
                                if (diff.TotalSeconds > 60.0) {
                                    isTimeOut = true;
                                }
                            }


                            if (isTimeOut || isForcedRenew) {
                               
                                Debug.WriteLine("**Expired : " + ticket.Expired);
                                Debug.WriteLine("**Current Date: " + DateTime.Now.ToString());
                                Debug.WriteLine("**Expiration Date: " + ticket.Expiration);


                                // Find Ticket TimeOut Value
                                double tckTimeOut = (isExtendExpire) ? 240.0 : 30.0;            // Default 30 min (normal) 240 min (extra)
                                if (!isExtendExpire) {
                                    Type formAuthType = typeof(FormsAuthentication);
                                    FieldInfo field = formAuthType.GetField("_Timeout", BindingFlags.Static | BindingFlags.NonPublic);
                                    if (field != null) {
                                        tckTimeOut = Convert.ToDouble(field.GetValue(null));
                                    }
                                }
                                else {
                                    var db = new RL2_Entities();
                                    string e_to = db.Scr_SystemSetting.Where(c => c.Argument == "Extra_TimeOut").Select(c => c.ControlValue).FirstOrDefault();
                                    if (!string.IsNullOrEmpty(e_to)) {
                                        tckTimeOut = double.Parse(e_to);
                                    }
                                }

                                // Renewal Authenication Ticket
                                var ticket_new = new FormsAuthenticationTicket(ticket.Version, ticket.Name, DateTime.Now, DateTime.Now.AddMinutes(tckTimeOut), ticket.IsPersistent, ticket.UserData, ticket.CookiePath);
                                string ticket_enc = FormsAuthentication.Encrypt(ticket_new);
                                cookie.Value = ticket_enc;
                                cookie.HttpOnly = true;                             // 2.2.0.0 (2021-9-18)  
                                cookie.SameSite = SameSiteMode.Strict;              // 2.2.0.0 (2021-9-18)
                                httpContext.Response.SetCookie(cookie);
                                Debug.WriteLine("-- ** New Expiration Date: " + ticket_new.Expiration);

                                // Update Time Stamp
                                //  SetTimeStamp(httpContext, utc_date);


                            }

                        }

                    }

                }

            }
            catch (Exception ex) {
                Debug.WriteLine("AuthTicketRenew: " + ex.Message);

            }

        }
    }
}