using RAPID_Angular.Controllers;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace RAPID_Angular.Helper
{
    public partial class TaskProgressStatusHandler
    {

        private List<LOV_ProcessStatus> process_status;
        private List<LOV_ProcessingMethod> processing_method;

        public TaskProgressStatusHandler()
        {
            var lv = new LOV_Entities();
            process_status = lv.LOV_ProcessStatus.ToList();
            processing_method = lv.LOV_ProcessingMethod.ToList();
        }

        #region "CheckTaskStatus"
        public TaskProgressStatus CheckTaskStatus(Guid taskid)
        {
            TaskProgressStatus tps = null;

            try {

                var sv = new StoredProcedure_SV();
                WorkInformation wi = sv.WorkSession_Query(taskid);
                if (wi == null) {       // If not exists, check taskid from WFC_WindowsService
                    var wis = sv.WS_QueryWorkInformation(taskid.ToString());
                    if (wis.Count > 0) {
                        wi = wis[0];            // First Record
                    }
                }
                if (wi != null) {

                    switch (wi.proc_task_name) {
                        case "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute":
                        case "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi":
                            tps = PolicyBilling_Insert_Update_Refund_PaidDebit_Execute(wi);
                            break;
                        case "SalesFileImport":
                            tps = SalesFileImport(wi);
                            break;
                        case "SalesRecordValidationAndUpload":
                            tps = SalesRecordValidationAndUpload(wi);
                            break;
                        case "DDProcessExportFile":
                            tps = DDProcessExportFile(wi);
                            break;
                        case "DDProcessImportFile":
                            tps = DDProcessImportFile(wi);
                            break;
                        case "Billing_Execute":
                            tps = Billing_Execute(wi);
                            break;
                        case "PostRecon_Execute":
                            tps = PostRecon_Execute(wi);
                            break;
                        case "ExportBillFiles":
                            tps = ExportBillFiles(wi);
                            break;
                        case "ImportReconFile":
                            tps = ImportReconFile(wi);
                            break;
                        case "AsyncWFCGenerateReport":
                            tps = AsyncWFCGenerateReport(wi);
                            break;
                        case "AsyncWFCGenerateCorrespondence":
                            tps = AsyncWFCGenerateCorrespondence(wi);
                            break;
                        case "AsyncWFCGenerateCorrespondenceIndividual":
                            tps = AsyncWFCGenerateCorrespondence(wi);           // Same approach as AsyncWFCGenerateCorrespondence
                            break;
                        case "WFC_ExportToDataFile":
                            tps = WFC_ExportToDataFile(wi);
                            break;
                        default:
                            Customize_CheckTaskStatus(wi, ref tps);
                            break;

                    }

                    // Debug
                    if (tps != null) {
                        Debug.WriteLine("time: {0}; status: {1}; progress: {2}; pct: {3}.",
                          tps.startTime, tps.processStatus,
                          tps.progressDescription, tps.percentage);
                    }

                }


            }
            catch (Exception ex) {
                Debug.WriteLine("TaskProgressStatusHandler:CheckTaskStatus : " + ex.Message);
            }

            return tps;
        }

        partial void Customize_CheckTaskStatus(WorkInformation wi, ref TaskProgressStatus tps);
        #endregion

        // 2.0.6.0 (2019-5-9)   Bug Fix
        #region "PolicyBilling"
        public TaskProgressStatus PolicyBilling_Insert_Update_Refund_PaidDebit_Execute(WorkInformation wi)
        {

            TaskProgressStatus tps = null;

            if (wi != null) {

                tps = new TaskProgressStatus();

                tps.processStatus = wi.proc_status.ToString();

                bool isCompleted = false;
                if (wi.proc_status == PROC_STATUS.Completed)
                    isCompleted = true;
                else if (wi.proc_status == PROC_STATUS.CompletedWithError) {
                    isCompleted = true;
                    tps.isOK = false;
                    tps.progressDescription = string.Empty;

                    // Message Box Prompt
                    tps.title = Resource.msg_title_Insert_Billing;
                    tps.icon = "error";
                    tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                    tps.button1 = Resource.btn_OK;
                }
                else {
                    tps.progressDescription = wi.proc_result;
                }

                tps.isCompleted = isCompleted;
            }

            return tps;
        }
        #endregion

        #region "SalesFileUpload"
        public TaskProgressStatus SalesFileImport(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); 

                if (process_status != null) {
                    string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (status_key) {
                        case "IDX_PROCESSSTATUS_COMPLETED":
                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_UploadSalesFile + Resource.status_Completed + ".";
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            DeleteServerFile("ServerSalesFilePath", rec.ProcessPath);
                            break;
                        case "IDX_PROCESSSTATUS_COMPLETEDWITHERROR":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {
                                tps.processStatus = Resource.status_CompletedWithError;
                                tps.progressDescription = Resource.status_UploadSalesFile + Resource.status_CompletedWithError + ".";
                                tps.percentage = 100.0;
                                tps.isCompleted = true;
                                DeleteServerFile("ServerSalesFilePath", rec.ProcessPath);

                                // 1.9.7.0 (2018-7-25)
                                if (rec.TotalRecords > 0) {
                                    tps.isOK = false;
                                    tps.title = Resource.msg_title_SalesFileUploadError;
                                    tps.icon = "error";
                                    tps.content = RapidBaseController.TextToHtml(string.Format(Resource.msg_msg_SalesFileUpload_Fails_Click, rec.ProcessDescription));
                                    tps.button1 = Resource.btn_OK;
                                    tps.clickAction1 = "sfu:precheckerror";
                                } else if (wi.proc_status == PROC_STATUS.CompletedWithError && !string.IsNullOrWhiteSpace(wi.proc_result)) {
                                    // Handle Stored Proc raise exception

                                    // Update ProcessLog
                                    if(wi.db_proc_logs != null) {
                                        var sv = new StoredProcedure_SV();
                                        var par = new StoredProcedure_SV.ProcessLogUpdate_Parameter();
                                        par.proc_id = wi.db_proc_logs.ProcessLogId.Value;
                                        par.status_arg = "IDX_PROCESSSTATUS_COMPLETEDWITHERROR";
                                        par.proc_path = wi.db_proc_logs.ProcessPath;
                                        par.proc_desc = Resource.status_UploadSalesFile  + wi.proc_result;
                                        par.totalsize = wi.db_proc_logs.TotalRecords;
                                        par.pending = false;
                                        sv.ProcessLogUpdate(par);
                                    }

                                    // Message Box Prompt
                                    tps.isOK = false;
                                    tps.title = Resource.msg_title_SalesFileUploadError;
                                    tps.icon = "error";
                                    tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                                    tps.button1 = Resource.btn_OK;
                                }



                            }
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            tps.progressDescription = Resource.status_ImportSalesFile;
                            tps.percentage = 100.0;
                            break;
                    }
                }

            }

            return tps;
        }

        public TaskProgressStatus SalesRecordValidationAndUpload(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (status_key) {
                        case "IDX_PROCESSSTATUS_INPROGRESSVERIFICATION":
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            tps.progressDescription = Resource.status_VerifyingAndUploadingSalesRecord;
                            tps.percentage = 0.0;
                            break;
                        case "IDX_PROCESSSTATUS_COMPLETED":
                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_UploadData_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            break;
                        case "IDX_PROCESSSTATUS_COMPLETEDWITHERROR":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {
                                tps.processStatus = Resource.status_CompletedWithError;
                                tps.progressDescription = Resource.status_UploadSalesFile + Resource.status_CompletedWithError + ".";
                                tps.percentage = 100.0;
                                tps.isCompleted = true;
                                //ErrorMessage(rec.ProcessDescription);
                            }
                            break;
                        default:
                            // Sale Upload Update Status
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0) {
                                tps.progressDescription = string.Format(Resource.status_UploadData_withCurrentUploadSize, string.Format( "{0:N0}", rec.CurrentRecords), string.Format("{0:N0}",rec.TotalRecords));  // 1.9.4.0 (2018-6-1)
                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0; 
                            }
                            else {
                                tps.progressDescription = Resource.status_VerifyingAndUploadingSalesRecord;
                                tps.percentage = 0.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }
        #endregion

        #region "DDAHandle"
        // 2.1.3.0 (2021-5-28)  Handle No Bill File Exported
        public TaskProgressStatus DDProcessExportFile(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:

                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_ExportDDAFile_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            

                            // Update Complete Status
                            var files = ExportFileData.ParseExportFileInfo(rec.ProcessPath, "ServerDDAExcelPath");
                            tps.export = new ExportFileInfo
                            {
                                title = Resource.msg_title_ExportDDAFile,
                                content = (files.Count > 0) ?  Resource.msg_msg_ExportDDAFile : Resource.msg_msg_ExportDDAFile_NoFile,
                                files = files,
                                no_click_reminder = (files.Count > 0) ? Resource.msg_msg_ExportDDAFile_Reminder : ""
                            };

               

                            DDProcessController.UpdateLogSuccess(rec.ProcessLogId, files);     // Per controller ?
                            
                            break;
                        case PROC_STATUS.CompletedWithError:
                            
                            tps.processStatus = Resource.status_CompletedWithError;
                            tps.progressDescription = Resource.status_ExportDDAFile_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;


                            UpdateCompleteStatusWithError(ref tps, wi,
                                                         "IDX_PROCESSTYPE_EXPORTDDAFILE",
                                                         Resource.msg_title_ExportDDAFileError, Resource.msg_msg_ExportDDAFile_Fail);

                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0) {
                                tps.progressDescription = string.Format(Resource.status_ExportDDAFile_withCurrentUploadSize, rec.ProcessDescription, rec.CurrentRecords, rec.TotalRecords);
                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                            }
                            else {
                                tps.progressDescription = Resource.status_ExportDDAFile_InProgress;
                                tps.percentage = 0.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }

        public TaskProgressStatus DDProcessImportFile(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_UploadData_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            DeleteServerFile("ServeDDAExcelPath", rec.ProcessPath);

                            break;
                        case PROC_STATUS.CompletedWithError:

                            tps.processStatus = Resource.status_CompletedWithError;
                            tps.progressDescription = Resource.status_UploadData_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            UpdateCompleteStatusWithError(ref tps, 
                                                         wi, "IDX_PROCESSTYPE_IMPORTDDAFILE",
                                                         Resource.msg_title_ImportDDAFileError, 
                                                         Resource.msg_msg_ImportDDFile_Fail,
                                                         wi.db_proc_logs.ProcessPath);
                            DeleteServerFile("ServeDDAExcelPath", rec.ProcessPath);
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0) {
                                tps.progressDescription = string.Format(Resource.status_ImportDDAFile_withCurrentUploadSize, rec.ProcessPath, rec.CurrentRecords, rec.TotalRecords);
                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                            }
                            else {
                                tps.progressDescription = Resource.status_ProcessingRecord;
                                tps.percentage = 0.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }

        #endregion

        #region "ExportBillFiles"

        // 2.1.3.0 (2021-5-28)  Handle No Bill File Exported
        public TaskProgressStatus ExportBillFiles(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (status_key) {
                        case "IDX_PROCESSSTATUS_COMPLETED":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {

                                tps.processStatus = Resource.status_Completed;
                                tps.progressDescription = Resource.status_ExportBillFiles_Completed;
                                tps.percentage = 100.0;
                                tps.isCompleted = true;

                                
                                // Bill File Handle
                                var files = ExportFileData.ParseExportFileInfo(rec.ProcessPath, "ServerBillFilePath");
                                tps.export = new ExportFileInfo
                                {
                                    title = Resource.msg_title_DownloadBillFiles,
                                    content = (files.Count > 0) ? Resource.msg_msg_DownloadBillFiles : Resource.msg_msg_DownloadBillFiles_NoFile,
                                    files = files,
                                    no_click_reminder = (files.Count > 0) ? Resource.msg_msg_DownloadBillFiles_Reminder : ""
                                };

                                // Archive File
                                ExportBillFileController.ArchiveFiles(files, "ServerBillFilePath", "ServerBillArchivePath");

                                // Update Process Log
                                ExportBillFileController.UpdateLogSuccess(rec.ProcessLogId, files);     // Per controller ?

                            }
                            break;
                        case "IDX_PROCESSSTATUS_COMPLETEDWITHERROR":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {
                                tps.processStatus = Resource.status_CompletedWithError;
                                tps.progressDescription = Resource.status_ExportBillFiles_Completed;
                                tps.percentage = 100.0;
                                tps.isCompleted = true;


                                UpdateCompleteStatusWithError(ref tps, wi,
                                                       "IDX_PROCESSTYPE_DOWNLOADBILLFILES",
                                                       Resource.msg_title_ExportBillFileError, Resource.msg_msg_ExportBillFile_Fail);
                            }
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0 && rec.CurFile > 0) {
                                string proc_mthd = string.Empty;
                                if(wi.db_proc_logs != null) {
                                    if (wi.db_proc_logs.ProcessingMethod.HasValue) {
                                        proc_mthd = processing_method.Where(c => c.LookupId == wi.db_proc_logs.ProcessingMethod.Value)
                                                                     .Select(c => c.LookupValue)
                                                                     .FirstOrDefault();
                                    }
                                }
                                tps.progressDescription = string.Format(Resource.status_ExportBillFile_withCurrentUploadSize, proc_mthd, rec.CurFile, rec.TotalFile, rec.CurrentRecords, rec.TotalRecords); ;
                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                            }
                            else {
                                tps.progressDescription = Resource.status_ExportBillFiles_InProgress;
                                tps.percentage = 0.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }
        #endregion

        #region "ImportReconFile"

        public TaskProgressStatus ImportReconFile(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    //string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_UploadData_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            DeleteServerFile("ServerReconFilePath", rec.ProcessPath);           // WC 2022-9-21  Typo Error
                            break;
                        case PROC_STATUS.CompletedWithError:
                            tps.processStatus = Resource.status_CompletedWithError;
                            tps.progressDescription = Resource.status_UploadData_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;


                            UpdateCompleteStatusWithError(ref tps,
                                                        wi, "IDX_PROCESSTYPE_UPLOADRECON",
                                                        Resource.msg_title_ImportReconFileError,
                                                        Resource.msg_msg_ImportReconFile_Fail,
                                                        wi.db_proc_logs.ProcessPath);

                            DeleteServerFile("ServerReconFilePath", rec.ProcessPath);         // WC 2022-9-21 Type Error
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0) {
                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                                tps.progressDescription = string.Format(Resource.status_UploadData_withCurrentUploadSize, string.Format("{0:N0}", rec.CurrentRecords), string.Format("{0:N0}", rec.TotalRecords));  // 1.9.4.0 (2018-6-1)
                            }
                            else {
                                tps.progressDescription = Resource.status_ImportRecon_InProgress;
                            }
                            break;
                    }
                }

            }

            return tps;
        }
        #endregion
        
        #region "PostRecon_Execute"

        public TaskProgressStatus PostRecon_Execute(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (status_key) {
                        case "IDX_PROCESSSTATUS_COMPLETED":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {

                                tps.processStatus = Resource.status_Completed;
                                tps.progressDescription = Resource.status_PostReconProcessCompleted;
                                tps.percentage = 100.0;
                                tps.isCompleted = true;

                            }
                            break;
                        case "IDX_PROCESSSTATUS_COMPLETEDWITHERROR":
                            if (wi.proc_status == PROC_STATUS.Completed || wi.proc_status == PROC_STATUS.CompletedWithError) {
                                tps.processStatus = Resource.status_CompletedWithError;
                                tps.progressDescription = Resource.status_PostReconProcessCompleted;
                                tps.percentage = 100.0;
                                tps.isCompleted = true;


                                // Only Prompt Error Message Box
                                UpdateCompleteStatusWithError(
                                        ref tps, 
                                        wi,
                                        "IDX_PROCESSTYPE_POSTRECON",
                                        Resource.msg_title_PostRecon,
                                        null,
                                        null,
                                        rec.ProcessDescription,
                                        false
                                    );

                            }
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            tps.progressDescription = Resource.status_PostRecon_InProgress;
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0 ) {
                                 tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }
        #endregion

        #region "Billing_Execute"
        public TaskProgressStatus Billing_Execute(WorkInformation wi)
        {

            TaskProgressStatus tps = null;
            PROC_STATUS ret = wi.proc_status;
            ProcessLog rec = wi.db_proc_logs;

            if (wi != null) {

                tps = new TaskProgressStatus();
                tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"); ;

                if (process_status != null) {
                    string status_key = process_status.Where(c => c.LookupId == rec.ProcessStatus).Select(c => c.LookupKey).FirstOrDefault();
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.processStatus = Resource.status_Completed;
                            tps.progressDescription = Resource.status_Billing_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            tps.billingStatus = 100;

                            break;
                        case PROC_STATUS.CompletedWithError:

                            tps.processStatus = Resource.status_CompletedWithError;
                            tps.progressDescription = Resource.status_Billing_Completed;
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            tps.billingStatus = 100;

                            // Prompt Error Message Box and update ProcessLog
                            UpdateCompleteStatusWithError(
                                    ref tps,
                                    wi,
                                    "IDX_PROCESSTYPE_POSTRECON",
                                    Resource.msg_title_BillingExecute,
                                    null,
                                    null,
                                    wi.proc_result,
                                    true
                                );
                          
                            break;
                        default:
                            tps.processStatus = Resource.status_InProgress + " " + TimeSpanWithNow(wi.proc_created_date.Value);
                            if (rec.TotalRecords > 0 && rec.CurrentRecords > 0) {

                                switch (status_key) {
                                    case "IDX_PROCESSSTATUS_INPROGRESS":
                                        // In Progress
                                        tps.progressDescription = Resource.status_ExecuteBilling_InProgress;
                                        break;
                                    case "IDX_PROCESSSTATUS_INPROGRESSFIRSTBILLING":
                                        // First Billing
                                        tps.billingStatus = 1;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_FirstTime, Resource.status_Billing_FirstTime_withCurrentUploadSize);
                                        break;
                                    case "IDX_PROCESSSTATUS_INPROGRESSFIRSTBILLINGREBILL":
                                        // First Billing Rebill
                                        tps.billingStatus = 2;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_FirstTimeRebill, Resource.status_Billing_FirstTimeRebill_withCurrentUploadSize);
                                        break;
                                    case "IDX_PROCESSSTATUS_INPROGRESSSUBSEQUENTBILLING":
                                        // Subsequent Billing
                                        tps.billingStatus = 3;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_Subsequent, Resource.status_Billing_Subsequent_withCurrentUploadSize);
                                        break;
                                    case "IDX_PROCESSSTATUS_INPROGRESSSUBSEQUENTBILLINGREBILL":
                                        // Subsequent Billing Rebill
                                        tps.billingStatus = 4;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_SubsequentRebill, Resource.status_Billing_SubsequentRebill_withCurrentUploadSize);
                                        break;

                                    case "IDX_PROCESSSTATUS_INPROGRESSDEBITADJUSTMENT":
                                        // Debit Adjustment Billing
                                        tps.billingStatus = 5;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_DebitAdjustment, Resource.status_Billing_DebitAdjustment_withCurrentUploadSize);
                                        break;
                                    case "IDX_PROCESSSTATUS_INPROGRESSCREDITADJUSTMENT":
                                        // Credit Adjustment Billing
                                        tps.billingStatus = 6;
                                        tps.progressDescription = SetBillingProcessStatusString(rec.CurrentRecords.Value, rec.TotalRecords.Value, Resource.status_Billing_CreditAdjustment, Resource.status_Billing_CreditAdjustment_withCurrentUploadSize);
                                        break;
                                }

                                tps.percentage = Convert.ToDouble(rec.CurrentRecords) / Convert.ToDouble(rec.TotalRecords) * 100.0;
                            }
                            else {
                                tps.progressDescription = Resource.status_ExecuteBilling_InProgress;
                                tps.percentage = 0.0;
                            }
                            break;
                    }
                }

            }

            return tps;
        }


        private string SetBillingProcessStatusString(int cur, int total, string str0, string str1)
        {
            string str = string.Empty;
            if (total == 0) {
                str = str0;
            }
            else {
                str = string.Format(str1, string.Format("{0:N0}", cur) , string.Format("{0:N0}", total));            // 1.9.4.0 (2018-6-1)
            }
            return str;
        }
        #endregion

        #region "AsyncWFCGenerateReport"
        public TaskProgressStatus AsyncWFCGenerateReport(WorkInformation wi)
        {

            TaskProgressStatus tps = null;

            if (wi != null) {

                tps = new TaskProgressStatus();

               
                if (process_status != null) {
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            var files = new List<ExportFileData>();
                            files.Add(new ExportFileData
                            {
                                 path_arg = "ServerReportOutputPath",
                                 file_name = FileUtilities.GetFileName(wi.proc_result)          
                            });
                            tps.export = new ExportFileInfo
                            {
                                files = files,
                            };
#if !DEBUG
                                WS_RemoveWorkInformation(wi.proc_id);
#endif
                            break;
                        case PROC_STATUS.CompletedWithError:
                            
                            // 2.3.0 (2024-10-23) Not display Real Error Message to the screen
                            var ex = new Exception(wi.proc_result);
                            string err_msg = RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName());
                            
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            tps.isOK = false;
                            tps.icon = "error";
                            tps.title = Resource.msg_title_GenerateReport;          // Change
                            tps.content = err_msg;    // 2.3.0.0 (2024-10-23)
                            //tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                            tps.button1 = Resource.btn_OK;
#if !DEBUG
                                WS_RemoveWorkInformation(wi.proc_id);
#endif
                            break;
                        default:
                            tps.progressDescription = string.Format(Resource.status_GenerateReport, wi.proc_description);       // wi.proc_description is report name
                            break;
                    }
                }

            }

            return tps;
        }


        #endregion

        #region "AsyncWFCGenerateCorrespondence"
        public TaskProgressStatus AsyncWFCGenerateCorrespondence(WorkInformation wi)
        {

            TaskProgressStatus tps = null;

            if (wi != null) {

                tps = new TaskProgressStatus();

                if (process_status != null) {
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
#if !DEBUG
                                WS_RemoveWorkInformation(wi.proc_id);
#endif
                            break;
                        case PROC_STATUS.CompletedWithError:

                            // 2.3.0 (2024-10-23) Not display Real Error Message to the screen
                            var ex = new Exception(wi.proc_result);
                            string err_msg = RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName());


                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            tps.isOK = false;
                            tps.icon = "error";
                            tps.title = Resource.msg_title_Correspondence;          // Change
                            tps.content = err_msg;    // 2.3.0.0 (2024-10-23)
                            //tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                            tps.button1 = Resource.btn_OK;
#if !DEBUG
                                WS_RemoveWorkInformation(wi.proc_id);
#endif
                            break;
                        default:
                            //tps.progressDescription = string.Format(Resource.msg_title_Correspondence, wi.proc_description);       // wi.proc_description is report name
                            break;
                    }
                }

            }

            return tps;
        }


        #endregion

        #region "WFC_ExportToDataFile"
        public TaskProgressStatus WFC_ExportToDataFile(WorkInformation wi)
        {

            TaskProgressStatus tps = null;

            if (wi != null) {

                tps = new TaskProgressStatus();

                if (process_status != null) {
                    switch (wi.proc_status) {
                        case PROC_STATUS.Completed:
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            break;
                        case PROC_STATUS.CompletedWithError:
                            tps.percentage = 100.0;
                            tps.isCompleted = true;
                            tps.isOK = false;
                            tps.icon = "error";
                            tps.title = Resource.msg_title_Correspondence;          // Change
                            tps.content = RapidBaseController.TextToHtml(FilterDescrition(wi.proc_result));    // 2.2.0.0 (2021-9-29)
                            tps.button1 = Resource.btn_OK;
                            break;
                        default:
                            //tps.progressDescription = string.Format(Resource.msg_title_Correspondence, wi.proc_description);       // wi.proc_description is report name
                            break;
                    }
                }

            }

            return tps;
        }


        #endregion

        #region "Utilities"
        private bool WS_RemoveWorkInformation(Guid proc_id)
        {
            var sv = new StoredProcedure_SV();
            return sv.WS_RemoveWorkInformation(proc_id.ToString());
        }

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        private void DeleteServerFile(string srvPathArg, string srvFile)
        {
            try {
#if VRCS
                FileUtilities.Delete(srvFile);     // 2.2.2.0 (2022-2-11)     
#else
                FileUtilities.Delete(srvFile, srvPathArg);     // 2.2.2.0 (2022-2-11)
#endif
            }
            catch (Exception ex) {

            }

        }

        private string TimeSpanWithNow(System.DateTime pdate)
        {
            TimeSpan ts = System.DateTime.Now.Subtract(pdate);
            return string.Format(Resource.status_ProcessingTime_hr_min_sec, ts.Hours, ts.Minutes, ts.Seconds);
        }


        private void UpdateCompleteStatusWithError(ref TaskProgressStatus tps,
                                                   WorkInformation wi,
                                                   string process_type_key,
                                                   string title_err,
                                                   string msg_err_1st = "",
                                                   string proc_path = "",
                                                   string errmsg = "",
                                                   bool isUpdateLog = true)
        {

            // Error Handle 
            var sb = new StringBuilder();
            string str = string.Empty;

            if (!string.IsNullOrEmpty(msg_err_1st)) {
                sb.AppendLine(msg_err_1st);     // Change

                var lst = ParseIDXErrorMsgList(wi.proc_result);
                ParseIDXToFields(lst, ref sb, ref str);
            }

            if (!string.IsNullOrEmpty(errmsg)) {
                sb.AppendLine(errmsg);
            }



            // Update ProcessLog
            if (isUpdateLog && wi.db_proc_logs.ProcessLogId.HasValue) {
                // Process Type
                var lv = new LOV_Entities();
                string process_type = lv.LOV_ProcessType.Where(c => c.LookupKey == process_type_key).Select(c => c.LookupValue).FirstOrDefault();
                process_type = (!string.IsNullOrEmpty(process_type)) ? process_type : string.Empty;

                // Update ProcessLog
                var sv = new StoredProcedure_SV();
                var par = new StoredProcedure_SV.ProcessLogUpdate_Parameter();
                par.proc_id = wi.db_proc_logs.ProcessLogId.Value;
                par.status_arg = "IDX_PROCESSSTATUS_COMPLETEDWITHERROR";
                par.proc_path = proc_path;
                par.proc_desc = process_type + ": " + str;
                par.totalsize = 0;
                sv.ProcessLogUpdate(par);

            }




            // Prompt Error Message
            tps.isOK = false;
            tps.icon = "error";
            tps.title = title_err;          // Change
            tps.content = RapidBaseController.TextToHtml(FilterDescrition(sb.ToString()));          // 2.2.0.0 (2021-10-1)  
            tps.button1 = Resource.btn_OK;

        }

        private List<string> ParseIDXErrorMsgList(string err)
        {
            List<string> lst = new List<string>();
            var lv = new LOV_Entities();
            string[] det = { "\r\n" };
            string[] erridx = err.Split(det, StringSplitOptions.None);
            foreach (string s in erridx) {
                string key = s.ToString().Trim();
                string msg = lv.LOV_SystemMessagingTable.Where(c => c.MsgKey == key).Select(c => c.DisplayMsg).FirstOrDefault();
                lst.Add(!string.IsNullOrEmpty(msg) ? msg : key);
            }
            return lst;
        }

        private void ParseIDXToFields(List<string> err_lst, ref StringBuilder sb_ret, ref string str_ret)
        {
            foreach (string s in err_lst) {
                str_ret = str_ret + s + "; ";
                sb_ret.AppendLine("- " + s);
            }
            if (str_ret.Length > 2) {
                str_ret = str_ret.Substring(0, str_ret.Length - 2);
            }
        }

        // 2.2.0.0 (2021-9-29)
        // 2.2.2.0 (2022-5-30)
        private string FilterDescrition(string text, bool include_lfcr_filter = false) 
        {
            string msg = text;
            try {
                var db = new RL2_Entities();
                var filter_lst = RapidBaseController.GetFiterPatterns(db, include_lfcr_filter);
                foreach (var f in filter_lst) {
                    msg = Regex.Replace(msg, f.Pattern, f.Replacement);
                }
            }
            catch {

            }
            return msg;
        
        }

        #endregion

    }
}