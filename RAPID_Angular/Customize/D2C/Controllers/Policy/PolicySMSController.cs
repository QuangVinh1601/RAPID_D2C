using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]
    public class PolicySMSController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // 2.0.9.0 (2019-9-20)  Handle Empty Mobile Number
                var db = new RL2_Entities();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
                var sms = db.Scr_Contact.Where(c => c.ContactId == pol.PolicyHolderId)
                                        .Select(c => new PolicySMSModel {
                                            PolicyHolderName = c.WholeName,
                                            CellPhoneNo = c.CellPhoneNo
                                        })
                                        .FirstOrDefault();

                //if (sms != null)
                //   sms.CellPhoneNo = HandlePhoneNumber(sms.CellPhoneNo);

                DoEncryptTextField(sms);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection


                var result = new {
                    sms = sms
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

        public class PolicySMSModel
        {
            public string PolicyHolderName { get; set; }
            public string CellPhoneNo { get; set; }
        }


        //private string HandlePhoneNumber(string num)
        //{
        //    return (string.IsNullOrWhiteSpace(num)) ? null : ("+" + num);
        //}

        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetPolicy"
        [ValidateFormToken]
        public ActionResult GetPolicy(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var result = new {
                    selected = PolicyController.GetPolicy(policyId)
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "SendSMS"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult SendSMS(LinkSMSRequestModel data)
        {
            try {

                if (!data.PolicyId.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(data.SMSType)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                bool isOK = true;
                string msg = string.Empty;
                try {

                    // 2.0.9.0 (2019-11-14)
                    var db = new RL2_Entities();
                    int? user_id = db.Scr_Users.Where(c => c.UserName == "rapid").Select(c => c.UserID_).FirstOrDefault();

                    if (user_id.HasValue)
                        data.UserId = user_id; // rs._UserId;

                    EfSqlCommand(db, "r2_Link_SMS_Request", data);

                }
                catch (Exception ex) {
                    isOK = false;
                    msg = ParseException(ex, GetMethodName());  // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
                }
                // Output Result 
                dynamic result = new {
                    isOK = isOK,
                    title = Resource.msg_title_SendSMS,
                    icon = (isOK) ? "info" : "error",
                    content = (isOK) ? string.Format(Resource.msg_msg_SendSMS_Reminder, data.SMSType) : TextToHtml(msg),
                    button1 = Resource.btn_OK
                };


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        public partial class LinkSMSRequestModel
        {
            public string SMSType { get; set; }
            public DateTime? NextPremiumDate { get; set; }
            public DateTime? ORDate { get; set; }
            public string ORNumber { get; set; }
            public int? PolicyId { get; set; }
            public int? UserId { get; set; }
            public string CorrespondenceKey { get; set; }

        }
        #endregion

        #region "GenerateCorrespondence"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GenerateCorrespondence(SendEMailModel model)
        {

            Guid? guid = null;
            bool isOK = true;
            string errmsg = null;
            string title = Resource.msg_title_Correspondence;
            string org_corr_type = string.Empty;        // 2.1.0.0 (2020-8-17)
            Scr_Policy selected = null;                 // 2.2.0.0 (2021-9-29)
            try {

                if (!model.policy_id.HasValue || model.policy_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!model.corr_type_id.HasValue || model.corr_type_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(model.corr_type_value)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var lv = new LOV_Entities();

                // 2.0.12.0 (2020-3-13)
                string[] epolicy_lst = {
                    "IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK"
                };
                bool isEPolicy = lv.LOV_CorrespondenceType.Any(c => c.LookupId == model.corr_type_id && epolicy_lst.Contains(c.LookupKey));

                // bool isEPolicy = lv.LOV_CorrespondenceType.Any(c => c.LookupId == model.corr_type_id && c.LookupKey == "IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK");
                //title = isEPolicy ? Resource.msg_title_Send_ePolicy : Resource.msg_title_Send_eCorrespondence;

                // Tag Correspondence Type
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        try {
                            // Open Symmetric Key
                            OpenSymKeyPAN(db);

                            // Save Correspondence
                            var pol = db.Scr_Policy.Where(c => c.PolicyId == model.policy_id).FirstOrDefault();
                            if (pol != null) {
                                org_corr_type = pol.CorrespondenceType;     // 2.1.0.0 (2020-8-17)
                                pol.CorrespondenceType = model.corr_type_value;
                                pol.UpdatedBy = rs._UserName;
                                SetNullStringEmpty(pol);      // 2.0.2.0 (2018-10-24)
                                db.Entry(pol).State = EntityState.Modified;
                                db.SaveChanges();
                            }

                            // Check Correspondence
                            var ret = PolicyController.FindDocByPolicyId(pol, db);
                            isOK = ret.isOK;
                            if (!ret.isOK) {
                                errmsg = ret.msg;

                                // Clear Correspondence
                                pol.CorrespondenceType = null;
                                pol.Modification_Num_++;
                                SetNullStringEmpty(pol);      // 2.0.2.0 (2018-10-24)
                                db.Entry(pol).State = EntityState.Modified;
                                db.SaveChanges();


                            }

                            // Close Symmetric Key
                            CloseSymKeyPAN(db);

                            // Commit all Transactions
                            tx.Commit();
                        }
                        catch (Exception ex) {
                            isOK = false;
                            errmsg = ParseException(ex, GetMethodName());   // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error

                            // Rollback all transactions
                            tx.Rollback();

                        }
                    }
                }

                // Re-generate PDF and send email and get GUID
                if (isOK) {
                    var sv = new StoredProcedure_SV();
                    var par = new StoredProcedure_SV.RegenECorr_InputParameters {
                        PolicyId = model.policy_id,
                        UserId = rs._UserId,
                        CorrespondenceType = model.corr_type_id,
                        IsEPolicy = isEPolicy
                    };
                    guid = sv.RegenECorr(par, org_corr_type);       // 2.1.0.0
                }
                else {
                    selected = PolicyController.GetPolicy(model.policy_id);         // 2.2.0.0 (2021-9-29)
                }

            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());       // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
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
                    selected = selected,            // 2.2.0.0 (2021-9-29)
                    title = title,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, err);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        public partial class SendEMailModel
        {
            public int? policy_id { get; set; }
            public int? corr_type_id { get; set; }
            public string corr_type_value { get; set; }
        }

        #endregion

    }
}