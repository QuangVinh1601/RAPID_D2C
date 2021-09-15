using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class SalesFileUploadUploadEventsController
    {

        #region "ExportSFUResponseFiles"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ExportSFUResponseFiles(TaskParameterModel data)
        {
            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            bool isOK = true;
            string errmsg = null;

            // --------------------------------------------------------------------------------------------------------
            // ExportSFUResponseFiles
            Guid? guid = null;
            try {
                var par = new StoredProcedure_SV.Export_SFU_Response_Files_InputParameters();
                par.user_id = rs._UserId;
                par.date_from = data.date1.Value;
                par.date_to = data.date2.Value;
                guid = sv.Export_SFU_Response_Files(par);
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ex.Message;
            }

            // -----------------------------------------------------------------------------------------------------
            // Return Value
            dynamic result = new
            {
                isOK = isOK,
                guid = guid.ToString()
            };
            if (!isOK) {

                // -----------------------------------------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUploadError,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Customize_AddCheckRunningTask"
        static partial void Customize_AddCheckRunningTask(ref List<string> task_names)
        {
            if (task_names != null) {
                task_names.Add("Export_SFU_Response_Files");
            }
        }
        #endregion
    }
}