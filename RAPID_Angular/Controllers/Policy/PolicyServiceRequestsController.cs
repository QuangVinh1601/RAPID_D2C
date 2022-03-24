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
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_ServiceRequest)]
    public partial class PolicyServiceRequestsController : RapidBaseController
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
                ObjectQuery<Scr_PolicyServiceRequest> query = new ObjectQuery<Scr_PolicyServiceRequest>("RL2_Entities.Scr_PolicyServiceRequest", objContext);
                IOrderedQueryable<Scr_PolicyServiceRequest> ioq = query.Where(c => c.PolicyId == policyId).OrderByDescending(c => c.Created);

                var result = new {
                    data = GetQueryData(ioq),                   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    cnts = GetContactNames(policyId.Value)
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
            string edit_form = Permission.Policy_ServiceRequest;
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

        // 1.9.2.0 (2018-4-19)   Support CallerName
        // 2.0.3.0 (2018-12-18)  Calling GetServiceRequest
        // 2.1.5.0 (2021-8-25)   Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Output Result
                var result = new {
                    data = GetServiceRequest(policyId.Value),
                    cnts = GetContactNames(policyId.Value)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };


            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        // Validate and Save Record in one Action
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_PolicyServiceRequest, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, ref strErr);
            dynamic selected = null;

            // Save
            if (isOK) {
                try {

                    int policy_id = data.rec1.PolicyId.Value;

                    using (var db = new RL2_Entities()) {
                        // Save AddNew
                        db.Scr_PolicyServiceRequest.Add(data.rec1);
                        db.SaveChanges();
                        // Get Contact record that may have some fields updated afterwards
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.5.0 (2021-8-28)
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

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_PolicyServiceRequest, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, ref strErr);
            dynamic selected = null;

            // Save
            if (isOK) {
                try {

                    int policy_id = data.rec1.PolicyId.Value;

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
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.5.0 (2021-8-28)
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(SaveModel<Scr_PolicyServiceRequest, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Validate
            var strErr = new StringBuilder();
            bool isOK = true;
            dynamic selected = null;

            try {
                int policy_id = data.rec1.PolicyId.Value;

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
                    selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)
                }

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.5.0 (2021-8-28)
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ValidateAddNewOrUpdate"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNewOrUpdate(Scr_PolicyServiceRequest rec)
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

        // 2.0.11.0 (2020-2-21)
        #region "Validate Rule"
        private bool ValidateRecord(Scr_PolicyServiceRequest rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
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

            // Service Status
            if (string.IsNullOrEmpty(rec.ServiceStatus)) {
                strErr.AppendLine(Resource.msg_msg_NullServiceStatus);
                ret = false;
            }

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        #endregion

        #region "ContactName"
        private List<GenericResult> GetContactNames(int policyId)
        {
            var db = new RL2_Entities();

            // Insured Persons and Beneficiaries
            var insured = db.Scr_PolicyInsured.Where(c => c.PolicyId == policyId).Select(c => new GenericResult { id = c.ContactId.Value, value = c.InsuredName }).ToList();
            var benf = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policyId).Select(c => new GenericResult { id = c.ContactId.Value, value = c.BeneficiaryName }).ToList();
            var cnts = new List<GenericResult>();
            cnts.AddRange(insured);
            cnts.AddRange(benf);

            // Add PolicyHolder
            var ph = db.Scr_Policy.Where(c => c.PolicyId == policyId).Select(c => new GenericResult { id = c.PolicyHolderId.Value, value = c.PolicyHolderName }).FirstOrDefault();
            if (ph != null) {
                cnts.Add(ph);
            }


            var cnts_grp = cnts.GroupBy(c => new { c.id })
                              .Select(c => new GenericResult
                              {
                                  id = c.Key.id,
                                  value = c.Select(d => d.value).First()
                              })
                              .OrderBy(c => c.value)
                              .ToList();
            return cnts_grp;
        }
        #endregion

        // 2.0.3.0 (2018-12-18)
        #region "GetServiceRequest"
        public static Scr_PolicyServiceRequest GetServiceRequest(int policy_id, string service_type_lk = null, string service_sub_type_lk = null)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // New Record
            var rec = new Scr_PolicyServiceRequest();

            SetRecordDefaultValue(ref rec);

            // PolicyId
            rec.PolicyId = policy_id;

            // Contact Name (Default PolicyHolder)
            rec.ContactName = db.Scr_Policy.Where(c => c.PolicyId == policy_id).Select(c => c.PolicyHolderName).FirstOrDefault();

            // 1.9.2.0 (2018-4-19)
            // Caller Name
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CallerName" && c.ControlValue == "1")) {
                rec.CallerName = db.Scr_Policy.Where(c => c.PolicyId == policy_id).Select(c => c.PolicyHolderName).FirstOrDefault();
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

            // 2.0.3.0 (2018-12-18)
            // Service Type
            if (!string.IsNullOrEmpty(service_type_lk)) {
                rec.ServiceType = lv.LOV_ServiceType.Where(c => c.LookupKey == service_type_lk).Select(c => c.ServiceType).FirstOrDefault();
            }

            // 2.0.3.0 (2018-12-18)
            // Service Sub Type
            if (!string.IsNullOrEmpty(service_sub_type_lk)) {
                rec.ServiceSubType = lv.LOV_ServiceSubType.Where(c => c.LookupKey == service_sub_type_lk).Select(c => c.ServiceSubType).FirstOrDefault();
            }

            DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            return rec;
        }
        #endregion
    }
}
