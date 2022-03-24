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
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using System.Data.Entity;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using JWT;
using System.Net;

namespace RAPID_Angular.Controllers
{
    // 2.0.5.0 (2019-3-11)   Change to Partial Public Class
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact_Attachement)]
    public partial class ContactAttachmentController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? contactId)
        {
            try {

                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact_Attachment> query = new ObjectQuery<Scr_Contact_Attachment>("RL2_Entities.Scr_Contact_Attachment", objContext);
                IOrderedQueryable<Scr_Contact_Attachment> ioq = query.Where(c => c.ContactId == contactId).OrderByDescending(c => c.Created);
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
            string edit_form = Permission.Contact_Attachement;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact_Attachement, CRUD.Update)) {          // 2.1.4.0 (2021-7-26)  Need Edit Right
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
            var perm = SessionManager.LoadLOVPermission(Permission.Contact_Attachement);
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
                cxtMenus.Add(new cxtMenu() { isSeperator= true});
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
        public ActionResult NewRecord(int? contactId)
        {
            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_Contact_Attachment();

                SetRecordDefaultValue(ref rec);

                // ContactId
                rec.ContactId = contactId;

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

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
        // 2.2.2.0 (2022-1-24)      External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_Contact_Attachment, IEnumerable<AttachmentOptions>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            Scr_Contact selected = null;            // 2.0.2.0 (2018-10-10)

            // List of Upload files
            var upload_files = new List<string>();
            if (data.rec2 != null) {
                var values = data.rec2.Where(c => c.key == "local_path").Select(c => c.values).FirstOrDefault();
                if (values.Count() > 0) {
                    upload_files.AddRange(values.ToList());
                }
            }


            // Save Record
            if (isOK) {

                try {

                    int contact_id = data.rec1.ContactId.Value;

                    using (var db = new RL2_Entities()) {

                        string srv_folder = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").Select(c => c.ControlValue).FirstOrDefault();

                        // 2.1.3.0 (2021-7-8)
                        foreach (string file in upload_files) {

                            // 2.2.0.0 (2021-10-8)
                            // Validate File Name (Make sure not full path) and Extension
                            if (System.IO.Path.IsPathRooted(file) || !ValidateUploadFileExtension(file, "ATT")) {
                                throw new Exception(string.Format(Resource.msg_msg_UploadFile_Invalid_File, file));
                            }

                            // Clone Record and upload related FileName
                            var rec = (Scr_Contact_Attachment)data.rec1.Clone();
                            rec.FileName = file;          // 2.1.3.0 (2021-7-8)

                            // Save Record
                            db.Scr_Contact_Attachment.Add(rec);
                            db.SaveChanges();

                            // Check New AttachmentId and Encrypt files
                            string filename = string.Format("Con_{0}.att", rec.ContactAttachmentId.ToString().PadLeft(7, '0'));
                            //string output_path = FileUtilities.Combine(srv_folder, filename);

                            // 2.1.3.0 (2021-7-8)
                            // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
                            string upload_path = Server.MapPath("~/Uploads");
                            //string input_path = FileUtilities.Combine(upload_path, rec.FileName);

                            var afu = new AttachmentFile_Util();
                            string enc_result = afu.EncryptFile(rec.FileName, filename);   // 2.2.2.0 (2022-2-11)
                            if (!string.IsNullOrWhiteSpace(enc_result)) {
                                isOK = false;
                                strErr.AppendLine(enc_result);
                            }

                            // 2.1.3.0 (2021-7-8)
                            // Delete uploaded file at input_path (~/Uploads)
                            //FileUtilities.Delete(upload_path, rec.FileName);                                       // 2.2.2.0 (2022-1-24)
                            FileUtilities.Delete(rec.FileName);    // 2.2.2.0 (2022-2-11)

                        }

                        // Get Contact record that may have some fields updated afterwards
                        selected = ContactController.GetContact(contact_id, db);  // 2.1.5.0 (2021-9-8)
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.0.8.0
                }

            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Insert_ContactAttachment;
                dynamic dlg = new
                {
                    title = title,
                    content =TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Contact_Attachment, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Note: There is no option for save yet that reserve for future

            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;


            // Save Record
            if (isOK) {

                try {

                    int contact_id = data.rec1.ContactId.Value;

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
                        selected = ContactController.GetContact(contact_id, db);  // 2.1.5.0 (2021-9-8)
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
                string title = Resource.msg_title_Update_ContactAttachment;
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

        #region "Delete"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(Scr_Contact_Attachment rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;

            // Delete Record
            if (isOK) {

                try {

                    int contact_id = rec.ContactId.Value;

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
                        selected = ContactController.GetContact(contact_id, db);  // 2.1.5.0 (2021-9-8)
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
                string title = Resource.msg_title_Delete_ContactAttachment;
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
                var att = db.Scr_Contact_Attachment.Where(c => c.ContactAttachmentId == id).FirstOrDefault();
                var sys = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").FirstOrDefault();
                string filename = string.Format("Con_{0}.att", id.ToString().PadLeft(7, '0'));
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