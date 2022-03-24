using RAPID_Angular.Controllers;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using SimpleImpersonation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;


namespace RAPID_Angular.Helper
{

    // 2.0.5.0 (2019-3-14)  Remove SimpleImpersonation and use Impersonator
    public partial class AttachmentFile_Util
    {
        private static int intSize = 4;

        // 1.3.3.247 (2015-10-30)
        #region "DecryptFile"
        public byte[] DecryptFile(string filename)
        {
            byte[] ret = null;
            if (FileUtilities.IsImpersonateOrDebugMode()) {
                ret = _decrypt_file(filename);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator(user, domain, password))                // 2.0.5.0 (2019-13-14)
                {
                    ret = _decrypt_file(filename);
                }
            }
            return ret;

        }

        private byte[] _decrypt_file(string filename)
        {

            // Loading Salt and Password
            string salt = ConfigurationManager.AppSettings["salt"];
            string password = ConfigurationManager.AppSettings["password"];
            if (string.IsNullOrEmpty(salt) && string.IsNullOrEmpty(password)) {
                throw new SystemException(Resources.Resource.str_ASPEncryptFile + Resources.Resource.str_MissingSalt_And_Password);                //   Exit Function
            }

            // Start to decrypt
            var aes = new System.Security.Cryptography.AesManaged();
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes(salt));
            aes.Key = deriveBytes.GetBytes(256 / 8);
            aes.IV = ReadByteArray(fs);
            // Get the initialization vector from the encrypted stream
            CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read);

            // Assuming byte size in Encrpyted File should be bigger than decrypted byte size
            // because excluding header
            byte[] buffer = new byte[fs.Length + 1];
            int bytesRead = cs.Read(buffer, 0, buffer.Length);            // 1.3.3.247

            // 1.2.2.82
            // Return exact length
            if (bytesRead < buffer.Length) {
                Array.Resize(ref buffer, bytesRead - 1);
            }

            cs.Close();
            fs.Close();

            return buffer;
        }
        #endregion


        #region "EncryptFile"
        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        public string EncryptFile(string InputFile, string OutputFile)
        {
            string ret = null;
            if (FileUtilities.IsImpersonateOrDebugMode()) {
                ret = _encrypt_file(InputFile, OutputFile);
            }
            else {
                string domain = StoredProcedure_SV.WS_DOMAIN;
                string user = StoredProcedure_SV.WS_USER;
                string password = StoredProcedure_SV.WS_PASSWORD;
                using (new Impersonator(user, domain, password)) {          // 2.0.5.0 (2019-13-14)
                    ret = _encrypt_file(InputFile, OutputFile);
                }
            }
            return ret;
        }


        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // 2.2.2.0 (2022-2-18)
        private string _encrypt_file(string InputFile, string OutputFile)
        {
            string ret = string.Empty;

#if VRCS
            const string InputPath = @"C:\inetpub\wwwroot\rapid\bplac\Uploads";
            const string OutputPath = @"D:\RAPID_Files\BPI-PL\Attachment";
#else
            // 2.2.2.0 (2022-2-11)
            string InputPath = HttpContext.Current.Server.MapPath("~/Uploads");

            var db = new RL2_Entities();
            string OutputPath = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").Select(c => c.ControlValue).FirstOrDefault();
#endif

            // Loading Salt and Password
            string salt = ConfigurationManager.AppSettings["salt"];
            string password = ConfigurationManager.AppSettings["password"];
            if (string.IsNullOrEmpty(salt) && string.IsNullOrEmpty(password)) {
                return Resource.str_ASPEncryptFile + Resource.str_MissingSalt_And_Password;
            }

            try {

                // Validate InputFile and Output File
                if (string.IsNullOrEmpty(InputPath)) {
                    return Resource.str_ASPEncryptFile + Resource.msg_msg_InvalidFileName;
                }
                if (string.IsNullOrEmpty(InputFile)) {
                    return Resource.str_ASPEncryptFile + Resource.msg_msg_InvalidFileName;
                }
                if (string.IsNullOrEmpty(OutputPath)) {
                    return Resource.str_ASPEncryptFile + Resource.msg_msg_InvalidFileName;
                }
                if (string.IsNullOrEmpty(OutputFile)) {
                    return Resource.str_ASPEncryptFile + Resource.msg_msg_InvalidFileName;
                }

                var regex = new System.Text.RegularExpressions.Regex(@"\.\.|\\|\/");
                if (!regex.IsMatch(InputFile) && !regex.IsMatch(OutputFile)) {
                   

                    string InputFileFull = Path.Combine(InputPath, InputFile);
                    string OutputFileFull = Path.Combine(OutputPath, OutputFile);

                    if (InputFileFull.StartsWith(InputPath) &&
                       OutputFileFull.StartsWith(OutputPath) &&
                       File.Exists(InputFileFull)) {

                        // 2.2.2.0 (2022-2-18) 
                        // Start to Encryption
#if !VRCS
                        var aes = new AesManaged();
                        FileStream fsi = new FileStream(InputFileFull, FileMode.Open, FileAccess.Read);
                        FileStream fso = new FileStream(OutputFileFull, FileMode.Create, FileAccess.Write);
                        Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes(salt));
                        aes.Key = deriveBytes.GetBytes(256 / 8);

                        fso.Write(BitConverter.GetBytes(aes.IV.Length), 0, intSize);
                        fso.Write(aes.IV, 0, aes.IV.Length);

                        var cs = new CryptoStream(fso, aes.CreateEncryptor(), CryptoStreamMode.Write);
                        int len = (int)fsi.Length;
                        byte[] rawPlaintext = new byte[len + 1];
                        fsi.Read(rawPlaintext, 0, len);
                        cs.Write(rawPlaintext, 0, rawPlaintext.Length);
                        cs.FlushFinalBlock();

                        cs.Close();
                        fso.Close();
                        fsi.Close();
#endif

                    }
                    else {
                        return Resource.str_ASPEncryptFile + Resource.msg_msg_InvalidFileName;
                    }
                } 
               
            }
            catch (Exception ex) {
                return RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName());          // 2.1.4.0 (2021-8-4)
                //return Resources.Resource.str_ASPEncryptFile + ex.Message;
            }

            return ret;
        }
        #endregion


        #region "ReadByteArray"
        private static byte[] ReadByteArray(Stream s)
        {

            //if (int.MaxValue == Int64.MaxValue) {
            //    intSize = 8;
            //}

            byte[] rawLength = new byte[intSize];
            if (s.Read(rawLength, 0, rawLength.Length) != rawLength.Length) {
                throw new SystemException("Stream did not contain properly formatted byte array");
            }

            byte[] buffer = new byte[BitConverter.ToInt32(rawLength, 0)];
            if (s.Read(buffer, 0, buffer.Length) != buffer.Length) {
                throw new SystemException("Did not read byte array properly");
            }

            return buffer;
        }
        #endregion

    }
}