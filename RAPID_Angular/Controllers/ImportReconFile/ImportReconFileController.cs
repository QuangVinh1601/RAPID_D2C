using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using static RAPID_Angular.Helper.StoredProcedure_SV;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Import_ReconFile, form_name2 = Permission.Import_ReconFile)]
    public partial class ImportReconFileController : RapidBaseController
    {

        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "ImportReconFile";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // 2.1.5.0 (2021-8-19)  Load data from UploadFileExtension Table and then set value to ViewBag.AcceptFileType
            LoadUploadFileExtension("RECON");


            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();


            // Any Task still Running 
            dynamic running_task = null;
            var tasks = CheckRunningTask();
            if (tasks.Count > 0) {
                running_task = tasks.Select(c => new
                {
                    //guid = c.proc_id.ToString(),
                    jwt = Generate_SignalR_JWT(c.proc_id.ToString(), HttpContext.Session.SessionID),    //  2.1.4.0 (2021-7-13)
                    task_name = c.wi.proc_task_name,
                    processing_method = GetProcessingMethodFromWS(c)
                }).FirstOrDefault();
            }



            // 1.9.3.0 (2018-5-29), 1.9.7.0 (2018-7-25)
            // System Configuration
            var lv = new LOV_Entities();

            string genericprocmethod = null;
            string procmethod_lk = lv.LOV_SystemConfiguration.Where(c => c.Argument == "ImportRecon_GenericProcMethod").Select(c => c.ControlValue).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(procmethod_lk)) {
                genericprocmethod = lv.LOV_ProcessingMethod.Where(c => c.LookupKey == procmethod_lk).Select(c => c.LookupValue).FirstOrDefault();
            }
            dynamic syscfg = new
            {
                import_allprocmethod = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ImportRecon_ImportAll" && c.ControlValue == "1"),
                show_financedate = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ImportRecon_FinanceDate" && c.ControlValue == "1"),
                genericprocmethod = genericprocmethod
            };

            dynamic result = new
            {
                formId = "task_event",
                perm = SessionManager.LoadPermission(Permission.Import_ReconFile),
                dgc = LoadDgcInfo(),
                lov_processingmethod = LoadProcessingMethod(),
                running_task = running_task,
                rsx = LoadRsx(),
                syscfg = syscfg         // 1.9.3.0 (2018-5-29)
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

            dynamic dd = new
            {
                lbl_ImportReconFilesStatus = Resource.lbl_ImportReconFilesStatus
            };
            rsx = TypeMerger.Merger.Merge(rsx, dd);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_ProcessStatus, binding="ProcessStatus", width="150", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_FileName, binding="ProcessPath", width="350", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_TotalRecords, binding="TotalRecords", width="150", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_ProcessStart, binding="ProcessStart", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=7, header=Resource.dgc_ProcessEnd, binding="ProcessEnd", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},

              new dgcInfo { order=8, header=Resource.dgc_MatchedRecords, binding="SuccessRecords", width="150", readOnly="true" },
              new dgcInfo { order=9, header=Resource.dgc_UnmatchedRecords, binding="FailRecords", width="150", readOnly="true" },

              new dgcInfo { order=10, header=Resource.dgc_Description, binding="ProcessDescription", width="600", readOnly="true" },
              new dgcInfo { order=11, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Import_ReconFile;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadProcessingMethod"
        static public List<LOV_GenericResult> LoadProcessingMethod()
        {
            var lv = new LOV_Entities();
            return lv.LOV_ProcessingMethod
                     .Select(c => new LOV_GenericResult { id = c.LookupId, value = c.LookupValue, key = c.LookupKey })
                     .OrderBy(c => c.value)
                     .ToList();
        }
        #endregion

        // 2.0.12.0 (2020-6-9)     Improve ProcessLog Speed
        // 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR
        #region "GetProcessLog"
        [ValidateFormToken]
        public ActionResult GetProcessLog()
        {
            try {
                string[] proccess_key = {
                    "IDX_PROCESSTYPE_UPLOADRECON"
                };

                var values = new StringBuilder();
                values.AppendFormat("'{0}'", proccess_key[0]);
                //for (int i = 1; i < proccess_key.Count(); i++) {
                //    values.AppendFormat(", '{0}'", proccess_key[i]);
                //}

                var sql = string.Format(SQLStatement.ProcesssLog_top250, values);
                var db = new RL2_Entities();
                var result = db.Database.SqlQuery<Scr_ProcessLog>(sql).ToList();

                FilterDescription(result, db, "ProcessDescription");   // 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR

                //var db = new RL2_Entities();
                //var result = db.Scr_ProcessLog
                //                .Where(c => proccess_key.Any(d => d.Contains(c.LookupKey)))
                //                .OrderByDescending(c => c.Created)
                //                .Take(250)
                //                .ToList();
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }
        #endregion

        // 2.1.4.0 (2021-7-14)  not use localFilePath but fileName
        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Assuming Recon files already at ~/Uploads folder of Web Server
        #region "ImportFile"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ImportFile(ImportFileModel task_params)
        {

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Guid? guid = null;
            bool isOK = true;
            string errmsg = null;
            try {
                var db = new RL2_Entities();
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 2.1.4.0 (2021-7-14)
                // Copy Sales File from Web to DB Proc Folder
                string upload_path = Server.MapPath("~/Uploads");
                string srv_path = db.Scr_SystemSetting.Where(c => c.Argument == "ServerReconFilePath").Select(c => c.ControlValue).FirstOrDefault();
                string local_file = FileUtilities.Combine(upload_path, task_params.fileName);
                string srv_file = FileUtilities.Combine(srv_path, task_params.fileName);

                // Move File from Web Local Path to Server Network Path
#if VRCS
                FileUtilities.Move(task_params.fileName, task_params.fileName);   // 2.2.2.0 (2022-2-11)        
#else
                FileUtilities.Move(task_params.fileName, task_params.fileName, "ServerReconFilePath");   // 2.2.2.0 (2022-2-11)
#endif



                // Import Recon File
                if (FileUtilities.Exists(srv_file)) {
                    var lv = new LOV_Entities();

                    var par = new StoredProcedure_SV.ImportReconFile_InputParameters();
                    par.UserId = rs._UserId.Value;
                    par.FileName = task_params.fileName;        // 2.1.4.0 (2021-7-14)
                    par.SvrPath = db.Scr_SystemSetting.Where(c => c.Argument == "LocalReconFilePath").Select(c => c.ControlValue).FirstOrDefault();      // It should be local path at DB server
                    par.ProcessLogId = task_params.proc_id;
                    par.ProcessingMethodId = lv.LOV_ProcessingMethod.Where(c => c.LookupValue == task_params.data.processingMethod).Select(c => c.LookupId).FirstOrDefault();

                    // Customize parameter for various Import Recon File Store Proc 
                    Customize_InitImportReconFile_Parameters(ref par, task_params);

                    guid = sv.ImportReconFile(par);

                    if (!guid.HasValue) {
                        isOK = false;
                    }

                }

            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());  // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
            }

            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                // Update Error to ProcessLog
                if (!string.IsNullOrWhiteSpace(errmsg)) {
                    UploadLogFileError(errmsg, task_params);
                }
                else {
                    // Cannot run Process that running by other user and prompt error and write process log
                    errmsg = string.Format(Resource.msg_msg_Process_Run_Others, Resource.menu_ImportReconFiles);
                    string tps_desc = Resource.status_UploadData_Completed;
                    var tps = UpdateRunByOtherUsers(task_params.proc_id, errmsg, tps_desc, task_params.fileName);       // 2.1.4.0 (2021-7-14)
                    errmsg = errmsg + ' ' + Resource.msg_msg_Process_Try_Later;

                    // -----------------------------------------------------------------------------------------
                    dynamic taskstatus = new  { tps = tps };
                    result = TypeMerger.Merger.Merge(result, taskstatus);
                }


                // --------------------------------------------------------------------
                // Return Error Result to Client
                dynamic err = new
                {
                    title = Resource.msg_title_ImportReconFileError,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, err);

            }
            else {
                dynamic result_guid = new
                {
                    //guid = guid.ToString(),                                                     //  2.1.4.0 (2021-7-13)
                    jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13)
                };
                result = TypeMerger.Merger.Merge(result, result_guid);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private void UploadLogFileError(string errmsg, ImportFileModel task_params)
        {

            try {
                var sv = new StoredProcedure_SV();
                var par = new ProcessLogUpdate_Parameter
                {
                    proc_id = task_params.proc_id,
                    status_arg = "IDX_PROCESSSTATUS_COMPLETEDWITHERROR",
                    proc_path = task_params.fileName,        // 2.1.4.0 (2021-7-14)
                    proc_desc = errmsg
                };
                sv.ProcessLogUpdate(par);
            }
            catch (Exception ex) {
                Debug.WriteLine("ImportReconFileController:UploadLogFileError : " + ParseException(ex, GetMethodName()));
            }
        }

        // 
        partial void Customize_InitImportReconFile_Parameters(ref StoredProcedure_SV.ImportReconFile_InputParameters par, ImportFileModel task_params);
        #endregion

        // Check whenever there are running 
        #region "CheckRunningTask"

        static public List<WorkSession> CheckRunningTask()
        {
            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var task_names = new List<string>()
            {
                "ImportReconFile"
            };
            Customize_AddCheckRunningTask(ref task_names);
            return sv.GetRunningTaskSession(rs._UserId.Value, task_names);

        }

        static partial void Customize_AddCheckRunningTask(ref List<string> task_names);
        #endregion
    }
}