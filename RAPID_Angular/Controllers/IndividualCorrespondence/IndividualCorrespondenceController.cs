using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.WFC_Correspondences, form_name2 = Permission.WFC_Correspondences)]             
    public partial class IndividualCorrespondenceController : RapidBaseController
    {

        // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(IndividualCorrespondenceModel model )
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {
                // Verify input parameter
                if (!model.id.HasValue || model.id.Value < 0) {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "");
                }

                // Verify Correspondence Permission here...
                if (!SessionManager.CheckPermission(Permission.WFC_Correspondences, CRUD.Update)) {
                    // send them to access denied page
                    var cjs = new CryptoJS();
                    string param = cjs.OpenSSLEncrypt(Request.Path, ConfigurationManager.AppSettings["cjs_pass_code"]);     // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                    var url2 = new UrlHelper(Request.RequestContext);
                    var accessDeniedUrl = url2.Content("~/accessdenied?param=" + HttpUtility.UrlEncode(param));             // 2.1.5.0 (2021-8-19)

                    // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                    var url = new UrlHelper();
                    if (url.IsLocalUrl(accessDeniedUrl)) {
                        return Redirect(accessDeniedUrl);
                    }
                    else {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "");
                    }
                }

                // These 3 ViewBag Variables must be included.
                ViewBag.ControllerName = "IndividualCorrespondence";
                ViewBag.WidgetConfig = LoadConfig();
                ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

                dynamic reminder = null;
                ViewBag.Reminder = (reminder != null) ? JSON_to_BASE64(reminder) : LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)

                ViewBag.policyId = model.id;

                var sv = new StoredProcedure_SV();
                var docs = sv.WS_FindDoc_ByPolicyId(model.id.Value).ToList();
                if (docs.Count > 0) {
                    var doc = docs.FirstOrDefault();

                    // Check CorrType and ProdType  ...

                    ViewBag.correspondenceType = doc.CorrType;
                    ViewBag.productType = doc.ProdType;
                }

                var db = new RL2_Entities();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == model.id).FirstOrDefault();
                ViewBag.policyNumber = pol.PolicyNumber;

                //ViewBag.correspondenceType = model.corr;
                //ViewBag.policyNumber = model.policy;
                //ViewBag.productType = model.prod;
                ViewBag.returnToPolicy = Resource.str_ReturnToPolicyScreen;


                return View();

            } catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "");
            }

           
        }

        // 2.1.3.0 (2021-6-23)
        private string JSON_to_BASE64(string json_str)
        {
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }


        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            dynamic result = new
            {
                formId = "task_event",
                perm = SessionManager.LoadPermission(Permission.WFC_Correspondences, "WFC_CorrespondenceGenerate"),
                //dgc = LoadDgcInfo(),

                permHistories = SessionManager.LoadPermission(Permission.WFC_Correspondences, "WFC_CorrespondenceHistory"),
                dgcHistories = CorrespondenceController.LoadDgcInfo_History(),

                rsx = LoadRsx()

            };
            result = TypeMerger.Merger.Merge(result, basic);
            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion


        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            dynamic corr = new
            {
                status_GenerateCorrespondence_Individual = Resource.status_GenerateCorrespondence_Individual
            };
            rsx = TypeMerger.Merger.Merge(rsx, corr);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        // 2.0.12.0 (2020-4-8)
        // Generate Correspondence (Individual)
        #region "GenerateCorrespondence"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GenerateCorrespondence(int? id)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var sv = new StoredProcedure_SV();

                // Do id verfication again
                try {
                    int count = sv.WS_FindDoc_ByPolicyId(id.Value).ToList().Count();
                }
                catch (InvalidOperationException ex) {
                    Debug.WriteLine("GenerateCorrespondence: {0}.", ParseException(ex, GetMethodName()));        // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error

                    return Json(new {
                        isOK = false,
                        icon = "error",
                        title = Resource.msg_title_Correspondence,
                        content = TextToHtml(Resource.msg_msg_GenerateCorrespondence_Error),        // 2.1.5.0 (2021-9-6)  Pen Test Fix: Application Error  // Display Generic Error Message
                        button1 = Resource.btn_OK

                    }, JsonRequestBehavior.AllowGet);
                }


                Guid guid = new Guid(); // Dummy
                string errmsg = null;
                bool isOK = true;
                try {
                 
                    var rs = SessionManager.Get<RapidSession>("rapid_session");

                    // 2.0.12.0 (2020-4-8)
                    var db = new RL2_Entities();
                    bool pdf_no_pwd = false;
                    if (db.Scr_SystemSetting.Any(c => c.Argument == "WFC_PDFPassword_IndvCorr_Disable" && c.ControlValue == "1")) {
                        pdf_no_pwd = true;
                    }

                    string result = sv.WS_GenerateCorrespondenceIndividual(id.Value, rs._UserId.Value, pdf_no_pwd);
                    if (!Guid.TryParse(result, out guid)) {
                        isOK = false;
                        errmsg = result;
                    }
                }
                catch (Exception ex) {
                    isOK = false;
                    errmsg = ParseException(ex, GetMethodName());
                }

                // -----------------------------------------------------------------------------------------------------
                // Return Value
                if (isOK) {
                    return Json(new {
                        isOK = true,
                        //guid = guid.ToString(),                                                     //  2.1.4.0 (2021-7-13)
                        jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13)
                    }, JsonRequestBehavior.AllowGet);
                }
                else {

                    // Return ActionResult
                    return Json(new {
                        isOK = false,
                        icon = "error",
                        title = Resource.msg_title_Correspondence,
                        content = TextToHtml(errmsg),
                        button1 = Resource.btn_OK

                    }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }


        #endregion


    }
}