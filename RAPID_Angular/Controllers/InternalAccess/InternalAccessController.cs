using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public class InternalAccessController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-19)  StringQuery Changed
        [Authorize]
        public ActionResult Index(ParamModel model)
        {
            // These 3 ViewBag Variables must be included.
            ViewBag.ControllerName = "InternalAccess";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)


            string module = "";
            try {
                var cjs = new CryptoJS();
                string data = cjs.OpenSSLDecrypt(model.param, Helper.CJS.pass_code);
                if (!string.IsNullOrEmpty(data)) {
                    string[] tmp = data.Split(',');
                    if (tmp.Count() >= 1) {
                        module = tmp[0];
                    }
                }
            }
            catch (Exception ex) {
            }


            string module_name = "RaPID";
            if (!string.IsNullOrWhiteSpace(module)) {
                string path = module.Split('/').Last();
                module_name = MenuItem.PathToMenuName(path);
               // module_name = path;
            }
            ViewBag.ModuleName = module_name;
            //ViewBag.ModuleName = module;

            //// 2.1.4.0 (2021-6-7)
            //var rs = SessionManager.Get<RapidSession>("rapid_session");
            //if (rs != null) {
            //    string desc = string.Format(Resource.str_AccessDenied_ProcDesc, module_name, module);
            //    LogFile.WriteSearchQuery(rs._SessionId, rs._UserId.Value, Resource.str_AccessDenied, desc);
            //}

            return View();
        }
    }
}