using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Diagnostics;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading;
using System.Configuration;
using WFC_wcf_ClientLib;


using RAPID_Angular.Models;
using System.Data.Linq;
using System.Data;
using System.Reflection;
using System.Net;
using System.IO;
using RAPID_Angular.Controllers;
using System.ComponentModel.DataAnnotations;

// 2.2.0.0 (2021-9-24)
namespace RAPID_Angular.Helper
{
    public partial class StoredProcedure_SV
    {

        // 1.3.3.247 (2015-11-14)
        // 1.4.1.310 (2016-7-29)    Add WFC_ExportToDataFile
        // LONG TIME OPERATION -- Enhancement for work on thread ------------------------------------
        #region "LONG TIME OPERATION"


        // 1.4.1.348 (2018-4-11)    Allow Work Session for MultiUserMode
        #region "MultiUserMode"
        private bool MultiUserMode(string argument)
        {
            bool ret = false;
            StoredProdDataContext db = new StoredProdDataContext();
            string bExclude = db.r2_SystemConfiguration_Query(argument);
            if (bExclude == "1")
                ret = true;


            return ret;
        }
        #endregion


        // 1.3.3.247 (2015-11-14)
        #region "Work Session"
        private static List<WorkSession> _worksessions = new List<WorkSession>();


        // 1.5.0.0 (2018-1-15)        
        public List<WorkSession> GetRunningTaskSession(int user_id, List<string> task_names)
        {

            var lst_ws = new List<WorkSession>();
            var lst_del = new List<WorkSession>();      // Work Session to be removed

            foreach (var ws in _worksessions.Where(x => task_names.Contains(x.wi.proc_task_name) && x.wi.db_user_id == user_id)) {
                // Check uncleared worksession which is completed (or completed with error).
                if (ws.wi.proc_status == PROC_STATUS.Completed || ws.wi.proc_status == PROC_STATUS.CompletedWithError) {
                    
                    // Clear working thead pointer firstly
                    ws.wt = null;

                    // if this worksession is not queried long time (say 5 min) (remove it directly from List).
                    if ((DateTime.Now - ws.wi.proc_query_date.Value).TotalMinutes >= 5.0)   // 1.4.0.302 (2016-5-20)    proc_query_date change to datetime?
                    {
                        // Insert record into deletion list
                        lst_del.Add(ws);
                    }

                }
                else {
                    lst_ws.Add(ws);         // Report WS to the user
                }
            }

            // Remove Complete Task
            foreach(var ws in lst_del) {
                _worksessions.Remove(ws);
            }


            return lst_ws;

        }

        // 1.3.3.247 (2016-2-23)  Add proc_query_date
        // 1.4.0.302 (2016-5-20)  Use ProcessLog Class
        [OperationContract()]
        public WorkInformation WorkSession_Query(Guid proc_id)
        {
            WorkInformation wi = null;
            if (_worksessions != null) {
                var ws = (from c in _worksessions where c.proc_id == proc_id select c).FirstOrDefault();
                if (ws != null) {
                    ws.wi.proc_query_date = DateTime.Now;       // 1.3.3.247 (2016-2-23)  Update proc_query_date

                    // Query ProcessLog from Database
                    // 1.4.0.302 (2016-5-20)  Use ProcessLog Class
                    if (ws.wi.db_proclog_id != -1) {
                        if (ws.wi.db_proc_logs == null) {
                            ws.wi.db_proc_logs = new ProcessLog();
                        }
                        string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
                        ws.wi.db_proc_logs.GetProcessLog(ws.wi.db_proclog_id, sql_connstr);
                    }

                    // Set Return Value
                    wi = ws.wi;

                    // Remove the task from the list if it is really completed
                    if (ws.wi.proc_status == PROC_STATUS.Completed || ws.wi.proc_status == PROC_STATUS.CompletedWithError) {
                        ws.wt = null;       // ?
                        _worksessions.Remove(ws);
                    }

                }
            }

            return wi;
        }


