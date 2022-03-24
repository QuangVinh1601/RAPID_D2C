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
using System.Reflection;
using System.Data.Entity;
using System.Text;
using System.Net;

namespace RAPID_Angular.Controllers
{

    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_ServiceRequest)]
    public class ClaimServiceRequestController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? claimId)
        {
            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_ClaimServiceRequest> query = new ObjectQuery<Scr_ClaimServiceRequest>("RL2_Entities.Scr_ClaimServiceRequest", objContext);
                IOrderedQueryable<Scr_ClaimServiceRequest> ioq = query.Where(c => c.ClaimId == claimId).OrderByDescending(c => c.Created);

                var result = new {
                    data = GetQueryData(ioq),                   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    cnts = GetContactNames(claimId.Value)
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
                new dgcInfo { order=2, header=Resource.dgc_SRNumber, binding="SRNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Priority, binding="Priority", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_ServiceStatus, binding="ServiceStatus", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ServiceType, binding="ServiceType", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_ServiceSubType, binding="ServiceSubType", width="200", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_ContactChannel, binding="ContactChannel", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=10, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Claim_ServiceRequest;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

        #region "ContactName"
        private List<GenericResult> GetContactNames(int claimId)
        {
            var db = new RL2_Entities();

            int? policyId = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();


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
                               .Select(c => new GenericResult {
                                   id = c.Key.id,
                                   value = c.Select(d => d.value).First()
                               })
                               .OrderBy(c => c.value)
                               .ToList();

            return cnts_grp;
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Claim_ServiceRequest);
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        // Validate and Save Record in one Action
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_ClaimServiceRequest, IEnumerable<Options>> data)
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

                    int claim_id = data.rec1.ClaimId.Value;

                    using (var db = new RL2_Entities()) {
                        // Save AddNew
                        db.Scr_ClaimServiceRequest.Add(data.rec1);
                        db.SaveChanges();
                        // Get Contact record that may have some fields updated afterwards
                        selected = ClaimController.GetClaim(claim_id, db);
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

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ClaimServiceRequest, IEnumerable<Options>> data)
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

                    int claim_id = data.rec1.ClaimId.Value;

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
                        selected = ClaimController.GetClaim(claim_id, db);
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(SaveModel<Scr_ClaimServiceRequest, IEnumerable<Options>> data)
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
                int claim_id = data.rec1.ClaimId.Value;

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
                    selected = ClaimController.GetClaim(claim_id, db);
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ValidateAddNewOrUpdate"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNewOrUpdate(Scr_ClaimServiceRequest rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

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
        private bool ValidateRecord(Scr_ClaimServiceRequest rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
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

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? claimId)
        {

            try {

                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                // New Record
                var rec = new Scr_ClaimServiceRequest();

                SetRecordDefaultValue(ref rec);

                rec.ClaimId = claimId;

                int? policyId = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();


                // PolicyId
                rec.PolicyId = policyId;
                rec.PolicyNumber = db.Scr_Policy.Where(c => c.PolicyId == policyId).Select(c => c.PolicyNumber).FirstOrDefault();


                // Contact Name (Default PolicyHolder)
                rec.ContactName = db.Scr_Policy.Where(c => c.PolicyId == policyId).Select(c => c.PolicyHolderName).FirstOrDefault();

                // SRNumber
                rec.SRNumber = "P-";

                // Received Date
                rec.ReceivedDate = DateTime.Today;

                // Close Date
                rec.ClosedDate = DateTime.Today;

                // Service Type
                rec.ServiceType = lv.LOV_ServiceType.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICETYPE_CLAIMENQUIRY").Select(c => c.ServiceType).FirstOrDefault();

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
                    cnts = GetContactNames(claimId.Value)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           

        }
        #endregion

    
    }


}