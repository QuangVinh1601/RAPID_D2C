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
  
    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_Claimant)]
    public class ClaimClaimantController : RapidBaseController
    {

        // 2.0.7.0 (2019-5-27)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? claimId)
        {

            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                int? policyId = null;
                List<Scr_ClaimClaimant> rec = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        policyId = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();
                        rec = db.Scr_ClaimClaimant.Where(c => c.ClaimId == claimId).ToList();

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                DoEncryptTextFieldList(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var result = new {
                    rec = rec,
                    lst_cln = PolicyClaimController.LoadClaimantData(policyId, true)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetContact"
        [ValidateFormToken]
        public ActionResult GetContact(int? contactId)
        {

            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var sv = new StoredProcedure_SV();
                var result = sv.Claim_GetClaimant(contactId.Value)
                               .AsEnumerable()
                               .Select(c => new GetClaimantResult{
                                   ContactId = c.ContactId,
                                   ClaimantName = c.WholeName,
                                   IntegrationId = c.IntegrationId,
                                   AlternativeId = c.AlternativeId,
                                   BirthDate = c.BirthDate,
                                   Gender = c.Sex,
                                   Address1 = c.Address1,
                                   Address2 = c.Address2,
                                   Address3 = c.Address3,
                                   Address4 = c.Address4,
                                   Address5 = c.Address5,
                                   PostCode = c.PostCode,
                                   State = c.State,
                                   HomePhone = c.HomePhoneNo,
                                   OfficePhone = c.WorkPhoneNo,
                                   MobilePhone = c.CellPhoneNo,
                                   Race = c.Race,
                                   EmailAddress = c.EmailAddress            // 2.1.5.0 (2021-9-11)
                               })
                               .FirstOrDefault();
                DoEncryptTextField(result);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

        public class GetClaimantResult
        {
            public int ContactId { get; set; }
            public string ClaimantName { get; set; }
            public string IntegrationId { get; set; }
            public string AlternativeId { get; set; }
            public DateTime? BirthDate { get; set; }
            public string Gender { get; set; }
            public string Race { get; set; }
            public string Address1 { get; set; }
            public string Address2 { get; set; }
            public string Address3 { get; set; }
            public string Address4 { get; set; }
            public string Address5 { get; set; }
            public string PostCode { get; set; }
            public string State { get; set; }
            //public string Country { get; set; }
            public string EmailAddress { get; set; }
            public string MobilePhone { get; set; }
            public string OfficePhone { get; set; }
            public string HomePhone { get; set; }

        }
        #endregion

        // 2.0.7.0 (2019-5-27)  Support Account Number Encrypt
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ClaimClaimant, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = true;
            bool isDetectChanged = false;
            Scr_Claim selected = null;
            Scr_ClaimClaimant rec = null;

            int claim_id = data.rec1.ClaimId.Value;

            var sv = new StoredProcedure_SV();
            var db = new RL2_Entities();

            // Do Detected Changed
            if (isOK) {
                var clm = sv.ClaimClaimant_DetectChanged(data.rec1.ClaimantId, data.rec1.ModificationNum_.Value).FirstOrDefault();
                if (clm != null) {
                    isOK = false;
                    isDetectChanged = true;
                    rec = db.Scr_ClaimClaimant.Where(c => c.ClaimantId == data.rec1.ClaimantId).FirstOrDefault();
                    DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    string claim_number = db.Scr_Claim.Where(c => c.ClaimId == claim_id).Select(c => c.ClaimNumber).FirstOrDefault();
                    strErr.AppendLine(
                        string.Format(Resource.msg_msg_Claims_DetectChanged, claim_number, clm.UpdatedBy, clm.Updated) + Resource.msg_msg_Claims_DetectChanged_Claimant
                        );
                }
            }

            // Validate Record
            if (isOK) {
                isOK = ValidateRecord(data.rec1, ref strErr);
            }

            // Save
            if (isOK) {
                try {

                    // Query Request
                    // UPDATE UpdatedBy
                    RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        data.rec1.UpdatedBy = rs._UserName;
                    }


                    // Update
                    SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                    db.Entry(data.rec1).State = EntityState.Modified;
                    db.SaveChanges();

                    // Get Contact record that may have some fields updated afterwards
                    using (var db2 = new RL2_Entities()) {
                        using (var tx = db2.Database.BeginTransaction()) {
                            // Open Symmetric Key
                            OpenSymKeyPAN(db2);

                            // Query Request
                            selected = ClaimController.GetClaim(claim_id, db);    

                            // Close Symmetric Key
                            CloseSymKeyPAN(db2);
                        }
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
                isDetectChanged = isDetectChanged,
                selected = selected,
                rec = rec
            };
            if (!isOK) {
                string title = (isDetectChanged) ? Resource.msg_title_Claims_DetectChanged : Resource.msg_title_Update_ClaimClaimant;
                dynamic dlg = new
                {
                    title = title,
                    icon = (isDetectChanged) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        // 1.9.2.0 (2018-4-27)
        #region "Validate Rule"
        private bool ValidateRecord(Scr_ClaimClaimant rec, ref StringBuilder strErr)
        {
            bool ret = true;

            // Claimat Name
            if (string.IsNullOrEmpty(rec.ClaimantName)) {
                strErr.AppendLine(Resource.msg_msg_NullClaimantName);
                ret = false;
            }

            return ret;
        }
        #endregion


    }


}