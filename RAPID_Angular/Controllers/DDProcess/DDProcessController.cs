using Microsoft.AspNet.SignalR;
using RAPID_Angular.Helper;
using RAPID_Angular.Hubs;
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
    [Permission(form_name = Permission.DDProcess, form_name2 = Permission.DDProcess)]
    public partial class DDProcessController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "DDProcess";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // 2.1.5.0 (2021-8-19)  Load data from UploadFileExtension Table and then set value to ViewBag.AcceptFileType
            LoadUploadFileExtension("DDA");

            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // Any DDA file should be recovery
            ExportFileInfo export = null;
            var recover_files = CheckRecoveryExportFile();
            if (recover_files.Count > 0) {
                export = new ExportFileInfo
                {
                    title = Resource.msg_title_ExportDDAFile_Recovery,
                    content = Resource.msg_msg_ExportDDAFile_Recovery,
                    files = recover_files,
                    no_click_reminder = Resource.msg_msg_ExportDDAFile_Reminder
                };
            }

            // Any Task still Running 
            dynamic running_task = null;
            var tasks = CheckRunningTask();
            if (tasks.Count > 0) {
                running_task = tasks.Select(c => new {
                    //guid = c.proc_id.ToString(),
                    jwt = Generate_SignalR_JWT(c.proc_id.ToString(), HttpContext.Session.SessionID),    //  2.1.4.0 (2021-7-13)
                    task_name = c.wi.proc_task_name,
                    //process_type = GetProcesTypeFromWS(c),
                    processing_method = GetProcessingMethodFromWS(c)
                }).FirstOrDefault();
            }


            dynamic result = new
            {
                formId = "task_event",
                perm = SessionManager.LoadPermission(Permission.DDProcess),
                dgc = LoadDgcInfo(),
                lov_processtype = LoadProcessType(),
                lov_processingmethod = LoadProcessingMethod(),
                export = export,
                running_task = running_task,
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

            dynamic dd = new
            {
                lbl_DDProcess_ImportExportStatus = Resource.lbl_DDProcess_ImportExportStatus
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
              new dgcInfo { order=2, header=Resource.dgc_ProcessType, binding="ProcessType", width="150", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_ProcessStatus, binding="ProcessStatus", width="150", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_FileName, binding="ProcessPath", width="350", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_TotalRecords, binding="TotalRecords", width="150", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_ProcessStart, binding="ProcessStart", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=8, header=Resource.dgc_ProcessEnd, binding="ProcessEnd", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=9, header=Resource.dgc_Description, binding="ProcessDescription", width="600", readOnly="true" },
              new dgcInfo { order=10, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.DDProcess;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadProcessType"
        static public List<LOV_GenericResult> LoadProcessType()
        {


            // Process Type
            var lov_processtype = new List<LOV_GenericResult> {
                new LOV_GenericResult { id = 1, key = "IDX_PROCESSTYPE_EXPORTDDAFILE", value = Resource.cb_ExportDDProcessFile, order = 1 },
                new LOV_GenericResult { id = 2, key = "IDX_PROCESSTYPE_IMPORTDDAFILE", value = Resource.cb_ImportDDProcessFile, order = 2 }
            };

            return lov_processtype;
        }
        #endregion

        #region "LoadProcessingMethod"
        static public List<LOV_GenericResult> LoadProcessingMethod()
        {
            var lv = new LOV_Entities();
            return lv.LOV_DDProcessMethod
                     .Select(c => new LOV_GenericResult { id = c.ProcessingMethodId , value = c.ProcessingMethod, key = c.ProcessingMethod_Key })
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
                    "IDX_PROCESSTYPE_EXPORTDDAFILE",
                    "IDX_PROCESSTYPE_IMPORTDDAFILE"
                };
                var values = new StringBuilder();
                values.AppendFormat("'{0}'", proccess_key[0]);
                for (int i = 1; i < proccess_key.Count(); i++) {
                    values.AppendFormat(", '{0}'", proccess_key[i]);
                }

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

        #region "ExportFile"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ExportFile(TaskParameterModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // --------------------------------------------------------------------------------------------------------
            // Insert Process Log
            int? proc_id = null;
            try {
                var par = new StoredProcedure_SV.ProcessLogInsert_Parameter();
                par.proctype_arg = "IDX_PROCESSTYPE_EXPORTDDAFILE";
                par.status_arg = "IDX_PROCESSSTATUS_INPROGRESS";
                par.createdby = rs._UserName;
                par.proc_method = data.processingMethod;
                par.pending = true;                             // set on 
                proc_id = sv.ProcessLogInsert(par);
            }
            catch (Exception ex) {
                Debug.WriteLine(ParseException(ex, GetMethodName()));
            }

            // --------------------------------------------------------------------------------------------------------
            // Export DDA  File
            Guid? guid = null;
            if (proc_id.HasValue) {
                var par = new StoredProcedure_SV.DDProcessExportFile_InputParameters();
                par.UserId = rs._UserId.Value;
                par.ProcessLogId = proc_id.Value;
                par.ProcessingMethod = data.processingMethod;
                guid = sv.DDProcessExportFile(par);
            }


            // -----------------------------------------------------------------------------------------------------
            // Return Value
            if (guid.HasValue) {
                return Json(new
                {
                    isOK = true,
                    //guid = guid.ToString(),                                                     //  2.1.4.0 (2021-7-13)
                    jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13) 
                }, JsonRequestBehavior.AllowGet);
            }
            else {
                // Cannot run Process that running by other user and prompt error and write process log
                string err_msg = string.Format(Resource.msg_msg_Process_Run_Others, Resource.cb_ExportDDProcessFile);
                string tps_desc = Resource.status_ExportDDAFile_Completed;
                var tps = UpdateRunByOtherUsers(proc_id, err_msg, tps_desc);


                // Return ActionResult
                return Json(new
                {
                    isOK = false,
                    tps = tps,
                    icon = "error",
                    title = Resource.msg_title_ExportDDAFileError,
                    content = TextToHtml(err_msg + ' ' + Resource.msg_msg_Process_Try_Later),
                    button1 = Resource.btn_OK

                }, JsonRequestBehavior.AllowGet);

            }



        }
        #endregion

        // 2.1.4.0 (2021-7-14)  not use localFilePath but fileName
        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Assuming DDA files already at ~/Uploads folder of Web Server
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
                string srv_path = db.Scr_SystemSetting.Where(c => c.Argument == "ServerDDAExcelPath").Select(c => c.ControlValue).FirstOrDefault();
                string local_file = FileUtilities.Combine(upload_path, task_params.fileName);
                string srv_file = FileUtilities.Combine(srv_path, task_params.fileName);

                // Move File from Web Local Path to Server Network Path
#if VRCS
                FileUtilities.Move(task_params.fileName, task_params.fileName);       // 2.2.2.0 (2022-2-11)    
#else
                FileUtilities.Move(task_params.fileName, task_params.fileName, "ServerDDAExcelPath");       // 2.2.2.0 (2022-2-11)
#endif



                // Import DDA File
                if (FileUtilities.Exists(srv_file)) {
                    var par = new StoredProcedure_SV.DDProcessImportFile_InputParameters();
                    par.UserId = rs._UserId.Value;
                    par.FileName = task_params.fileName;        // 2.1.4.0 (2021-7-14)
                    par.SvrPath = db.Scr_SystemSetting.Where(c => c.Argument == "LocalDDAExcelPath").Select(c => c.ControlValue).FirstOrDefault();      // It should be local path at DB server
                    par.ProcessLogId = task_params.proc_id;
                    par.ProcessingMethod = task_params.data.processingMethod;
                    guid = sv.DDProcessImportFile(par);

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
                    errmsg = string.Format(Resource.msg_msg_Process_Run_Others, Resource.cb_ImportDDProcessFile);
                    string tps_desc = Resource.status_UploadData_Completed;
                    var tps = UpdateRunByOtherUsers(task_params.proc_id, errmsg, tps_desc, task_params.fileName);
                    errmsg = errmsg  +' ' + Resource.msg_msg_Process_Try_Later;

                    dynamic task_status = new { tps = tps };
                    result = TypeMerger.Merger.Merge(result, task_status);
                }


                // --------------------------------------------------------------------
                // Return Error Result to Client
                dynamic err = new
                {
                    title = Resource.msg_title_ImportDDAFileError,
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
                    proc_path = task_params.fileName,           // 2.1.4.0 (2021-7-14)
                    proc_desc = errmsg
                };
                sv.ProcessLogUpdate(par);
            }
            catch (Exception ex) {
                Debug.WriteLine("DDProcessController:UploadLogFileError : " + ParseException(ex, GetMethodName()));
            }
        }

        #endregion

        // 2.1.3.0 (2021-5-28)      Bug fix
        #region "UpdateCompletedStatus"
        static public void UpdateLogSuccess(int? proc_id, List<ExportFileData> files)
        {
            if(files != null) {

                if (files.Count > 0) {      // 2.1.3.0 (2021-5-28)      Bug fix
                    int total = 0;
                    string str = string.Empty;
                    string desc = string.Empty;
                    string path = string.Empty;
                    if (files.Count > 0) {
                        foreach (var r in files) {
                            total = total + r.size.Value;
                            str = str + string.Format(Resource.status_ExportDDAFile_FileInfo, r.file_name, r.size);
                            path = path + r.file_name + ",";
                        }
                        if (str.Length > 2) {
                            str = str.Substring(0, str.Length - 2);
                        }
                        if (path.Length > 2) {
                            path = path.Substring(0, path.Length - 1);
                        }
                        desc = string.Format(Resource.status_ExportDDAFile_Completed_Desc, str);
                    }


                    // Update ProcessLog
                    var sv = new StoredProcedure_SV();
                    var par = new StoredProcedure_SV.ProcessLogUpdate_Parameter();
                    par.proc_id = proc_id.Value;
                    par.status_arg = "IDX_PROCESSSTATUS_COMPLETED";
                    par.proc_path = path;
                    par.proc_desc = desc;
                    par.totalsize = total;
                    par.pending = false;
                    sv.ProcessLogUpdate(par);
                }
               
            }
        }
        #endregion

        // Check whenever there are running 
        #region "CheckRunningTask"

        static public List<WorkSession> CheckRunningTask()
        {
            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var task_names = new List<string>()
            {
                "DDProcessExportFile", "DDProcessImportFile"
            };
            Customize_AddCheckRunningTask(ref task_names);
            return sv.GetRunningTaskSession(rs._UserId.Value, task_names);

        }

        static partial void Customize_AddCheckRunningTask(ref List<string> task_names);
        #endregion

        // Check whenever there is export file generated but not download before
        #region "CheckRecoveryExportFile"
        static public List<ExportFileData> CheckRecoveryExportFile()
        {

            var recover_files = new List<ExportFileData>();
            var db = new RL2_Entities();
            var lv = new LOV_Entities();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Find Pending ProcessLog for Export DDA File
            string completed = lv.LOV_ProcessStatus.Where(c => c.LookupKey == "IDX_PROCESSSTATUS_COMPLETED").Select(c => c.LookupValue).FirstOrDefault();
            var logs = db.Scr_ProcessLog
                         .Where(c => c.Pending.Value &&
                                     c.ProcessStatus == completed &&
                                     c.CreatedBy == rs._UserName &&
                                     c.LookupKey == "IDX_PROCESSTYPE_EXPORTDDAFILE")
                         .OrderBy(c => c.ProcessLogId)
                         .ToList();
            foreach(var log in logs) {
                var files = ExportFileData.ParseExportFileInfo(log.ProcessPath, "ServerDDAExcelPath");
                if (files.Count > 0) {
                    bool change_log = false;
                    foreach(var file in files) {
                        // Check whenever DDA Files still exist.
                        var sys = db.Scr_SystemSetting.Where(c => c.Argument == file.path_arg).FirstOrDefault();
                        string filename = file.file_name;
                        string srv_folder = sys.ControlValue.EndsWith("\\") ? sys.ControlValue : sys.ControlValue + "\\";
                        string fullpath = srv_folder + filename;
                        if (FileUtilities.Exists(fullpath)) {
                            recover_files.Add(file);                // Add file in recover list
                            change_log = true;
                        }
                    }
                    if (change_log) {
                        UpdateLogSuccess(log.ProcessLogId, files);
                    }
                }
            }

            return recover_files;

        }
        #endregion



    }
}