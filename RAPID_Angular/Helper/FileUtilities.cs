using Microsoft.Win32.SafeHandles;
using RAPID_Angular.Models;
using SimpleImpersonation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Web;
using System.Web.Configuration;


// 2.0.5.0 (2019-2-19)  Remove SimpleImpersonation and use Impersonator
namespace RAPID_Angular.Helper
{


    public partial class Impersonator : IDisposable
    {
        #region Public methods.
        // ------------------------------------------------------------------

        /// <summary>
        /// Constructor. Starts the impersonation with the given credentials.
        /// Please note that the account that instantiates the Impersonator class
        /// needs to have the 'Act as part of operating system' privilege set.
        /// </summary>
        /// <param name="userName">The name of the user to act as.</param>
        /// <param name="domainName">The domain name of the user to act as.</param>
        /// <param name="password">The password of the user to act as.</param>
        public Impersonator(
            string userName,
            string domainName,
            string password)
        {
            ImpersonateValidUser(userName, domainName, password);
        }

        // ------------------------------------------------------------------
        #endregion

        #region IDisposable member.
        // ------------------------------------------------------------------

        public void Dispose()
        {
            UndoImpersonation();
        }

        // ------------------------------------------------------------------
        #endregion

        #region P/Invoke.
        // ------------------------------------------------------------------

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern int LogonUser(
            string lpszUserName,
            string lpszDomain,
            string lpszPassword,
            int dwLogonType,
            int dwLogonProvider,
            ref IntPtr phToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int DuplicateToken(
            IntPtr hToken,
            int impersonationLevel,
            ref IntPtr hNewToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool RevertToSelf();

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern bool CloseHandle(
            IntPtr handle);

        private const int LOGON32_LOGON_INTERACTIVE = 2;
        private const int LOGON32_PROVIDER_DEFAULT = 0;

        // ------------------------------------------------------------------
        #endregion

        #region Private member.
        // ------------------------------------------------------------------

        /// <summary>
        /// Does the actual impersonation.
        /// </summary>
        /// <param name="userName">The name of the user to act as.</param>
        /// <param name="domainName">The domain name of the user to act as.</param>
        /// <param name="password">The password of the user to act as.</param>
        private void ImpersonateValidUser(
            string userName,
            string domain,
            string password)
        {
            WindowsIdentity tempWindowsIdentity = null;
            IntPtr token = IntPtr.Zero;
            IntPtr tokenDuplicate = IntPtr.Zero;

            try {
                if (RevertToSelf()) {
                    if (LogonUser(
                        userName,
                        domain,
                        password,
                        LOGON32_LOGON_INTERACTIVE,
                        LOGON32_PROVIDER_DEFAULT,
                        ref token) != 0) {
                        if (DuplicateToken(token, 2, ref tokenDuplicate) != 0) {
                            tempWindowsIdentity = new WindowsIdentity(tokenDuplicate);
                            impersonationContext = tempWindowsIdentity.Impersonate();
                        }
                        else {
                            throw new Win32Exception(Marshal.GetLastWin32Error());
                        }
                    }
                    else {
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    }
                }
                else {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            }
            finally {
                if (token != IntPtr.Zero) {
                    CloseHandle(token);
                }
                if (tokenDuplicate != IntPtr.Zero) {
                    CloseHandle(tokenDuplicate);
                }
            }
        }

        /// <summary>
        /// Reverts the impersonation.
        /// </summary>
        private void UndoImpersonation()
        {
            if (impersonationContext != null) {
                impersonationContext.Undo();
            }
        }

        private WindowsImpersonationContext impersonationContext = null;

        // ------------------------------------------------------------------
        #endregion
    }


    // 2.0.5.0 (2019-3-13)    Add WriteAllBytes
    public partial class FileUtilities
    {

        #region "IsImpersonateOrDebugMode"
        static public bool IsImpersonateOrDebugMode()
        {
            bool bImpersonate = false;
#if DEBUG
            bImpersonate = true;
#else
            IdentitySection identify = (IdentitySection)ConfigurationManager.GetSection("system.web/identity");
            if (identify != null) {
                bImpersonate = identify.Impersonate;
            }
#endif
            return bImpersonate;

            //return false;
        }
        #endregion

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        #region "Move"
        static public void Move(string source_file, string dest_file, string argument = null)
        {
            // 2.2.2.0 (2022-2-11)
#if VRCS
            const string source_path = @"C:\inetpub\wwwroot\rapid\bplac\Uploads";
            const string dest_path = @"D:\RAPID_Files\BPI-PL\DB_Proc_Files";
#else
            string source_path = HttpContext.Current.Server.MapPath("~/Uploads");
            var db = new RL2_Entities();
            string dest_path = db.Scr_SystemSetting.Where(c => c.Argument == argument).Select(c => c.ControlValue).FirstOrDefault();
#endif
            // Validate 
            if (string.IsNullOrEmpty(source_path)) {
                throw new Exception("Empty source_path");
            }
            if (string.IsNullOrEmpty(source_file)) {
                throw new Exception("Empty source_file");
            }
            if (string.IsNullOrEmpty(dest_path)) {
                throw new Exception("Empty dest_path");
            }
            if (string.IsNullOrEmpty(dest_file)) {
                throw new Exception("Empty dest_file");
            }

            var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
            if(!regex.IsMatch(source_file) && !regex.IsMatch(dest_file)) {

                string source_file_full = Path.Combine(source_path, source_file);
                string desc_file_full = Path.Combine(dest_path, dest_file);

                if (source_file_full.StartsWith(source_path) &&
                    desc_file_full.StartsWith(dest_path) &&
                    Exists(source_file_full)) {

                    // 2.2.2.0 (2022-2-18)
#if !VRCS
                    if (IsImpersonateOrDebugMode()) {
                        File.Copy(source_file_full, desc_file_full, true);
                        File.Delete(source_file_full);
                    }
                    else {
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;

                        using (new Impersonator(user, domain, password)) {
                            File.Copy(source_file_full, desc_file_full, true);
                            File.Delete(source_file_full);
                        }
                    }
#endif

                }
                else {
                    throw new Exception("Invalid FileUtilities::Move.");
                }
            } 
            
        }
        #endregion

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73) (NOT VALIDATE)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        #region "Copy"
        static public void Copy(string source_file, string dest_file, bool overwrite = true, string argument1 = null, string argument2 = null)
        {

#if VRCS
            const string source_path = @"D:\RAPID_Files\BPI-PL\DB_Proc_Files";
            const string dest_path = @"D:\RAPID_Files\BPI-PL\BillFile";
#else
            var lv = new LOV_Entities();
            string source_path = lv.LOV_SystemConfiguration.Where(c => c.Argument == argument1).Select(c => c.ControlValue).FirstOrDefault();
            string dest_path = lv.LOV_SystemConfiguration.Where(c => c.Argument == argument2).Select(c => c.ControlValue).FirstOrDefault();
            source_path = source_path.EndsWith("\\") ? source_path : source_path + "\\";
            dest_path = dest_path.EndsWith("\\") ? dest_path : dest_path + "\\";
#endif


            // Validate 
            if (string.IsNullOrEmpty(source_path)) {
                throw new Exception("Empty source_path");
            }
            if (string.IsNullOrEmpty(source_file)) {
                throw new Exception("Empty source_file");
            }
            if (string.IsNullOrEmpty(dest_path)) {
                throw new Exception("Empty dest_path");
            }
            if (string.IsNullOrEmpty(dest_file)) {
                throw new Exception("Empty dest_file");
            }

            var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
            if(!regex.IsMatch(source_file) && !regex.IsMatch(dest_file)) {

                string source_file_full = Path.Combine(source_path, source_file);
                string desc_file_full = Path.Combine(dest_path, dest_file);

                if (source_file_full.StartsWith(source_path) &&
                    desc_file_full.StartsWith(dest_path) &&
                    Exists(source_file_full)) {

                    // 2.2.2.0 (2022-2-18)
#if !VRCS
                    if (IsImpersonateOrDebugMode()) {
                        File.Copy(source_file_full, desc_file_full, overwrite);
                    }
                    else {
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;
                        using (new Impersonator(user, domain, password)) {
                            File.Copy(source_file_full, desc_file_full, overwrite);
                        }
                    }
#endif

                }
                else {
                    throw new Exception("Invalid FileUtilities::Copy.");
                }
            }

        }
        #endregion

        #region "Exists"
        static public bool Exists(string FileName)
        {
            bool ret = false;
            if (IsImpersonateOrDebugMode()) {
                ret = File.Exists(FileName);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = File.Exists(FileName);
                }
            }
            return ret;
        }
        #endregion

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        #region "Delete"
        static public void Delete(string file_name, string argument = null)
        {

            // 2.2.2.0 (2022-2-11)
#if VRCS
            const string file_path = @"C:\inetpub\wwwroot\rapid\bplac\Uploads";
#else
            string file_path = HttpContext.Current.Server.MapPath("~/Uploads");
            if (!string.IsNullOrEmpty(argument)) {
                var db = new RL2_Entities();
                var sys = db.Scr_SystemSetting.Where(c => c.Argument == argument).FirstOrDefault();
                file_path = sys.ControlValue.EndsWith("\\") ? sys.ControlValue : sys.ControlValue + "\\";
            }
#endif

            // Validate 
            if (string.IsNullOrEmpty(file_path)) {
                throw new Exception("Empty file_path");
            }
            if (string.IsNullOrEmpty(file_name)) {
                throw new Exception("Empty file_name");
            }

            var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
            if (!regex.IsMatch(file_name)) {

                string file_name_full = Path.Combine(file_path, file_name);

                if (file_name_full.StartsWith(file_path) && Exists(file_name_full)) {

                    // 2.2.2.0 (2022-2-18)
#if !VRCS
                    if (IsImpersonateOrDebugMode()) {
                        File.Delete(file_name_full);
                    }
                    else {
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;
                        using (new Impersonator(user, domain, password)) {
                            File.Delete(file_name_full);
                        }
                    }
#endif

                }
                else {
                    throw new Exception("Invalid FileUtilities::Delete.");
                }
            }
            
        }
        #endregion

        #region "GetFileName"
        static public string GetFileName(string path)
        {
            string ret = string.Empty;
            if (IsImpersonateOrDebugMode()) {
                ret = System.IO.Path.GetFileName(path);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = System.IO.Path.GetFileName(path);
                }
            }
            return ret;
        }
        #endregion

