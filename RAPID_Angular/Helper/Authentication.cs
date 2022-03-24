
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.DirectoryServices;

using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using UAParser;
using System.Web.Configuration;
using System.DirectoryServices.AccountManagement;

//using My.Resources;


// 1.4.1.331 (2017-4-5)
namespace RAPID_Angular.Helper
{
    public class Authentication
    {
        // 1.2.0.63 (2012-3-8)
        // 1.3.3.247 (2015-10-30)
        // Expiring Auth Ticket at once
        #region "Expiring AuthTicket"
        public LoginInfo Expiring_AuthTicket()
        {
            FormsAuthenticationTicket ticket = null;
            LoginInfo li = null;
            if (!string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name)) {
                FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                string str = FormsAuthentication.FormsCookieName;
                HttpCookie authcookie = HttpContext.Current.Request.Cookies[str];
                if (authcookie != null) {
                    ticket = FormsAuthentication.Decrypt(authcookie.Value);
                    if (ticket.Expired == false) {
                        // Set issue date = expire date
                        var ticket_new = new FormsAuthenticationTicket(ticket.Version, ticket.Name, System.DateTime.Now, System.DateTime.Now, ticket.IsPersistent, ticket.UserData, ticket.CookiePath);
                        ticket = ticket_new;
                        string encTicket = FormsAuthentication.Encrypt(ticket_new);
                        authcookie.Value = encTicket;
                        HttpContext.Current.Response.SetCookie(authcookie);
                    }
                }
            }
            return li;
        }
        #endregion

