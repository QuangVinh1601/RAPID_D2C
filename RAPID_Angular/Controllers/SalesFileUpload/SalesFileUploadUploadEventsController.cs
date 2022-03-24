using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Text;
using System.Data.Entity;
using Microsoft.AspNet.SignalR;
using RAPID_Angular.Hubs;
using static RAPID_Angular.Helper.StoredProcedure_SV;
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.SalesFileUpload, form_name2 = Permission.SalesFileUpload)]
    public partial class SalesFileUploadUploadEventsController : RapidBaseController
    {

        // 2.0.12.0 (2020-6-9)     Improve Processlog Speed
        // 2.1.1.0  (2021-2-16)    IDX_PROCESSTYPE_SALESVALIDATION
        // 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR
        #region "GetProcessLog"
        [ValidateFormToken]
        public ActionResult GetProcessLog()
        {
            try {
                // Add LookupKey regardless of Project
                string[] proccess_key = {
                    "IDX_PROCESSTYPE_UPLOADSALESFILES",
                    "IDX_PROCESSTYPE_UPLOADSALESRECORDS",
                    "IDX_PROCESSTYPE_DELETESALESRECORDS",
                    "IDX_PROCESSTYPE_CREDITCARDMAPPING",
                    "IDX_PROCESSTYPE_UPLOADEXCEPTIONS",
                    "IDX_PROCESSTYPE_SFURESPONSEFILESGENERATION",
                    "IDX_PROCESSTYPE_SALESVALIDATION"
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

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_ProcessType, binding="ProcessType", width="150", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_ProcessStatus, binding="ProcessStatus", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_FileName, binding="ProcessPath", width="350", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_ProcessStart, binding="ProcessStart", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=6, header=Resource.dgc_ProcessEnd, binding="ProcessEnd", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=7, header=Resource.dgc_Description, binding="ProcessDescription", width="600", readOnly="true" },
              new dgcInfo { order=8, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Sales File Upload_Events";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        // 2.1.4.0 (2021-7-14)
        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form(string session_id)
        {
            dynamic running_task = null;
            var tasks = CheckRunningTask();
            if (tasks.Count > 0) {
                running_task = tasks.Select(c => 
                    new { 
                        jwt = Generate_SignalR_JWT(c.proc_id.ToString(), session_id),    //  2.1.4.0 (2021-7-13)
                        task_name = c.wi.proc_task_name 
                    }
                ).FirstOrDefault();
            }

            //running_task = new {
            //    guid = "01aaf786-7162-4e3c-af1f-113e598f3d8d",
            //    task_name = "SalesRecordValidationAndUpload"
            //};

            var result = new
            {
                formId = "task_event",
                dgc = LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.SalesFileUpload, "Sales File Upload_Events"),
                lov_processtype = LoadProcessType(),
                running_task = running_task
            };
            return result;
        }
        #endregion

        #region "LoadProcessType"
        static public List<LOV_GenericResult> LoadProcessType()
        {
            
            
            // Process Type
            var lov_processtype = new List<LOV_GenericResult> {
                new LOV_GenericResult { id = 1, key = "IDX_PROCESSTYPE_UPLOADSALESFILES", value = Resource.cb_SalesUploadFile, order = 1 },
                new LOV_GenericResult { id = 2, key = "IDX_PROCESSTYPE_UPLOADSALESRECORDS", value = Resource.cb_SalesUploadData, order = 2 },
                new LOV_GenericResult { id = 3, key = "IDX_PROCESSTYPE_DELETESALESRECORDS", value = Resource.cb_SalesDeleteData, order = 3 }
            };


            var db = new RL2_Entities();
            int i = 3;

            // 1.1.2.50 (2012-2-10)
            // Add New Option - Upload Exception
            if (db.Scr_SystemSetting.Any(c => c.Argument == "SFU_UploadExceptions" && c.ControlValue == "1")) {
                i = i + 1;
                lov_processtype.Add(new LOV_GenericResult { id = i, key = "IDX_PROCESSTYPE_UPLOADEXCEPTIONS", value = Resource.cb_SalesUploadExceptions, order = i });
            }

            // 1.4.1.328 (2017-3-17)
            // Note: Resource.cb_GenerateResponseFiles is from SLM version and please copy from Resource.resx
            if (db.Scr_SystemSetting.Any(c => c.Argument == "SFU_Response_File_Export" && c.ControlValue == "1")) {
                i = i + 1;
                lov_processtype.Add(new LOV_GenericResult { id = i, key = "IDX_PROCESSTYPE_GENERATERESPONSEFILES", value = Resource.cb_GenerateResponseFiles, order = i });
            }


            // 2.1.1.0 (2021-2-10)
            Customize_LoadProcessType(db, lov_processtype, i);

            return lov_processtype;
        }

        // 2.1.1.0 (2021-2-10)
        static partial void Customize_LoadProcessType(RL2_Entities db, List<LOV_GenericResult> lov_processtype, int i);

        #endregion

        // Assuming sales files already at ~/Uploads folder of Web Server
        // 2.1.3.0 (2021-7-8)       Pen Test fix: File Path Traversal
        // 2.2.2.0 (2022-1-24)      External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SalesFileImport"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult SalesFileImport(ImportFileModel task_params)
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

                string upload_path = Server.MapPath("~/Uploads");

                // 2.1.4.0 (2021-7-14)
                // Copy Sales File from Web to DB Proc Folder
                string srv_path = db.Scr_SystemSetting.Where(c => c.Argument == "ServerSalesFilePath").Select(c => c.ControlValue).FirstOrDefault();
                string local_file = FileUtilities.Combine(upload_path, task_params.fileName);
                string srv_file = FileUtilities.Combine(srv_path, task_params.fileName);

                // Move File from Web Local Path to Server Network Path
                if (FileUtilities.Exists(local_file)) {

#if VRCS
                    FileUtilities.Move(task_params.fileName, task_params.fileName);  // 2.2.2.0 (2022-2-11)  
#else
                    FileUtilities.Move(task_params.fileName, task_params.fileName, "ServerSalesFilePath");  // 2.2.2.0 (2022-2-11)
#endif

                    // Import Sale File
                    if (FileUtilities.Exists(srv_file)) {
                        var par = new StoredProcedure_SV.SalesFileImport_InputParameters();
                        par.UserId = rs._UserId.Value;
                        par.FileName = task_params.fileName;        // 2.1.4.0 (2021-7-14)
                        par.ProcessLogId = task_params.proc_id;
                        guid = sv.SalesFileImport(par);
                    } else {
                        // Server Path not exists??
                        isOK = false;
                        errmsg = string.Format(Resource.msg_msg_UploadFileNotFound, task_params.fileName);
                    }

                } else {
                    // Local Path not exists (probably file is quarantined due to virus scan)
                    isOK = false;
                    errmsg = string.Format(Resource.msg_msg_UploadFileNotFound, task_params.fileName);
                }

               

            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());        // 2.1.4.0 (2021-8-4)
            }

          

            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                // Update Error to ProcessLog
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
                    Debug.WriteLine("SalesFileImport: " + ParseException(ex, GetMethodName()));
                }

                // --------------------------------------------------------------------
                // Return Error Result to Client
                dynamic err = new
                {
                    title = Resource.msg_title_SalesFileUploadError,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, err);

                // ------------------------------------------------------------------------
                // TPS
                dynamic err2 = new { 
                    tps = new TaskProgressStatus {
                        startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                        processStatus = Resource.status_CompletedWithError,
                        progressDescription = Resource.status_UploadSalesFile + Resource.status_CompletedWithError + ".",
                        percentage = 100.0,
                        isCompleted = true
                    }
                };
                result = TypeMerger.Merger.Merge(result, err2);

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
        #endregion

        #region "SalesRecordUpload"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult SalesRecordUpload()
        {
            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // --------------------------------------------------------------------------------------------------------
            // Insert Process Log
            int? proc_id = null;
            try {
                var par = new StoredProcedure_SV.ProcessLogInsert_Parameter();
                par.proctype_arg = "IDX_PROCESSTYPE_UPLOADSALESRECORDS";
                par.status_arg = "IDX_PROCESSSTATUS_INPROGRESS";
                par.createdby = rs._UserName;
                proc_id = sv.ProcessLogInsert(par);
            }
            catch (Exception ex) {
                Debug.WriteLine(ParseException(ex, GetMethodName()));
            }

            // --------------------------------------------------------------------------------------------------------
            // SalesRecordValidationAndUpload
            Guid? guid = null;
            if (proc_id.HasValue) {
                var par = new StoredProcedure_SV.SalesRecordValidationAndUpload_InputParameters();
                par.UserId = rs._UserId.Value;
                par.ProcessLogId = proc_id.Value;
                guid = sv.SalesRecordValidationAndUpload(par);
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
                string err_msg = string.Format(Resource.msg_msg_Process_Run_Others, Resource.cb_SalesUploadData);
                string tps_desc = Resource.status_UploadSalesFile + Resource.status_CompletedWithError + ".";
                var tps = UpdateRunByOtherUsers(proc_id, err_msg, tps_desc);


                // Return ActionResult
                return Json(new
                {
                    isOK = false,
                    tps = tps,
                    icon = "error",
                    title = Resource.msg_title_SalesFileUploadError,
                    content = TextToHtml(err_msg + ' ' + Resource.msg_msg_Process_Try_Later),
                    button1 = Resource.btn_OK

                }, JsonRequestBehavior.AllowGet);

            }



        }
        #endregion

        #region "SalesRecordDelete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult SalesRecordDelete(int? proc_id = null)
        {

            bool isOK = true;
            string errmsg = null;

            try {

                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // --------------------------------------------------------------------------------------------------------
                // Insert Process Log
                if (!proc_id.HasValue) {
                    var par = new StoredProcedure_SV.ProcessLogInsert_Parameter();
                    par.proctype_arg = "IDX_PROCESSTYPE_DELETESALESRECORDS";
                    par.status_arg = "IDX_PROCESSSTATUS_INPROGRESS";
                    par.createdby = rs._UserName;
                    proc_id = sv.ProcessLogInsert(par);
                }

                // --------------------------------------------------------------------------------------------------------
                // Delete Sales Records
                errmsg = sv.DeleteAllSalesFileRecords(rs._UserId, proc_id);     // 1.9.5.0 (2018-6-5)
                if (!string.IsNullOrEmpty(errmsg))
                    isOK = false;
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            string processStatus = (isOK) ? Resource.status_Completed : Resource.status_CompletedWithError;
            dynamic result = new
            {
                isOK = isOK,
                percentage = 100.0,
                processStatus = processStatus,
                progressDescription = Resource.status_DeleteSalesRecord + ": " + processStatus + "."
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUploadError,
                    icon = "error",
                    content = TextToHtml(string.Format(Resource.msg_msg_DeleteSalesRecord_FailedWithReason, errmsg)),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };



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
                "SalesFileImport", "SalesRecordValidationAndUpload"
            };
            Customize_AddCheckRunningTask(ref task_names);
            return sv.GetRunningTaskSession(rs._UserId.Value, task_names);
            
        }

        static partial void Customize_AddCheckRunningTask(ref List<string> task_names);
        #endregion


    }
}