        #region "GetFileNameWithoutExtension"
        static public string GetFileNameWithoutExtension(string path)
        {
            string ret = string.Empty;
            if (IsImpersonateOrDebugMode()) {
                ret = System.IO.Path.GetFileNameWithoutExtension(path);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = System.IO.Path.GetFileNameWithoutExtension(path);
                }
            }
            return ret;
        }
        #endregion

        #region "GetExtension"
        static public string GetExtension(string path)
        {
            string ret = string.Empty;
            if (IsImpersonateOrDebugMode()) {
                ret = System.IO.Path.GetExtension(path);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = System.IO.Path.GetExtension(path);
                }
            }
            return ret;
        }
        #endregion

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        #region "ReadAllBytes"

#if !VRCS
        static public byte[] ReadAllBytes(string file_name, string argument = null)
        {

            string file_path = argument;

            // Validate 
            if (string.IsNullOrEmpty(file_path)) {
                throw new Exception("Empty file_path");
            }
            if (string.IsNullOrEmpty(file_name)) {
                throw new Exception("Empty file_name");
            }

            var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
            if (!regex.IsMatch(file_name)) {

                string file_name_full = Path.Combine(file_path, file_name);
                if (file_name_full.StartsWith(file_path) && Exists(file_name_full)) {

                    if (IsImpersonateOrDebugMode()) {
                        return File.ReadAllBytes(file_name_full);
                    }
                    else {
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;
                        using (new Impersonator(user, domain, password)) {
                            return File.ReadAllBytes(file_name_full);
                        }
                    }

                }
                else {
                    throw new Exception("Invalid FileUtilities::ReadAllBytes.");
                }
            } else {
                throw new Exception("Invalid file_name");
            }
            
        }
