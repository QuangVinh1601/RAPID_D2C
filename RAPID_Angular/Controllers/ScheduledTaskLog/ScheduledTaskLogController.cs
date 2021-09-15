using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Net;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.ScheduledTasks, form_name2 = Permission.ScheduledTasks)]
    public class ScheduledTaskLogController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "ScheduledTaskLog";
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

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.ScheduledTasks);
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

              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_TaskDescription, binding="ProcessDescription", width="600", readOnly="true", wordWrap="true" },
              new dgcInfo { order=3, header=Resource.dgc_TaskStatus, binding="ProcessStatus", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_TotalRecords, binding="TotalRecords", width="150", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_ProcessStart, binding="ProcessStart", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=6, header=Resource.dgc_ProcessEnd, binding="ProcessEnd", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=7, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            SetDgcOrder_Width(ref dgci, Permission.ScheduledTasks);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        // 2.1.3.0 (2021-7-9)      AppScan Fix: Possible Server Path Disclosure Pattern Found
        // 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR
        #region "Page"
        [ValidateFormToken]
        public ActionResult Page()
        {
            try {
                var db = new RL2_Entities();
                var data = db.Scr_ScheduledTask.OrderByDescending(c => c.Created)
                                               .Take(500)
                                               .Select(c => new SchedulerTaskResult {
                                                   Created = c.Created,
                                                   ProcessDescription = c.ProcessDescription,
                                                   ProcessStatus = c.ProcessStatus,
                                                   TotalRecords = c.TotalRecords,
                                                   ProcessStart = c.ProcessStart,
                                                   ProcessEnd = c.ProcessEnd,
                                                   CreatedBy = c.CreatedBy
                                               })
                                               .ToList();

                FilterDescription<SchedulerTaskResult>(data, db, "ProcessDescription");   // 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR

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
    }
}