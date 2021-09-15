using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{


    #region "TaskProgressStatusHandler"
    public partial class TaskProgressStatusHandler
    {
        partial void Customize_CheckTaskStatus(WorkInformation wi, ref TaskProgressStatus tps)
        {
            if (wi != null) {
                switch (wi.proc_task_name) {
                    // SFU
                    case "Export_SFU_Response_Files":
                        tps = ExportSFUResponseFiles(wi);
                        break;
                }
            }
        }

        #region "ExportSFUResponseFiles"
        public TaskProgressStatus ExportSFUResponseFiles(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                switch (ret) {
                    case PROC_STATUS.Completed:
                        tps.processStatus = Resource.status_Completed;
                        tps.progressDescription = Resource.status_GenerateResponseFiles + Resource.status_Completed + ".";
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        break;
                    case PROC_STATUS.CompletedWithError:
                        tps.processStatus = Resource.status_CompletedWithError;
                        tps.progressDescription = Resource.status_GenerateResponseFiles + Resource.status_CompletedWithError + ".";
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        break;
                    default:
                        tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                        tps.progressDescription = Resource.status_GenerateResponseFiles_InProcess;
                        tps.percentage = 0.0;
                        break;
                }

            }

            return tps;
        }
        #endregion
    }
    #endregion
}