        // If ticket is nothing, that mean the session is either timeout or not login
        // 1.3.3.247 (2015-10-30)
        #region  "Get_AuthTicket"
        public LoginInfo Get_AuthTicket(int UserId, int SessionId)
        {
            FormsAuthenticationTicket ticket = null;
            LoginInfo li = null;

            // string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name) | string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name) ???
            if (string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name)) {
                LogFile_SessionTimeout(UserId, SessionId);                // Record LogFile Timeout
            } else {
                FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                if (id != null) {
                    ticket = id.Ticket;
                    Debug.WriteLine("*Expired : " + ticket.Expired);
                    Debug.WriteLine("*Current Date: " + System.DateTime.Now.ToString());
                    Debug.WriteLine("*Expiration Date: " + ticket.Expiration);
                    li = new LoginInfo();
                    li.CurrentDate = System.DateTime.Now;
                    li.ExpirationDate = ticket.Expiration;
                    li.Expired = ticket.Expired;
                }
            }
            return li;
        }
        #endregion

        // 1.3.3.247 (2015-10-30)
        // Renewal Auth Ticket based on timeout setting in Web.Config
        #region "ReNew_AuthTicket"
        public LoginInfo ReNew_AuthTicket(int UserId, int SessionId)
        {
            FormsAuthenticationTicket ticket = null;
            LoginInfo li = null;

            // Timeout 
            double timeout = 30.0;            // Default 30 min
            Type formAuthType = typeof(FormsAuthentication);
            FieldInfo field = formAuthType.GetField("_Timeout", BindingFlags.Static | BindingFlags.NonPublic);
            if (field != null)
            {
                timeout = Convert.ToDouble(field.GetValue(null));
            }

            // string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name) || string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name)???
            if (string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
            {
                LogFile_SessionTimeout(UserId, SessionId);                // Record LogFile Timeout
            }
            else
            {
                FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                string str = FormsAuthentication.FormsCookieName;
                HttpCookie authcookie = HttpContext.Current.Request.Cookies[str];
                if (authcookie != null)
                {
                    ticket = FormsAuthentication.Decrypt(authcookie.Value);
                    Debug.WriteLine("*Expired : " + ticket.Expired);
                    Debug.WriteLine("*Current Date: " + System.DateTime.Now.ToString());
                    Debug.WriteLine("*Expiration Date: " + ticket.Expiration);
                    if (!ticket.Expired)
                    {
                        var ticket_new = new FormsAuthenticationTicket(ticket.Version, ticket.Name, System.DateTime.Now, System.DateTime.Now.AddMinutes(timeout), ticket.IsPersistent, ticket.UserData, ticket.CookiePath);
                        ticket = ticket_new;
                        string encTicket = FormsAuthentication.Encrypt(ticket_new);
                        authcookie.Value = encTicket;
                        HttpContext.Current.Response.SetCookie(authcookie);
                        Debug.WriteLine("-- New Expiration Date: " + ticket.Expiration);

                        li = new LoginInfo();
                        li.CurrentDate = System.DateTime.Now;
                        li.ExpirationDate = ticket.Expiration;
                        li.Expired = ticket.Expired;
                    }
                    else
                    {
                        ticket = null;                                                     // No ticket return then RAPID treat as timeout 
                        li = null;
                        LogFile_SessionTimeout(UserId, SessionId);                        // Record LogFile Timeout
                    }
                }
            }

            return li;
        }
        #endregion

        // 1.3.3.247 (2015-10-30)
        // Renewal Auth Ticket with specified timeout (in minutes).
        #region "ReNewExtra_AuthTicket"
        public LoginInfo ReNewExtra_AuthTicket(int timeout, int UserId, int SessionId)
        {
            FormsAuthenticationTicket ticket = null;
            LoginInfo li = null;


            if (string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name) | string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
            {
                LogFile_SessionTimeout(UserId, SessionId);
                // Record LogFile Timeout
            }
            else
            {
                FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                string str = FormsAuthentication.FormsCookieName;
                HttpCookie authcookie = HttpContext.Current.Request.Cookies[str];

                if (authcookie != null)
                {
                    ticket = FormsAuthentication.Decrypt(authcookie.Value);
                    Debug.WriteLine("*Expired : " + ticket.Expired);
                    Debug.WriteLine("*Current Date: " + System.DateTime.Now.ToString());
                    Debug.WriteLine("*Expiration Date: " + ticket.Expiration);
                    if (ticket.Expired == false)
                    {
                        var ticket_new = new FormsAuthenticationTicket(ticket.Version, ticket.Name, System.DateTime.Now, System.DateTime.Now.AddMinutes(timeout), ticket.IsPersistent, ticket.UserData, ticket.CookiePath);
                        ticket = ticket_new;
                        string encTicket = FormsAuthentication.Encrypt(ticket_new);
                        authcookie.Value = encTicket;
                        HttpContext.Current.Response.SetCookie(authcookie);
                        Debug.WriteLine("-- New Expiration Date: " + ticket.Expiration);

                        li = new LoginInfo();
                        li.CurrentDate = System.DateTime.Now;
                        li.ExpirationDate = ticket.Expiration;
                        li.Expired = ticket.Expired;
                    }
                    else
                    {
                        ticket = null;
                        // No ticket return then RAPID treat as timeout 
                        li = null;

                        LogFile_SessionTimeout(UserId, SessionId);
                        // Record LogFile Timeout
                    }
                }
            }

            return li;
        }
        #endregion


        // 1.5.0.0 (2018-2-12)   Revise
        #region "GetSystemUserInfo"
        public static IEnumerable<aspnet_Membership_GetUserByNameResult> GetSystemUserInfo(string UserName)
        {
            var db = new RL2_Entities();
            string AppName = db.Scr_SystemSetting.Where(c => c.Argument == "ASPNet_AppName").Select(c => c.ControlValue).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(AppName)) {
                return null;
            }
            var sv = new StoredProdDataContext();
            return sv.aspnet_Membership_GetUserByName(AppName, UserName, null, false).AsEnumerable();
        }
        #endregion

        // 1.2.4.132 (2013-2-28)
        #region "Insert UserLog"
        public static void InsertUserLog(string ActType_key, string SubType_key, string UserName, int UpdatedById, string Field = null, string OldValue = null, string NewValue = null, string RoleName = null)
        {
            // Insert UserLog
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                var act_type = db.r2_LookupList_Get_ByKey(ActType_key).AsEnumerable().FirstOrDefault().LookupId;
                var sub_type = db.r2_LookupList_Get_ByKey(SubType_key).AsEnumerable().FirstOrDefault().LookupId;
                db.r2_UserLog_Insert(act_type, sub_type, Field, OldValue, NewValue, RoleName, UserName, UpdatedById);
            } catch (Exception ex) {
            }
        }
        #endregion

        // 2.1.4.0 (2021-6-7)
        #region "LogFile"
        public IEnumerable<r2_LogFile_CommenceSessionResult> LogFile_CommenceSession(int user_id, string user_name)
        {

            var info = GetRapidVersion();
            string strProcDesc = string.Format(Resource.str_CommenceSession_ProcDesc_V2, 
                                                user_name, 
                                                info.ip_address, 
                                                info.browser_name, 
                                                info.browser_ver, 
                                                info.os_name, 
                                                info.rapid_ver, 
                                                info.device_name);

            var db = new StoredProdDataContext();
            return db.r2_LogFile_CommenceSession(Resource.str_CommenceSession, user_id, strProcDesc);
        }


        public void LogFile_EndSession(int? UserId, int? SessionId)
        {
            // 1.6.0.X (2017-4-10)
            LogFile_Insert(SessionId, UserId, Resource.str_EndSession, Resource.str_LogOut_ProcDesc);
        }

        public void LogFile_SessionTimeout(int? UserId, int? SessionId)
        {
            LogFile_Insert(SessionId, UserId, Resource.str_EndSession, Resource.str_TimeOut_ProcDesc);
        }


        // 2.1.4.0 (2021-6-7)
        public int LogFile_Insert(int? SessionId, int? UserId, string LogType, string ProcDesc)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_LogFile_Insert(LogType, UserId, ProcDesc, SessionId);
        }

        static public string GetClientIPAddress()
        {
            System.Web.HttpContext context = System.Web.HttpContext.Current;
            string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress)) {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0) {
                    return addresses[0];
                }
            }

            return context.Request.ServerVariables["REMOTE_ADDR"];
        }
        #endregion


        // -----------------------------------------------------------------------------------------------------
        // REMOVE THIS CODE (AVOID FROM VERACODE SCAN)
        // 1.2.4.132 (2013-2-26)
        // 1.3.3.247 (2016-3-3)    CmdShellProxyAccount_Name and CmdShellProxyAccount_Pwd  by GetRaPIDCredential
        // 1.9.6.0   (2018-7-10)   Static function 
        // 2.1.3.0   (2021-3-30)   Add Email Address
        // 2.1.4.0   (2021-7-27)   Change to use  PrincipalContext
        // 2.2.2.0   (2022-1-21)   FIX: Improper Neutralization of Special Elements used in an LDAP Query ('LDAP Injection') (CWE ID 90)
        #region "QueryActiveDirectory"
        //public static IEnumerable<ADUserInfo> QueryActiveDirectory()
        //{

        //    var ret = new List<ADUserInfo>();
        //    Stopwatch timer = Stopwatch.StartNew();
        //    int count = 0;
        //    try {
        //        // LDAP://corp.remarkgroup.local/DC=corp,DC=remarkgroup,DC=local
        //        var db = new StoredProdDataContext();
        //        string username = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Name");
        //        string password = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Pwd");
        //        if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password)) {
        //            db.r2_GetRaPIDCredential("Windows", ref username, ref password);
        //        }
        //        string path = System.Configuration.ConfigurationManager.ConnectionStrings["ADConnectionString"].ConnectionString;
        //        string name = "";
        //        string container = "";
        //        string[] str = path.Split('/');
        //        if (str.Length >= 4) {
        //            name = str[2];
        //            container = str[3];
        //        }

        //        using (PrincipalContext context = new PrincipalContext(ContextType.Domain, name, container, username, password)) {
        //            UserPrincipal userPrincipal = new UserPrincipal(context);
        //            userPrincipal.Enabled = true;
        //           // userPrincipal.SamAccountName = "a*";
        //            PrincipalSearcher principalSearch = new PrincipalSearcher(userPrincipal);
        //           // ((DirectorySearcher)principalSearch.GetUnderlyingSearcher()).SizeLimit = 25;

        //            //  principalSearch.QueryFilter = "(&(objectCategory = person)(!userAccountControl:1.2.840.113556.1.4.803:= 2))"; 
        //            foreach (UserPrincipal result in principalSearch.FindAll()) {

        //                var ad = new ADUserInfo {
        //                    user_name = result.SamAccountName,
        //                    email_address = result.EmailAddress,
        //                    full_name = result.Name
        //                };

        //                ret.Add(ad);
        //                //if (result != null && result.EmailAddress != null && result.EmailAddress.Equals(user.Email, StringComparison.OrdinalIgnoreCase)) {
        //                //    user.FirstName = result.GivenName;
        //                //    user.LastName = result.Surname;
        //                //}

        //                count++;
        //            }
        //        }

        //    }
        //    catch (Exception ex) {
        //        Debug.WriteLine(ex.Message);
        //    }

        //    timer.Stop();
        //    Debug.WriteLine("***QueryActiveDirectory(): {0} count, {1} ms at {2}", count, timer.ElapsedMilliseconds, DateTime.Now.ToString());
        //    return ret;

        //}


        //public static IEnumerable<ADUserInfo> QueryActiveDirectory()
        //{
        //    Stopwatch timer = Stopwatch.StartNew();
        //    var ret = new List<ADUserInfo>();
        //    DirectoryEntry de = new DirectoryEntry();
        //    if (de != null) {
        //        StoredProdDataContext db = new StoredProdDataContext();
        //        db.CommandTimeout = int.MaxValue;

        //        de.Path = System.Configuration.ConfigurationManager.ConnectionStrings["ADConnectionString"].ConnectionString;

        //        // 1.3.3.247 (2016-3-3)  CmdShellProxyAccount_Name and CmdShellProxyAccount_Pwd  by GetRaPIDCredential 
        //        //                       if no information at SystemConfiguration Table
        //        string strUser = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Name");
        //        string strPwd = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Pwd");
        //        if (string.IsNullOrEmpty(strUser) && string.IsNullOrEmpty(strPwd)) {
        //            db.r2_GetRaPIDCredential("Windows", ref strUser, ref strPwd);
        //        }
        //        de.Username = strUser;
        //        de.Password = strPwd;

        //        DirectorySearcher ds = new DirectorySearcher(de);
        //        ds.SearchScope = SearchScope.Subtree;
        //        ds.Filter = "(&(objectCategory=person)(!userAccountControl:1.2.840.113556.1.4.803:=2))";                // Only Person and filter out disabled account
        //        ds.PropertiesToLoad.Add("samaccountname");      // Account
        //        ds.PropertiesToLoad.Add("name");                // full name
        //        ds.PropertiesToLoad.Add("mail");
        //        //ds.PropertiesToLoad.Add("mobile");
        //        ds.PageSize = 5000;

        //        foreach (SearchResult sr in ds.FindAll()) {
        //            try {
        //                var ad = new ADUserInfo();
        //                if (sr.Properties["samaccountname"] != null) {
        //                    ad.user_name = sr.Properties["samaccountname"][0].ToString();
        //                    // Debug.WriteLine("sAMAccountName: " & sr.Properties("sAMAccountName")(0).ToString())
        //                }

        //                if (sr.Properties["name"] != null) {
        //                    ad.full_name = sr.Properties["name"][0].ToString();
        //                    ////  Debug.WriteLine("Name: " + sr.Properties["Name"][0].ToString());

        //                    //// 2.1.3.0 (2021-3-30)
        //                    //if (!string.IsNullOrWhiteSpace(ad.full_name))
        //                    //    ad.email_address = SearchEmailAddress(de, ad.full_name);


        //                }

        //                //if(sr.Properties["mail"][0] != null) {

        //                //    ad.email_address = sr.Properties["mail"][0].ToString();
        //                //}


        //                ret.Add(ad);

        //            }
        //            catch (Exception ex) {

        //            }
        //        }
        //    }
        //    timer.Stop();
        //    Console.WriteLine("***AD Search: {0} ms", timer.ElapsedMilliseconds);
        //    return ret;
        //}

        // 2.1.3.0 (2021-3-30)
        // 2.2.2.0 (2022-1-21)  FIX: Improper Neutralization of Special Elements used in an LDAP Query ('LDAP Injection') (CWE ID 90) 
        //public static string SearchEmailAddress(DirectoryEntry de, string name)
        //{
        //    string email_address = null;
        //    try {
        //        if (de != null) {
        //            var ds = new DirectorySearcher(de);
        //            ds.Filter = "(cn=" + name + ")";
        //            SearchResult result = ds.FindOne();
        //            if (result != null) {
        //                if (result.Properties["mail"] != null) {
        //                    email_address = result.Properties["mail"][0].ToString();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex) {


        //    }

        //    return email_address;
        //}

        #endregion

        //
        //
        //  Find Current MemberShipProvider 
        // 
        //  For Rapid 1.0,
        //
        //  This information is written into Session["AltProvider"] when Webpage is loaded.
        //
        //  For Rapid 2.0, it will provider this at Session["AltProvider"]. 
        //  
        //  Hence, input at optional parameter bAltProvider
        //
        #region "GetCurrentMembershipProvider"
        public static MembershipProvider GetCurrentMembershipProvider(bool? bAltProvider = null)
        {

            // No input, Rapid 1.0 mode
            // Read Session Information to detemine whenever Alternative Member Provider used.
            if (!bAltProvider.HasValue) {
                try {
                    bAltProvider = System.Convert.ToBoolean( HttpContext.Current.Session["AltProvider"]);
                    Debug.WriteLine("GetCurrentMembershipProvider() - AltMemberProvider: " + bAltProvider.Value);
                }
                catch (Exception ex) {
                    Debug.WriteLine("UserLogin - AltMemberProvider: " + ex.Message);
                    bAltProvider = false;
                }
            }



            MembershipProvider mbr = null;
            if (!bAltProvider.Value) {
                // Use Default Membership Provider
                mbr = Membership.Provider;
            } else {
                // Alternative Membership Provider (Pickup the first one if there are many ones.
                foreach (MembershipProvider r in Membership.Providers) {
                    if (r.Name != "AspNetSqlMembershipProvider" && r.Name != Membership.Provider.Name.ToString()) {
                        mbr = r;
                        break; // TODO: might not be correct. Was : Exit For
                    }
                }
            }
            return mbr;
        }
        #endregion

        // For SQLProvider Only, if Hash Algorithm is changed, then change new PasswordSalt and encrypted password
        #region "SQLProvider_PasswordSalt_Change"
        public static bool SQLProvider_PasswordSalt_Change(string username, string password, MembershipUser mu)
        {
            StoredProdDataContext db = new StoredProdDataContext();

            // Check whenever the user has to changed Salt and Hash Algothirm.
            bool bChanged = false;
            PasswordUtil pu = new PasswordUtil();
            string phat = pu.GetHashAlgorithm(false);   // check "PreviousHashAlgorithmType" AppSettings

            if (!string.IsNullOrEmpty(phat)) {
                // Previous Hash Algorithm setup and then check user whenever change Hash Algorithm
                try {
                    // Check user exists and current Hash Algorithm is different than previous ones.
                    string hat = pu.GetHashAlgorithm(true);
                    if (hat != phat && mu != null) {
                        List<r2_User_HashAlgorithm_GetFlagResult> uha = db.r2_User_HashAlgorithm_GetFlag(username).ToList();
                        bChanged = uha.FirstOrDefault().Changed.Value;
                    }
                } catch (Exception ex) {
                    Debug.WriteLine("UserLogin - ChangeHashAlgorithm: " + ex.Message);
                    bChanged = false;
                }
            }

            if (bChanged) {
                // Validate password with previous Hash Algorithm
                List<r2_User_GetSaltResult> us = db.r2_User_GetSalt(username).ToList();
                string salt = us.FirstOrDefault().PasswordSalt;
                if (!string.IsNullOrEmpty(salt)) {
                    string hashpassword = pu.EncodePassword(password, salt, false);
                    List<r2_User_ValidatePasswordHistoryResult> ph = db.r2_User_ValidatePasswordHistory(username, hashpassword, false).ToList();
                    bool bSucceed = ph.FirstOrDefault().PasswordRepeated.Value;
                    if (bSucceed) {
                        // Migrate to new Hash Algorithm
                        // 1. Change the user with new salt
                        // 2. Update this password with new hash algorithm
                        // 3. Reset ChangeHashAlgorithm Flag
                        string newSalt = pu.GenerateSalt();
                        byte[] b_newSalt = Convert.FromBase64String(newSalt);
                        string newHashPassword = pu.EncodePassword(password, newSalt, true);
                        byte[] b_newHashPasssword = Convert.FromBase64String(newHashPassword);
                        byte[] b_All = new byte[b_newSalt.Length + b_newHashPasssword.Length];
                        System.Buffer.BlockCopy(b_newSalt, 0, b_All, 0, b_newSalt.Length);
                        System.Buffer.BlockCopy(b_newHashPasssword, 0, b_All, b_newSalt.Length, b_newHashPasssword.Length);
                        string All = Convert.ToBase64String(b_All);

                        db.r2_User_SetSalt(username, All);
                        db.r2_User_HashAlgorithm_SetFlag(username, false);
                    }
                }
            }

            return bChanged;
        }
        #endregion

        // 1.3.3.247    (2015-11-26)    If reset as Default Password len_password = 0, len_password_old = 0
        // 1.9.6.0      (2018-7-11)     Add  AltProvider
        // 2.2.2.0      (2022-1-21)     Use of Hard-coded Password (CWE ID 259)
        #region "ResetPassword"
        static public string ResetPassword(string username, string password, string password_old, int len_password, int len_password_old, int UpdatedById, bool alt_provider = false)
        {
            string Result = string.Empty;
            StoredProdDataContext db = new StoredProdDataContext();

            // 1.3.3.247 (2015-11-26) If reset as Default Password len_password = 0, len_password_old = 0
            bool bResetDefaultPassword = false;
            Nullable<DateTime> LastPasswordChangedDate = null;      // 1.3.3.247 (2016-1-7)
            if ((len_password == 0) && (len_password_old == 0)) {
                // 1.3.3.247 (2016-1-7)  Get LastPasswordChangedDate
                try {
                    db.r2_User_GetLastPasswordChangedDate(username, ref LastPasswordChangedDate);
                } catch (Exception ex) {
                    Debug.Write("LastPasswordChangedDate : " + ex.Message);
                }

                // RaPID Default Password at r2_tblServiceAccount Table
                string sa_user = string.Empty;
                string sa_pwd = string.Empty;
                try {
                    db.r2_GetRaPIDCredential("Rapid_Default", ref sa_user, ref sa_pwd);
                } catch (Exception ex) {
                    Debug.Write("ResetPassword : " + ex.Message);
                }
                if (string.IsNullOrEmpty(sa_pwd)) {
                    sa_pwd = ConfigurationManager.AppSettings["sa_pwd"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                }

                password = sa_pwd;          // Default RaPID password
                bResetDefaultPassword = true;
            } 

            // 1.2.4.132 (2013-2-27)
            // Unlock Account if neccessary
            // UnlockAccount using key now 1.3.2.223 (2013-8-29)
            if (!UnlockAccount(username, UpdatedById, alt_provider)) {               // 1.9.6.0    (2018-7-11)   Add  AltProvider
                MembershipProvider mbr = GetCurrentMembershipProvider(alt_provider); // 1.9.6.0    (2018-7-11)   Add  AltProvider

                // 1.4.1.331 (2017-4-4)     Verify Old Password for Reset
                if (mbr != null && (len_password_old > 0)) {
                    if (!mbr.ValidateUser(username, password_old)) {
                        Result = Resource.msg_msg_OldPassword_NotCorrect;
                        return Result;
                    }
                }

                if (db.r2_User_SetBlockAccess(username, true) == 0) {
                    if (mbr != null) {
                        // ------------------------------------------------------------------------------------------
                        // 1.3.3.247 (2015-11-25)  Validate new password with PasswordStrengthRegularExpression
                        string reg_expr = mbr.PasswordStrengthRegularExpression;
                        if (!string.IsNullOrEmpty(reg_expr)) {
                            Regex r = new Regex(reg_expr);
                            if (!r.IsMatch(password)) {
                                try {
                                    if (bResetDefaultPassword) {
                                        // Default Password Error Msg
                                        Result = Resource.msg_msg_Defaut_DefaultPasswordComplexity_ErrMsg;
                                    } else {
                                        // Customize Password Complexity Error Message in "web.config"
                                        string ErrMsg = ConfigurationManager.AppSettings["CustomizePasswordComplexityErrMsg"];
                                        if (!string.IsNullOrEmpty(ErrMsg)) {
                                            Result = ErrMsg;
                                        } else {
                                            Result = Resource.msg_msg_Default_PasswordComplexity_ErrMsg;
                                        }
                                    }
                                } catch (Exception ex) {
                                    Result = Resource.msg_msg_Default_PasswordComplexity_ErrMsg;
                                }
                                return Result;
                            }
                        }

                        // ------------------------------------------------------------------------------------------
                        // 1.3.3.247 (2015-12-11)  Support Password History
                        // Get SecurityPasswordHistory Value if HistNo = 0, skip
                        int HistNo = 0;
                        string sph = db.r2_GetSystemConfiguration("SecurityPasswordHistory");
                        if (!string.IsNullOrEmpty(sph)) {
                            try {
                                HistNo = Convert.ToInt32(sph);
                            } catch (Exception ex) {

                            }
                        }
                        if (HistNo > 0) {
                            // Save Last Password Changed before checking Password History 
                            // It would not save default password.
                            db.r2_User_SaveLastPasswordChanged(username);

                            // For Change Password, this will check Password History
                            if (!bResetDefaultPassword) {
                                List<r2_User_GetSaltResult> ps = db.r2_User_GetSalt(username).ToList();
                                if (ps != null) {
                                    if (ps.Count() > 0) {
                                        // Encode plain password with passwordsalt 
                                        string passwordsalt = ps.FirstOrDefault().PasswordSalt;
                                        if (!string.IsNullOrEmpty(passwordsalt)) {
                                            // Use PasswordUtil class now.
                                            PasswordUtil pu = new PasswordUtil();
                                            string hashpassword = pu.EncodePassword(password, passwordsalt);

                                            // Verify hashed password with Password History
                                            List<r2_User_ValidatePasswordHistoryResult> ph = db.r2_User_ValidatePasswordHistory(username, hashpassword, true).ToList();
                                            if (ph != null) {
                                                if (ph.Count() > 0) {
                                                    // If detect repeat password , prompt error message
                                                    if (ph.FirstOrDefault().PasswordRepeated.Value) {
                                                        Result = string.Format(Resource.msg_msg_NewPassword_Repeated, HistNo);
                                                        return Result;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }

                        // ------------------------------------------------------------------------------------------
                        // Change Password Here
                        MembershipUser mu = mbr.GetUser(username, false);
                        string rp = mu.ResetPassword();
                        try {
                            mu.ChangePassword(rp, password);
                        } catch (Exception ex) {
                            Result = ex.Message.ToString();

                            // Resume old password if there is an issue
                            if (string.IsNullOrEmpty(password_old) == false) {
                                mu.ChangePassword(rp, password_old);
                            }
                            return Result;
                        }

                        // After changing pasword, uncheck 1st login flag 
                        if (!bResetDefaultPassword) {
                            db.r2_User_Uncheck_FirstLogin(username);
                        }

                        // Uncheck Password Change Reminder
                        db.r2_User_Uncheck_PasswordChangeReminder(username);

                        // 1.3.3.247 (2015-12-11)  Password History Support
                        // Markup whenever this is reset default password
                        db.r2_User_PasswordReset_SetFlag(username, bResetDefaultPassword);

                        // 1.3.3.247 (2016-1-7) Password History Support
                        // For Password Reset case
                        if (bResetDefaultPassword) {
                            db.r2_User_ResetPasswordExpiryDate(username, LastPasswordChangedDate);
                        }

                        // Insert UserLog 1.2.4.132 (2013-2-28)
                        // If Password_Old is empty => reset default password
                        if (bResetDefaultPassword) {
                            InsertUserLog("IDX_USERACTIVITYTYPE_UPDATEUSER", "IDX_USERSUBTYPE_RESETDEFAULTPASSWORD", username, UpdatedById);
                        }
                    }
                }
            }
            return Result;
        }
        #endregion

        // 1.9.6.0    (2018-7-11)   Add  AltProvider
        #region "UnlockAccount"
        static public bool UnlockAccount(string username, int UpdatedById, bool alt_provider = false)
        {
            bool Result = false;
            StoredProdDataContext db = new StoredProdDataContext();
            if (db.r2_User_SetBlockAccess(username, true) == 0) {
                MembershipProvider mbr = GetCurrentMembershipProvider(alt_provider);
                if (mbr != null) {
                    MembershipUser mu = mbr.GetUser(username, false);
                    if (mu != null) {
                        if (mu.IsLockedOut) {
                            Result =  mu.UnlockUser();
                            if (Result) {
                                // Extend Password Expiry Date if Locked Out and over Password Reminder
                                db.r2_User_ExtendPasswordExpiryDate(username);

                                // Insert UserLog
                                InsertUserLog("IDX_USERACTIVITYTYPE_UPDATEUSER", "IDX_USERSUBTYPE_UNLOCKACCOUNT", username, UpdatedById);
                            }
                        }
                    }
                }
            } else {
                Result = true;
            }
            return Result;
        }
        #endregion

        // 1.9.6.0    (2018-7-11)   Add  AltProvider
        #region "ValidateAccount"
        public static bool ValidateAccount(string username, string password, bool alt_provider = false)
        {
            MembershipProvider mbr = GetCurrentMembershipProvider(alt_provider);
            bool ret = false;
            if (mbr != null) {
                ret = mbr.ValidateUser(username, password);
            }
            return ret;

        }
        #endregion

        // For Rapid 2.0, add optional input parameter bAltProvider
        //   2.1.4.0 (2021-6-7)      Check Concurrent Users
        //   2.2.0.0 (2021-10-21)    Bug fix: check Concurrent Users
        #region "UserLogin"
        public static LoginResultModel UserLogin(HttpRequestBase request, string username, string password, bool? bAltProvider = null) 
        {

            var result = new LoginResultModel {
                isOK = true
            };

            try {

                //   2.1.4.0 (2021-6-7)   Check Concurrent Users
                //   Check Same ConcurrentUser Exists
                
                if (MvcApplication.checkSameUserLogin) {
                    var users = MvcApplication.concurrentUsers.GetActiveUsers();
                    if (users != null) {

                        if (users.Any(c => c.UserName == username.ToLower().Trim() && !c.IsLogOut)) {

                            // Write File Log
                            var lv = new LOV_Entities();
                            var u = lv.LOV_User.Where(c => c.LoginID == username.ToLower().Trim()).FirstOrDefault();
                            if (u != null) {
                                var info = GetRapidVersion();
                                string desc = string.Format(Resource.str_CommenceSession_ProcDesc_V2,
                                                                    u.FullName,
                                                                    info.ip_address,
                                                                    info.browser_name,
                                                                    info.browser_ver,
                                                                    info.os_name,
                                                                    info.rapid_ver,
                                                                    info.device_name);
                                LogFile.WriteSearchQuery(null, u.ID, Resource.str_AttemptDuplicateLogin, desc);
                            }
                            


                            // Return Result
                            result.isOK = false;
                            result.msg = new ResponseMsg {
                                title = Resource.msg_title_Rapid_Error,
                                icon = "error",
                                content = Resource.str_AccountAlreadyLoggedIn,
                                button1 = Resource.btn_OK
                            };
                        } else {
                            //// Add user into concurrentUsers
                            //var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                            //string aspnet_sessionid = request.Cookies[sessionSection.CookieName].Value;         // Copy Request.Cookies
                            //MvcApplication.concurrentUsers.AddOrUpdate(aspnet_sessionid, username.ToLower().Trim());
                        }
                    }
                }

                if (result.isOK) {
                    // Find out MembershipProvider
                    MembershipProvider mbr = GetCurrentMembershipProvider(bAltProvider);

                    // 1.3.3.247 (2015-12-17) Password History Enhancement
                    // 1.4.1.330 (2017-3-29)  
                    bool bChange = false;
                    if (mbr.Name == "SqlProvider") {
                        MembershipUser mu = mbr.GetUser(username, false);
                        bChange = SQLProvider_PasswordSalt_Change(username, password, mu);
                    }

                    // If change password salt , skip ValidateUser
                    result.isOK = (!bChange) ? mbr.ValidateUser(username, password) : true;


                }

                // Login Succeed , Set Auth Cookie
                if (result.isOK) {
                    FormsAuthentication.SetAuthCookie(username, false);

                    // 2.2.0.0 (2021-10-21)   Bug fix
                    if (MvcApplication.checkSameUserLogin) {
                        // Add user into concurrentUsers
                        var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                        string aspnet_sessionid = request.Cookies[sessionSection.CookieName].Value;         // Copy Request.Cookies
                        MvcApplication.concurrentUsers.AddOrUpdate(aspnet_sessionid, username.ToLower().Trim());
                    }
                }




            } catch (Exception ex) {
                Debug.WriteLine("UserLogin : " + ex.Message);                // 1.3.3.246 (2015-7-31)
                StoredProdDataContext db = new StoredProdDataContext();
                db.r2_LogFile_Insert(Resource.str_UserLogin, null, ex.Message, null);
            }

            return result;

        }
        #endregion

        // 2.1.4.0 (2021-7-16) Pen Test : IMPROPER SERVER-SIDE SESSION INVALIDATION
        #region "UserLogout"
        public static bool UserLogout()
        {
            FormsAuthentication.SignOut();

            HttpContext.Current.Session.RemoveAll();
            HttpContext.Current.Session.Abandon();
            
            
            HttpContext.Current.Response.Cookies.Clear();

            // Clear ASP.NET_SEssionId Cookie
            var sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            var cookie1 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            HttpContext.Current.Response.Cookies.Add(cookie1);

            // Clear Form Authentication Cookie
            var cookie2 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            HttpContext.Current.Response.Cookies.Add(cookie2);

            return true;
        }
        #endregion

        // 1.4.1.332 (2017-4-19)
        #region "SetExcludePasswordMinAge"
        static public string SetExcludePasswordMinAge(int user_id, bool exclude_passwordminage)
        {
            string ret = string.Empty;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                db.r2_User_SetExcludePasswordMinAge(user_id, exclude_passwordminage);
            }
            catch (Exception ex) {
                ret = ex.Message;
            }

            return ret;
        }
        #endregion

       
        // 1.9.3.0 (2018-5-29)   Do Check Enforce Password Change ONLY
        #region "CheckEnforcePasswordChange"
        static public bool CheckEnforcePasswordChange(AuthenticationMode auth_mode, bool bPasswordNeverExpire)
        {
            // This is function to check Enforce password change under SecurityPasswordExpiryOption = '1' in SQL Authenication only.
            // Exclude if set Password Never Expire
            var db = new RL2_Entities();
            return (db.Scr_SystemSetting.Any(c => c.Argument == "SecurityPasswordExpiryOption" && c.ControlValue == "1") &&
                auth_mode == AuthenticationMode.Forms_SQLMember &&
                !bPasswordNeverExpire);

        }
        #endregion


        // 1.9.3.0 (2018-5-29)  Check only at SQL Authenication mode.
        #region "CheckPasswordExpired"
        static public bool CheckPasswordExpired(AuthenticationMode auth_mode, DateTime? LastPasswordChangedDate, bool bPasswordNeverExpire)
        {
            bool ret = false;

            if (auth_mode == AuthenticationMode.Forms_SQLMember && LastPasswordChangedDate.HasValue && !bPasswordNeverExpire) {
                var db = new RL2_Entities();
                DateTime expirydate = LastPasswordChangedDate.Value;
                int exp_day = 0;
                try {
                    exp_day = System.Convert.ToInt32(db.Scr_SystemSetting.Where(c => c.Argument == "SecurityPasswordExpiryDay").FirstOrDefault().ControlValue);
                }
                catch {

                }

                // If Password is expired (SecurityPasswordExpiryDay is on)
                if (exp_day > 0) {
                    expirydate = expirydate.AddDays(exp_day);
                    int day_left = (expirydate.Date - System.DateTime.Today).Days;    // 1.3.3.247 (2016-1-4) ignore Time. compare by Date only
                    if (day_left < 0) {
                        ret = true;
                    }
                }
            }

            return ret;

        }
        #endregion

        // 1.5.0.0 (2018-2-12)
        #region "PasswordExpireReminder"
        static public string PasswordExpireReminder(DateTime LastPasswordChangedDate)
        {
            string str = string.Empty;
            var db = new RL2_Entities();
            DateTime expirydate = LastPasswordChangedDate;
            int exp_day = 0;
            try {
                exp_day = System.Convert.ToInt32(db.Scr_SystemSetting.Where(c => c.Argument == "SecurityPasswordExpiryDay").FirstOrDefault().ControlValue);
            }
            catch {

            }

            if (exp_day > 0) {
                expirydate = expirydate.AddDays(exp_day);
                int day_left = (expirydate.Date - System.DateTime.Today).Days;    // 1.3.3.247 (2016-1-4) ignore Time. compare by Date only
                if (day_left >= 0) {
                    str = string.Format(Resource.str_PasswordExpiryDateReminder, expirydate, day_left);
                }
                else {
                    str = string.Format(Resource.str_PasswordExpiryDate_Expired, expirydate);       // 1.3.3.247 (2015-1-4)
                }
            }

            return str;

        }

        #endregion

        // 1.5.0.0 (2018-2-12)
        #region "PasswordMinimumAgeReminder"
        static public string PasswordMinimumAgeReminder(DateTime LastPasswordChangedDate)
        {
            string str = string.Empty;
            var db = new RL2_Entities();
            int min_day = 0;
            try {
                min_day = Convert.ToInt32(db.Scr_SystemSetting.Where(c => c.Argument == "SecurityPasswordMinimumDay").FirstOrDefault().ControlValue);
            }
            catch (Exception ex) {

            }
            if (min_day > 0) {
                DateTime next_pwdchg_date = LastPasswordChangedDate.AddDays(min_day);
                int day_left = (next_pwdchg_date.Date - System.DateTime.Today).Days;
                if (day_left > 0) {
                    str = string.Format(Resource.str_PasswordMinimumAgeReminder, next_pwdchg_date, day_left);
                }
            }
            return str;
        }
        #endregion

        #region "FillLoginInformation"
        static public void FillLoginInformation(LOV_User user, RapidSession rs)
        {
            if (user != null) {
                rs._UserId = user.ID;
                rs._LoginName = user.LoginID;       // 1.5.0.0
                rs._UserName = user.FullName;
                rs._Administrator = user.Administrator.Value;
                rs._DefaultForms = user.DefaultForms;
                rs._LastPasswordChangedDate = user.LastPasswordChangedDate;
                rs._FirstLogon = user.FirstLogon.Value;
             
                rs._PasswordChangeReminder = user.PasswordChangeReminder.Value;
                rs._PasswordNeverExpire = user.PasswordNeverExpire.Value;
                rs._BlockAccess = user.BlockAccess.Value;
                rs._PasswordReset = user.PasswordReset.Value;
                rs._ExcludePasswordMinAge = user.ExcludePasswordMinAge.Value;         // 1.4.1.332 (2017-4-18)
                rs._Function = user.Function;
                rs._Department = user.Department;

                rs._PasswordExpired = CheckPasswordExpired(rs._AuthMode, rs._LastPasswordChangedDate, rs._PasswordNeverExpire);              // 1.9.3.0 (2018-5-29)
                rs._EnforcePasswordChange = CheckEnforcePasswordChange(rs._AuthMode, rs._PasswordNeverExpire);                              // 1.9.3.0 (2018-5-29)
            }

        }
        #endregion

        #region "GetAltProviderMembership"
        static public bool GetAltProviderMembership()
        {
            // 1.5.0.0  (2017-7-21)  ReturnUrl may stored at UrlReferrer
            bool ret = false;
            string strReturnURL = HttpContext.Current.Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrEmpty(strReturnURL)) {
                if (strReturnURL.Contains("provider=alt")) {
                    ret = true;
                }
            }
            else {
                string strQuery = HttpUtility.UrlDecode(HttpContext.Current.Request.UrlReferrer.Query);
                if (strQuery.Contains("provider=alt")) {
                    ret = true;
                }
            }
            return ret;
        }
        #endregion

        // 1.2.1.72   (2012-4-3)    Add Alternative Membership Provider check
        // 1.2.4.132  (2013-2-28)   Insert UserLog
        // 1.3.3.247  (2015-11-26)  Remove password input password parameter
        // 1.5.0.0    (2018-3-27)   Move to Authentication Class
        // 1.9.6.0    (2018-7-11)   Add  AltProvider
        // 2.2.2.0    (2022-1-21)   Use of Hard-coded Password (CWE ID 259)
        // Login Account Create/Remove
        #region "Create Login Account"
        static public string CreateAccount(string user_name, int updated_id, bool alt_provider = false)
        {

            string str = string.Empty;
            string password = string.Empty;

            // 1.3.3.247 (2015-11-26)
            // RaPID Default Password at r2_tblServiceAccount Table
            string sa_user = string.Empty;
            string sa_pwd = string.Empty;
            try {
                StoredProdDataContext db = new StoredProdDataContext();
                db.r2_GetRaPIDCredential("Rapid_Default", ref sa_user, ref sa_pwd);
            }
            catch (Exception ex) {
                Debug.Write("ResetPassword : " + ex.Message);
            }
            if (string.IsNullOrEmpty(sa_pwd)) {
                sa_pwd = ConfigurationManager.AppSettings["sa_pwd"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
            }
            password = sa_pwd;          // Default RaPID password


            MembershipProvider mbr = GetCurrentMembershipProvider(alt_provider);        // 1.9.6.0 (2018-7-11)
            if (mbr != null) {
                // 1.3.3.247 (2015-11-25)  Validate Default Password with PasswordStrengthRegularExpression
                string reg_expr = mbr.PasswordStrengthRegularExpression;
                if (!string.IsNullOrEmpty(reg_expr)) {
                    Regex r = new Regex(reg_expr);
                    if (!r.IsMatch(password)) {
                        return Resource.msg_msg_CreateAcccount_DefaultPassword_ErrMsg;        // Not Create User with password complexity not fulfilled.
                    }
                }


                MembershipCreateStatus status = new MembershipCreateStatus();
                try {
                    mbr.CreateUser(user_name, password, null, null, null, true, null, out status);
                    str = status.ToString();

                    // Insert UserLog
                    InsertUserLog("IDX_USERACTIVITYTYPE_UPDATEUSER", "IDX_USERSUBTYPE_FIELDMODIFICATION", user_name, updated_id, Resource.str_AccountActivation, Resource.str_No, Resource.str_Yes);

                }
                catch (MembershipCreateUserException ex) {
                    str = ex.Message;
                }
            }

            return str;
        }
        #endregion

        // 1.2.1.72  (2012-4-3)   Add Alternative Membership Provider check
        // 1.2.4.132 (2013-2-28)  Add UpdateById, Insert UserLog
        // 1.3.3.247 (2016-1-8)   Password History Enhancement
        // 1.5.0.0   (2018-3-27)  Move to Authentication Class
        // 1.9.6.0   (2018-7-11)  Add  AltProvider
        #region "Remove Login Account"
        static public string RemoveAccount(string user_name, int updated_id, bool alt_provider = false)
        {
            string str = "Removed";
            MembershipProvider mbr = GetCurrentMembershipProvider(alt_provider);    // 1.9.6.0   (2018-7-11)
            try {

                // 1.3.3.247 (2016-1-8)   Password History Enhancement
                StoredProdDataContext db = new StoredProdDataContext();
                db.r2_User_ChangeHashAlgorithm(user_name, false);


                var b = mbr.DeleteUser(user_name, true);

                // Insert UserLog
                InsertUserLog("IDX_USERACTIVITYTYPE_UPDATEUSER", "IDX_USERSUBTYPE_FIELDMODIFICATION", user_name, updated_id, Resource.str_AccountActivation, Resource.str_Yes, Resource.str_No);

            }
            catch (MembershipCreateUserException ex) {
                str = ex.Message;
            }
            return str;
        }
        #endregion

        // 2.1.4.0 (2021-6-7)
        #region "GetRapidVersion"
        static public VersionInfo GetRapidVersion()
        {
            var result = new VersionInfo { };

            // -------------------------------------------------------------------------
            // IP Address
            result.ip_address = GetClientIPAddress();

            // -------------------------------------------------------------------------
            // RAPID Version
            Assembly asm = Assembly.GetExecutingAssembly();
            char[] det = { ',' };
            string[] part = asm.FullName.Split(det);
            string str_ver = part[1].ToString();
            string strOp = " Version=";
            if (string.Compare(str_ver, " Version=") != -1) {
                result.rapid_ver = str_ver.Substring(strOp.Length, str_ver.Length - strOp.Length);
            }

            // -----------------------------------------------------------------------
            // Using  ua-parser to find Client OS Version, Browser Name and Version , Device
            // Reference : http://www.uaparser.org/
            var uaParser = Parser.GetDefault();
            ClientInfo ci = uaParser.Parse(HttpContext.Current.Request.UserAgent);
            result.os_name = ci.OS.ToString();
            result.browser_name = ci.UA.Family;
            result.browser_ver = ci.UA.Major + ((!string.IsNullOrWhiteSpace(ci.UA.Minor)) ? "." + ci.UA.Minor : "");
            result.device_name = ci.Device.Family;



            if (string.IsNullOrWhiteSpace(result.browser_name)) {
                result.browser_name = HttpContext.Current.Request.Browser.Browser.ToString();
            }

            if (string.IsNullOrWhiteSpace(result.browser_ver)) {
                result.browser_ver = HttpContext.Current.Request.Browser.Version.ToString();
            }

            return result;
        }
        #endregion

        //// 2.1.3.0 (2021-3-30)
        //#region "GeneratePassword"
        //static public string GeneratePassword(int length, int numberOfNonAlphanumericCharacters)
        //{
        //    return Membership.GeneratePassword(length, numberOfNonAlphanumericCharacters);
        //}
        //#endregion
    }

    #region "LoginInfo"
    public partial class LoginInfo
    {
        public DateTime CurrentDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool? Expired { get; set; }
    }
    #endregion

    // 1.9.6.0 (2018-7-10) 
    // 2.1.2.0 (2021-3-30)  Add email_address
    #region "ADUserInfo"
    public partial class ADUserInfo
    {
        public string user_name { get; set; }
        public string full_name { get; set; }
        public string email_address { get; set; }
    }
    #endregion

    // 2.1.4.0 (2021-6-7)
    #region "VersionInfo"
    public partial class VersionInfo
    {
        public string ip_address { get; set; }
        public string rapid_ver { get; set; }
        public string browser_name { get; set; }
        public string browser_ver { get; set; }
        public string os_name { get; set; }
        public string device_name { get; set; }

    }
    #endregion
}