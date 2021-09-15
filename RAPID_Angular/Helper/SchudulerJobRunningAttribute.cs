using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Controllers;
using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Helper
{
    // This is to bypass action when Scheduler Job is running and return isOK = false 
    public class SchudulerJobRunningAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            bool IsRunning = false;
            try {
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._IsCheckScheduledJob) {
                        var sv = new StoredProcedure_SV();
                        IsRunning = sv.IsSchedulerJobRunning();
                    }
                }
            }
            catch {

            }

            if (IsRunning) {
                bool isOK = false;
                dynamic result = new
                {
                    isOK = isOK
                };
                if (!isOK) {
                    string title = Resource.msg_title_ScheduledJob;
                    dynamic dlg = new
                    {
                        title = title,
                        content = RapidBaseController.TextToHtml(Resource.msg_msg_ScheduledJob_Running_NoOperation),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
                filterContext.Result = new JsonResult { Data = result };
                return;
            }
            else
                base.OnActionExecuting(filterContext);

        }
    }
}