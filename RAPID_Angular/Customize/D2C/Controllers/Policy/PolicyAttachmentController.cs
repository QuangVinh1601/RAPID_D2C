using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using static RAPID_Angular.Helper.StoredProcedure_SV;
using System.Net;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyAttachmentController
    {

        // 2.0.6.0 (2019-3-26)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        [ValidateFormToken]
        public ActionResult Get_eMailInfo(PolAttModel rec)
        {

            try {

                if (!rec.policy_id.HasValue || rec.policy_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.attachment_id.HasValue || rec.attachment_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var att = db.Scr_PolicyAttachment.Where(c => c.PolicyAttachmentId == rec.attachment_id && c.PolicyId == rec.policy_id).FirstOrDefault();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == rec.policy_id).FirstOrDefault();
                var cnt = db.Scr_Contact.Where(c => c.ContactId == pol.PolicyHolderId).FirstOrDefault();


                // 2.0.6.0 (2019-4-9)
                // New Record
                var eMail = new Get_eMailModel {
                    attachment_id = rec.attachment_id,
                    policy_id = rec.policy_id.Value,
                    //path = path,
                    attachment_file = att.FileName,
                    policy_holder = cnt.WholeName,
                    email_address = cnt.EmailAddress,
                    is_invalid_email = !string.IsNullOrWhiteSpace(cnt.EmailAddress) && ContactController.ValidateEmailAddress(cnt.EmailAddress)
                };

                DoEncryptTextField(eMail);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                return new ContentResult { Content = JsonSerialization(eMail), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }


        }


        // 2.0.5.0 (2019-3-13)    Fix Bug: Decrypted ePolicy should overwrite existing one.
        // 2.1.1.0 (2020-10-14)   Update PDF Password
        // 2.1.5.0 (2021-8-25)    Fix Pen Test: APPLICATION ERROR
        [ValidateFormToken]
        public ActionResult Send_eMail(Send_eMailModel rec)
        {
            try {

                if (!rec.policy_id.HasValue || rec.policy_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.attachment_id.HasValue || rec.attachment_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.send_mode.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                var sys = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").FirstOrDefault();
                if (sys == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var epol = db.Scr_SystemSetting.Where(c => c.Argument == "ePolicyPath").FirstOrDefault();
                if (epol == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var att = db.Scr_PolicyAttachment.Where(c => c.PolicyId == rec.policy_id && c.PolicyAttachmentId == rec.attachment_id).FirstOrDefault();
                if (att == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                Guid? guid = null;
                bool isOK = true;
                string errmsg = null;

                string filename = string.Format("Pol_{0}.att", rec.attachment_id.ToString().PadLeft(7, '0'));
                string att_path = Path.Combine(sys.ControlValue, filename);
                string pdf_path = Path.Combine(epol.ControlValue, att.FileName);

                var sv = new StoredProcedure_SV();

                // 1) Check attachment file exists
                if (isOK) {
                    if (!FileUtilities.Exists(att_path)) {
                        isOK = false;
                        errmsg = string.Format(Resource.msg_msg_DownloadFileNotExist, att.FileName);
                    }
                }

                // 2.0.5.0 (2019-3-13)
                // 2) Decrypt ePolicy Document from Attachment and save it into PDF folder (overwrite existing one)
                if (isOK) {
                    try {

                        var afu = new AttachmentFile_Util();
                        FileUtilities.WriteAllBytes(att.FileName, afu.DecryptFile(att_path), epol.ControlValue);      // 2.2.3.0 (2022-9-28) 

                        if (!FileUtilities.Exists(pdf_path)) {
                            isOK = false;
                            errmsg = string.Format(Resource.msg_msg_DecryptFile_Fail, att.FileName);  // 2.1.5.0 (2021-8-27)
                        }

                    }
                    catch (Exception ex) {
                        isOK = false;
                        errmsg = ParseException(ex, GetMethodName());
                    }
                }


                // 2.1.1.0 (2020-10-14)
                // 3) Change PDF Password if changed
                if (isOK && db.Scr_SystemSetting.Any(c => c.Argument == "AttachmentEmailEpolChangePwd" && c.ControlValue == "1")) {
                    try {
                        string pdf_pwd = GetAttachmentPassword(Permission.Policy_Attachment, rec.attachment_id.Value, db);
                        string cur_pwd = GetCurrentPassword(rec.policy_id.Value, db);
                        if (pdf_pwd != cur_pwd) {
                            sv.WS_PDF_ChangePassword(pdf_path, pdf_pwd, cur_pwd, null);
                        }
                    }
                    catch (Exception ex) {
                        isOK = false;
                        errmsg = ParseException(ex, GetMethodName());
                    }
                }


                // 4) Do Send email 
                if (isOK) {
                    try {
                        var rs = SessionManager.Get<RapidSession>("rapid_session");
                        var par = new SendEMail_InputParameters {
                            policy_att_id = rec.attachment_id,              // 2.0.6.0 (2019-3-26)
                            policy_id = rec.policy_id,
                            file_path = pdf_path,
                            user_id = rs._UserId,
                            send_mode = rec.send_mode
                        };

                        guid = sv.SendEMail(par);

                    }
                    catch (Exception ex) {
                        isOK = false;
                        errmsg = ParseException(ex, GetMethodName());
                    }
                }

                // -------------------------------------------------------------------------------------------------
                // Output Result
                dynamic result = new {
                    isOK = isOK
                };
                if (isOK) {
                    dynamic result_guid = new {
                        // guid = guid.ToString()
                        jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13)
                    };
                    result = TypeMerger.Merger.Merge(result, result_guid);
                }
                else {

                    dynamic err = new {
                        title = Resource.msg_title_Send_ePolicy,
                        icon = "error",
                        content = TextToHtml(errmsg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, err);
                }

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }


        // 2.1.1.0 (2020-10-14)
        private string GetCurrentPassword(int policy_id, RL2_Entities db = null)
        {
            string ret = string.Empty;
            if (db == null)
                db = new RL2_Entities();
            string sql = string.Format("select [dbo].[r2_Fn_Set_PDF_Password]({0})", policy_id);
            ret = db.Database.SqlQuery<string>(sql).FirstOrDefault();
            return ret;
        }

    }

    // 2.1.5.0 (2021-8-27)
    public partial class PolAttModel
    {
        public int? attachment_id { get; set; }
        public int? policy_id { get; set; }
    }

    // 2.1.5.0 (2021-8-27)  Rename as Get_eMailModel
    public partial class Get_eMailModel
    {
        public int? attachment_id { get; set; }
        public int? policy_id { get; set; }
        public string email_address { get; set; }
        public bool? is_invalid_email { get; set; } = true;              // 2.0.6.0 (2019-4-9)
        public string policy_holder { get; set; }
        // public string path { get; set; }
        public string attachment_file { get; set; }
        public int? send_mode { get; set; } = 1;
    }

    // 2.1.5.0 (2021-8-27)
    public partial class Send_eMailModel
    {
        public int? attachment_id { get; set; }
        public int? policy_id { get; set; }
        public int? send_mode { get; set; }
    }


}