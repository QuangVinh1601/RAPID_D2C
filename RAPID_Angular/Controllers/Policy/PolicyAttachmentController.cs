using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Text;
using System.Data.Entity;
using JWT.Algorithms;
using JWT.Serializers;
using JWT;
using JWT.Builder;
using Newtonsoft.Json;
using JWT.Exceptions;
using WFC_wcf_ClientLib;
using System.Threading;
using System.IO;
using System.Net;
using System.Data.SqlClient;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Attachment)]
    public partial class PolicyAttachmentController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PolicyAttachment> query = new ObjectQuery<Scr_PolicyAttachment>("RL2_Entities.Scr_PolicyAttachment", objContext);
                IOrderedQueryable<Scr_PolicyAttachment> ioq = query.Where(c => c.PolicyId == policyId).OrderByDescending(c => c.Created);


                return GetQuerySubData(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_FileName, binding="FileName", width="350", readOnly="true"},
                new dgcInfo { order=3, header=Resource.dgc_Comments, binding="Comments", width="350", readOnly="true"},
                new dgcInfo { order=4, header=Resource.dgc_Location, binding="Location", width="300", readOnly="true"},
                new dgcInfo { order=5, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=6, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Attachment;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Policy_Attachment, CRUD.Update)) {            // 2.1.4.0 (2021-7-26)   Need Edit Right
                var col = dgci.Where(c => c.binding == "FileName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_Attachment);
            if (perm != null) {
                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Edit
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuEdit,
                    action = "edit",
                    isAllow = perm.Edit.Value
                });
                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuDelete,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });
            }
            return cxtMenus;
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_PolicyAttachment();

                SetRecordDefaultValue(ref rec);
                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // PolicyId
                rec.PolicyId = policyId;

                // Output Result
                return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion


        // 2.0.8.0 (2019-7-10)      Change to use AttachmentOptions and Support Attach Multi Files
        // 2.1.3.0 (2021-7-8)       Pen Test fix: File Path Traversal
        // 2.2.1.0 (2021-10-13)     VeraCode Fix: SQL Injection
        // 2.2.2.0 (2022-1-24)      External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_PolicyAttachment, IEnumerable<AttachmentOptions>> data)
        {

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;

            int? pol_att_id = null;
            var db = new RL2_Entities();
            string sql = "delete from PolicyAttachment where PolicyAttachmentId = @PolicyAttachmentId";     // 2.2.1.0 (2021-10-13)


            // Save Record
            try {

                string upload_path = Server.MapPath("~/Uploads");



                // List of Upload files
                var upload_files = new List<string>();
                if (data.rec2 != null) {
                    var values = data.rec2.Where(c => c.key == "local_path").Select(c => c.values).FirstOrDefault();
                    if (values.Count() > 0) {
                        upload_files.AddRange(values.ToList());
                    }
                }

                string srv_folder = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").Select(c => c.ControlValue).FirstOrDefault();

                // 2.1.3.0 (2021-7-8)
                
                foreach (string file in upload_files) {

                    // 2.2.0.0 (2021-10-8)
                    // Validate File Name (Make sure not full path) and Extension
                    if (System.IO.Path.IsPathRooted(file) || !ValidateUploadFileExtension(file, "ATT")) {
                        throw new Exception(string.Format(Resource.msg_msg_UploadFile_Invalid_File, file));
                    }


                    pol_att_id = null;

                    // Clone Record and upload related FileName
                    var rec = (Scr_PolicyAttachment)data.rec1.Clone();
                    rec.FileName = file;          // 2.1.3.0 (2021-7-8)

                    // Save Record
                    db.Scr_PolicyAttachment.Add(rec);
                    db.SaveChanges();

                    // Check New AttachmentId and Encrypt files
                    pol_att_id = rec.PolicyAttachmentId;
                    string filename = string.Format("Pol_{0}.att", pol_att_id.ToString().PadLeft(7, '0'));
                   // string output_path = FileUtilities.Combine(srv_folder, filename);

                    // 2.1.3.0 (2021-7-8)

                    string input_path = FileUtilities.Combine(upload_path, rec.FileName);

                    // Encrypt File and then insert Attachment record
                    if (FileUtilities.Exists(input_path)) {

                        var afu = new AttachmentFile_Util();

                        // 2.1.3.0 (2021-7-8)
                        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
                        string enc_result = afu.EncryptFile(rec.FileName, filename);   // 2.2.2.0 (2022-2-11)
                        if (!string.IsNullOrWhiteSpace(enc_result)) {
                            isOK = false;
                            strErr.AppendLine(enc_result);
                        }

                        // Delete uploaded file at input_path (~/Uploads)
                        //FileUtilities.Delete(upload_path, rec.FileName);                                        // 2.2.2.0 (2022-1-24)
                        FileUtilities.Delete(rec.FileName);   // 2.2.2.0 (2022-2-11)

                    }
                    else {
                        // Error Message
                        isOK = false;
                        strErr.AppendLine(string.Format(Resource.msg_msg_UploadFileNotFound, rec.FileName));

                        // Delete PolicyAttachment Record
                        if (pol_att_id.HasValue) {
                            db.Database.ExecuteSqlCommand(sql, new SqlParameter("@PolicyAttachmentId", pol_att_id.Value));      // 2.2.1.0 (2021-10-13)
                        }

                        break;      // Exit Loop
                    }

                }

                // Get Contact record that may have some fields updated afterwards
                if (isOK)
                    selected = PolicyController.GetPolicy(data.rec1.PolicyId.Value);        // 2.0.4.0 (2019-1-10)

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.0.8.0

                // Delete PolicyAttachment Record
                if (pol_att_id.HasValue) {
                    db.Database.ExecuteSqlCommand(sql, new SqlParameter("@PolicyAttachmentId", pol_att_id.Value));      // 2.2.1.0 (2021-10-13)
                }
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Insert_PolicyAttachment;
                dynamic dlg = new
                {
                    title = title,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_PolicyAttachment, IEnumerable<Options>> data)
        {
            // Note: There is no option for save yet that reserve for future

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;

            // Save Record
            if (isOK) {

                try {

                    int policy_id = data.rec1.PolicyId.Value;

                    using (var db = new RL2_Entities()) {

                        // UPDATE UpdatedBy
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }

                        // Save AddNew
                        db.Entry(data.rec1).State = EntityState.Modified;
                        db.SaveChanges();

                        // Get Contact record that may have some fields updated afterwards
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.4.0 (2021-8-4)
                }

            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Update_PolicyAttachment;
                dynamic dlg = new
                {
                    title = title,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(Scr_PolicyAttachment rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;

            // Delete Record
            if (isOK) {

                try {

                    int policy_id = rec.PolicyId.Value;

                    using (var db = new RL2_Entities()) {

                        // UPDATE UpdatedBy
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            rec.UpdatedBy = rs._UserName;
                        }

                        // Delete
                        db.Entry(rec).State = EntityState.Deleted;
                        db.SaveChanges();

                        // Get Contact record that may have some fields updated afterwards
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.4.0 (2021-8-4)
                }

            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Delete_PolicyAttachment;
                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "DownloadAndDecryptFile"
        [ValidateFormToken]
        public ActionResult DownloadAndDecryptFile(int? id)
        {
            try {

                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                db.Configuration.ProxyCreationEnabled = false;
                var att = db.Scr_PolicyAttachment.Where(c => c.PolicyAttachmentId == id).FirstOrDefault();
                var sys = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").FirstOrDefault();
                string filename = string.Format("Pol_{0}.att", id.ToString().PadLeft(7, '0'));
                string srv_folder = sys.ControlValue.EndsWith("\\") ? sys.ControlValue : sys.ControlValue + "\\";
                string fullpath = srv_folder + filename;
                if (!FileUtilities.Exists(fullpath)) {
                    return new HttpStatusCodeResult(404, string.Format(Resource.msg_msg_DownloadFileNotExist, att.FileName));
                }
                string decryptfilename = att.FileName;
                var afu = new AttachmentFile_Util();
                return File(afu.DecryptFile(fullpath), "application/octet-stream", decryptfilename);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        

    }
}
