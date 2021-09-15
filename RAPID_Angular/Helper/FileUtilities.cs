using Microsoft.Win32.SafeHandles;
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

        #region "Move"
        static public void Move(string sourceFileName, string destFileName)
        {
            if (IsImpersonateOrDebugMode()) {
                System.IO.File.Copy(sourceFileName, destFileName, true);
                System.IO.File.Delete(sourceFileName);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;

                using (new Impersonator( user, domain, password)) {
                    System.IO.File.Copy(sourceFileName, destFileName, true);
                    System.IO.File.Delete(sourceFileName);
                }
            }
        }
        #endregion

        #region "Copy"
        static public void Copy(string sourceFileName, string destFileName, bool overwrite = true)
        {
            if (IsImpersonateOrDebugMode()) {
                System.IO.File.Copy(sourceFileName, destFileName, overwrite);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    System.IO.File.Copy(sourceFileName, destFileName, overwrite);
                }
            }
        }
        #endregion

        #region "Exists"
        static public bool Exists(string FileName)
        {
            bool ret = false;
            if (IsImpersonateOrDebugMode()) {
                ret = System.IO.File.Exists(FileName);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    ret = System.IO.File.Exists(FileName);
                }
            }
            return ret;
        }
        #endregion

        #region "Delete"
        static public void Delete(string FileName)
        {
            if (IsImpersonateOrDebugMode()) {
                System.IO.File.Delete(FileName);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    System.IO.File.Delete(FileName);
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

        #region "ReadAllBytes"
        static public byte[] ReadAllBytes(string path)
        {
            if (IsImpersonateOrDebugMode()) {
                return System.IO.File.ReadAllBytes(path);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator( user, domain, password)) {
                    return System.IO.File.ReadAllBytes(path);
                }
            }
        }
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


        // 2.0.5.0 (2019-3-13)    Add WriteAllBytes
        #region "WriteAllBytes"
        static public void WriteAllBytes(string path, byte[] bytes)
        {
            if (IsImpersonateOrDebugMode()) {
                System.IO.File.WriteAllBytes(path, bytes);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator(user, domain, password)) {
                    System.IO.File.WriteAllBytes(path, bytes);
                }
            }
        }
        #endregion

    }
}