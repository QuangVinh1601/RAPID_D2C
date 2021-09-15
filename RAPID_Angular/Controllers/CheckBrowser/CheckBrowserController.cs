using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers.CheckBrowser
{
    public class CheckBrowserController : Controller
    {
        public partial class CheckBrowserModel
        {

            public string param { get; set; }

            //public string ie { get; set; }
            //public string compatible { get; set; }
        }

        // 2.1.4.0 (2021-7-24)  StringQuery Changed
        public ActionResult Index(CheckBrowserModel model)
        {
            string ie = "", compatible = "";
            bool showText = true;
            try {
                var cjs = new CryptoJS();
                string data = cjs.OpenSSLDecrypt(model.param, Helper.CJS.pass_code);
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