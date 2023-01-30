using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;

namespace RAPID_Angular.Helper
{
    public class PathToken
    {
        static public string _salt_hex = "d267885a77109a7fa94cf3064dd94492"; // = GetSalt();


        #region "Generate"
        static public string Generate(HttpRequestBase request, string path, string param = null, string pass_phrase = null, double? timeout = null)
        {
            

            // aspnet_sessionId
            string aspnet_sessionid = "";
            var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            if (sessionSection != null) {
                aspnet_sessionid = request.Cookies[sessionSection.CookieName].Value;
            }

            return Generate(aspnet_sessionid, path, param, pass_phrase, timeout);
        }

        static public string Generate(string aspnet_sessionid, string path, string param = null, string pass_phrase = null, double? timeout = null)
        {
            string ret;

            // exp
            if (!timeout.HasValue) {
                timeout = FormsAuthentication.Timeout.TotalMinutes * 60 * 2;
            }
            string exp = DateTimeOffset.UtcNow.AddSeconds(timeout.Value).ToUnixTimeSeconds().ToString();


            // text formation
            string text;
            if (!string.IsNullOrEmpty(param)) {
                text = exp + "|" + aspnet_sessionid + "|" + path + "|" + param;
            }
            else {
                text = exp + "|" + aspnet_sessionid + "|" + path;
            }

            // encrypt
            if (string.IsNullOrEmpty(pass_phrase)) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    pass_phrase = rs._PassPhrase;
                }
            }

            //ret = Convert.ToBase64String(WFC_Crypto.EncryptByPassPhrase(text, pass_phrase));
            ret = Encrypt(text, _salt_hex, pass_phrase);


