using RAPID_Angular.Controllers;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{
    public partial class TaskProgressStatusHandler
    {
        partial void Customize_CheckTaskStatus(WorkInformation wi, ref TaskProgressStatus tps)
        {
            if (wi != null) {
                switch (wi.proc_task_name) {
                    case "SendEMail":
                        tps = SendEMail(wi);
                        break;
                }
            }
        }


        #region "SendEMail"
        public TaskProgressStatus SendEMail(WorkInformation wi)
        {
            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.updateEvent = "policyattachment:hub_update_event";      // 2.0.1.0 (2018-8-11)

                // 2.0.6.0 (2019-3-26)
                string title = (wi.proc_parameters == "2") ? Resource.msg_title_Send_eCorrespondence : Resource.msg_title_Send_ePolicy;

                switch (ret) {
                    case PROC_STATUS.Completed:
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        tps.title = title;
                        tps.icon = "info";
                        tps.content = (wi.proc_parameters == "2") ? Resource.msg_msg_Send_eCorrespondence_Success : Resource.msg_msg_Send_ePolicy_Success; 
                        tps.button1 = Resource.btn_OK;
                        break;
                    case PROC_STATUS.CompletedWithError:
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        tps.isOK = false;
                        tps.title = title;
                        tps.icon = "error";
                        tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                        tps.button1 = Resource.btn_OK;
                        break;
                    default:
                        tps.percentage = 0.0;
                        break;
                }

            }

            return tps;
        }
        #endregion


    }
}