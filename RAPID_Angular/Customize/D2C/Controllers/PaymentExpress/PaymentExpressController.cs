using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]
    public class PaymentExpressController : RapidBaseController
    {
        // 2.0.7.0 (2019-5-10)  Support Account Number Encrypt
        [IndexView]
        public ActionResult Index(PaymentExpressModel model)
        {

            ViewBag.ControllerName = "paymentexpress";
            ViewBag.WidgetConfig = LoadConfig();

            // id and url are mandatory fields
            if (model.id.HasValue && !string.IsNullOrEmpty(model.url)) {

                // Check SessionId
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    bool isOK_SessionId = false;
                    if (model.session_id.HasValue) {
                        isOK_SessionId = (model.session_id == rs._SessionId) ? true : false;
                    }
                    if (isOK_SessionId) {
                        // 2.0.7.0 (2019-5-10)  Support Account Number Encrypt
                        using (var db = new RL2_Entities()) {
                            using (var tx = db.Database.BeginTransaction()) {
                                // Open Symmetric Key
                                OpenSymKeyPAN(db);

                                // Query Request
                                var pol = db.Scr_Policy.Where(c => c.PolicyId == model.id).FirstOrDefault();
                                ViewBag.body_title = string.Format(Resource.info_PaymentExpress_CreateTokenId, pol.PolicyNumber, pol.PolicyHolderName);
                                ViewBag.url = model.url;

                                // Close Symmetric Key
                                CloseSymKeyPAN(db);
                            }
                        }
                    }
                    else {
                        ViewBag.Reminder = LoadReminder(Resource.msg_msg_PxPay_Create_Token_ErrMsg_SessionId);
                    }
                }
                
            }
            else {
                ViewBag.Reminder = LoadReminder(Resource.msg_msg_PxPay_Create_Token_ErrMsg_No_Id_Or_Url);
            }

            return View();
        }

        public ActionResult ProcessResponse()
        {
            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadReminder"
        public dynamic LoadReminder(string content)
        {
            dynamic dlg = new
            {
                title = Resource.msg_title_CreateToken,
                icon = "error",
                content = TextToHtml(content),
                button1 = Resource.btn_OK,
                clickAction1 = "return:policy"
            };
            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(dlg);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion
    }
}