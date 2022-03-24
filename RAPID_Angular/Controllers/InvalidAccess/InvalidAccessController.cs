using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public class InvalidAccessController : RapidBaseController
    {
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public ActionResult Index(ParamModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if (string.IsNullOrEmpty(model.param)) throw new ArgumentNullException();

                // These 3 ViewBag Variables must be included.
                ViewBag.ControllerName = "InvalidAccess";
                ViewBag.WidgetConfig = LoadConfig();
                ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

                string area = "";
                string module = "";
                int error_code = 0;

                var cjs = new CryptoJS();
                string data = cjs.OpenSSLDecrypt(model.param, ConfigurationManager.AppSettings["cjs_pass_code"]);   // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                if (!string.IsNullOrEmpty(data)) {
                    string[] tmp = data.Split('|');
                    if (tmp.Count() >= 3) {
                        area = tmp[0];
                        module = tmp[1];
                        Int32.TryParse(tmp[2], out error_code);
                    }
                }

                string title = Resource.str_URL_Invalid;
                if (area == "Token") {
                    if ((PathToken.ErrorCode)error_code == PathToken.ErrorCode.EXP_Expired)
                        title = Resource.str_URL_Token_Expired;
                    else if ((PathToken.ErrorCode)error_code == PathToken.ErrorCode.Token_Null)
                        title = Resource.str_URL_Token_Missing;
                    else 
                        title = Resource.str_URL_Token_Invalid;
                }
                ViewBag.Title = title;


                string module_name = "RaPID";
                if (!string.IsNullOrWhiteSpace(module)) {
                    string path = module.Split('/').Last();
                    module_name = MenuItem.PathToMenuName(path);
                }
                ViewBag.Description = string.Format(Resource.str_URLTokenInvalid_Desc, module_name);               


                return View();

            } catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
    }
}