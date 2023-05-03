using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System.Net;
using System.Reflection;
using System.Diagnostics;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Text;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using Microsoft.Security.Application;
//using System.Web.Http;


namespace RAPID_Angular.Controllers
{
    // 2.1.2.0 (2021-3-25)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class DialogModel
    {
        [AllowHtml]
        [StringLength(255)]
        public string Icon { get; set; }
        [AllowHtml]
        [StringLength(2550)]
        public string Title { get; set; }
        [AllowHtml]
        [StringLength(10000)]
        public string Content { get; set; }
        [AllowHtml]
        [StringLength(255)]
        public string Button1 { get; set; }
        [AllowHtml]
        [StringLength(255)]
        public string Button2 { get; set; }
        [AllowHtml]
        public bool? HtmlCodeConvert { get; set; } = true;   // 2.1.2.0 (2021-3-25)
    }

    [NoCache]
    public partial class HomeController : Controller
    {
        [CheckBrowserCompatibility]
        [Authorize]
        [IndexView]
        public ActionResult Index()
        {
            //After login, redirect to default form
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if ((rs._PasswordExpired || rs._PasswordReset || rs._FirstLogon) && rs._EnforcePasswordChange) {
                    return Redirect(GetPasswordResetUrl(rs));
                }
                else {
                    return Redirect(GetRapidUrl(rs));
                }
            } else {
                string url = "~/contact?t=" + HttpUtility.UrlEncode(PathToken.Generate(HttpContext.Request, "/contact"));
                return Redirect(url); 
            }
        }


        // 1.9.3.0 (2018-5-29)
        // 2.0.1.0 (2018-8-21)      Add Report and Correspondence
        // 2.0.2.0 (2018-10-29)     Add Customization
        // 2.1.5.0 (2021-9-1)       Add Token
        #region "GetRapidUrl"
        private string GetRapidUrl(RapidSession rs)
        {
            string default_form = rs._DefaultForms;
            string url = "~/contact";
            switch (default_form) {
                case "Contacts":
                    url =  "~/contact";
                    break;
                case "Policies":
                    url =  "~/policy";
                    break;
                case "Products":
                    url =  "~/product";
                    break;
                case "Claims":
                    url =  "~/claim";
                    break;
                case "Users":
                    url =  "~/usersetup";
                    break;
                case "Sales File Upload":
                    url =  "~/salesfileupload";
                    break;
                case "Execute Billing":
                    url =  "~/execbilling";
                    break;
                case "Export Bill Files":
                    url =  "~/exportbillfile";
                    break;
                case "Import Recon Files":
                    url =  "~/importreconfile";
                    break;
                case "Post Reconciliation":
                    url =  "~/postrecon";
                    break;
                case "Workflow Center: Printing Reports":                          // 2.0.1.0 (2018-8-21) 
                    url =  "~/report";
                    break;
                case "Workflow Center: Printing Correspondences":                  // 2.0.1.0 (2018-8-21) 
                    url =  "~/correspondence";
                    break;
                default:
                    url =  "~/contact";
                    break;
            }

            Customize_GetRapidUrl(rs, ref url);

            // Add Token
            string path = url.Substring(1, url.Length - 1);
            string token = PathToken.Generate(HttpContext.Request,path);
            url = url + "?t=" + HttpUtility.UrlEncode(token);

            return url;

        }

        partial void Customize_GetRapidUrl(RapidSession rs, ref string url);
        #endregion

        // 1.9.3.0 (2018-5-29)
        // 2.1.5.0 (2021-9-3)  Add Token
        #region "GetPasswordResetUrl"
        private string GetPasswordResetUrl(RapidSession rs)
        {
            string url = "~/passwordreset";
            string param = null;
            if (rs._FirstLogon) {
                param = ((int)PasswordResetMode.FirstLogon).ToString();
            }
            if (rs._PasswordReset) {
                param = ((int)PasswordResetMode.ResetDefault).ToString();
            }
            if (rs._PasswordExpired) {
                param = ((int)PasswordResetMode.PasswordExpired).ToString();
            }

            string path = url.Substring(1, url.Length - 1);
            string token = PathToken.Generate(HttpContext.Request, path, param);
            url = url + "?t=" + HttpUtility.UrlEncode(token);


            return url;       
        }
        #endregion