        // 1.3.3.247 (2015-11-14)  Count Current running specified task
        // 1.3.3.247 (2016-2-23)   Enhance for cut overtime task
        //                         Add UserId   If UserId = -1 , this is global Task; otherwise, check task based on UserId.
        private int WorkSession_TaskCount(string task_name, int user_id = -1)
        {

            int num = 0;
            List<WorkSession> del_list = null;      // Work Session to be removed

            // Check any "existing"  Work Session
            foreach (WorkSession ws in _worksessions.Where(x => (x.wi.proc_task_name == task_name))) {

                // Check uncleared worksession which is completed (or completed with error).
                if (ws.wi.proc_status == PROC_STATUS.Completed || ws.wi.proc_status == PROC_STATUS.CompletedWithError) {
                    // Clear working thead pointer firstly
                    ws.wt = null;

                    // if this worksession is not queried long time (say 5 min) (remove it directly from List).
                    if ((DateTime.Now - ws.wi.proc_query_date.Value).TotalMinutes >= 5.0)   // 1.4.0.302 (2016-5-20)    proc_query_date change to datetime?
                    {

                        // Create deletion list if not exists
                        if (del_list == null) {
                            del_list = new List<WorkSession>();
                        }

                        // Insert record into deletion list
                        del_list.Add(ws);

                    }

                }
                else {
                    // For other proc status, if it is running very long. HANDLE LATER.
                }

            }


            // Remove timeout item
            if (del_list != null) {
                foreach (WorkSession r in del_list) {
                    _worksessions.Remove(r);
                }
            }


            // Query Task Name which is not Completed (or Completed with error) and working thread not null.
            num = _worksessions.Where(x => (x.wi.proc_task_name == task_name) &&
                                           (x.wt != null) &&
                                           (x.wi.proc_status == PROC_STATUS.Created || x.wi.proc_status == PROC_STATUS.InProgress)).Count();


            return num;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // Export Bill Files
        #region "Export Bill Files"

        #region "ExportBillFiles_InputParameters"
        public class ExportBillFiles_InputParameters
        {
            public int UserId { get; set; }
            public int ProcessingMethodId { get; set; }
            public DateTime PostDate { get; set; }
            public int ProcessLogId { get; set; }
        }
        #endregion

        #region "ExportBillFiles_Work"
        public class ExportBillFiles_Work
        {
            public void DoExportBillFiles(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<ExportBillFiles_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_Billing_ExportBillFiles(wp.par.UserId,
                                                              wp.par.ProcessingMethodId,
                                                              wp.par.PostDate,
                                                              wp.par.ProcessLogId
                                                              );
                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoExportBillFiles: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> ExportBillFiles(ExportBillFiles_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "ExportBillFiles";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {                                 // 1.5.0.0 (2018-1-17)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);       // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<ExportBillFiles_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new ExportBillFiles_Work();
                    var wt = new Thread(w.DoExportBillFiles);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // Export Bill Files All ProcMtd
        #region "Export Bill Files All ProcMtd"

        #region "ExportBillFiles_AllProcMtd_InputParameters"
        [DataContract]
        public class ExportBillFiles_AllProcMtd_InputParameters
        {
            [DataMember]
            public int UserId;
            [DataMember]
            public DateTime PostDate;
            [DataMember]
            public int ProcessLogId;
        }
        #endregion

        #region "ExportBillFiles_AllProcMtd_Work"
        public class ExportBillFiles_AllProcMtd_Work
        {
            public void DoExportBillFiles_AllProcMtd(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<ExportBillFiles_AllProcMtd_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_Billing_ExportBillFiles_AllProcMtd(wp.par.UserId,
                                                                         wp.par.PostDate,
                                                                         wp.par.ProcessLogId
                                                                         );
                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoExportBillFiles_AllProcMtd: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        [OperationContract()]
        public Nullable<Guid> ExportBillFiles_AllProcMtd(ExportBillFiles_AllProcMtd_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "ExportBillFiles_AllProcMtd";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name) == 0) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId);

                    var wp = new WorkParameters<ExportBillFiles_AllProcMtd_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new ExportBillFiles_AllProcMtd_Work();
                    var wt = new Thread(w.DoExportBillFiles_AllProcMtd);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // Billing Execute
        #region "Billing Execute"

        #region "Billing_Execute_InputParameters"
        public class Billing_Execute_InputParameters
        {
            public DateTime BillPeriod { get; set; }
            public int ProcessingMethodId { get; set; }
            public DateTime PostDate { get; set; }
            public int PolicyId { get; set; }
            public int UserId { get; set; }
            public int ProcessLogId { get; set; }
        }
        #endregion

        #region "Billing_Execute_Work"
        public class Billing_Execute_Work
        {
            public void DoBilling_Execute(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<Billing_Execute_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_Billing_Execute(wp.par.BillPeriod,
                                                         wp.par.ProcessingMethodId,
                                                         wp.par.PostDate,
                                                         wp.par.PolicyId,
                                                         wp.par.UserId,
                                                         wp.par.ProcessLogId);
                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoBilling_Execute: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> Billing_Execute(Billing_Execute_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "Billing_Execute";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {                             // 1.5.0.0 (2018-1-17)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);    // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<Billing_Execute_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new Billing_Execute_Work();
                    var wt = new Thread(w.DoBilling_Execute);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // Post Recon
        #region "PostRecon"

        #region "PostRecon_Execute_InputParameters"
        public class PostRecon_Execute_InputParameters
        {
            public int ProcessingMethodId { get; set; }
            public int PolicyId { get; set; }
            public int UserId { get; set; }
            public int ProcessLogId { get; set; }

        }
        #endregion

        #region "PostRecon_Execute_Work"
        public class PostRecon_Execute_Work
        {
            public void DoPostRecon_Execute(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<PostRecon_Execute_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_Reconciled_Execute(wp.par.ProcessingMethodId,
                                                         wp.par.PolicyId,
                                                         wp.par.UserId,
                                                         wp.par.ProcessLogId);
                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoPostRecon_Execute: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> PostRecon_Execute(PostRecon_Execute_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "PostRecon_Execute";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);               // 1.5.0.0 (2018-1-16)

                    var wp = new WorkParameters<PostRecon_Execute_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new PostRecon_Execute_Work();
                    var wt = new Thread(w.DoPostRecon_Execute);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
        // Sales File Import
        #region "Sales File Import"

        #region "SalesFileImport_InputParameters"
        public class SalesFileImport_InputParameters
        { 
            public int UserId { get; set; }
            public string FileName { get; set; }
            public int ProcessLogId { get; set; }

        }
        #endregion

        #region "SalesFileImport_Work"
        public class SalesFileImport_Work
        {
            public void DoSalesFileImport(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<SalesFileImport_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_SalesFileUpload_ImportFiles_UI(wp.par.UserId,
                                                                     wp.par.FileName,
                                                                     wp.par.ProcessLogId);


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoSalesFileImport: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        // 1.5.0.0   (2018-1-16)    Add UserId at WorkInforation
        public Nullable<Guid> SalesFileImport(SalesFileImport_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "SalesFileImport";

            // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0 || MultiUserMode("WorkSession_SFU_Exclude")) {
                try {
                    procid = Guid.NewGuid();
                    
                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);           // 1.5.0.0 (2018-1-16)

                    var wp = new WorkParameters<SalesFileImport_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new SalesFileImport_Work();
                    var wt = new Thread(w.DoSalesFileImport);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
        // Sales Record Validate and Upload
        #region "Sales Record Validate and Upload"

        #region "SalesRecordValidationAndUpload_InputParameters"
        public class SalesRecordValidationAndUpload_InputParameters
        {
            public int UserId { get; set; }
            public int ProcessLogId { get; set; }

        }
        #endregion

        #region "SalesRecordValidationAndUpload_Work"
        public class SalesRecordValidationAndUpload_Work
        {
            public void DoSalesRecordValidationAndUpload(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<SalesRecordValidationAndUpload_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_SalesFileUpload_ValidateAndUpload_UI(wp.par.UserId,
                                                                           wp.par.ProcessLogId);

                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoSalesRecordValidationAndUpload: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        // 1.5.0.0 (2018-1-16)      Add UserId at WorkInformation
        public Nullable<Guid> SalesRecordValidationAndUpload(SalesRecordValidationAndUpload_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "SalesRecordValidationAndUpload";

            // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0 || MultiUserMode("WorkSession_SFU_Exclude")) {            // 1.5.0.0 (2018-1-16)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);               // 1.5.0.0 (2018-1-16)

                    var wp = new WorkParameters<SalesRecordValidationAndUpload_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new SalesRecordValidationAndUpload_Work();
                    var wt = new Thread(w.DoSalesRecordValidationAndUpload);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.1.2.50 (2012-2-10)
        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
        #region "Sales Exceptions Upload"

        #region "SalesExceptionsUpload_InputParameters"
        public class SalesExceptionsUpload_InputParameters
        {
            public int UserId { get; set; }
            public int ProcessLogId { get; set; }

        }
        #endregion

        #region "SalesExceptionsUpload_Work"
        public class SalesExceptionsUpload_Work
        {
            public void DoSalesExceptionsUpload(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<SalesExceptionsUpload_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_SalesFileUpload_UploadExceptions_UI(wp.par.UserId,
                                                                          wp.par.ProcessLogId);


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoSalesExceptionsUpload: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
        public Nullable<Guid> SalesExceptionsUpload(SalesExceptionsUpload_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "SalesExceptionsUpload";

            // 1.4.1.348 (2018-4-11)    Allow SFU for Mutiuser
            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId ) == 0 || MultiUserMode("WorkSession_SFU_Exclude")) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);

                    var wp = new WorkParameters<SalesExceptionsUpload_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new SalesExceptionsUpload_Work();
                    var wt = new Thread(w.DoSalesExceptionsUpload);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        #region "DD Process Export"

        #region "DDProcessExportFile_InputParameters"
        public class DDProcessExportFile_InputParameters
        {
            public string ProcessingMethod { get; set; }
            public int UserId { get; set; }
            public int ProcessLogId { get; set; }
        }
        #endregion

        #region "DDProcessExportFile_Work"
        public class DDProcessExportFile_Work
        {
            public void DoDDProcessExportFile(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<DDProcessExportFile_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_DDProcess_ExportFile_UI(wp.par.ProcessingMethod,
                                                              wp.par.UserId,
                                                              wp.par.ProcessLogId);


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoDDProcessExportFile: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion


        public Nullable<Guid> DDProcessExportFile(DDProcessExportFile_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "DDProcessExportFile";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {                                     // 1.5.0.0 (2018-1-17)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);           // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<DDProcessExportFile_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new DDProcessExportFile_Work();
                    var wt = new Thread(w.DoDDProcessExportFile);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        #region "DD Process Import"

        #region "DDProcessImportFile_InputParameters"
        public class DDProcessImportFile_InputParameters
        {
            public string ProcessingMethod { get; set; }
            public int UserId { get; set; }
            public string SvrPath { get; set; }
            public string FileName { get; set; }
            public int ProcessLogId { get; set; }
        }
        #endregion

        #region "DDProcessImportFile_Work"
        public class DDProcessImportFile_Work
        {
            public void DoDDProcessImportFile(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<DDProcessImportFile_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_DDProcess_ImportFile_UI(wp.par.ProcessingMethod,
                                                              wp.par.UserId,
                                                              wp.par.SvrPath,
                                                              wp.par.FileName,
                                                              wp.par.ProcessLogId);


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoDDProcessImportFile: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> DDProcessImportFile(DDProcessImportFile_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "DDProcessImportFile";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {                // 1.5.0.0 (2018-1-17) 
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);           // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<DDProcessImportFile_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new DDProcessImportFile_Work();
                    var wt = new Thread(w.DoDDProcessImportFile);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }

        #endregion

        // 1.4.1.310 (2016-7-29)    Add WFC_ExportToDataFile
        #region "WFC_ExportToDataFile"

        #region "WFC_ExportToDataFile_InputParameters"
        public class WFC_ExportToDataFile_InputParameters
        {
            public int UserId { get; set; }
            public string ProductType { get; set; }
            public string CorrespondenceType { get; set; }
            public string FileName { get; set; }
        }
        #endregion

        #region "WFC_ExportToDataFile_Work"
        public class WFC_ExportToDataFile_Work
        {
            public void DoWFC_ExportToDataFile(object data)
            {
                if (data != null) {



                    var wp = (WorkParameters<WFC_ExportToDataFile_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_WFC_ExportToDataFile(wp.par.UserId,
                                                           wp.par.ProductType,
                                                           wp.par.CorrespondenceType,
                                                           wp.par.FileName);

                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;



                                // For Complete , Insert WFC Print Corr History
                                db.r2_WFC_InsertPrintCorrHistory(wp.par.ProductType,
                                                                wp.par.CorrespondenceType,
                                                                wp.par.UserId,
                                                                wp.par.FileName);
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoWFC_ExportToDataFile: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }



                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> WFC_ExportToDataFile(WFC_ExportToDataFile_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "WFC_ExportToDataFile";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId) == 0) {        // 1.5.0.0 (2018-1-17) 
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1, par.UserId);           // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<WFC_ExportToDataFile_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new WFC_ExportToDataFile_Work();
                    var wt = new Thread(w.DoWFC_ExportToDataFile);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }

        #endregion

        #endregion


        // 1.3.3.247 (2015-11-27)
        // 1.5.0.0   (2017-6-27)    Revised that is different to original one
        // PROCESS LOG
        #region "PROCESS LOG"

        #region "ProcessLogInsert"
        public partial class ProcessLogInsert_Parameter
        {
            public string proctype_arg { get; set; }
            public string status_arg { get; set; }
            public string proc_path { get; set; }  = string.Empty;              // Avoid error
            public string proc_method { get; set; } = string.Empty;             // Avoid error
            public string proc_desc { get; set; } = string.Empty;               // Avoid error
            public bool pending { get; set; } = false;                          // 1.5.0.0 (2018-1-18)
            public DateTime? billperiod { get; set; } = null;
            public DateTime? postdate { get; set; } = null;
            public string createdby { get; set; } = null;
        }


        public int? ProcessLogInsert(ProcessLogInsert_Parameter par)
        {

            if (string.IsNullOrEmpty(par.createdby)) {
                throw new ArgumentNullException("Missing CreatedBy");
            }


            int? proc_id = null;
            StoredProdDataContext db = new StoredProdDataContext();

            var lov = new LOV_Entities();

            string proc_type = lov.LOV_ProcessType.Where(c => c.LookupKey == par.proctype_arg).Select(c => c.LookupValue).FirstOrDefault();
            string status = lov.LOV_ProcessStatus.Where(c => c.LookupKey == par.status_arg).Select(c => c.LookupValue).FirstOrDefault();
            IEnumerable<r2_ProcessLog_InsertResult> ret = db.r2_ProcessLog_Insert(
                    proc_type,
                    status,
                    par.proc_method,
                    0,
                    null,
                    null,
                    par.proc_path,
                    par.proc_desc,
                    par.billperiod,
                    par.postdate,
                    par.createdby,
                    0,
                    par.pending                 // 1.5.0.0 (2018-1-18)
                ).AsEnumerable();
            if (ret != null) {
                proc_id = ret.FirstOrDefault().ProcessLogId;
            }


            return proc_id;
        }
        #endregion

        #region "ProcessLogUpdate"

        public partial class ProcessLogUpdate_Parameter
        {
            public int proc_id { get; set; }
            public string status_arg { get; set; }
            public string proc_path { get; set; } = null;
            public string proc_desc { get; set; } = null;
            public int? totalsize { get; set; } = null;
            public bool pending { get; set; } = false;                          // 1.5.0.0 (2018-1-18)
        }

        public int ProcessLogUpdate(ProcessLogUpdate_Parameter par)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            var lov = new LOV_Entities();
            string status = lov.LOV_ProcessStatus.Where(c => c.LookupKey == par.status_arg).Select(c => c.LookupValue).FirstOrDefault();
            return db.r2_ProcessLog_Update(
                    par.proc_id,
                    status,
                    null,
                    par.proc_path,
                    par.proc_desc,
                    par.pending,                                                // 1.5.0.0 (2018-1-18)
                    par.totalsize
                );
        }
        #endregion

        #region "ProcessLogSelect"
        public IEnumerable<r2_ProcessLog_SelectResult> ProcessLogSelect(int ProcessLogId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ProcessLog_Select(ProcessLogId).AsEnumerable();
        }
        #endregion

        #endregion


        // 1.4.0.300 (2016-3-17)
        // 1.5.0.0   (2017-8-2)     This is a common feature for all RaPID versions now.
        #region "Is Scheduler Job Running"
        [OperationContract()]
        public bool IsSchedulerJobRunning()
        {
            bool ret = false;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                ISingleResult<r2_Scheduler_IsJobRunningResult> result = db.r2_Scheduler_IsJobRunning(string.Empty, string.Empty);
                if (result != null) {
                    ret = result.FirstOrDefault().IsRunning.Value;
                }
            }
            catch (Exception ex) {
                Debug.WriteLine("r2_Scheduler_IsJobRunning: " + ex.Message);
            }

            return ret;

        }
        #endregion


        // 1.3.3.247 (2015-11-27)
        // CONTACT
        #region "CONTACT"

        // 1.3.3.247 (2015-10-30)
        // 2.2.2.0   (2022-6-16)   OBSELETE
        #region "Format WholeName"
        //public string Contact_FormatWholeName(int id, string lastname, string middlename, string firstname, string title, string indicator)
        //{

        //    StoredProdDataContext db = new StoredProdDataContext();
        //    db.CommandTimeout = int.MaxValue;
        //    return db.r2_Contact_FormatWholeName(id, firstname, middlename, lastname, title, indicator);
        //    //Return db.r2_Contact_FormatWholeName(id, firstname, middlename, lastname, _
        //    //                              title, indicator).AsEnumerable()

        //}
        #endregion

        // 1.2.3.99 (2012-10-8)
        #region "ContactAddress DetectChanged"
        public IEnumerable<r2_ContactAddress_DetectChangedResult> ContactAddress_DetectChanged(int ContactId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ContactAddress_DetectChanged(ContactId, ModificationNum);
        }
        #endregion

        // 1.3.3.247 (2015-10-30)
        // 1.5.0.0   (2017-8-18)    input parameter as Model
        #region "Contact Address Validate"

        public partial class ContactAddress_Validate_Parameter
        {
            public string addr1 { get; set; }
            public string addr2 { get; set; }
            public string addr3 { get; set; }
            public string addr4 { get; set; }
            public string state { get; set; } 
            public string postcode { get; set; }
        }


        public string ContactAddress_Validate(ContactAddress_Validate_Parameter par)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return db.r2_ContactAddress_Validate(par.addr1, par.addr2, par.addr3, par.addr4, par.state, par.postcode);
        }
        #endregion

        // 1.3.3.247 (2015-10-30)
        #region "Contact Address Validate PostCode"
        public bool ContactAddress_ValidatePostCode(string code)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return Convert.ToBoolean(db.r2_ContactAddress_IsValidPostCode(code));
            // 1.3.3.247
        }
        #endregion

        // Address Record Delete 1.2.3.102 (2012-10-30)
        #region "Address Record Delete"
        public string ContactAddressDelete(int ContactAddressId, int ContactId, System.DateTime EffectiveDate, string CreatedBy, string UpdatedBy, int ModificationNum, int ServiceRequestId)
        {

            StoredProdDataContext db = new StoredProdDataContext();
            string result = string.Empty;
            try {
                db.r2_ContactAddress_Delete(ContactAddressId, ContactId, EffectiveDate, CreatedBy, UpdatedBy, ModificationNum, ServiceRequestId);
            }
            catch (Exception ex) {
                result = ex.Message;
            }
            return result;
        }
        #endregion


        // 1.5.0.0 (2017-7-31)  Allow Null Birthdate
        #region "Contact Dedup"
        public IEnumerable<r2_Contact_DedupResult> ContactDedup(int ContactId, string WholeName, string IntegrationId, System.DateTime? Birthdate)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Contact_Dedup(ContactId, WholeName, IntegrationId, Birthdate).AsEnumerable();
        }
        #endregion

        // Contact Detect Changed
        #region "Contact Detect Changed"
        // 1.2.3.99 Add Modification_Num
        public IEnumerable<r2_Contact_DetectChangedResult> ContactDetectChanged(int ContactId, System.DateTime Updated, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Contact_DetectChanged(ContactId, Updated, ModificationNum);
        }
        #endregion

        // 1.2.3.100 (2012-10-8)
        #region "ContactSegmentationData DetectChanged"
        public IEnumerable<r2_ContactSegmentationData_DetectChangedResult> ContactSegmentationData_DetectChanged(int ContactSegmentationId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ContactSegmentationData_DetectChanged(ContactSegmentationId, ModificationNum);
        }
        #endregion

        // 1.3.1.211 (2013-8-6)     Add IntegrationIdType, AlternativeIdType
        // 1.5.0.0   (2017-7-31)    BirthDate allow null
        #region "Contact Validate"
        public string ContactValidate(int ContactId, string WholeName, string IntegrationId, string AlternativeId, System.DateTime? Birthdate, string IntegrationIdType, string AlternativeIdType)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Contact_Validate(ContactId, WholeName, IntegrationId, AlternativeId, Birthdate, IntegrationIdType, AlternativeIdType);
        }
        #endregion

        // 1.3.3.247 (2015-10-30)
        #region "Calculate Age"
        public int CalculateAge(DateTime BirthDate, DateTime CurrentDate)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return Convert.ToInt32(db.r2_CalcAge(BirthDate, CurrentDate));
            // 1.3.3.247 (2015-10-30)
        }
        #endregion

        #endregion

        // 1.3.3.247 (2015-11-27)
        // POLICY
        #region "POLICY"
        // 1.3.3.230 (2013-10-11)
        #region "Benefit Level from Premium Rate"

        public string Get_BenefitLevel_PremiumRate(string ProductCode, string BenefitAmount)
        {


            string ret = "0";
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                ret = db.r2_Create_PremiumRate_BenefitLevel(ProductCode, BenefitAmount).ToString();
            }
            catch (Exception ex) {
                ret = ex.Message;
            }
            return ret;
        }

        #endregion

        // 1.0.4.23 (2012-2-21)
        #region "GetLastEndorsementDate"
        public IEnumerable<r2_Policy_LastEndorsementDate_GetDateResult> GetLastEndorsementDate(int PolicyId, int ByUI)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Policy_LastEndorsementDate_GetDate(PolicyId, ByUI).AsEnumerable();
        }
        #endregion


        // 1.3.3.247 (2015-10-26)
        #region "Policy Individual Print Permission"
        public IEnumerable<r2_Policy_IndividualPrint_PermissionResult> Policy_IndividualPrint_Permission(int PolicyId, int UserId, string CorrespondenceType)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Policy_IndividualPrint_Permission(PolicyId, UserId, CorrespondenceType);
        }
        #endregion

        // 1.2.0.65 (2012-8-15), 1.2.3.93 (2012-9-5)
        #region "Policy Billing Refund Paid Debit"
        public int PolicyBillingUpdate_Refund_PaidDebit(int BillingId, int RefundBillingId, double RefundAmount, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyBilling_Update_Refund_PaidDebit(BillingId, RefundBillingId, RefundAmount, UpdatedById);
        }
        #endregion

        // Policy Dedup
        #region "Policy Dedup"
        public IEnumerable<r2_Policy_DedupResult> PolicyDedup(int PolicyHolderId, int ProductId, int CoverageId, int BenefitLevelId, int PaymentFrequencyId, int RelationTypeId, DateTime EffectiveDate)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Policy_Dedup(PolicyHolderId, ProductId, CoverageId, BenefitLevelId, PaymentFrequencyId, RelationTypeId, EffectiveDate).AsEnumerable();
        }
        #endregion

        // Policy Detect Changed
        #region "Policy Detect Changed"
        // 1.2.3.99
        public IEnumerable<r2_Policy_DetectChangedResult> PolicyDetectChanged(int PolicyId, System.DateTime Updated, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Policy_DetectChanged(PolicyId, Updated, ModificationNum);
        }
        #endregion


        // Calculate Rerate"
        #region "Policy Rate"
        // 1.0.4.23 (2012-1-31)
        public IEnumerable<r2_PolicyRerate_BillingCalc_BackDateResult> PolicyRerateBillingCalcBackDate(int PolicyId, int ProductId, int CoverageId, int PaymentFreqId, int BenefitLevelId, System.DateTime BackDate)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyRerate_BillingCalc_BackDate(PolicyId, ProductId, CoverageId, PaymentFreqId, BenefitLevelId, BackDate).AsEnumerable();
        }
        //[OperationContract()]
        //public IEnumerable<r2_PolicyRerate_Indv_CalculateResult> ReCalcIndividualPremium(int PolicyId, int ProductId, int CoverageId, int PaymentFreqId, int BenefitLevelId)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_PolicyRerate_Indv_Calculate(PolicyId, ProductId, CoverageId, PaymentFreqId, BenefitLevelId).AsEnumerable();
        //}

        //[OperationContract()]
        //public int UpdateIndividualPremium(int PolicyContactsId, int ProductRateId, double GrossPremium, double TaxAmount, double NetPremium, int UpdatedById)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_PolicyRerate_Indv_Update(PolicyContactsId, ProductRateId, GrossPremium, TaxAmount, NetPremium, UpdatedById);
        //}

        [OperationContract()]
        public IEnumerable<r2_PolicyRerate_Group_CalculateResult> ReCalcGroupPremium(int PolicyId, int ProductId, int CoverageId, int PaymentFreqId, int BenefitLevelId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyRerate_Group_Calculate(PolicyId, ProductId, CoverageId, PaymentFreqId, BenefitLevelId).AsEnumerable();
        }

        // 1.0.4.23 (2012-1-19)
        // 2.1.3.0  (2021-4-26)
        //[OperationContract()]
        public IEnumerable<r2_PolicyRerate_Indv_Calculate_IBResult> ReCalcIndividualRate_IB(int PolicyId, int ProductId, int CoverageId, int PaymentFreqId, int BenefitLevelId, string InsuredArr, System.DateTime InceptionDate, bool? AddRemove)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyRerate_Indv_Calculate_IB(PolicyId, ProductId, CoverageId, PaymentFreqId, BenefitLevelId, InsuredArr, InceptionDate, AddRemove).AsEnumerable();
        }
        #endregion


        #region "Reinstatement Precalculation"
        public IEnumerable<r2_Reinstatement_PreCalculationResult> ReinstatementPrecalculation(int PolicyId, DateTime BillPeriod, int UserId)
        {

            IEnumerable<r2_Reinstatement_PreCalculationResult> ret = null;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                ret = db.r2_Reinstatement_PreCalculation(BillPeriod, PolicyId, UserId).AsEnumerable();
            }
            catch (Exception ex) {
                Debug.WriteLine("ReinstatementPrecalculation: " +  ex.Message);
            }

            return ret;
        }
        #endregion

        // 1.0.4.23 (2012-2-21)
        // 2.0.5.0  (2019-1-30)   Not Use her
        // Policy LastEndorsementDate
        #region "UpdateLastEndorsementDate"
        //public int UpdateLastEndorsementDate(int PolicyId, System.DateTime EndorsementDate, int UpdatedById)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_Policy_LastEndorsementDate_Update(PolicyId, EndorsementDate, UpdatedById);
        //}
        #endregion

        // 1.3.3.242 (2014-9-18)
        #region "Validate Plan or PaymentMode Change"
        public string Validate_BL_PF_Change(int ProductId, int PolicyId)
        {
            string ret = string.Empty;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                ret = db.r2_Validate_Plan_PaymentMode_Change(ProductId, PolicyId);

            }
            catch (Exception ex) {
            }

            return ret;
        }
        #endregion

        #endregion

        // 1.3.3.247 (2015-11-27)
        // CLAIM
        #region "CLAIM"



        // 1.2.3.96 (2012-9-18)
        #region "Claim Copy"
        public int Claim_Copy(int scrClaimId, int dscClaimId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_Copy(scrClaimId, dscClaimId);
        }
        #endregion

        // 1.2.3.96 (2012-9-18)
        #region "Claim Delete"
        public int Claim_Delete(int ClaimId, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_Delete(ClaimId, UpdatedById);
        }
        #endregion

        // 1.2.1.78
        #region "Claim_Get_BranchCode"
        public IEnumerable<r2_Claim_Get_BranchCodeResult> Claim_Get_BranchCode()
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_Get_BranchCode().AsEnumerable();
        }
        #endregion

        // 1.2.1.77
        #region "Claim_Get_CauseOfRisk_Desc"
        public string Claim_Get_CauseOfRisk_Desc(string Code)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_Get_CauseOfRisk_Desc(Code);
        }
        #endregion

        // 1.2.3.96 (2012-9-17)
        #region "Claim_GetClaimant"
        public IEnumerable<r2_Claim_Get_ClaimantResult> Claim_GetClaimant(int ClaimantId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_Get_Claimant(ClaimantId);
        }
        #endregion

        // 1.2.3.98 (2012-10-2)  Add DoubleHospitalization, HospitalizedStartDate_Double, HospitalizedEndDate_Double
        // 1.5.0.0  (2017-11-7)  Revised DateTime?
        #region "Claim HIP Calculation"
        public IEnumerable<r2_Claim_HIP_CalculateResult> Claim_HIP_Calculation(int ClaimId, DateTime? HospitalizedStartDate, DateTime? HospitalizedEndDate, bool DoubleHospitalization, DateTime? HospitalizedStartDate_Double, DateTime? HospitalizedEndDate_Double)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Claim_HIP_Calculate(ClaimId, HospitalizedStartDate, HospitalizedEndDate, DoubleHospitalization, HospitalizedStartDate_Double, HospitalizedEndDate_Double).AsEnumerable();
        }
        #endregion




        // 1.2.2.84 (2012-7-6)
        #region "Claims DetectChanged"

        public IEnumerable<r2_ClaimDetails_DetectChangedResult> ClaimDetails_DetectChanged(int ClaimId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ClaimDetails_DetectChanged(ClaimId, ModificationNum);
        }


        public IEnumerable<r2_ClaimAssessment_DetectChangedResult> ClaimAssessment_DetectChanged(int AssessmentId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ClaimAssessment_DetectChanged(AssessmentId, ModificationNum);
        }


        public IEnumerable<r2_ClaimPayment_DetectChangedResult> ClaimPayment_DetectChanged(int PaymentId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ClaimPayment_DetectChanged(PaymentId, ModificationNum);
        }

        public IEnumerable<r2_ClaimClaimant_DetectChangedResult> ClaimClaimant_DetectChanged(int ClaimantId, int ModificationNum)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ClaimClaimant_DetectChanged(ClaimantId, ModificationNum);
        }
        #endregion

        #endregion

        // 1.3.3.247 (2015-11-27)
        // PRODUCT
        // 1.5.0.0   (2017-11-30)   int ProductId -> int? ProductId
        #region "PRODUCT"
        public IEnumerable<r2_Product_DedupResult> ProductDedup(int? ProductId, string ProductCode)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Product_Dedup(ProductId, ProductCode).AsEnumerable();
        }

        public IEnumerable<r2_Product_Dedup2Result> ProductDedup2(string ProductCode)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Product_Dedup2(ProductCode).AsEnumerable();
        }


        public int CopyCampaign(int CampaignId, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Product_Campaign_Copy(CampaignId, UpdatedById);
        }


        public int CopyBenefitLevel(int BenefitLevelId, int ProductId, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Product_BenefitLevel_Copy(BenefitLevelId, ProductId, UpdatedById);
        }

        public IEnumerable<r2_Product_Copy_ByManualResult> Product_Copy(string NewProdCode, string OldProdCode, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Product_Copy_ByManual(NewProdCode, OldProdCode, UpdatedById).AsEnumerable();
        }
        #endregion

        // 1.3.3.247 (2015-11-27)
        // 1.9.5.0   (2018-6-5)
        // SFU
        #region SFU"

        // 1.9.5.0 (2018-6-5)   
        // Sales Record Delete
        #region "Sales Record Delete"
        public string DeleteAllSalesFileRecords(int? UserId, int? ProcessLogId = null)
        {
            string ret = string.Empty;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                if (ProcessLogId.HasValue)
                    db.r2_SalesFileUpload_DeleteRecord_UI(UserId, ProcessLogId);
                else
                    db.r2_Scr_SalesUpload_StagingTable_DeleteAllRecords(UserId);
            }
            catch (Exception ex) {
                ret = ex.Message;                // 1.3.3.247 (2015-10-30) Prepare for C# translate
            }
            return ret;
        }
        #endregion

        // Sales Record Other User List
        #region "Sales Record Other User List"
        public IEnumerable<r2_Scr_SalesUpload_StagingTable_OtherUsersResult> SalesRecord_OtherUsersList(int UserId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Scr_SalesUpload_StagingTable_OtherUsers(UserId);
        }
        #endregion

        // Sales Record Transfer Records
        #region "Sales Record Transfer Records"
        public int SalesRecord_TransferRecord(int UserId, int TransferId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Scr_SalesUpload_TrasferRecords(UserId, TransferId);
        }
        #endregion

        // 1.9.5.0   (2018-6-5)
        // Sales Record Delete Batch
        #region "DeleteBatchSalesFileRecords"
        public string DeleteBatchSalesFileRecords(string SFU_Id_Arr)
        {
            string ret = string.Empty;
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                db.r2_Scr_SalesUpload_StagingTable_DeleteBatch(SFU_Id_Arr);
            }
            catch (Exception ex) {
                ret = ex.Message;
            }
            return ret;
        }

        #endregion


        #endregion

        // 1.3.3.247 (2015-11-27)
        // DDPROCESS
        #region "DDPROCESS"

        // DDA Check Allow
        #region "DDA check Allow"
        //[OperationContract()]
        public IEnumerable<r2_DDProcess_CheckAllowResult> DDProcessCheckAllow(int PolicyId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_DDProcess_CheckAllow(PolicyId).AsEnumerable();
        }
        #endregion

        // Update Void
        #region "Update Void"
        // 1.3.3.247 (2015-10-30)
        //[OperationContract()]
        //public int Update_Void(string PolicyNumber, int UpdatedById)
        //{
        //    int ret = 0;
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    db.CommandTimeout = int.MaxValue;
        //    try {
        //        ret = db.r2_DDProcess_Update_Void(PolicyNumber, UpdatedById, false);
        //    }
        //    catch (Exception ex) {
        //        Debug.WriteLine("Execute Update Void: " + ex.Message.ToString());
        //    }

        //    return ret;
        //}
        #endregion

        // Update Issue To Bank
        #region "Update Issue To Bank"
        // 1.3.3.247 (2015-10-30)
        //[OperationContract()]
        //public int Update_IssueToBank(int TxId, string PolicyNumber, DateTime IssueToBankDate, int UpdatedById)
        //{
        //    int ret = 0;
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    db.CommandTimeout = int.MaxValue;
        //    try {
        //        ret = db.r2_DDProcess_Update_IssueToBank(TxId, PolicyNumber, IssueToBankDate, UpdatedById);
        //    }
        //    catch (Exception ex) {
        //        Debug.WriteLine("Execute Update Issue To Bank: " + ex.Message.ToString());
        //    }

        //    return ret;
        //}
        #endregion

        // Update Success
        #region "Update_Success"
        // 1.3.3.247 (2015-10-30)
        //[OperationContract()]
        //public int Update_Success(int TxId, string PolicyNumber, DateTime SignatureRcvDate, int UpdatedById)
        //{
        //    int ret = 0;
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    db.CommandTimeout = int.MaxValue;
        //    try {
        //        ret = db.r2_DDProcess_Update_Success(TxId, PolicyNumber, SignatureRcvDate, UpdatedById);
        //    }
        //    catch (Exception ex) {
        //        Debug.WriteLine("Execute Update_Success: " + ex.Message.ToString());
        //    }

        //    return ret;
        //}
        #endregion

        // Update Rejected
        #region "Update_Rejected"
        //[OperationContract()]
        //public IEnumerable<r2_DDProcess_Update_RejectedResult> Update_Rejected(int TxId, string PolicyNumber, string RejectReasonCode, DateTime SignatureRcvDate, int UpdatedById)
        //{
        //    IEnumerable<r2_DDProcess_Update_RejectedResult> ret = null;
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    db.CommandTimeout = int.MaxValue;
        //    try {
        //        ret = db.r2_DDProcess_Update_Rejected(TxId, PolicyNumber, SignatureRcvDate, RejectReasonCode, UpdatedById);
        //    }
        //    catch (Exception ex) {
        //        Debug.WriteLine("Execute Update_Rejected: " + ex.Message.ToString());
        //    }

        //    return ret;
        //}
        #endregion

        // -- Update at 1.1.0.31 (2011-6-16)
        // Validate Account Number  
        #region "Validate DDProcess Account Number"
        //[OperationContract()]
        public IEnumerable<r2_Validate_AccNumber_DDProcess_TblResult> Validate_DDProc_AccountNumber(int PolicyId, string AccountNum, int ProdId, int AccTypeId, string BankCode, string BranchCode)
        {
            // this is obselete
            //    Return db.r2_Validate_AccNumber(ProdId, AccTypeId, BankCode, BranchCode)

            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Validate_AccNumber_DDProcess_Tbl(PolicyId, AccountNum, ProdId, AccTypeId, BankCode, BranchCode).AsEnumerable();


        }
        #endregion


        #endregion


        // 1.3.3.247 (2015-11-27)
        // USER MANAGEMENT 
        #region "USER MANAGEMENT"

        // 1.2.4.131 (2013-2-15)
        // 1.3.3.247 (2015-10-30)
        #region "Copy Role Correspondence and Report Listing"
        [OperationContract()]
        public int RoleCopyCorrRpt(int ScrRoleId, int DscRoleId, int CreatedById)
        {
            int ret = 0;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                ret = db.r2_Role_Copy_CorrRpt(ScrRoleId, DscRoleId, CreatedById);
            }
            catch (Exception ex) {
                Debug.WriteLine("RoleCopyCorrRpt: " + ex.Message.ToString());
            }

            return ret;
        }

