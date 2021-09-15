using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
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


        #region "SendSMS"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult SendSMS(LinkSMSRequestModel data)
        {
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
                msg = ParseException(ex, GetMethodName());
            }
            // Output Result 
            dynamic result = new {
                isOK = isOK,
                title = Resource.msg_title_SendSMS,
                icon =  (isOK) ? "info" : "error",
                content =  (isOK) ?  string.Format(Resource.msg_msg_SendSMS_Reminder, data.SMSType) : TextToHtml(msg),
                button1 = Resource.btn_OK
            };

          
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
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
    }
}