using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UAParser;
using System.Diagnostics;
using System.Net;

namespace RAPID_Angular.Helper
{
    // 2.1.4.0 (2021-8-9)   Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
    public class CheckBrowserCompatibilityAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {


            // Check HEADER Host IP Address
            if (!IPAddressHelper.CheckIPAddress(filterContext.HttpContext.Request.Headers["Host"])) {
                filterContext.HttpContext.Response.StatusCode = 400;
                filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return;
            }


            // -----------------------------------------------------------------------
            // Using  ua-parser to find Client OS Version, Browser Name and Version , Device
            // Reference : http://www.uaparser.org/
            var uaParser = Parser.GetDefault();
            ClientInfo ci = uaParser.Parse(HttpContext.Current.Request.UserAgent);


            //var cjs2 = new CryptoJS();
            //string test = "10,y";
            //string test1 = HttpUtility.UrlEncode(cjs2.OpenSSLEncrypt(test, CheckBrowser.pass_code));
            //Debug.WriteLine("encrpt:" + test1);

            // 2.1.3.0 (2021-7-13)  ci.UserAgent => ci.UA
            // 2.1.4.0 (2021-7-24)  querystring changed
            // Detect for IE 11 or below
            if (ci.UA.Family == "IE") {
                try {
                    int major_ver = Int32.Parse(ci.UA.Major);
                    if(major_ver < 11) {

                        string ver = ci.UA.Major + ((!string.IsNullOrWhiteSpace(ci.UA.Minor)) ? "." + ci.UA.Minor : "");
                        var url = new UrlHelper(filterContext.RequestContext);

                        string compatible = "n";
                        string[] tridents = {
                            "Trident/7.0",
                            "Trident/6.0",
                            "Trident/5.0",
                            "Trident/4.0"
                        };
                        if (ci.String.Contains("MSIE 7.0") && tridents.Any(c => ci.String.Contains(c))) {
                            compatible = "y";
                        }


                        //string compatible = (ci.String.Contains("compatible;")) ? "y" : "n";

                        var cjs = new CryptoJS();
                        string data = ver + ',' + compatible;
                        string param = cjs.OpenSSLEncrypt(data, CJS.pass_code);
                        string path = "~/checkbrowser?param=" + HttpUtility.UrlEncode(param);


                        string checkBrowserUrl = url.Content(path);
                        SetResponseCache(filterContext.HttpContext.Response);           // 2.2.0.0 (2021-9-24)
                        filterContext.HttpContext.Response.Redirect(checkBrowserUrl, true);

                    }

                }
                catch (Exception ex){
                    Debug.WriteLine("CheckBrowserCompatibility: " + ex.Message);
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