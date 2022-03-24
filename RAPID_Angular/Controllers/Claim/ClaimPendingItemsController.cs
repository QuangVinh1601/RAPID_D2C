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

    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_PendingItems)]
    public class ClaimPendingItemsController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? claimId)
        {
            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Query
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Followup> query = new ObjectQuery<Scr_Followup>("RL2_Entities.Scr_Followup", objContext);
                IOrderedQueryable<Scr_Followup> ioq = query.Where(c => c.ClaimId == claimId).OrderByDescending(c => c.Created);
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

           
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_PendingItem, binding="Description", width="400", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Completed, binding="Completed", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_CompletedDate, binding="FollowupDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=5, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=6, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Claim_PendingItems;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Claim_PendingItems);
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
        public ActionResult NewRecord(int? claimId)
        {
            try {

                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_Followup();

                SetRecordDefaultValue(ref rec);

                // ClaimId
                rec.ClaimId = claimId;

                // PolicyId
                rec.PolicyId = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();

                // Type, Status (Completed Flag)
                rec.FollowupType_LookupKey = "IDX_FOLLOWUPTYPE_CLAIMPENDINGITEMS";
                rec.Status_LookupKey = "IDX_FOLLOWUPSTATUS_INPROGRESS";

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion

        #region "AddNew"
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Validate and Save Record in one Action
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_Followup, IEnumerable<Options>> data)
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
                        db.Scr_Followup.Add(data.rec1);
                        db.SaveChanges();
                        // Get Contact record that may have some fields updated afterwards
                        selected = db.Scr_Claim.Where(c => c.ClaimId == claim_id).FirstOrDefault();
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Invalid_PendingItem;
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
        public ActionResult Update(SaveModel<Scr_Followup, IEnumerable<Options>> data)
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
                    strErr.AppendLine(ParseException(ex, GetMethodName()));  // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Invalid_PendingItem;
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
        public ActionResult Delete(SaveModel<Scr_Followup, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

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
                    selected = db.Scr_Claim.Where(c => c.ClaimId == claim_id).FirstOrDefault();
                }

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                string title = Resource.msg_title_Invalid_PendingItem;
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
        public ActionResult ValidateAddNewOrUpdate(Scr_Followup rec)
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
                string title = Resource.msg_title_Invalid_PendingItem;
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
        private bool ValidateRecord(Scr_Followup rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            if (string.IsNullOrEmpty(rec.Description)) {
                strErr.AppendLine(Resource.msg_msg_NullPendingItem);
                ret = false;
            }

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }
        #endregion

    }


}