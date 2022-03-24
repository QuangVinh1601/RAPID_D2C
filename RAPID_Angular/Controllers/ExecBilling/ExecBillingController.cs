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

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Execute_Billing, form_name2 = Permission.Execute_Billing)]
    public partial class ExecBillingController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "ExecBilling";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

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
                    all_processing_method = string.IsNullOrEmpty(GetProcessingMethodFromWS(c)) ? true : false,
                    processing_method = GetProcessingMethodFromWS(c),
                    bill_to_date = c.wi.db_proc_logs.BillPeriod,
                    post_date = c.wi.db_proc_logs.PostDate
                }).FirstOrDefault();
            }

            dynamic result = new
            {
                formId = "task_event",
                perm = SessionManager.LoadPermission(Permission.Execute_Billing),
                dgc = LoadDgcInfo(),
                lov_processingmethod = LoadProcessingMethod(),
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
                lbl_ExecuteBillingStatus = Resource.lbl_ExecuteBillingStatus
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
              new dgcInfo { order=2, header=Resource.dgc_BillPeriod, binding="BillPeriod", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=3, header=Resource.dgc_PostDate, binding="PostDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=4, header=Resource.dgc_ProcessStatus, binding="ProcessStatus", width="150", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_TotalRecords, binding="TotalRecords", width="100", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_ProcessStart, binding="ProcessStart", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=8, header=Resource.dgc_ProcessEnd, binding="ProcessEnd", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},

              new dgcInfo { order=9, header=Resource.dgc_FirstBilling, binding="FirstTimeBilling", width="100", readOnly="true" },
              new dgcInfo { order=10, header=Resource.dgc_FirstBilling_Rebill, binding="FirstTimeBilling_Rebill", width="100", readOnly="true" },
              new dgcInfo { order=11, header=Resource.dgc_SubSequent, binding="SubSeqBilling", width="100", readOnly="true" },
              new dgcInfo { order=12, header=Resource.dgc_SubSequent_Rebill, binding="SubSeqBilling_Rebill", width="100", readOnly="true" },
              new dgcInfo { order=13, header=Resource.dgc_DebitAdj, binding="DebitAdj", width="100", readOnly="true" },
              new dgcInfo { order=14, header=Resource.dgc_CreditAdj, binding="CreditAdj", width="100", readOnly="true" },

              new dgcInfo { order=15, header=Resource.dgc_Reins_Debit, binding="Reins_Debit", width="100", readOnly="true" },
              new dgcInfo { order=16, header=Resource.dgc_Tabarru_Credit, binding="Tabarru_Credit", width="100", readOnly="true" },
              new dgcInfo { order=17, header=Resource.dgc_Tabarru_Debit, binding="Tabarru_Debit", width="100", readOnly="true" },

              new dgcInfo { order=18, header=Resource.dgc_Description, binding="ProcessDescription", width="600", readOnly="true" },
              new dgcInfo { order=19, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Execute_Billing;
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
                     "IDX_PROCESSTYPE_EXECUTEBILLING"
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

        // 2.1.4.0 (2021-7-26)  Rename from ExecBilling to DoExec
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "DoExec"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult DoExec(TaskParameterModel data)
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
                par.proctype_arg = "IDX_PROCESSTYPE_EXECUTEBILLING";
                par.status_arg = "IDX_PROCESSSTATUS_INPROGRESS";
                par.createdby = rs._UserName;
                par.proc_method = (!data.allProcessingMethod.Value) ? data.processingMethod : null;
                par.billperiod = data.date1;
                par.postdate = data.date2;
                //par.pending = true;                             // set on 
                proc_id = sv.ProcessLogInsert(par);
            }
            catch (Exception ex) {
                Debug.WriteLine(ParseException(ex, GetMethodName()));
            }

            // --------------------------------------------------------------------------------------------------------
            // Exec Billing
            Guid? guid = null;
            if (proc_id.HasValue) {
                var lv = new LOV_Entities();
                var par = new StoredProcedure_SV.Billing_Execute_InputParameters();
                par.UserId = rs._UserId.Value;
                par.ProcessLogId = proc_id.Value;
                par.ProcessingMethodId = (!data.allProcessingMethod.Value) ?
                                        lv.LOV_ProcessingMethod.Where(c => c.LookupValue == data.processingMethod).Select(c => c.LookupId).FirstOrDefault() :
                                        0;
                par.BillPeriod = data.date1.Value;
                par.PostDate = data.date2.Value;
                par.PolicyId = 0;

                guid = sv.Billing_Execute(par);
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
                string err_msg = string.Format(Resource.msg_msg_Process_Run_Others, Resource.menu_ExecuteBilling);
                string tps_desc = Resource.status_Billing_Completed;
                var tps = UpdateRunByOtherUsers(proc_id, err_msg, tps_desc);


                // Return ActionResult
                return Json(new
                {
                    isOK = false,
                    tps = tps,
                    icon = "error",
                    title = Resource.msg_title_BillingExecute,
                    content = TextToHtml(err_msg + ' ' + Resource.msg_msg_Process_Try_Later),
                    button1 = Resource.btn_OK

                }, JsonRequestBehavior.AllowGet);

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
                "Billing_Execute"
            };
            Customize_AddCheckRunningTask(ref task_names);
            return sv.GetRunningTaskSession(rs._UserId.Value, task_names);

        }

        static partial void Customize_AddCheckRunningTask(ref List<string> task_names);
        #endregion

    }
}