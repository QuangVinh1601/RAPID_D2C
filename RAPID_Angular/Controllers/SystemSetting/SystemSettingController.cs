using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.SystemSettings, form_name2 = Permission.SystemSettings, internal_access = true)]
    public partial class SystemSettingController : RapidBaseController
    {
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(SystemSettingModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "SystemSetting";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // 2.0.8.0 (2019-7-15)
            string reserve_value = string.Empty;
            Customize_ViewBagReserve(ref reserve_value, data);
            ViewBag.ReserveValue = reserve_value;           

            return View();
        }

        // 2.0.8.0 (2019-7-15)
        partial void Customize_ViewBagReserve(ref string value, SystemSettingModel data);


        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.SystemSettings);
            dynamic result = new
            {
                perm = perm,
                dgc = LoadDgcInfo(),
                rsx = LoadRsx()
            };

            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {
            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Argument, binding="Argument", width="250", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_Value, binding="ControlValue", width="300", readOnly= SessionManager.CheckPermission(Permission.SystemSettings, CRUD.Update) ? "false" : "true" },
                new dgcInfo { order=3, header=Resource.dgc_Description, binding="Description", width="800", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=5, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Revise Order and Width based on UserProfile
            SetDgcOrder_Width(ref dgci, Permission.SystemSettings);

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "Page"
        [ValidateFormToken]
        public ActionResult Page()
        {
            try {
                var db = new RL2_Entities();
                var data = db.Scr_SystemSetting.OrderBy(c => c.Argument).ToList();
                DoEncryptTextFieldList(data);                       // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                var scr = new {
                    data = data,
                    paging = Paging.Calc(1, data.Count),            //  Although there is no paging control show, that is to standarize format 
                    qry = Resource.tooltip_AllRecords
                };

                return new ContentResult { Content = JsonSerialization(scr), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(IEnumerable<Scr_SystemSetting> data)
        {

            DoDecryptTextFieldList(data);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                foreach(var r in data) {
                    if (r.isEdited) {
                        if (string.IsNullOrWhiteSpace(r.ControlValue)) {
                            r.ControlValue = string.Empty;
                        }
                        r.UpdatedBy = rs._UserName;
                        db.Entry(r).State = EntityState.Modified;
                    }
                }

                db.SaveChanges();
            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_SystemSetting,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}