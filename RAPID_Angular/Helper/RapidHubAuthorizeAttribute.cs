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
using System.Web.Configuration;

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

                // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS
                // Check Host Header
                if (request != null) {
                    if(request.Headers != null) {
                        string host = request.Headers["Host"];
                        if(!string.IsNullOrWhiteSpace(host))
                            ret = IPAddressHelper.CheckIPAddress(host, "RapidHubAuthorizeAttribute:AuthorizeHubConnection()");
                    }
                }

                // 2.2.3.0 (2022-9-1)       CheckURI
                // Check Referer Header
                if (ret) {
                    if (request.Headers != null) {
                        string referer = request.Headers["Referer"];
                        if(referer != null) {
                            var uri = new Uri(referer);
                            ret = IPAddressHelper.CheckURI(uri, "RapidHubAuthorizeAttribute:AuthorizeHubConnection()");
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
                            // 2.2.0.0 (2021-9-23)
                            // Verify session_id
                            var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                            if (sessionSection != null) {
                                var cookies = request.Cookies[sessionSection.CookieName];
                                if (cookies.Value != result.session_id) {
                                    result.isOK = false;
                                }
                            } else {
                                ret = false;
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