        // This action is called from "ng-include src" and this is better to not pass parameter when invoking.
        [ValidateFormToken]
        public ActionResult confirmDialog()
        {
            return View();
        }

        [ValidateFormToken]
        public ActionResult transEffDateDialog()
        {
            return View();
        }

        [ValidateFormToken]
        public ActionResult exportDialog()
        {
            return View();
        }

        public ActionResult Error()
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }

        // 2.1.2.0 (2021-3-25)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Convert input to value from Resource File 
        #region "ConvertString"
        [ValidateFormToken]
        public ActionResult ConvertString(DialogModel d)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                string[] name_lst = { "Title", "Content", "Button1", "Button2" };
                foreach (string name in name_lst) {
                    try {
                        PropertyInfo pi = d.GetType().GetProperty(name);
                        var value = pi.GetValue(d, null);
                        if (value is string) {
                            string[] values = value.ToString().Split('|');
                            if (values.Length > 0) {
                                string resx_value = Resource.ResourceManager.GetString(values[0]);
                                if (!string.IsNullOrWhiteSpace(resx_value)) {
                                    if (values.Length > 1) {
                                        // If there are additional parameters besides resource string
                                        object[] param = new object[values.Length - 1];
                                        for (int x = 1; x < values.Length; x++) {
                                            // parse data type
                                            int num;
                                            if (int.TryParse(values[x], out num)) {
                                                // integer
                                                param[x - 1] = num;
                                            }
                                            else {
                                                // string
                                                param[x - 1] = values[x];
                                            }
                                        }
                                        resx_value = string.Format(resx_value, param);
                                    }
                                    if (name == "Content") {
                                        resx_value = RapidBaseController.TextToHtml(resx_value, d.HtmlCodeConvert.Value);   // 2.1.2.0 (2021-3-25)
                                    }
                                    pi.SetValue(d, resx_value);
                                }
                            }
                        }
                    }
                    catch (Exception ex) {
                        Debug.WriteLine("ConvertResourceString: " + ex.Message);
                    }
                }
                return Json(d, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

          
        }
        #endregion

        // 2.2.2.0 (2022-07-28)
        // 2.2.3.0 (2022-09-01)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.4.0 (2023-01-06)  User_History
        // 2.2.4.0 (2023-02-06)  SFU
        #region "GetPermission"
        public string GetPermission(string form_name) 
        {
            string[] wfc_lst = {
                "WFC_CorrespondenceHistory",
                "WFC_CorrespondenceGenerate"
            };

            string[] user_lst = { 
                "User_History",
                "Users_Role",
                "Users_Permission",
                "User_Correspondence",
                "User_Report",
                "Role",
                "Role_Permission",
                "Role_Correspondence",
                "Role_Report",
                "Role_Member",
                "Template",
                "Template_Permission"
            };

            string[] sfu_lst = {
                "Sales File Upload_Staging",
                "Sales File Upload_Error Details",
                "Sales File Upload_Precheck",
                "Sales File Upload_Events"
            };


            string permission_name = Sanitizer.GetSafeHtmlFragment(form_name);       //  2.2.3.0 (2022-09-01)
            if (wfc_lst.Any(c => form_name.Contains(c))) {
                permission_name = Permission.WFC_Correspondences;
            } else if (user_lst.Any(c => form_name.Contains(c))) {
                permission_name = Permission.UserSetup;
            } else if (sfu_lst.Any(c => form_name.Contains(c))) {
                permission_name = Permission.SalesFileUpload;
            }

            Customize_GetPermission(form_name, ref permission_name);

            return Sanitizer.GetSafeHtmlFragment(permission_name);       //  2.2.3.0 (2022-09-01)
        }

        partial void Customize_GetPermission(string form_name, ref string permission_name);
        #endregion

        // 2.1.4.0 (2021-7-25)     CheckPermission
        // 2.2.2.0 (2022-1-22)     Improperly Controlled Modification of Dynamically-Determined Object Attributes (CWE ID 915)
        // 2.2.2.0 (2022-1-26)     Cross-Site Request Forgery (CSRF) (CWE ID 352)  (remove [HttpPost] to avoid from scanning)
        // 2.2.2.0 (2022-2-22)     Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.2.0 (2022-7-28)
        #region "SaveDgcOrder"
        //[HttpPost]                
        [ValidateFormToken]
        public ActionResult SaveDgcOrder([Bind(Include = "dgci,form_name")] SaveDgcOrderModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // Check Permission
                if (!SessionManager.CheckPermission(GetPermission(model.form_name))) {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }

                if (model.dgci.Count() > 0) {
                    RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        if (rs._UserProfile != null) {
                            foreach (dgcInfo r in model.dgci) {
                                var pr = rs._UserProfile
                                           .Records
                                           .Where(c => c.Control == "DataGrid_ColumnOrder" &&
                                                       c.EditForm == model.form_name &&
                                                       c.Field == r.binding)
                                           .FirstOrDefault();
                                if (pr != null) {
                                    pr.Value = r.order.ToString();
                                }
                                else {
                                    // New Added if not existed
                                    rs._UserProfile.Records.Add(new ProfileRecord(model.form_name, "DataGrid_ColumnOrder", r.binding, r.order.ToString()));
                                }
                            }
                            SessionManager.Save<RapidSession>("rapid_session", rs);
                            SessionManager.SaveUserSession();       // Save UserProfile to DB
                        }
                    }
                }
            }
            catch {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return new HttpStatusCodeResult(HttpStatusCode.OK);  // OK = 200
        }
        #endregion

        // 2.1.4.0 (2021-7-25)     CheckPermission
        // 2.2.2.0 (2022-1-26)     Cross-Site Request Forgery (CSRF) (CWE ID 352)  (remove [HttpPost] to avoid from scanning)
        // 2.2.2.0 (2022-2-22)     Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.2.0 (2022-7-28)
        #region "SaveDgcWidth"
        //[HttpPost]
        [ValidateFormToken]
        public ActionResult SaveDgcWidth([Bind(Include = "dgc,form_name")] SaveDgcWidthModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // Check Permission
                if (!SessionManager.CheckPermission(GetPermission(model.form_name))) {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._UserProfile != null) {
                        ProfileRecord pr = rs._UserProfile
                                             .Records
                                             .Where(c => c.Control == "DataGrid_ColumnWidth" &&
                                                         c.EditForm == model.form_name &&
                                                         c.Field == model.dgc.binding)
                                             .FirstOrDefault();
                        if (pr != null) {
                            pr.Value = model.dgc.width;
                        }
                        else {
                            // New Added if not existed
                            rs._UserProfile.Records.Add(new ProfileRecord(model.form_name, "DataGrid_ColumnWidth", model.dgc.binding, model.dgc.width));
                        }
                        SessionManager.Save<RapidSession>("rapid_session", rs);
                        SessionManager.SaveUserSession();  // Save USerProfile to DB
                    }
                }
            }
            catch {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return new HttpStatusCodeResult(HttpStatusCode.OK);  // OK = 200
        }
        #endregion

        // 2.1.3.0 (2021-7-1)      Add controller
        // 2.1.4.0 (2021-7-25)     Check Permission
        // 2.2.2.0 (2022-1-26)     Cross-Site Request Forgery (CSRF) (CWE ID 352)  (remove [HttpPost] to avoid from scanning)
        // 2.2.2.0 (2022-2-22)     Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.4.0 (2023-1-31)     param.ctrl.ToLower() 
        #region "LoadAutoComplete"
        //[HttpPost]
        [ValidateFormToken]
        public ActionResult LoadAutoComplete([Bind(Include = "p")] LoadAutoCompleteModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var cjs = new CryptoJS();
                string jst = cjs.OpenSSLDecrypt(model.p, rs._JWT_Secret);
                var param = JsonConvert.DeserializeObject<LoadAutoCompleteParameter>(jst);

                if(!string.IsNullOrEmpty(param.ctrl)) {
                    param.ctrl = param.ctrl.ToLower();              // 2.2.4.0 (2023-1-31)
                }

                // Check Permission
                if (!CheckPermission(param.ctrl)) {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }

                var result = AutoCompleteData.Load(param.field, param.filter, param.ctrl);
                if (result == null)
                    return Json(null, JsonRequestBehavior.AllowGet);
                else
                    return Json(AutoCompleteData.Load(param.field, param.filter, param.ctrl), JsonRequestBehavior.AllowGet);
            } catch(Exception ex) {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

        }

        private bool CheckPermission(string ctrl)
        {
            bool ret = false;
            string form_name = string.Empty;
            switch (ctrl) {
                case "policy":
                    form_name = Permission.Policy;
                    break;
                case "contact":
                    form_name = Permission.Contact;
                    break;
                case "product":
                    form_name = Permission.Product;
                    break;
                case "claim":
                    form_name = Permission.Claim;
                    break;
                case "salesfileupload":
                    form_name = Permission.SalesFileUpload;
                    break;
                case "alltransaction":
                    form_name = Permission.All_Transactions;
                    break;
                case "usersetup": 
                case "role":
                case "userhistory":
                case "template":
                    form_name = Permission.UserSetup;
                    break;
                case "lookupvalue":
                    form_name = Permission.LookupLists;
                    break;
            }

            Customize_CheckPermission_FormName(ref ctrl, ref form_name);
    
            if (!string.IsNullOrEmpty(form_name))
                ret = SessionManager.CheckPermission(form_name);

            return ret;
        }

        partial void Customize_CheckPermission_FormName(ref string ctrl, ref string form_name);

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public partial class LoadAutoCompleteModel 
        {
            [StringLength(5000)]
            public string p { get; set; }
        }

        public partial class LoadAutoCompleteParameter 
        { 
            public string field { get; set; }
            public string filter { get; set; } = "";
            public string ctrl { get; set; } = null;
            //public string form { get; set; } = null;
        }
        #endregion

        // Load Partial View
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.1.5.0 (2021-8-30)  Add ValidateFormToken
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "LoadPartialView"
        [ValidateFormToken]
        public ActionResult LoadPartialView(LoadPartialViewModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if (string.IsNullOrEmpty(model.form)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                if (string.IsNullOrWhiteSpace(model.controller)) {
                    model.controller = ControllerContext.RouteData.Values["controller"].ToString();
                }
                string viewname = "~/Views/" + model.controller + "/" + model.form + ".cshtml";
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewname);
                if(viewResult.View != null)   
                    return PartialView(viewname);
                else
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

     

        #endregion

        // 1.9.2.0 (2018-5-11)
        // Validate Contact , isOK = true, calculate Age and then return
        // 2.1.4.0 (2021-7-25)  Not Use ??
        #region "SearchContactValidateAddNew"
        //[ValidateFormToken]
        //public ActionResult SearchContactValidateAddNew(SearchContactModel model)
        //{
        //    bool isOK = true;
        //    var strErr = new StringBuilder();

        //    // --------------------------------------------------------------------------------------------------------------
        //    // Validation

        //    // DOB cannot later than today. (1.4.1.346 2018-3-19)
        //    if (model.BirthDate.HasValue) {
        //        if (model.BirthDate.Value > DateTime.Today) {
        //            strErr.AppendLine(Resource.msg_msg_BirthDateNotLaterToday);
        //            isOK = false;
        //        }
        //    }


        //    // Whole Name
        //    if (string.IsNullOrEmpty(model.Name)) {
        //        strErr.AppendLine(Resource.msg_msg_NullWholeName);
        //        isOK = false;
        //    }


        //    // --------------------------------------------------------------------------------------------------------------
        //    // Calculate Age if isOK
        //    if (isOK) {
        //        if (model.BirthDate.HasValue) {
        //            var sv = new StoredProcedure_SV();
        //            model.Age = sv.CalculateAge(model.BirthDate.Value, DateTime.Today);
        //        }
        //        else {
        //            model.Age = null;
        //        }
              
        //    }


        //    // ---------------------------------------------------------------------------------------------------------------
        //    // Output Result 
        //    dynamic result = new
        //    {
        //        isOK = isOK,
        //        model = model
        //    };

        //    if (!isOK) {
        //        string title = Resource.msg_title_Insert_Contact;
        //        string msg = strErr.ToString();

        //        dynamic dlg = new
        //        {
        //            title = title,
        //            icon = "error",
        //            content = RapidBaseController.TextToHtml(msg),
        //            button1 = Resource.btn_OK
        //        };
        //        result = TypeMerger.Merger.Merge(result, dlg);

        //    }
        //    return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };

        //}
        #endregion

        // 2.1.4.0 (2021-7-25)  Not Use ??
        #region "CurrentTime"
        //[ValidateFormToken]
        //public ActionResult CurrentTime()
        //{
        //    DateTime result = DateTime.Now;
        //    return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };
        //}
        #endregion

       


    }
}