#endif

        #endregion

        #region "GetDirectoryInfo"
        static public System.IO.DirectoryInfo GetDirectoryInfo(string path)
        {
            if (IsImpersonateOrDebugMode()) {
                return new DirectoryInfo(path);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    return new DirectoryInfo(path);
                }
            }
        }
        #endregion

        #region "Combine"
        static public string Combine(string path1 , string path2)
        {
            string ret = string.Empty;
            if (IsImpersonateOrDebugMode()) {
                ret = System.IO.Path.Combine(path1, path2);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = System.IO.Path.Combine(path1, path2);
                }
            }
            return ret;
        }
        #endregion

        // 2.0.5.0 (2019-3-13)      Add WriteAllBytes
        // 2.2.2.0 (2022-1-24)      External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        #region "WriteAllBytes"
        static public void WriteAllBytes(string file_name, byte[] bytes, string argument = null)
        {

#if VRCS
            const string file_path = @"D:\RAPID_Files\BPI-PL\Attachment";
#else
            string file_path = argument;
#endif

            // Validate 
            if (string.IsNullOrEmpty(file_path)) {
                throw new Exception("Empty file_path");
            }
            if (string.IsNullOrEmpty(file_name)) {
                throw new Exception("Empty file_name");
            }

            // Reference: https://community.veracode.com/s/question/0D53400004hALNaCAO/this-call-to-mscorlibdllsystemlofilewriteallbytes-contains-a-path-manipulaton-flaw-the-argument-to-the-function-is-a-filename-constructed-using-untrusted-input
            var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
            if (!regex.IsMatch(file_name)) {

                string file_name_full = Path.Combine(file_path, file_name);
                if (file_name_full.StartsWith(file_path)) {

                    // 2.2.2.0 (2022-2-18)
#if !VRCS
                    if (IsImpersonateOrDebugMode()) {
                        File.WriteAllBytes(file_name_full, bytes);
                    }
                    else {
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;
                        using (new Impersonator(user, domain, password)) {
                            File.WriteAllBytes(file_name_full, bytes);
                        }
                    }
#endif

                }
                else {
                    throw new Exception("Invalid FileUtilities::WriteAllBytes.");
                }

            } else {
                throw new Exception("Invalid file_name");
            }
        }
        #endregion

    }
}