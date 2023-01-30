using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Diagnostics;

using RAPID_Angular.Resources;
using RAPID_Angular.Models;
using System.Configuration;
using System.Web.Configuration;
using System.Runtime.Serialization;
using System.IO;
using System.Globalization;
using System.Security.Cryptography;

// Manage Session that we can save/load different Object Type from session besides plain text.

namespace RAPID_Angular.Helper
{
    public partial class SessionManager
    {

        public static string UserName()
        {
            string username = string.Empty;
            var rs = Get<RapidSession>("rapid_session");
            if (rs != null) {
                username = rs._UserName;
            }
            return username;
        }

        #region "CheckPermission"
        public static bool CheckPermission(string form_name, CRUD crud = CRUD.Read)
        {
            // EditFormPermission Information for a login user is stored Session and this is loaded during logon.
            bool ret = false;

            var rs = Get<RapidSession>("rapid_session");
            var lst_permission = Get<List<LOV_EditFormPermission>>("editform_permission");
            if (lst_permission != null) {
                var p = lst_permission.Where(c => c.EditForm == form_name).FirstOrDefault();
                if (p != null) {
                    switch (crud) {
                        case CRUD.Create:
                            ret = p.Add.Value & p.Edit.Value;
                            break;
                        case CRUD.Read:
                            ret = p.View.Value;
                            break;
                        case CRUD.Update:
                            ret = p.Edit.Value;
                            break;
                        case CRUD.Delete:
                            ret = p.Delete.Value;
                            break;
                    }
                }
            }

            // 2.1.4.0 (2021-7-26)
            // For User Module, Permission should be checked with Admin Right (Except View Permission)
            if (form_name == Permission.UserSetup && crud != CRUD.Read) {
                if (rs != null) {
                    ret = ret & rs._Administrator;
                }
            }

            // Except Change Password Module, not allow to access other module when user have to be forced to change Password
            if (form_name != Permission.PasswordReset) {
                if (rs != null) {
                    if((rs._PasswordExpired || rs._PasswordReset || rs._FirstLogon) && rs._EnforcePasswordChange) {
                        ret = false;
                    }
                }
            }

            // Customize
            Customize_CheckPermission(form_name, crud, ref ret);

            return ret;
        }

        static partial void Customize_CheckPermission(string form_name, CRUD crud, ref bool ret);
        #endregion

        // 2.2.0.0 (2021-10-7)
        #region "LoadPermission"
        public static LoadPermissionResult LoadPermission(string form_name, string form_name_alt = null)
        {
            LOV_EditFormPermission p = LoadLOVPermission(form_name);

            var ret = new  LoadPermissionResult {
                form = (string.IsNullOrWhiteSpace(form_name_alt)) ? form_name : form_name_alt,
                c = (p != null) ? p.Add.Value : false,
                r = (p != null) ? p.View.Value : false,
                u = (p != null) ? p.Edit.Value : false,
                d = (p != null) ? p.Delete.Value : false
            };

            return ret;
        }

        // 2.2.0.0 (2021-10-7)
        public class LoadPermissionResult 
        { 
            public string form { get; set; }
            public bool c { get; set; }
            public bool r { get; set; }
            public bool u { get; set; }
            public bool d { get; set; }
        
        }
        #endregion

        // 2.0.11.0 (2019-12-17)      For User Module, Deletion Permission worked if the user is granted with Admin Right
        #region "LoadLOVPermission"
        public static LOV_EditFormPermission LoadLOVPermission(string form_name)
        {
            LOV_EditFormPermission perm = null;
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                var lst_permission = SessionManager.Get<List<LOV_EditFormPermission>>("editform_permission");
                if (lst_permission != null) {
                    perm = lst_permission.Where(c => c.EditForm == form_name).FirstOrDefault();
                    if (perm != null) {

                        perm.Add = perm.Add.Value & perm.Edit;                      // Add = Add + Edit

                        // For UserSetup
                        if (form_name == Permission.UserSetup) {
                            perm.Add = perm.Add.Value & rs._Administrator;          // Add = Add + Admin
                            perm.Edit = perm.Edit.Value & rs._Administrator;        // Edit = Edit + Admin
                            perm.Delete = perm.Delete & rs._Administrator;         // Delete = Delete + Admin
                        }

                        //// 2.0.11.0 (2019-12-17)
                        //// Expect Sales File Upload, Attachments
                        //string[] exclude_lst = {
                        //    Permission.SalesFileUpload,
                        //    Permission.Policy_Attachment,
                        //    Permission.Contact_Attachement,
                        //    Permission.Claim_Attachment
                        //};
                        //if (!exclude_lst.Contains(form_name)) {
                        //    perm.Delete = perm.Delete & rs._Administrator;         // Delete = Delete + Admin
                        //}
                            
                    }
                }
            }

