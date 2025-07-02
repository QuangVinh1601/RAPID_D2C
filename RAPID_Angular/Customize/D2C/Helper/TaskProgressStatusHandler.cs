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
                    case "RegenECorr":
                        tps = RegenECorr(wi);   // 2.0.10.0 (2019-12-3)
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

                // 2.3.2.0 (2025-6-26)
                string title = "";
                switch (wi.proc_parameters)
                {
                    case "1":
                        title = Resource.msg_title_Send_ePolicy;
                        break;
                    case "2":
                        title = Resource.msg_title_Send_eCorrespondence;
                        break;
                    case "3":
                        title = Resource.msg_title_Send_eInvoiceDocument;
                        break;           
                }


                switch (ret) {
                    case PROC_STATUS.Completed:
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        tps.title = title;
                        tps.icon = "info";
                        switch (wi.proc_parameters)         // 2.3.2.0 (2025-6-26)
                        {
                            case "1":
                                tps.content = Resource.msg_msg_Send_ePolicy_Success;
                                break;
                            case "2":
                                tps.content = Resource.msg_msg_Send_eCorrespondence_Success;
                                break;
                            case "3":
                                tps.content = Resource.msg_msg_Send_eInvoiceDocument_Success;
                                break;
                        }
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


        // 2.0.10.0 (2019-12-3)
        #region "RegenECorr"
        public TaskProgressStatus RegenECorr(WorkInformation wi)
        {
            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.updateEvent = "policy_sms:hub_update_event";      // 2.0.1.0 (2018-8-11)

                int policy_id = -1;
                bool is_policy_id = false;
                string title = Resource.msg_title_Correspondence;
                string content = Resource.msg_msg_Regenerate_eCorrespondence_Success;
                string[] par = wi.proc_parameters.Split('|');
                if (par.Count() >= 2) {
                    is_policy_id = Int32.TryParse(par[0], out policy_id);
                    //title = (par[1] == "0") ? Resource.msg_title_Send_eCorrespondence : Resource.msg_title_Send_ePolicy;
                    content = (par[1] == "0") ? Resource.msg_msg_Regenerate_eCorrespondence_Success : Resource.msg_msg_Regenerate_ePolicy_Success;
                }

                switch (ret) {
                    case PROC_STATUS.Completed:
                        tps.percentage = 100.0;
                        tps.isCompleted = true;
                        tps.title = title;
                        tps.icon = "info";
                        tps.content = content;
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