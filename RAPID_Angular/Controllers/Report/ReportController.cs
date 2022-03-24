using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
//using System.Reflection;

using System.Web.Http;
using System.Diagnostics;
using System.Text;
using System.Globalization;
using System.Data.Entity;
using System.Web.Security;
using static RAPID_Angular.Helper.StoredProcedure_SV;
using System.IO;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.WFC_Reports, form_name2 = Permission.WFC_Reports)]
    public class ReportController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "Report";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // Before launch page , delete previous generated reports
            DeletePreviousGeneratedReports();

            return View();
        }

        private void DeletePreviousGeneratedReports()
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var old_files = GetServerPathFileList("ServerReportOutputPath");
            string owner = string.Format("_{0}.", rs._UserId.Value.ToString("0000"));
            DeleteArchiveFiles(old_files.Where(c => c.file_name.Contains(owner) && c.date_modified < DateTime.Today.AddDays(-7)));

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
                perm = SessionManager.LoadPermission(Permission.WFC_Reports),
                rsx = LoadRsx()
            };
            result = TypeMerger.Merger.Merge(result, basic);
            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region "GetSetting"
        [ValidateFormToken]
        public ActionResult GetSetting()
        {

            bool isOK = true;
            string errmsg = string.Empty;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var sv = new StoredProcedure_SV();

            List<Scr_User_Report> lov_rpt_perm = null;
            List<ReportOutputFormat> lov_outputformat = null;
            List<ReportFileName> lov_report = null;

            // -----------------------------------------------------------------------------------------
            // 1) Get Report Permission (if Role Based)
            if (rs._RoleBased) {
                try {
                    var db = new RL2_Entities();
                    lov_rpt_perm = db.Scr_User_Report.Where(c => c.UserId == rs._UserId).ToList();
                }
                catch (Exception ex) {
                    isOK = false;
                    errmsg = ParseException(ex, GetMethodName());
                }
            }


            // ----------------------------------------------------------------------------------------
            // 2) Get Report Name 
            if (isOK) {
                try {
                    var rn = sv.WS_Report_GetFileName();
                    if (!string.IsNullOrWhiteSpace(rn.err_msg)) {
                        isOK = false;
                        errmsg = rn.err_msg;
                    }
                    else {
                        lov_report = new List<ReportFileName>();
                        foreach (string r in rn.lst_rpt) {
                            if (rs._RoleBased) {
                                // Role-based; Compare file name with Report Permission listing
                                string file_name_with_ext = FileUtilities.GetFileName(r);
                                var rpt = lov_rpt_perm.Where(c => c.ReportFile == file_name_with_ext).FirstOrDefault();
                                if (rpt != null) {
                                    lov_report.Add(new ReportFileName { file_name = FileUtilities.GetFileNameWithoutExtension(r), file_name_full = rpt.ReportName });
                                }
                            }
                            else {
                                // Non Role-based; Insert all report names in the report folder
                                lov_report.Add(new ReportFileName { file_name = FileUtilities.GetFileNameWithoutExtension(r), file_name_full = FileUtilities.GetFileNameWithoutExtension(r)});      // 2.0.5.0 (2019-3-12)
                            }
                        }
                    }
                }
                catch (Exception ex) {
                    isOK = false;
                    errmsg = ParseException(ex, GetMethodName());
                }

            }


            // ----------------------------------------------------------------------------------------
            // 3) Get Report Format
            if (isOK) {
                try {
                    var rf = sv.WS_Report_GetOutputFormatList();
                    if (!string.IsNullOrWhiteSpace(rf.err_msg)) {
                        isOK = false;
                        errmsg = rf.err_msg;
                    }
                    else {
                        lov_outputformat = rf.lst_format;
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    errmsg = ParseException(ex, GetMethodName());
                }
            }


            // -------------------------------------------------------------------------------------------
            // Result
            dynamic result = new
            {
                isOK = isOK,
                lov_report = lov_report.OrderBy(c => c.file_name_full).ToList(),        // 2019-3-6
                lov_outputformat = lov_outputformat
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_GenerateReport,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetParameters"
        [ValidateFormToken]
        public ActionResult GetParameters(string file_name = null)
        {
            try {

                if (string.IsNullOrEmpty(file_name)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                bool isOK = true;
                string errmsg = string.Empty;
                var sv = new StoredProcedure_SV();

                List<ReportParameter> lov_parameter = new List<ReportParameter>();

                try {
                    var rp = sv.WS_Report_GetParameters(file_name);
                    if (!string.IsNullOrWhiteSpace(rp.err_msg)) {
                        isOK = false;
                        errmsg = rp.err_msg;
                    }
                    else {

                        foreach (var par in rp.lst_param) {

                            ReportParameter rec = new ReportParameter {
                                parameter_name = par.parameter_name,
                                prompt_text = par.prompt_text,
                                parameter_kind = par.parameter_kind

                            };

                            // List of Default Values
                            var lst = new List<string>();
                            foreach (var r in par.default_values.Split(',')) {
                                string value = r.Trim();
                                if (!string.IsNullOrWhiteSpace(value)) {
                                    lst.Add(value);
                                }
                            }
                            if (rec.parameter_kind == "DateTimeParameter" || rec.parameter_kind == "DateParameter") {
                                DateTime? default_date = null;
                                try {
                                    default_date = DateTime.Parse(par.default_values);
                                }
                                catch (Exception ex) {
                                    Debug.WriteLine("GetParameters: " + ParseException(ex, GetMethodName()));
                                }
                                rec.value = (default_date.HasValue) ? default_date.Value : DateTime.Today;
                            }
                            else if (rec.parameter_kind == "StringParameter" || rec.parameter_kind == "NumberParameter") {

                                rec.is_combobox = (lst.Count > 1) ? true : false;
                                rec.value = (lst.Count >= 1) ? lst[0] : null;
                            }
                            else if (rec.parameter_kind == "BooleanParameter") {
                                rec.value = false;
                                if (lst.Count >= 1) {
                                    rec.value = (lst[0].ToLower() == "true") ? true : false;
                                }
                            }
                            rec.lst_values = lst;

                            // Insert Data
                            lov_parameter.Add(rec);

                        }
                    }
                }
                catch (Exception ex) {
                    isOK = false;
                    errmsg = ParseException(ex, GetMethodName());
                }

                // -------------------------------------------------------------------------------------------
                // Result
                dynamic result = new {
                    isOK = isOK,
                    lov_parameter = lov_parameter
                };
                if (!isOK) {

                    // --------------------------------------------------------------------
                    dynamic dlg = new {
                        title = Resource.msg_title_GenerateReport,
                        icon = "error",
                        content = TextToHtml(errmsg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);

                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }
        #endregion

        // Formating output file name based server time
        // 2.1.4.0 (2021-8-9)       Add Validation on file_name and file_ext
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        #region "GetOutputFileName"
        [ValidateFormToken]
        public ActionResult GetOutputFileName(string file_name = null, string file_ext = null)
        {
            try {

                if (string.IsNullOrEmpty(file_name)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(file_ext)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                string fileName = string.Empty;
                try {
                    char[] invalidChars = Path.GetInvalidFileNameChars();
                    if (file_name.IndexOfAny(invalidChars) == -1 ||
                        file_ext.IndexOfAny(invalidChars) == -1) {
                        var rs = SessionManager.Get<RapidSession>("rapid_session");
                        fileName = string.Format("{0}_{1}_{2}.{3}",
                                                    file_name,
                                                    DateTime.Now.ToString("yyyyMMddHHmmss"),
                                                    rs._UserId.Value.ToString("0000"),
                                                    file_ext);
                    }
                }
                catch (Exception ex) {

                }
                var result = new { fileName = fileName };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Generate Report
        #region "GenerateReport"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GenerateReport(GenerateReportModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                Guid guid = new Guid(); // Dummy
                string errmsg = null;
                bool isOK = true;
                try {
                    var sv = new StoredProcedure_SV();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    var db = new RL2_Entities();
                    var server_path = db.Scr_SystemSetting
                                        .Where(c => c.Argument == "ServerReportOutputPath")
                                        .Select(c => c.ControlValue)
                                        .FirstOrDefault();
                    string parameter_string = BuildParametersString(data.parameter);
                    string result = sv.WS_GenerateReport(data.report.file_name,
                                                      parameter_string,
                                                      data.format.file_format_code,
                                                      FileUtilities.Combine(server_path, data.file_name),
                                                      rs._UserId.Value);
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
                        title = Resource.msg_title_GenerateReport,
                        content = TextToHtml(errmsg),
                        button1 = Resource.btn_OK

                    }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           

        }

        private string BuildParametersString(IEnumerable<ReportParameter> parameter)
        {
            string ret = string.Empty;
            if (parameter != null) {
                foreach (ReportParameter r in parameter) {
                    string text_value = "";
                    if (r.parameter_kind == "DateTimeParameter" || r.parameter_kind == "DateParameter") {
                        if (r.value != null) {
                            try {
                                DateTime date = DateTime.Parse(r.value.ToString());
                                text_value = date.ToString("yyyy-MM-dd");
                            }
                            catch (Exception ex) {

                            }
                        }
                    }
                    else if (r.parameter_kind == "StringParameter" || r.parameter_kind == "NumberParameter") {
                        if (r.value != null)
                            text_value = r.value.ToString();
                    }
                    else if (r.parameter_kind == "BooleanParameter") {
                        if (r.value != null)
                            text_value = (r.value.ToString().ToLower() == "true") ? "True" : "False";
                    }
                    ret = ret + r.parameter_name + "|" + text_value + ";";
                }
                if (ret.Count() > 0) {
                    ret = ret.Substring(0, ret.Count() - 1);
                }
            }
            return ret;
        }

        #endregion

    }
}