        #endregion

        // 1.2.4.131 (2013-2-14)
        // 1.3.3.247 (2015-10-30)
        #region "Update All Members Correspondence"
        [OperationContract()]
        public int RoleUpdateAllMembersCorrespondence(int RoleId)
        {
            int ret = 0;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                ret = db.r2_Role_Update_AllMembers_Correspondence(RoleId);
            }
            catch (Exception ex) {
                Debug.WriteLine("RoleUpdateAllMembersCorrespondence: " + ex.Message.ToString());
            }

            return ret;
        }

        #endregion

        // 1.2.4.130 (2013-2-6)
        // 1.3.3.247 (2015-10-30)
        #region "Update All Members Permission"
        [OperationContract()]
        public int RoleUpdateAllMembersPermission(int RoleId)
        {
            int ret = 0;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                ret = db.r2_Role_Update_AllMembers_Permission(RoleId);
            }
            catch (Exception ex) {
                Debug.WriteLine("RoleUpdateAllMembersPermission: " + ex.Message.ToString());
            }

            return ret;
        }

        #endregion

        // 1.2.4.131 (2013-2-14)
        // 1.3.3.247 (2015-10-30)
        #region "Update All Members Report"
        [OperationContract()]
        public int RoleUpdateAllMembersReport(int RoleId)
        {
            int ret = 0;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                ret = db.r2_Role_Update_AllMembers_Report(RoleId);
            }
            catch (Exception ex) {
                Debug.WriteLine("RoleUpdateAllMembersReport: " + ex.Message.ToString());
            }

            return ret;
        }

        #endregion

        // 1.3.3.247 (2015-10-30)
        #region "User Permission Change Profile"
        [OperationContract()]
        public int UserPermissionChangeProfile(int UserId, int TemplateId, int UpdatedById)
        {
            int ret = 0;
            // 1.3.3.247
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                ret = db.r2_User_Permission_ChangeProfile(UserId, TemplateId, UpdatedById);
            }
            catch (Exception ex) {
                Debug.WriteLine("User Permission Change Profile: " + ex.Message.ToString());
            }

            return ret;
        }
        #endregion

        #region "User Profile Insert"
        [OperationContract()]
        public int UserProfileInsert(int UserId, byte[] ProfileData)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_User_Profiles_Insert(UserId, ProfileData);
        }
        #endregion

        #region "User Profile Update"
        [OperationContract()]
        public int UserProfileUpdate(int ProfileId, int UserId, byte[] ProfileData)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_User_Profiles_Update(ProfileId, UserId, ProfileData);
        }
        #endregion

        #endregion

        #region "Delete File in Server file"
        //[OperationContract()]
        public string ServerDeleteFile(string SvrPath, string SvrFile)
        {

            if (SvrPath.EndsWith("\\") == false) {
                SvrPath = SvrPath + "\\";
            }

            try {
                File.Delete(SvrPath + SvrFile);
            }
            catch (Exception ex) {
                return ex.Message;
            }
            return SvrFile;
        }
        #endregion


        // 1.4.1.310 (2016-5-24)
        #region "CORRESPONDENCE"

        #region "ClearCorrespondenceHistoryAndDeleteFile"
        //[OperationContract()]
        public string ClearCorrespondenceHistoryAndDeleteFile(string svr_path_arg, List<CorrespondenceInfo> docs, int user_id)
        {
            string ret = string.Empty;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                string svr_path = db.r2_GetSystemConfiguration(svr_path_arg);
                foreach (CorrespondenceInfo r in docs) {

                    // Clear History
                    db.r2_WFC_ClearCorrByHistoryId(r.doc_id, user_id);

                    // Delete File
                    ret = ServerDeleteFile(svr_path, r.doc_filename);
                }
            }
            catch (Exception ex) {
                ret = ex.Message;
            }
            return ret;
        }

        public partial class CorrespondenceInfo
        {
            public int doc_id { get; set; }
            public string doc_filename { get; set; }
        }
        #endregion


        // 1.4.1.310 (2016-7-28)   Enhance to provide ExtractDataFile, ExtractDataFile_Ext
        // 1.4.1.312 (2016-8-25)   If corr_type is null => ShowAllTypes
        #region "GetCorrespondence_ProdTypeCount"
        public IEnumerable<Correspondence_ProdTypeCount_Result> GetCorrespondence_ProdTypeCount(string corr_type, int user_id, bool show_zerorec)
        {
            List<Correspondence_ProdTypeCount_Result> lst = new List<Correspondence_ProdTypeCount_Result>();
            StoredProdDataContext db = new StoredProdDataContext();
            List<r2_WFC_ProductTypes_ExtDataResult> lst_ext = db.r2_WFC_ProductTypes_ExtData(corr_type).ToList();

            if (!string.IsNullOrEmpty(corr_type)) {
                // Individual Correspondence Type
                List<r2_WFC_ProductTypesResult> lst_indv = db.r2_WFC_ProductTypes(corr_type, user_id, show_zerorec).ToList();
                foreach (r2_WFC_ProductTypesResult r in lst_indv) {
                    Correspondence_ProdTypeCount_Result cp_r = new Correspondence_ProdTypeCount_Result();
                    cp_r.CorrespondenceType = r.CorrespondenceType;
                    cp_r.ProductType = r.ProductType;
                    cp_r.RecordCount = r.RecordCount;

                    r2_WFC_ProductTypes_ExtDataResult r_e = (from c in lst_ext
                                                             where c.CorrespondenceType == r.CorrespondenceType
                                                             && c.ProductType == r.ProductType
                                                             select c).FirstOrDefault();
                    if (r_e != null) {
                        cp_r.ExtractDataFile = r_e.ExtractDataFile;
                        cp_r.ExtractDataFile_Ext = r_e.ExtractDataFile_Ext;
                    }
                    lst.Add(cp_r);
                }

            }
            else {
                // All Correspondence Type
                List<r2_WFC_AllProductTypesResult> lst_all = db.r2_WFC_AllProductTypes(user_id, show_zerorec).ToList();
                foreach (r2_WFC_AllProductTypesResult r in lst_all) {
                    Correspondence_ProdTypeCount_Result cp_r = new Correspondence_ProdTypeCount_Result();
                    cp_r.CorrespondenceType = r.CorrespondenceType;
                    cp_r.ProductType = r.ProductType;
                    cp_r.RecordCount = r.RecordCount;

                    r2_WFC_ProductTypes_ExtDataResult r_e = (from c in lst_ext
                                                             where c.CorrespondenceType == r.CorrespondenceType
                                                             && c.ProductType == r.ProductType
                                                             select c).FirstOrDefault();
                    if (r_e != null) {
                        cp_r.ExtractDataFile = r_e.ExtractDataFile;
                        cp_r.ExtractDataFile_Ext = r_e.ExtractDataFile_Ext;
                    }
                    lst.Add(cp_r);
                }
            }

            return lst.AsEnumerable();
        }

        // 1.4.1.310 (2016-7-28)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)

        public class Correspondence_ProdTypeCount_Result
        {
            [StringLength(2550)]
            public string CorrespondenceType { get; set; }
            [StringLength(2550)]
            public string ProductType { get; set; }
            public int? RecordCount { get; set; }
            public bool? ExtractDataFile { get; set; }
            [StringLength(2550)]
            public string ExtractDataFile_Ext { get; set; }
            public bool Selected { get; set; } = false;                 // 1.5.0.0
        }
        #endregion

        #endregion

        // 1.4.1.310 (2016-5-20)
        // WFC_wcf_ClientLib
        #region "WFC_wcf_ClientLib

        #region "WS_Information"

        #region "Get_WS_URL"
        private static void Get_WS_URL()
        {
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                string host_name = db.r2_GetSystemConfiguration("RAPID_Host");
                string url_scheme = db.r2_GetSystemConfiguration("URLScheme");
                if (!url_scheme.Equals("http") && !url_scheme.Equals("https")) {
                    url_scheme = "http";
                }
                int port_num = 0;
                if (!Int32.TryParse(db.r2_GetSystemConfiguration("WFC_PortNumber"), out port_num)) {
                    switch (url_scheme) {
                        case "http":
                            port_num = 80;
                            break;
                        case "https":
                            port_num = 443;
                            break;
                    }
                }
                _ws_url = string.Format("{0}://{1}:{2}/WFC_wcf_SrvLib/Service1/", url_scheme, host_name, port_num);

                Debug.WriteLine("URL: " + _ws_url);
            }
            catch (Exception ex) {
                Debug.WriteLine("Get_WS_URL: " + ex.Message);
            }
        }
        #endregion

        #region "Get_WS_ADLogon"
        private static void Get_WS_ADLogon()
        {
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                string account_name = db.r2_GetSystemConfiguration("CmdShellProxyAccount_Name");
                string account_pwd = db.r2_GetSystemConfiguration("CmdShellProxyAccount_Pwd");
                if (string.IsNullOrEmpty(account_name) && string.IsNullOrEmpty(account_pwd)) {
                    db.r2_GetRaPIDCredential("Windows", ref account_name, ref account_pwd);
                }

                string[] tmp = account_name.Split('\\');       // format <domain>\<user>
                _ws_domain = tmp[0];
                _ws_user = tmp[1];
                _ws_password = account_pwd;

                //             Debug.WriteLine("D: {0}; U: {1}; P:{2}",  _ws_domain, _ws_user, _ws_password);
            }
            catch (Exception ex) {
                Debug.WriteLine("Get_WS_ADLogon: " + ex.Message);
            }
        }
        #endregion

        #region "WS_URL"
        private static string _ws_url;
        public static string WS_URL
        {
            get
            {
                if (string.IsNullOrEmpty(_ws_url)) {
                    Get_WS_URL();       // Get URL
                }
                return _ws_url;
            }
        }
        #endregion

        #region "WS_DOMAIN"
        private static string _ws_domain;
        public static string WS_DOMAIN
        {
            get
            {
                if (string.IsNullOrEmpty(_ws_domain)) {
                    Get_WS_ADLogon();
                }
                return _ws_domain;
            }
        }
        #endregion

        #region "WS_USER"
        private static string _ws_user;
        public static string WS_USER
        {
            get
            {
                if (string.IsNullOrEmpty(_ws_user)) {
                    Get_WS_ADLogon();
                }
                return _ws_user;
            }
        }
        #endregion

        #region "WS_PASSWORD"
        private static string _ws_password;
        public static string WS_PASSWORD
        {
            get
            {
                if (string.IsNullOrEmpty(_ws_password)) {
                    Get_WS_ADLogon();
                }
                return _ws_password;
            }
        }
        #endregion

        #endregion

        #region "WS_QueryWorkInformation"
        public List<WorkInformation> WS_QueryWorkInformation(string proc_id)
        {
            DataTable dt = WFC_Client.Async_QueryWorkInformation(proc_id, WS_URL, WS_DOMAIN, WS_USER, WS_PASSWORD);
            List<WorkInformation> lst = new List<WorkInformation>();
            foreach (DataRow r in dt.Rows) {
                if (!r.IsNull("proc_id")) {

                    // proc_id
                    WorkInformation wi = new WorkInformation(new Guid(r["proc_id"].ToString()));

                    // Mapping SQL Result into related field of WorkInformation Class except proc_id
                    foreach (PropertyInfo pi in wi.GetType().GetProperties()) {
                        if (!pi.Name.Equals("proc_id")) {

                            string type_name = string.Empty;
                            string field_name = pi.Name;
                            Type pt = pi.PropertyType;
                            if (pt.IsGenericType && pt.GetGenericTypeDefinition() == typeof(Nullable<>)) {
                                Type u_pt = Nullable.GetUnderlyingType(pt);
                                type_name = u_pt.Name;
                            }
                            else {
                                type_name = pt.Name;
                            }

                            //        Debug.WriteLine("Name: " + field_name + "; Type: " + type_name );

                            // Set Value for non-null and the field exist.
                            if (r.Table.Columns.Contains(field_name)) {     // Column Name Exists
                                if (r[field_name] != DBNull.Value) {        // Column Value not NULL
                                    switch (type_name) {
                                        case "String":
                                            pi.SetValue(wi, System.Convert.ToString(r[field_name]), null);
                                            break;
                                        case "Int32":
                                            pi.SetValue(wi, System.Convert.ToInt32(r[field_name]), null);
                                            break;
                                        case "Boolean":
                                            pi.SetValue(wi, System.Convert.ToBoolean(r[field_name]), null);
                                            break;
                                        case "DateTime":
                                            pi.SetValue(wi, System.Convert.ToDateTime(r[field_name]), null);
                                            break;
                                        case "PROC_STATUS":     // RaPID customize ENUM
                                            pi.SetValue(wi, Enum.Parse(typeof(PROC_STATUS), System.Convert.ToString(r[field_name])), null);
                                            break;
                                        case "ProcessLog":
                                            // Reserve that not handle at this stage.
                                            break;
                                    }
                                }
                            }

                        }

                    }


                    // Insert Record
                    lst.Add(wi);
                }

            }
            return lst;
        }
        #endregion

        #region "WS_RemoveWorkInformation"
        public bool WS_RemoveWorkInformation(string proc_id)
        {
            return WFC_Client.Async_RemoveWorkInformation(proc_id,
                                                         WS_URL,
                                                         WS_DOMAIN,
                                                         WS_USER,
                                                         WS_PASSWORD);

        }
        #endregion

        #region "WS_Report_GetParameters

        #region "WS_Report_GetParameters_Result"
        public class WS_Report_GetParameters_Result
        {
            public string err_msg { get; set; }
            public List<Report_Parameters> lst_param { get; set; }
        }
        #endregion



        #region "Report_Parameters"
        public class Report_Parameters
        {
            public string parameter_name { get; set; }
            public string prompt_text { get; set; }
            public string parameter_kind { get; set; }
            public string default_values { get; set; }
        }
        #endregion

        // 2.1.3.0 (2021-6-1)   Encrypt sql_connstr when send to WFC_WindowsService
        public WS_Report_GetParameters_Result WS_Report_GetParameters(string report)
        {
            WS_Report_GetParameters_Result ret = new WS_Report_GetParameters_Result();
            try {
                string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
                var lv = new LOV_Entities();
                if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                    sql_connstr = WFC_Crypto.EncryptData(sql_connstr);
                }
                DataTable dt = WFC_Client.WFC_Report_GetParameters(report, sql_connstr, WS_URL, WS_DOMAIN, WS_USER, WS_PASSWORD);
                ret.lst_param = new List<Report_Parameters>();
                foreach (DataRow r in dt.Rows) {
                    Report_Parameters rp = new Report_Parameters();

                    // parameter_name
                    if (!r.IsNull("parameter_name")) {
                        rp.parameter_name = r["parameter_name"].ToString();
                    }

                    // prompt_text
                    if (!r.IsNull("prompt_text")) {
                        rp.prompt_text = r["prompt_text"].ToString();
                    }

                    // parameter_kind
                    if (!r.IsNull("parameter_kind")) {
                        rp.parameter_kind = r["parameter_kind"].ToString();
                    }

                    // default_values
                    if (!r.IsNull("default_values")) {
                        rp.default_values = r["default_values"].ToString();
                    }

                    // Insert Data
                    ret.lst_param.Add(rp);
                }

            }
            catch (Exception ex) {
                ret.err_msg = WS_HandleException(ex);
            }

            return ret;

        }
        #endregion

        // 1.4.1.313 (2016-8-31)
        #region "WS_Report_GetFileName"

        #region "WS_Report_GetFileName_Result"
        public class WS_Report_GetFileName_Result
        {
            public string err_msg { get; set; }
            public List<string> lst_rpt { get; set; }

        }
        #endregion

        // 1.4.1.322 (2017-1-19)    Add WebInvokeAttribute
        // 2.1.3.0   (2021-6-1)     Encrypt sql_connstr when send to WFC_WindowsService
        public WS_Report_GetFileName_Result WS_Report_GetFileName()
        {
            //// TEST
            //Debug.WriteLine("TOKEN: " + HttpContext.Current.Session["Token"].ToString());

            WS_Report_GetFileName_Result ret = new WS_Report_GetFileName_Result();
            try {
                string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
                var lv = new LOV_Entities();
                if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                    sql_connstr = WFC_Crypto.EncryptData(sql_connstr);
                }
                DataTable dt = WFC_Client.WFC_Report_GetFileName(sql_connstr, WS_URL, WS_DOMAIN, WS_USER, WS_PASSWORD);
                ret.lst_rpt = new List<string>();
                foreach (DataRow r in dt.Rows) {
                    if (!r.IsNull("file_name")) {
                        ret.lst_rpt.Add(r["file_name"].ToString());
                    }
                }
            }
            catch (Exception ex) {
                ret.err_msg = WS_HandleException(ex);
            }
            return ret;
        }
        #endregion

        // 1.4.1.313 (2016-9-2)
        // 2.1.3.0   (2021-6-1)     Encrypt sql_connstr when send to WFC_WindowsService
        #region "WS_GenerateReport"
        public string WS_GenerateReport(string report, string parameters, string export_format, string outputfile, int userid)
        {
            string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
            var lv = new LOV_Entities();
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                sql_connstr = WFC_Crypto.EncryptData(sql_connstr);
            }
            string ret = string.Empty;
            try {


                ret = WFC_Client.Async_WFC_GenerateReport(report,
                                                        parameters,
                                                        export_format,
                                                        outputfile,
                                                        userid,
                                                        sql_connstr,
                                                        WS_URL,
                                                        WS_DOMAIN,
                                                        WS_USER,
                                                        WS_PASSWORD);
            }
            catch (Exception ex) {
                ret = WS_HandleException(ex);
            }

            return ret;
        }
        #endregion

        // 1.4.1.313 (2016-9-6)
        #region "WS_Report_GetOutputFormatList"

        #region "WS_Report_GetOutFormatList_Result"
        public class WS_Report_GetOutFormatList_Result
        {
            public string err_msg { get; set; }
            public List<ReportOutputFormat> lst_format { get; set; }
        }
        #endregion

        #region "ReportOutputFormat"
        public partial class ReportOutputFormat
        {
            public string file_format { get; set; }
            public string file_format_code { get; set; }
            public string file_ext { get; set; }

        }
        #endregion

        public WS_Report_GetOutFormatList_Result WS_Report_GetOutputFormatList()
        {

            WS_Report_GetOutFormatList_Result ret = new WS_Report_GetOutFormatList_Result();
            try {
                DataTable dt = WFC_Client.WFC_Report_GetOutputFormatList(WS_URL, WS_DOMAIN, WS_USER, WS_PASSWORD);

                ret.lst_format = new List<ReportOutputFormat>();
                foreach (DataRow r in dt.Rows) {
                    string file_format = r["file_format"].ToString();
                    string file_format_code = r["file_format_code"].ToString();
                    string file_ext = r["file_ext"].ToString();
                    ret.lst_format.Add(new ReportOutputFormat {
                         file_format = file_format,
                         file_format_code = file_format_code,
                         file_ext =file_ext
                    });
                }
            }
            catch (Exception ex) {
                ret.err_msg = WS_HandleException(ex);
            }
            return ret;
        }

        #endregion

        #region "WS_GenerateCorrespondence"
        // 2.1.3.0   (2021-6-1)     Encrypt sql_connstr when send to WFC_WindowsService
        public string WS_GenerateCorrespondence(string prod_type, string corr_type, int user_id)
        {
            string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
            var lv = new LOV_Entities();
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                sql_connstr = WFC_Crypto.EncryptData(sql_connstr);
            }
            string ret = string.Empty;
            try {

                ret = WFC_Client.Async_WFC_GenerateCorrespondence(prod_type,
                                                                  corr_type,
                                                                  user_id,
                                                                  sql_connstr,
                                                                  WS_URL,
                                                                  WS_DOMAIN,
                                                                  WS_USER,
                                                                  WS_PASSWORD);
            }
            catch (Exception ex) {
                ret = WS_HandleException(ex);
            }

            return ret;
        }
        #endregion

        // 2.0.12.0  (2020-4-8)     Add Optional pdf_no_pwd  (linked with WFC_wcf_ClientLib.dll ver 1.4.3.0)
        // 2.1.3.0   (2021-6-1)     Encrypt sql_connstr when send to WFC_WindowsService
        #region "WS_GenerateCorrespondenceIndividual"
        public string WS_GenerateCorrespondenceIndividual(int policy_id, int user_id, bool pdf_no_pwd = false)
        {
            string sql_connstr = ConfigurationManager.ConnectionStrings["Responder2_SV"].ConnectionString;
            var lv = new LOV_Entities();
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                sql_connstr = WFC_Crypto.EncryptData(sql_connstr);
            }
            string ret = string.Empty;
            try {
                ret = WFC_Client.Async_WFC_GenerateCorrespondenceIndividual(policy_id,
                                                                            user_id,
                                                                            sql_connstr,
                                                                            WS_URL,
                                                                            WS_DOMAIN,
                                                                            WS_USER,
                                                                            WS_PASSWORD,
                                                                            pdf_no_pwd);

            }
            catch (Exception ex) {
                ret = WS_HandleException(ex);
            }
            return ret;
        }
        #endregion

        #region "WS_HandleException"
        private string WS_HandleException(Exception ex)
        {
            string ret_msg = string.Empty;

            // Debug
            Debug.WriteLine("WS_HandleException: " + ex.GetType().Name);

            // Web Exception
            if (ex is WebException) {
                WebException web_ex = (WebException)ex;
                if (web_ex.InnerException != null) {
                    if (!string.IsNullOrEmpty(web_ex.InnerException.Message)) {
                        ret_msg = web_ex.InnerException.Message;
                    }
                }
            }

            if (string.IsNullOrEmpty(ret_msg)) {
                ret_msg = ex.Message;
            }

            return ret_msg;
        }
        #endregion

        #region "WS_FindDoc_ByPolicyId"
       
        public IEnumerable<r2_WFC_WS_FindDoc_ByPolicyIdResult> WS_FindDoc_ByPolicyId(int policy_id)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_WFC_WS_FindDoc_ByPolicyId(policy_id);
        }
        #endregion

        // 2.1.1.0   (2020-10-14)    Change PDF Password
        // 2.1.3.0   (2021-6-1)      Encrypt old_password and new_password when send to WFC_WindowsService
        #region "WS_PDF_ChangePassword"
        public string WS_PDF_ChangePassword(string pdf_file, string old_password, string new_password, string new_pdf_file)
        {
            string ret = string.Empty;
            try {
                var lv = new LOV_Entities();
                if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "WFC_EncryptSensitiveData" && c.ControlValue == "1")) {
                    old_password = WFC_Crypto.EncryptData(old_password);
                    new_password = WFC_Crypto.EncryptData(new_password);
                }
                ret = WFC_Client.PDF_ChangePassword(pdf_file,
                                                    old_password,
                                                    new_password,
                                                    new_pdf_file,
                                                    WS_URL,
                                                    WS_DOMAIN,
                                                    WS_USER,
                                                    WS_PASSWORD);
            }
            catch (Exception ex) {
                ret = WS_HandleException(ex);
            }

            return ret;
        }
        #endregion

        #endregion


    }
}