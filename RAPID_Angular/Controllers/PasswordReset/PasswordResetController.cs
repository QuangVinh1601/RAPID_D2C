using Newtonsoft.Json;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.PasswordReset, form_name2 = Permission.PasswordReset)]
    public partial class PasswordResetController : RapidBaseController
    {
        // 2.1.5.0 (2021-9-3)
        [IndexView]
        public ActionResult Index()
        {
            // Get mode from token
            int? mode = null;
            try {
                string token = HttpContext.Request.QueryString["t"];
                if (!string.IsNullOrEmpty(token)) {
                    var result = PathToken.Verify(token, HttpContext.Request, "/passwordreset");
                    if (result != null) {
                        if (!string.IsNullOrEmpty(result.param)) {
                            mode = Int32.Parse(result.param);
                        }
                    }
                }
            } catch {

            }

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "PasswordReset";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            var cjs = new CryptoJS();
            string pass_code0 = GeneratePassPharse();
            string pass_code1 = GetUniqueKey(128);
            string par1 = cjs.OpenSSLEncrypt(pass_code0, pass_code1);
            ViewBag.Parameter1 = par1;
            ViewBag.Parameter2 = pass_code1;

            // Prompt Reminder Message based on PasswordResetMode
            ViewBag.Reminder = LoadReminder(mode);      

            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadReminder"
        public dynamic LoadReminder(int? mode = null)
        {
            dynamic dlg = null;

            // New Insert Reminder
            if (mode.HasValue) {
                switch ((PasswordResetMode)mode.Value) {
                    case PasswordResetMode.FirstLogon:
                        dlg = new
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "warning",
                            content = TextToHtml(Resource.msg_msg_ChangeDefaultPasswordImmediately),
                            button1 = Resource.btn_OK
                        };
                        break;
                    case PasswordResetMode.ResetDefault:
                        dlg = new
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "warning",
                            content = TextToHtml(Resource.msg_msg_ChangePasswordResetImmediately),
                            button1 = Resource.btn_OK
                        };
                        break;
                    case PasswordResetMode.PasswordExpired:
                        dlg = new
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "warning",
                            content = TextToHtml(Resource.msg_msg_ChangePasswordImmediately),
                            button1 = Resource.btn_OK
                        };
                        break;

                }
           }

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(dlg);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region "GetUserInfo"
        [ValidateFormToken]
        public ActionResult GetUserInfo()
        {
            try {
                return new ContentResult { Content = JsonSerialization(_getUserInfo()), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        private UserInfoResult _getUserInfo()
        {
            bool isEnabled = true;
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // -------------------------------------------------------------------------------------
            // Reset Password Reason
            string reason = Resource.lbl_PasswordReset;
            string reasonClsName = "black-text";

            if (rs._FirstLogon) {
                reason = Resource.str_PasswordFirstLogonChangePwd;
                reasonClsName = "green-text";
            }
            if (rs._PasswordReset) {
                reason = Resource.str_PasswordResetChangePwd;
                reasonClsName = "blue-text";
            }
            if (rs._PasswordExpired || rs._PasswordChangeReminder) {
                reason = Authentication.PasswordExpireReminder(rs._LastPasswordChangedDate.Value);
                reasonClsName = "text-danger";
            }
            if (!rs._PasswordNeverExpire &&
                !(rs._FirstLogon || rs._PasswordReset || rs._PasswordExpired)) {
                string min_pwd_age_reminder = Authentication.PasswordMinimumAgeReminder(rs._LastPasswordChangedDate.Value);
                if (!string.IsNullOrWhiteSpace(min_pwd_age_reminder)) {
                    reason = min_pwd_age_reminder;
                    reasonClsName = "text-danger";
                    isEnabled = false;
                }
            }

            // -------------------------------------------------------------------------------------
            // Login Date Information
            string loginInfo = string.Empty;
            var user = Authentication.GetSystemUserInfo(rs._LoginName);
            var info = user.FirstOrDefault();
            if (info != null) {
                loginInfo = string.Format(Resource.info_LastLoginLastPasswordChanged,
                                          info.LastLoginDate.ToLocalTime().ToString("G"),
                                          rs._LastPasswordChangedDate.Value.ToLocalTime().ToString("G"));
            }

            var result = new UserInfoResult
            {
                loginName = rs._LoginName,
                isEnabled = isEnabled,
                reason = reason,
                reasonClsName = reasonClsName,
                loginInfo = loginInfo
            };
            return result;
        }

        #endregion

        // 1.9.6.0   (2018-7-11)   Add  AltProvider
        // 2.1.3.0   (2021-6-25) 
        // 2.1.3.0   (2021-7-2)
        // 2.2.2.0   (2022-2-22)   Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ChangePassword"
        [ValidateFormToken]
        public ActionResult ChangePassword(ParameterModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            bool isOK = false;
            string response = string.Empty;
            ChangePasswordModel cpm = DecryptParameter(data.Parameter);

            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // 0. flag for checking whenever need to reload Page after password reset !!!
            bool bReload = rs._FirstLogon | rs._PasswordReset | rs._PasswordExpired;

            if (cpm != null) {

                // 1. Validate Password formats
                isOK = ValidatePassword(cpm, rs, ref response);     // 2.1.4.0 (2021-7-15)

                // 2. Validate Old Password
                if (isOK) {
                    isOK = Authentication.ValidateAccount(cpm.loginName, cpm.oldPassword, rs._AltProvider);
                    if (!isOK) {
                        response = Resource.msg_msg_OldPassword_NotCorrect;
                    }
                    else {
                        // 3. Change Password
                        response = Authentication.ResetPassword(cpm.loginName,
                                                                cpm.newPassword, cpm.oldPassword,
                                                                cpm.newPassword.Length, cpm.oldPassword.Length,
                                                                rs._UserId.Value, rs._AltProvider);  // 1.9.6.0    (2018-7-11)   Add  AltProvider
                        if (!string.IsNullOrWhiteSpace(response)) {
                            isOK = false;
                        }
                        else {
                            // 4. Get Latest User Login Information and refresh
                            var lv = new LOV_Entities();
                            var user = lv.LOV_User.Where(c => c.LoginID.ToLower() == cpm.loginName.ToLower()).FirstOrDefault();
                            Authentication.FillLoginInformation(user, rs);
                            SessionManager.Save<RapidSession>("rapid_session", rs);

                        }
                    }
                }
            }
            else {
                response = Resource.msg_msg_ResetPassword_InternalError;
            }
            


            // ------------------------------------------------------------------------------------------------
            // Result
            dynamic result = new
            {
                isOK = isOK,
                response = !isOK ? response : Resource.msg_msg_ResetPassword_Succeeded
            };
            if (isOK) {
                // Update User Login Information if change password succeed
                dynamic userinfo = new { reset = _getUserInfo() };
                result = TypeMerger.Merger.Merge(result, userinfo);

                // Message for reload web page
                
                if (bReload) {
                    dynamic dlg = new
                    {
                        dlg = new 
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "info",
                            content = TextToHtml(Resource.msg_msg_ChangePasswordAfterExpiry),
                            button1 = Resource.btn_OK,
                            clickAction1 = "passwordreset:reloadpage",
                            clickOption1 = AccountController.UrlRemoveLastSlash(Url.Content("~/"))      // 2.1.5.0 (2021-9-3)
                        }
                       
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        // 2.1.3.0 (2021-6-25)
        private ChangePasswordModel DecryptParameter(string parameter)
        {
            // Decrypt 
            string jst = "";
            ChangePasswordModel login = null;
            var cjs = new CryptoJS();

            // 0 day
            try {
                jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse());
            }
            catch (Exception ex) {

            }

            // -1 day
            if (string.IsNullOrEmpty(jst)) {
                try {
                    jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse(-1));
                }
                catch (Exception ex) {

                }
            }

            // 1 day
            if (string.IsNullOrEmpty(jst)) {
                try {
                    jst = cjs.OpenSSLDecrypt(parameter, GeneratePassPharse(1));
                }
                catch (Exception ex) {

                }
            }

            if (!string.IsNullOrEmpty(jst)) {
                login = JsonConvert.DeserializeObject<ChangePasswordModel>(jst);
            }

            return login;

        }

        #endregion

        // 2.1.3.0 (2021-6-25)
        // 2.1.4.0 (2021-7-15)  Pen Test: Insecure Direct Object Reference (IDOR)  
        #region "ValidatePassword"
        private bool ValidatePassword(ChangePasswordModel data, RapidSession rs, ref string response)
        {

            //  2.1.4.0 (2021-7-15)
            //  Verify Login Name
            if(rs._LoginName.ToLower() != data.loginName.ToLower()) {
                response = Resource.msg_msg_LoginNameNotSame;
                return false;
            }

            // Empty Passwords
            if (data.oldPassword == null || data.newPassword == null || data.confirmPassword == null) {
                response = Resource.msg_msg_ResetPassword_EmptyPasswords;
                return false;
            }

            // Empty Reset Password
            if (string.IsNullOrEmpty(data.newPassword) && string.IsNullOrEmpty(data.confirmPassword)) {
                response = Resource.msg_msg_ResetPassword_EmptyPassword;
                return false;
            }

            // Password not Match
            if (data.newPassword != data.confirmPassword) {
                response = Resource.msg_msg_ResetPassword_NotMatch;
                return false;
            }
            else {

                var lv = new LOV_Entities();

                // Check new Password Length
                int chk0 = 0;
                try {
                    chk0 = Convert.ToInt32(lv.LOV_SystemConfiguration.Where(c => c.Argument == "SecurityPasswordLength").Select(c => c.ControlValue).FirstOrDefault());
                }
                catch (Exception ex) {
                }
                if (data.newPassword.Length < chk0) {
                    response = string.Format(Resource.msg_msg_ResetPassword_NewPasswordMinLength, chk0);
                    return false;
                }


                // Check User and Password should be not same
                string chk1 = "0";
                try {
                    chk1 = lv.LOV_SystemConfiguration.Where(c => c.Argument == "SecurityPasswordCheckPwdNotSame").Select(c => c.ControlValue).FirstOrDefault();
                }
                catch (Exception ex) {
                }
                if (data.newPassword.ToLower().Contains(data.loginName.ToLower()) == true && chk1 == "1") {
                    response = Resource.msg_msg_ResetPassword_ContainUserName;
                    return false;
                }


                // Check New Password and Old Password be not same
                string chk2 = "0";
                try {
                    chk2 = lv.LOV_SystemConfiguration.Where(c => c.Argument == "SecurityPasswordCheckPwdNotHaveUserName").Select(c => c.ControlValue).FirstOrDefault();
                }
                catch (Exception ex) {
                }
                if ((data.newPassword == data.oldPassword) && chk2 == "1") {
                    response = Resource.msg_msg_ResetPassword_SameAsOldPassword;
                    return false;
                }
            }


            return true;

        }
        #endregion

        //// 2.1.3.0 (2021-6-25)
        //#region "GeneratePassPharse"
        //private string GeneratePassPharse(int day = 0)
        //{
        //    string version = LogFile.GetVersion();
        //    return string.Format("&h.was/mAx.e{0}f7yi\\u,p.sve5{1}&y~.L", version, DateTime.Today.AddDays(day).ToString(">MMMM?yyyy#dd", new CultureInfo("en-US")));
        //}
        //#endregion

        //// 2.1.3.0 (2021-6-25)  Encrypt UserName and Password
        //#region "GetUniqueKey"
        //private string GetUniqueKey(int size = 6, string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890+/")
        //{
        //    using (var crypto = new RNGCryptoServiceProvider()) {
        //        var data = new byte[size];

        //        // If chars.Length isn't a power of 2 then there is a bias if
        //        // we simply use the modulus operator. The first characters of
        //        // chars will be more probable than the last ones.

        //        // buffer used if we encounter an unusable random byte. We will
        //        // regenerate it in this buffer
        //        byte[] smallBuffer = null;

        //        // Maximum random number that can be used without introducing a
        //        // bias
        //        int maxRandom = byte.MaxValue - ((byte.MaxValue + 1) % chars.Length);

        //        crypto.GetBytes(data);

        //        var result = new char[size];

        //        for (int i = 0; i < size; i++) {
        //            byte v = data[i];

        //            while (v > maxRandom) {
        //                if (smallBuffer == null) {
        //                    smallBuffer = new byte[1];
        //                }

        //                crypto.GetBytes(smallBuffer);
        //                v = smallBuffer[0];
        //            }

        //            result[i] = chars[v % chars.Length];
        //        }

        //        return new string(result);
        //    }
        //}
        //#endregion

    }
}