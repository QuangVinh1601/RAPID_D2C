using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class ClaimPaymentController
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
                ObjectQuery<Scr_ClaimPayment> query = new ObjectQuery<Scr_ClaimPayment>("RL2_Entities.Scr_ClaimPayment", objContext);
                IQueryable<Scr_ClaimPayment> ioq = query.Where(c => c.ClaimId == claimId);

                var result = GetQuerySubData_SingleOrNew(ioq);
                DoEncryptTextFieldList(result);     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion

        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ClaimPayment, IEnumerable<Options>> data)
        {
            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            bool isDetectChanged = false;
            dynamic selected = null;
            dynamic rec = null;

            int claim_id = data.rec1.ClaimId.Value;

            var sv = new StoredProcedure_SV();
            var db = new RL2_Entities();

            bool bWarning = false;

            // Validate
            if (isOK) {
                isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, ref bWarning);
            }



            // Do Detected Changed
            if (isOK) {

                var clm = sv.ClaimPayment_DetectChanged(data.rec1.ClaimPaymentId, data.rec1.ModificationNum_.Value).FirstOrDefault();
                if (clm != null) {
                    isOK = false;
                    isDetectChanged = true;
                    rec = db.Scr_ClaimPayment.Where(c => c.ClaimPaymentId == data.rec1.ClaimPaymentId).FirstOrDefault();
                    DoEncryptTextField(rec);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    string claim_number = db.Scr_Claim.Where(c => c.ClaimId == claim_id).Select(c => c.ClaimNumber).FirstOrDefault();
                    strErr.AppendLine(
                        string.Format(Resource.msg_msg_Claims_DetectChanged, claim_number, clm.UpdatedBy, clm.Updated) + Resource.msg_msg_Claims_DetectChanged_Payment
                        );
                }
            }

            // Save
            if (isOK) {
                try {

                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        data.rec1.UpdatedBy = rs._UserName;
                    }

                    // Update
                    SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                    db.Entry(data.rec1).State = EntityState.Modified;
                    db.SaveChanges();

                    // Get Contact record that may have some fields updated afterwards
                    selected = ClaimController.GetClaim(claim_id, db);

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                isDetectChanged = isDetectChanged,
                selected = selected,
                rec = rec
            };
            if (!isOK) {
                string title = (isDetectChanged) ? Resource.msg_title_Claims_DetectChanged : Resource.msg_title_Update_ClaimPayment;
                dynamic dlg = new
                {
                    title = title,
                    icon = (isDetectChanged || bWarning) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "Validate Rule"
        private bool ValidateRecord(Scr_ClaimPayment rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool bWarning)
        {
            bool ret = true;

            Customize_ValidateRecord(rec, options, ref strErr, ref bWarning, ref ret);

            return ret;
        }

        partial void Customize_ValidateRecord(Scr_ClaimPayment rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool bWarning, ref bool ret);
        #endregion
    }
}