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

    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_Assessment)]
    public partial class ClaimAssessmentController : RapidBaseController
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
                ObjectQuery<Scr_ClaimAssessment> query = new ObjectQuery<Scr_ClaimAssessment>("RL2_Entities.Scr_ClaimAssessment", objContext);
                IOrderedQueryable<Scr_ClaimAssessment> ioq = query.Where(c => c.ClaimId == claimId).OrderByDescending(c => c.Created);

                // 1.9.3.0 (2018-5-16)
                // Set default Value = 0.0 if null value
                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("ExpectedAmountPayable", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("ApprovedAmountPayable", typeof(double), 0.00, true));
                return GetQuerySubData(ioq, d_lst);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ClaimAssessment, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            //var strErr = new StringBuilder();
            bool isOK = true;
            bool isDetectChanged = false;
            dynamic selected = null;
            dynamic rec = null;

            int claim_id = data.rec1.ClaimId.Value;

            var sv = new StoredProcedure_SV();
            var db = new RL2_Entities();

            var vr = new ValidateResult();

            //bool bWarning = false;
            //bool bYesNo = false;        // 2.1.0.0 (2020-9-21)
            // Validate
            if (isOK) {
                isOK = ValidateRecord(data.rec1, data.rec2, vr);
            }



            // Do Detected Changed
            if (isOK) {

                var clm = sv.ClaimAssessment_DetectChanged(data.rec1.AssessmentId, data.rec1.ModificationNum_.Value).FirstOrDefault();
                if (clm != null) {
                    isOK = false;
                    isDetectChanged = true;
                    rec = db.Scr_ClaimAssessment.Where(c => c.AssessmentId == data.rec1.AssessmentId).FirstOrDefault();
                    DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    string claim_number = db.Scr_Claim.Where(c => c.ClaimId == claim_id).Select(c => c.ClaimNumber).FirstOrDefault();
                    vr.strErr.AppendLine(
                        string.Format(Resource.msg_msg_Claims_DetectChanged, claim_number, clm.UpdatedBy, clm.Updated) + Resource.msg_msg_Claims_DetectChanged_Assessment
                        );
                }
            }


            // Save
            if (isOK) {
                try {


                    if (!data.rec1.StartDate.HasValue) {
                        data.rec1.StartDate = DateTime.Today;
                    }


                    RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        data.rec1.UpdatedBy = rs._UserName;

                        
                        if (string.IsNullOrWhiteSpace(data.rec1.Assessor)) {
                            data.rec1.Assessor = rs._UserName;
                        }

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
                    vr.strErr.AppendLine(ParseException(ex, GetMethodName()));       // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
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
                string title = (isDetectChanged) ? Resource.msg_title_Claims_DetectChanged : Resource.msg_title_Update_ClaimAssessement;
                dynamic dlg = new
                {
                    title = title,
                    icon = (isDetectChanged || vr.bWarning) ? "warning" : "error",
                    content = TextToHtml(vr.strErr.ToString())
                };
                if (!vr.bYesNo) {
                    dynamic dlg_1 = new {
                        button1 = vr.button1
                    };
                    dlg = TypeMerger.Merger.Merge(dlg, dlg_1);
                } else {
                    dynamic dlg_2 = new {
                        button1 = vr.button1,
                        button2 = vr.button2,
                        clickAction1 = vr.clickAction1,
                        clcikAction2 = vr.clickAction2
                    };
                    dlg = TypeMerger.Merger.Merge(dlg, dlg_2);
                }


                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        // 2.1.0.0 (2020-9-21)  
        #region "Validate Rule"
        private bool ValidateRecord(Scr_ClaimAssessment rec, IEnumerable<Options> options,  ValidateResult vr)
        {
            bool ret = true;

            Customize_ValidateRecord(rec, options, vr, ref ret);

            return ret;
        }

        partial void Customize_ValidateRecord(Scr_ClaimAssessment rec, IEnumerable<Options> options, ValidateResult vr, ref bool ret);
        #endregion

    }


}