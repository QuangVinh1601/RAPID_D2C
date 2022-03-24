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
using System.Net;

namespace RAPID_Angular.Controllers
{
    // 2.0.5.0 (2019-3-11)   Change to Partial Public Class
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact_ServiceRequest)]
    public partial class ContactServiceRequestsController : RapidBaseController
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
                ObjectQuery<Scr_Contact_ServiceRequests> query = new ObjectQuery<Scr_Contact_ServiceRequests>("RL2_Entities.Scr_Contact_ServiceRequests", objContext);
                IOrderedQueryable<Scr_Contact_ServiceRequests> ioq = query.Where(c => c.ContactId == contactId).OrderBy(c => c.PolicyNumber).OrderByDescending(c => c.Created);

                var result = new {
                    data = GetQueryData(ioq),                   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    cnts = GetContactNames(contactId.Value)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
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
                new dgcInfo { order=2, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_SRNumber, binding="SRNumber", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Priority, binding="Priority", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ServiceStatus, binding="ServiceStatus", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_ServiceType, binding="ServiceType", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_ServiceSubType, binding="ServiceSubType", width="200", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_ContactChannel, binding="ContactChannel", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_ServiceRequest;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Contact_ServiceRequest);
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

        #region "NewRecord"

        // 1.9.2.0 (2018-4-19)   Support CallerName
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        [ValidateFormToken]
        public ActionResult NewRecord(int? contactId)
        {

            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                // New Record
                var rec = new Scr_Contact_ServiceRequests();

                SetRecordDefaultValue(ref rec);

                // ContactId
                rec.ContactId = contactId;

                // Contact Name
                rec.ContactName = db.Scr_Contact.Where(c => c.ContactId == contactId).Select(c => c.WholeName).FirstOrDefault();

                // 1.9.2.0 (2018-4-19)
                // Caller Name
                if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CallerName" && c.ControlValue == "1")) {
                    rec.CallerName = db.Scr_Contact.Where(c => c.ContactId == contactId).Select(c => c.WholeName).FirstOrDefault();
                }

                // SRNumber
                rec.SRNumber = "P-";

                // Received Date
                rec.ReceivedDate = DateTime.Today;

                // Close Date
                rec.ClosedDate = DateTime.Today;

                // Customer Service Priority
                rec.Priority = lv.LOV_ServicePriority.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICEPRIORITY_MEDIUM").Select(c => c.ServicePriority).FirstOrDefault();

                // Customer Service Status 
                rec.ServiceStatus = lv.LOV_ServiceStatus.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESTATUS_COMPLETED").Select(c => c.ServiceStatus).FirstOrDefault();

                // Customer Service Contact Channel
                rec.ContactChannel = lv.LOV_ContactChannel.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICECONTACTCHANNEL_INBOUND-CALL").Select(c => c.ContactChannel).FirstOrDefault();


                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                var result = new {
                    data = rec,
                    cnts = GetContactNames(contactId.Value)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           

        }
        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Validate and Save Record in one Action
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_Contact_ServiceRequests, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, ref strErr);
            Scr_Contact selected = null;

            // Save
            if (isOK) {
                try {

                    int contact_id = data.rec1.ContactId.Value;   

                    using (var db = new RL2_Entities()) {
                        // Save AddNew
                        db.Scr_Contact_ServiceRequests.Add(data.rec1);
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
                string title = Resource.msg_title_Invalid_ServiceRequest;
                dynamic dlg = new
                {
                    title = title,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return  new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Contact_ServiceRequests, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, ref strErr);
            Scr_Contact selected = null;

            // Save
            if (isOK) {
                try {

                    int contact_id = data.rec1.ContactId.Value;

                    using (var db = new RL2_Entities()) {

                        // UPDATE UpdatedBy
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }

                        // Update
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
                string title = Resource.msg_title_Invalid_ServiceRequest;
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

        #region "Delete"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(SaveModel<Scr_Contact_ServiceRequests, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Validate
            var strErr = new StringBuilder();
            bool isOK = true;
            Scr_Contact selected = null;

            try {
                int contact_id = data.rec1.ContactId.Value;

                using (var db = new RL2_Entities()) {

                    // UPDATE UpdatedBy
                    RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        data.rec1.UpdatedBy = rs._UserName;
                    }

                    // DELETE
                    db.Entry(data.rec1).State = EntityState.Deleted;
                    db.SaveChanges();

                    // Get Contact record that may have some fields updated afterwards
                    selected = ContactController.GetContact(contact_id, db);  // 2.1.5.0 (2021-9-8)
                }

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.4.0 (2021-8-4)
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Delete_ServiceRequest;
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

        #region "ValidateAddNewOrUpdate"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNewOrUpdate(Scr_Contact_ServiceRequests rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(rec, ref strErr);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                string title = Resource.msg_title_Invalid_ServiceRequest;
                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region "Validate Rule"
        private bool ValidateRecord(Scr_Contact_ServiceRequests rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            // Service Type
            if (string.IsNullOrEmpty(rec.ServiceType)) {
                strErr.AppendLine(Resource.msg_msg_NullServiceType);
                ret = false;
            }

            // Service Subtype
            if (string.IsNullOrEmpty(rec.ServiceSubType)) {
                strErr.AppendLine(Resource.msg_msg_NullServiceSubType);
                ret = false;
            }

         

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        #endregion

        #region "ContactName"
        private List<GenericResult> GetContactNames(int contactId)
        {
            var db = new RL2_Entities();
            return db.Scr_Contact.Where(c => c.ContactId == contactId).Select(c => new GenericResult{ id = c.ContactId, value = c.WholeName }).ToList();
        }
        #endregion

      
    }
}