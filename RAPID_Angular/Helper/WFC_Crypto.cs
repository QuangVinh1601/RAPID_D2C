using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RAPID_Angular.Helper
{
    public class WFC_Crypto
    {
        //static string pass_phase_base = "pU31!c5a%e#";

        const uint MagicPrefix = 0xbaadf00d;


        static public string EncryptData(string text)
        {
            // Encrypt as Current Date
            string ret = null;
            try {
                if (text != null) {
                    string pass_phase_base = ConfigurationManager.AppSettings["wfc_crypto_pass_phrase_base"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                    string pass_phase = pass_phase_base + DateTime.Today.ToString("ddMMM/yyyy").ToUpper();
                    ret = Convert.ToBase64String(EncryptByPassPhrase(text, pass_phase));
                }
            } catch (Exception ex) {

            }
            return ret;
        }
         
        static public void DecryptData(ref string text)
        {
            // Decrypt Data if it is BASE64 format
            if (!string.IsNullOrEmpty(text)) {
                if (IsBase64String(text)) {

                    string pass_phase_base = ConfigurationManager.AppSettings["wfc_crypto_pass_phrase_base"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                    string pass_phase;
                    DecryptResult result;

                    // Decrpyt as Current Date
                    pass_phase = pass_phase_base + DateTime.Today.ToString("ddMMM/yyyy").ToUpper();
                    result = DecryptByPassPhrase(text, pass_phase);
                    if (result.is_ok) {
                        text = result.text;
                        return;
                    }

                    // Decrypt as Next Date
                    pass_phase = pass_phase_base + DateTime.Today.AddDays(1).ToString("ddMMM/yyyy").ToUpper();
                    result = DecryptByPassPhrase(text, pass_phase);
                    if (result.is_ok) {
                        text = result.text;
                        return;
                    }

                    // Decrypt as last Date
                    pass_phase = pass_phase_base + DateTime.Today.AddDays(-1).ToString("ddMMM/yyyy").ToUpper();
                    result = DecryptByPassPhrase(text, pass_phase);
                    if (result.is_ok) {
                        text = result.text;
                        return;
                    }

                }
            }
           
        }



        // Simulate DECRYPTBYPASSPHASE from SQL SERVER
        static public DecryptResult DecryptByPassPhrase(string text, string pass_phrase)
        {

            var ret = new DecryptResult(); 

            try {
                // Encode password as UTF16-LE
                byte[] passwordBytes = Encoding.Unicode.GetBytes(pass_phrase);

                // Base64 to HEX string
                byte[] buff = Convert.FromBase64String(text);
                string hex = BitConverter.ToString(buff).Replace("-", "").ToLower();

                int version = BitConverter.ToInt32(StringToByteArray(hex.Substring(0, 8)), 0);
                byte[] encrypted = null;

                HashAlgorithm hashAlgo = null;
                SymmetricAlgorithm cryptoAlgo = null;
                int keySize = (version == 1 ? 16 : 32);

                if (version == 1) {
                    hashAlgo = SHA1.Create();
                    cryptoAlgo = TripleDES.Create();
                    cryptoAlgo.IV = StringToByteArray(hex.Substring(8, 16));
                    encrypted = StringToByteArray(hex.Substring(24));
                }
                else if (version == 2) {
                    hashAlgo = SHA256.Create();
                    cryptoAlgo = Aes.Create();
                    cryptoAlgo.IV = StringToByteArray(hex.Substring(8, 32));
                    encrypted = StringToByteArray(hex.Substring(40));
                }
                else {
                    throw new Exception("Unsupported encryption");
                }

                cryptoAlgo.Padding = PaddingMode.PKCS7;
                cryptoAlgo.Mode = CipherMode.CBC;

                hashAlgo.TransformFinalBlock(passwordBytes, 0, passwordBytes.Length);
                cryptoAlgo.Key = hashAlgo.Hash.Take(keySize).ToArray();

                byte[] decrypted = cryptoAlgo.CreateDecryptor().TransformFinalBlock(encrypted, 0, encrypted.Length);
                int decryptLength = BitConverter.ToInt16(decrypted, 6);
                UInt32 magic = BitConverter.ToUInt32(decrypted, 0);
                if (magic != 0xbaadf00d) {
                    throw new Exception("Decrypt failed");
                }

                byte[] decryptedData = decrypted.Skip(8).ToArray();
                bool isUtf16 = (Array.IndexOf(decryptedData, (byte)0) != -1);
                ret.text = (isUtf16 ? Encoding.Unicode.GetString(decryptedData) : Encoding.UTF8.GetString(decryptedData));
            }
            catch (Exception ex) {
                ret.is_ok = false;
                ret.err_msg = ex.Message;
            }


            return ret;
        }

        public class DecryptResult
        {
            public string text { get; set; } = null;
            public bool is_ok { get; set; } = true;
            public string err_msg { get; set; }
        }


        // Simlate ENCRYPTBYPASSPHASE from SQL Server (Version 2)
        public static byte[] EncryptByPassPhrase(string text, string pass_phrase)
        {
            var keyBytes = Encoding.Unicode.GetBytes(pass_phrase);
            // Depending on whether you're working with NVARCHAR/VARCHAR on SQL Server, use Unicode/UTF encoding here
            var valueBytes = Encoding.UTF8.GetBytes(text);
            var payload = new List<byte>();
            payload.AddRange(BitConverter.GetBytes(MagicPrefix));
            payload.AddRange(BitConverter.GetBytes((UInt16)0));
            payload.AddRange(BitConverter.GetBytes((UInt16)valueBytes.Length));
            payload.AddRange(valueBytes);
            var payloadBytes = payload.ToArray();

            HashAlgorithm hash = SHA256.Create();
            SymmetricAlgorithm encryption = Aes.Create();
            encryption.GenerateIV();
            encryption.Padding = PaddingMode.PKCS7;
            encryption.Mode = CipherMode.CBC;
            hash.TransformFinalBlock(keyBytes, 0, keyBytes.Length);
            encryption.Key = hash.Hash.Take(32).ToArray();

            byte[] encryptedPayload = encryption.CreateEncryptor().TransformFinalBlock(payloadBytes, 0, payloadBytes.Length);

            byte[] version = new byte[] { 2, 0, 0, 0 };

            var encryptedBytes = new List<byte>();
            encryptedBytes.AddRange(version);
            encryptedBytes.AddRange(encryption.IV);
            encryptedBytes.AddRange(encryptedPayload);

            return encryptedBytes.ToArray();
        }

        // Method taken from https://stackoverflow.com/questions/321370/how-can-i-convert-a-hex-string-to-a-byte-array?answertab=votes#tab-top
        static public byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        static public bool IsBase64String(string base64)
        {
            base64 = base64.Trim();
            return (base64.Length % 4 == 0) && Regex.IsMatch(base64, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
        }

    }
}