            return ret;
        }
        #endregion

        #region "Verify"

        static public VerifyResult Verify(string token, string aspnet_sessionid, string path, string pass_phrase) 
        {
            // Verify Parameter
            if (string.IsNullOrEmpty(token)) {
                return new VerifyResult {
                    is_ok = false,
                    code = ErrorCode.Token_Null
                };
            }

            if (string.IsNullOrEmpty(aspnet_sessionid) || string.IsNullOrEmpty(path) || string.IsNullOrEmpty(pass_phrase)) {
                return new VerifyResult { 
                    is_ok = false,
                    code = ErrorCode.Param_Invalid
                };
            }


            var ret = new VerifyResult();

            //var dr = WFC_Crypto.DecryptByPassPhrase(token, pass_phrase);
            string text = "";
            bool is_ok = false;
            try {
                text = Decrypt(token, _salt_hex, pass_phrase);
                is_ok = true;
            } catch(Exception ex) {
                is_ok = false;
            }


            
            if (is_ok) {

                ret.is_ok = true;
            //    ret.text = dr.text;

                string[] item = text.Split('|');

                // -----------------------------------------------------------------------
                // 1) exp
                if (ret.is_ok) {
                    try {
                        long exp = long.Parse(item[0]);
                        long cur = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                        if (cur > exp) {
                            ret.is_ok = false;
                            ret.code = ErrorCode.EXP_Expired;
                        }
                    }
                    catch {
                        ret.is_ok = false;
                        ret.code = ErrorCode.EXP_Bad_Text;
                    }
                }

                // --------------------------------------------------------------------------
                // 2) asp.net_sessionid
                if (ret.is_ok) {
                    try {
                        string token_session_id = item[1];
                        if (token_session_id != aspnet_sessionid) {
                            ret.is_ok = false;
                            ret.code = ErrorCode.SID_Not_Match;
                        }
                    }
                    catch {
                        ret.is_ok = false;
                        ret.code = ErrorCode.SID_Bad_Text;
                    }
                }

                // -----------------------------------------------------------------------------
                // 3) path
                if (ret.is_ok) {
                    try {
                        string token_path = item[2];
                        if (!path.ToLower().Contains(token_path.ToLower())) {
                            ret.is_ok = false;
                            ret.code = ErrorCode.PATH_Not_Match;
                        }
                    }
                    catch {
                        ret.is_ok = false;
                        ret.code = ErrorCode.PATH_Bad_Text;
                    }
                }

                // ----------------------------------------------------------------------------------
                // 4) param (optional)
                if (ret.is_ok) {
                    try {
                        if (item.Length >= 4) {
                            ret.param = item[3];
                        }
                    }
                    catch {

                    }
                }


            }
            else {
                ret.is_ok = false;
                ret.code = ErrorCode.Fail_Decrypt;
            }



            return ret;
        }


        static public VerifyResult Verify(string token, HttpRequestBase request, string path, string pass_phrase = null)
        {

            //Pass Phrase
            if (string.IsNullOrEmpty(pass_phrase)) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if(rs != null)
                   pass_phrase = rs._PassPhrase;
            }

            // ASP.NET Session ID from Cookie
            string cookie_session_id = "";
            var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            if (sessionSection != null) {
                cookie_session_id = request.Cookies[sessionSection.CookieName].Value;
            }

            return Verify(token, cookie_session_id, path, pass_phrase);

        }

        public class VerifyResult
        {
            public bool is_ok { get; set; } = false;
         //   public string text { get; set; } = null;
            public string param { get; set; } = null;
            public ErrorCode code { get; set; } = 0;
        }

        public enum ErrorCode
        {
            None = 0,                  
            Fail_Decrypt = 1,
            EXP_Bad_Text = 2,
            EXP_Expired = 3,
            SID_Bad_Text = 4,
            SID_Not_Match = 5,
            PATH_Bad_Text = 6,
            PATH_Not_Match = 7,
            Token_Null = 98,
            Param_Invalid = 99

        }
        #endregion

        #region "Encryption"

        static public byte[] HexStringToBytes(string hex)
        {
            return Enumerable.Range(0, hex.Length).Where(x => x % 2 == 0).Select(x => Convert.ToByte(hex.Substring(x, 2), 16)).ToArray();
        }

        // 2.2.3.0 (2022-12-20)     Veracode Fix: Use of a Broken or Risky Cryptographic Algorithm (CWE ID 327)
        //static public string GetSalt()
        //{

        //    //var enc = Encoding.ASCII.GetEncoder();

        //    byte[] data = new byte[9];
        //    using (RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider()) {
        //        rngCsp.GetBytes(data);
        //    }

        //    // This is one implementation of the abstract class MD5.
        //    //var md5 = new MD5CryptoServiceProvider();
        //    //byte[] result = md5.ComputeHash(data);

        //    return BitConverter.ToString(result).Replace("-", "").ToLower();

        //}

        // 2.2.2.0 (2022-1-29)  Veracode Fix: Improper Resource Shutdown or Release (CWE ID 404)
        static public string Encrypt(string data, string salt_hex, string pwd)
        {

            // Password
            if (string.IsNullOrEmpty(pwd)) {
                throw new ArgumentNullException("Password doesn't exist.");
                //  Return String.Empty
            }

            // Salt
            if (string.IsNullOrEmpty(salt_hex)) {
                throw new ArgumentNullException("Salt doesn't exist.");
                // Return String.Empty
            }
            // 1.3.3.247 (2015-10-30)
            if (salt_hex.Length < 22) {
                throw new ArgumentException("Salt length is not correct.");
                // Return String.Empty
            }

            string result = "";
            using (MemoryStream encryptionStream = new MemoryStream()) {

                // Iterations
                byte[] salt = HexStringToBytes(salt_hex).Skip(2).Take(9).ToArray();

                int Iterations = 1000;

                Rfc2898DeriveBytes k1 = new Rfc2898DeriveBytes(pwd, salt, Iterations);

                var encAlg = new AesManaged();
                encAlg.Key = k1.GetBytes(16);

                encryptionStream.Write(encAlg.IV, 0, encAlg.IV.Length);

                CryptoStream encrypt = new CryptoStream(encryptionStream, encAlg.CreateEncryptor(), CryptoStreamMode.Write);
                byte[] utfD1 = new UTF8Encoding(false).GetBytes(data);
                encrypt.Write(utfD1, 0, utfD1.Length);
                encrypt.FlushFinalBlock();
                encrypt.Close();
                byte[] edata = encryptionStream.ToArray();
                k1.Reset();

                // return BitConverter.ToString(edata).Replace("-", "").ToLower();
                result = Convert.ToBase64String(edata);
            }

            return result;
        }

        static public string Decrypt(string data, string salt_hex, string pwd)
        {

  
            // 1.3.3.247 (2015-10-30)
            if (salt_hex.Length < 22) {
                throw new ArgumentException("Salt length is not correct.");
                // Return String.Empty
            }


            byte[] salt = HexStringToBytes(salt_hex).Skip(2).Take(9).ToArray();
            byte[] edata = Convert.FromBase64String(data);

            Rfc2898DeriveBytes k2 = new Rfc2898DeriveBytes(pwd, salt);
            var decAlg = new System.Security.Cryptography.AesManaged();

            byte[] iv_data = edata.Take(decAlg.IV.Length).ToArray();
            byte[] d_data = edata.Skip(decAlg.IV.Length).ToArray();

            decAlg.Key = k2.GetBytes(16);
            decAlg.IV = iv_data;

            MemoryStream decryptionStreamBacking = new MemoryStream();
            CryptoStream decrypt = new CryptoStream(decryptionStreamBacking, decAlg.CreateDecryptor(), CryptoStreamMode.Write);
            //   decrypt.Write(edata, 0, edata.Length)
            decrypt.Write(d_data, 0, d_data.Length);
            decrypt.Flush();
            decrypt.Close();
            k2.Reset();

            return new UTF8Encoding(false).GetString(decryptionStreamBacking.ToArray());

        }
        #endregion

     

    }
}