            // Customization
            Customize_LoadLOVPermission(form_name, ref perm);

            return perm;
        }

        static partial void Customize_LoadLOVPermission(string form_name, ref LOV_EditFormPermission perm);
        #endregion

        #region "Load Profile Value"
        public static string LoadProfileValue(string formname, string control, string field, string defaultvalue = "")
        {
            string str = defaultvalue;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                var val = rs._UserProfile.Records.Where(c => c.EditForm == formname && c.Control == control && c.Field == field).Select(c => c.Value).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(val)) {
                    str = val;
                }
            }
            return str;
        }
        #endregion

        #region "Save Profile Value"
        public static bool SaveProfileValue(string formname, string control, string field, string val)
        {

            bool bBool = false;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                var rec = rs._UserProfile.Records.Where(c => c.EditForm == formname && c.Control == control && c.Field == field).FirstOrDefault();
                if (rec != null) {
                    rec.Value = val;
                }
                else {
                    rs._UserProfile.Records.Add(new ProfileRecord(formname, control, field, val));
                }

                // Save Session
                try {
                    SessionManager.Save<RapidSession>("rapid_session", rs);
                    bBool = true;
                }
                catch (Exception ex) {
                    Debug.WriteLine("SaveProfileValue: " + ex.Message);
                }

            }
            return bBool;
        }

        #endregion

      
        // 1.9.9.0 (2018-8-8)    Set Time Stamp Cookie
        // Load UserProfile, UserEditForm and other login information.......
        public static void InitUserSession(string user_name, bool bAltProvider)
        {
            var sm = new SessionManager();
            sm.LoadSession(user_name, bAltProvider);

            //RapidCookie.SetTimeStamp();   // Set Time Stamp Cookie

        }


        #region "LoadSession"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        // 2.0.4.0 (2019-1-10)   _Is_Encrypt_AccountNum
        // 2.1.0.0 (2020-9-8)    _JWT_Secret
        // 2.2.4.0 (2023-1-6)    _AccessLevel
        private void LoadSession(string user_name, bool bAltProvider)
        {

            // ----------------------------------------------------------------------
            // Authenication Mode
            var msp = Authentication.GetCurrentMembershipProvider(bAltProvider);
            AuthenticationMode am = AuthenticationMode.None;
            Debug.WriteLine("Membership Provider: " + msp.Name);
            switch (msp.Name) {
                case "SqlProvider":
                    am = AuthenticationMode.Forms_SQLMember;
                    break;
                case "MembershipADProvider":
                    am = AuthenticationMode.Forms_ADMember;
                    break;
                default:
                    am = AuthenticationMode.Forms_SQLMember;
                    break;
            }

            // -----------------------------------------------------------------------------
            // Check whenever login user has profile at RaPID System.

            var db_l = new LOV_Entities();
            var user = db_l.LOV_User.Where(c => c.LoginID.ToLower() == user_name.ToLower()).FirstOrDefault();
            if (user == null) {
                throw new RapidException(string.Format(Resource.msg_msg_UserNoProfile, user_name));      // 2.2.0.0 (2021-9-18)
            }

            // --------------------------------------------------------------------
            // Retrive User Login information and store at Session.
            var rs = new RapidSession();

            // --------------------------------------------------------------------------
            // Insert LogFile CommenceSession
            rs._SessionId = LogFile.WriteCommenceSession(user.ID, user.FullName);

            // Authenication Mode
            rs._AuthMode = am;

            // Alternative Membership Provider
            rs._AltProvider = bAltProvider;

            // User Login Information
            Authentication.FillLoginInformation(user, rs);

            // Attachment file Password and Salt
            rs._Salt = ConfigurationManager.AppSettings["salt"];
            rs._Password = ConfigurationManager.AppSettings["password"];

            // MaxUploadFileSize
            HttpRuntimeSection cfg = (HttpRuntimeSection)ConfigurationManager.GetSection("system.web/httpRuntime");
            rs._MaxUploadFileSize = cfg.MaxRequestLength;

            // Project Name and OperatingClient
            var db_r = new RL2_Entities();
            rs._ProjName = db_r.Scr_SystemSetting.Where(c => c.Argument == "ProjectName").FirstOrDefault().ControlValue;
            rs._OperatingClient = db_r.Scr_SystemSetting.Where(c => c.Argument == "OperatingClient").FirstOrDefault().ControlValue;

            // User Profile
            var lov_up = db_l.LOV_UserProfiles.Where(c => c.UserId == rs._UserId).FirstOrDefault();
            if (lov_up != null) {
                DataContractSerializer dcs = new DataContractSerializer(typeof(UserProfile));
                MemoryStream ms = new MemoryStream(lov_up.ProfileData);
                try {
                    rs._UserProfile = (UserProfile)dcs.ReadObject(ms);
                    rs._ProfileId = lov_up.ProfileId;                       // New for Rapid 2.0
                }
                catch (Exception ex) {
                    //Debug.WriteLine("User Profile: " + ex.Message);
                }
            }
            else {
                rs._UserProfile = new UserProfile();
            }

            // ------------------------------------------------------------------------
            // Load Form Permission and Save into Session
            List<LOV_EditFormPermission> editform_permission = db_l.LOV_EditFormPermission.Where(c => c.UserId == rs._UserId).ToList();
            if (editform_permission != null) {
                SessionManager.Save<List<LOV_EditFormPermission>>("editform_permission", editform_permission);
            }


            // ------------------------------------------------------------------------
            // Get Default Form
            var default_form = db_r.Scr_SystemSetting.Where(c => c.Argument == "DefaultForms").FirstOrDefault().ControlValue;
            if (string.IsNullOrEmpty(default_form)) {
                default_form = "Contacts";
            }
            if (!string.IsNullOrEmpty(rs._DefaultForms)) {
                if (!CheckPermission(rs._DefaultForms, CRUD.Read)) {
                    rs._DefaultForms = default_form;
                }
            }
            else {
                rs._DefaultForms = default_form;
            }

            // ------------------------------------------------------------------------
            // Enable to check Scheduler Job Running
            rs._IsCheckScheduledJob = db_r.Scr_SystemSetting.Any(c => c.Argument == "SchedulerJobCheck" && c.ControlValue == "1");


            // -------------------------------------------------------------------------
            // Time Picker Hour Step/ Minute Step
            string str_hour = ConfigurationManager.AppSettings["time_hour_step"];
            if (!string.IsNullOrEmpty(str_hour)) {
                int hour;
                if (int.TryParse(str_hour, out hour)) {
                    rs._Time_HourStep = hour;
                }
            }
            string str_min = ConfigurationManager.AppSettings["time_min_step"];
            if (!string.IsNullOrEmpty(str_min)) {
                int min;
                if (int.TryParse(str_min, out min)) {
                    rs._Time_MinStep = min;
                }
            }

            // ------------------------------------------------------------------------
            // 1.9.1.0 (2018-4-10)  Role Based
            rs._RoleBased = db_r.Scr_SystemSetting.Any(c => c.Argument == "UserManagement" && c.ControlValue == "1");

            // ------------------------------------------------------------------------
            // 2.0.4.0 (2019-1-10)  Encryption Field Flag
            rs._Is_Encrypt_AccountNum = db_r.Scr_SystemSetting.Any(c => c.Argument == "Encrypt_AccountNumber" && c.ControlValue == "1");

            // -----------------------------------------------------------------------
            // 2.1.0.0 (2020-9-8)    _JWT_Secret
            rs._JWT_Secret = GetUniqueKey(48);

            // 2.1.5.0 (2021-9-2)   
            rs._PassPhrase = GetUniqueKey(48);

            // 2.2.4.0 (2023-1-6)
            try {
                if (rs._UserId.HasValue) {
                    var sql = string.Format(SQLStatement.AccessLevel_SQL, rs._UserId);
                    rs._AccessLevel = db_r.Database.SqlQuery<int?>(sql).FirstOrDefault();
                }
            } catch(Exception ex) {

            }


            // ------------------------------------------------------------------------
            // Customization
            Customize_LoadSession(ref rs);

            // ------------------------------------------------------------------------
            // Save Session
            SessionManager.Save<RapidSession>("rapid_session", rs);
           
        }


        partial void Customize_LoadSession(ref RapidSession rs);
        #endregion

        // 2.1.0.0 (2020-9-8)
        // 2.2.2.0 (2022-1-28)  const string chars
        #region "GetUniqueKey"
        private string GetUniqueKey(int size = 6)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

            using (var crypto = new RNGCryptoServiceProvider()) {
                var data = new byte[size];

                // If chars.Length isn't a power of 2 then there is a bias if
                // we simply use the modulus operator. The first characters of
                // chars will be more probable than the last ones.

                // buffer used if we encounter an unusable random byte. We will
                // regenerate it in this buffer
                byte[] smallBuffer = null;

                // Maximum random number that can be used without introducing a
                // bias
                int maxRandom = byte.MaxValue - ((byte.MaxValue + 1) % chars.Length);

                crypto.GetBytes(data);

                var result = new char[size];

                for (int i = 0; i < size; i++) {
                    byte v = data[i];

                    while (v > maxRandom) {
                        if (smallBuffer == null) {
                            smallBuffer = new byte[1];
                        }

                        crypto.GetBytes(smallBuffer);
                        v = smallBuffer[0];
                    }

                    result[i] = chars[v % chars.Length];
                }

                return new string(result);
            }
        }
        #endregion


        // Actually, for saving UserProfile only.
        public static void SaveUserSession()
        {
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {

                //// Log End of Session
                //LogFile.WriteEndSession(rs._UserId.Value, rs._SessionId);


                // Save UserProfile
                if (rs._UserProfile != null) {
                    int len = rs._UserProfile.Records.Count * 200;
                    if (len < 40000)
                        len = 40000;
                    MemoryStream ms = new MemoryStream(len);
                    DataContractSerializer dcs = new DataContractSerializer(typeof(UserProfile));
                    StoredProdDataContext db = new StoredProdDataContext();
                    switch (rs._UserProfile.OperationMode) {
                        case CRUD.Create:
                            rs._UserProfile.OperationMode = CRUD.Update;                // Change Create -> Update for Next Profile Load
                            SessionManager.Save<RapidSession>("rapid_session", rs);     // Update this in rapid_session 
                            dcs.WriteObject(ms, rs._UserProfile);
                            byte[] profile_data1 = ms.ToArray();
                            db.r2_User_Profiles_Insert(rs._UserId, ms.ToArray());
                            break;
                        case CRUD.Update:
                            dcs.WriteObject(ms, rs._UserProfile);
                            byte[] profile_data2 = ms.ToArray();
                            db.r2_User_Profiles_Update(rs._ProfileId, rs._UserId, ms.ToArray());
                            break;
                    }
                }

            }
        }

        public static T Get<T>(string key)
        {
            object sessionObject = HttpContext.Current.Session[key];
            if (sessionObject == null) {
                return default(T);
            }
            return (T)HttpContext.Current.Session[key];
        }

        public static T Get<T>(string key, T defaultValue)
        {
            object sessionObject = HttpContext.Current.Session[key];
            if (sessionObject == null) {
                HttpContext.Current.Session[key] = defaultValue;
            }

            return (T)HttpContext.Current.Session[key];
        }

        public static void Save<T>(string key, T entity)
        {
            HttpContext.Current.Session[key] = entity;
        }

        public static void Remove(string key)
        {
            HttpContext.Current.Session.Remove(key);
        }
    }
}