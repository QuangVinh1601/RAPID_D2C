using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Diagnostics;
using System.Web.Security;
using RAPID_Angular.Models;
using RAPID_Angular.Hubs;

namespace RAPID_Angular.Helper
{
    public class RapidHubAuthorizeAttribute : AuthorizeAttribute
    {
        // Validate FormAuthetication Cookie
        // true => 200 ; false => 403
        public override bool AuthorizeHubConnection(HubDescriptor hubDescriptor, IRequest request)
        {


            bool ret = false;
            try {

                // Check Host Header
                if(request != null) {
                    if(request.Headers != null) {
                        string host = request.Headers["Host"];
                        ret = IPAddressHelper.CheckIPAddress(host);
                    }
                }

                // Check Referer Header
                if (ret) {
                    if (request.Headers != null) {
                        string referer = request.Headers["Referer"];
                        if(referer != null) {
                            var uri = new Uri(referer);
                            ret = IPAddressHelper.CheckIPAddress(uri.Host);
                        }
                    }
                }


                // Check Form Authentication Ticket
                if (ret) {
                    if (request != null) {
                        if (request.Cookies != null) {
                            string form_cookie_name = FormsAuthentication.FormsCookieName;
                            var cookie_auth = request.Cookies[form_cookie_name];
                            if (cookie_auth != null) {
                                var ticket = FormsAuthentication.Decrypt(cookie_auth.Value);
                                if (ticket != null) {
                                    ret = !ticket.Expired;
                                }
                            }
                        }
                    }
                }
               

                // Check JWT Token (session_id)
                if (ret) {
                    
                    string jwt = request.QueryString["jwt"].ToString();
                    if (!string.IsNullOrEmpty(jwt)) {
                        var result = RapidTaskHub.Verify_SignalR_JWT(jwt);
                        if (result.isOK) {
                            // Verify session_id
                            var cookies = request.Cookies["ASP.NET_SessionId"];
                            if(cookies.Value != result.session_id) {
                                result.isOK = false;
                            }
                        } else {
                            ret = false;
                        }
                    } else {
                        ret = false;         // uncomment if all task_id removed
                    }
                }

            }
            catch (Exception ex) {
                ret = false;
                Debug.WriteLine("AuthorizeHubConnection(): " + ex.Message);
            }
            return ret;

            // return base.AuthorizeHubConnection(hubDescriptor, request);
        }


    }
}