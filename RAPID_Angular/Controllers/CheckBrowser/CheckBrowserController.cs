using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers.CheckBrowser
{
    public class CheckBrowserController : Controller
    {
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public partial class CheckBrowserModel
        {
            [StringLength(2500)]
            public string param { get; set; }

            //public string ie { get; set; }
            //public string compatible { get; set; }
        }

        // 2.1.4.0 (2021-7-24)  StringQuery Changed
        // 2.2.2.0 (2022-1-21)  Use of Hard-coded Password (CWE ID 259)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public ActionResult Index(CheckBrowserModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string ie = "", compatible = "";
            bool showText = true;
            try {
                var cjs = new CryptoJS();
                string data = cjs.OpenSSLDecrypt(model.param, ConfigurationManager.AppSettings["cjs_pass_code"]);
                if (!string.IsNullOrEmpty(data)) {
                    string[] tmp = data.Split(',');
                    if(tmp.Count() >= 2) {
                        ie = tmp[0];
                        compatible = tmp[1];
                    }
                }
            } catch  {
                showText = false;
            }


            ViewBag.ShowText = showText;

            if (showText) {
                string curr_browser = string.Format(Resource.str_CheckBrowser_Version_IE, ie);
                if (compatible.ToLower() == "y") {
                    curr_browser = curr_browser + Resource.str_CheckBrowser_CompatibilityMode;
                }
                ViewBag.CurrentBrowser = curr_browser;
                ViewBag.CompatibilityMode = (compatible.ToLower() == "y") ? true : false;
            } else {
                ViewBag.CurrentBrowser = "";
                ViewBag.CompatibilityMode = false;
            }

            


            return View();
        }
    }
}