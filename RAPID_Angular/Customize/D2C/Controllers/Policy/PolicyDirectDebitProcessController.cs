using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyDirectDebitProcessController
    {
        partial void Customize_ValidateRecord(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            if (rec != null) {
                var lv = new LOV_Entities();
                string new_status_key = lv.LOV_SignatureStatus.Where(c => c.LookupValue == rec.SignatureStatus).Select(c => c.LookupKey).FirstOrDefault();

                // ---------------------------------------------------------------------------------------------------------------------------------
                // Application Received Date
                if (!rec.ApplicationReceivedDate.HasValue) {
                    switch (new_status_key) {
                        case "IDX_SIGNATURESTATUS_WAITINGFORSENDTOBANK":
                        case "IDX_SIGNATURESTATUS_WAITINGFORBANKVERIFICATION":
                        case "IDX_SIGNATURESTATUS_SUCCESS":
                        case "IDX_SIGNATURESTATUS_REJECTED":
                            strErr.AppendLine(string.Format(Resource.msg_msg_DDProcessStagingTable_NullApplicationReceivedDate, rec.SignatureStatus));
                            ret = false;
                            break;
                    }
                }

                // ---------------------------------------------------------------------------------------------------------------------------------
                // Signature Status (1.3.1.211)
                // i.e. Waiting for Signature -> waiting for send to bank or Void
                if (operation_mode == CRUD.Update) {
                    // Previous Status = "Waiting for Signature"
                    // Previous Status
                    if (rec.SignatureStatus_LookupKey == "IDX_SIGNATURESTATUS_WAITINGFORSIGNATURE") {
                        // Current Status
                        if (new_status_key == "IDX_SIGNATURESTATUS_SUCCESS" || new_status_key == "IDX_SIGNATURESTATUS_REJECTED" || new_status_key == "IDX_SIGNATURESTATUS_WAITINGFORBANKVERIFICATION") {
                            strErr.AppendLine(string.Format(Resource.msg_msg_D2c_SignatureStatusHandle_Chng_from_WFS, rec.SignatureStatus));
                            ret = false;
                        }
                    }

                    // 1.3.2.220 (2013-8-26)
                    // Previous Status = "Waiting for send to bank"
                    if (rec.ProcessingMethod_Key == "IDX_PROCESSINGMETHOD_TAKGIDD") {
                        // Previous Status
                        if (rec.SignatureStatus_LookupKey == "IDX_SIGNATURESTATUS_WAITINGFORSENDTOBANK") {
                            // Current Status
                            if (new_status_key == "IDX_SIGNATURESTATUS_SUCCESS" || new_status_key == "IDX_SIGNATURESTATUS_REJECTED") {
                                strErr.AppendLine(string.Format(Resource.msg_msg_D2c_SignatureStatusHandle_Chng_from_WSB, rec.SignatureStatus));
                                ret = false;
                            }
                        }
                    }
                }
            }
        }

        // 2.0.8.0 (2019-8-5)
        partial void CheckReminder(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options_in, ref string strTitle, ref StringBuilder strReminder, ref List<Options> options_out, ref bool ret, ref bool isYesNO, CRUD operation_mode)
        {
            if (rec != null) {

                var lv = new LOV_Entities();
                string new_status_key = lv.LOV_SignatureStatus.Where(c => c.LookupValue == rec.SignatureStatus).Select(c => c.LookupKey).FirstOrDefault();

                bool bValidate_NONCIMBDD = true;
                if (options_in != null) {
                    bValidate_NONCIMBDD = !options_in.Any(c => c.key == "validate_noncimbdd");
                }

                // Signature Status per Processing Method Check (1.3.1.211)
                if (operation_mode == CRUD.Update && bValidate_NONCIMBDD) {
                    switch (rec.ProcessingMethod_Key) {
                        case "IDX_PROCESSINGMETHOD_TAKGIDD":
                            // This is CIMBDD
                            break;

                        case "IDX_PROCESSINGMETHOD_NONCIMBDD":
                            // This is NONCIMBDD
                            // Previous Status
                            if (rec.SignatureStatus_LookupKey == "IDX_SIGNATURESTATUS_WAITINGFORSENDTOBANK") {
                                // Current Status
                                if (new_status_key == "IDX_SIGNATURESTATUS_WAITINGFORBANKVERIFICATION") {
                                    ret = false;
                                    strTitle = Resource.msg_title_DDA_Handle;
                                    strReminder.AppendLine(string.Format(Resource.msg_msg_D2C_SignatueStatusHandle_NONCIMBDD_Proc, rec.AccountType));
                                    options_out.Add(new Options { key = "validate_noncimbdd", value = "true" });
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }

    }
}