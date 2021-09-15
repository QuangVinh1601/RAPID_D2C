using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace RAPID_Angular.Helper
{
    public partial class RapidEncrypt
    {

        // 1.9.9.0 (2018-8-8)
        // This is simple version that salt_hex and pwd is fixed.
        private const string _salt_hex = "d25c81557ceda3e3d1591c6e27f1875f";
        private const string _pwd = "4a1!d2uPP0r5@r6m7Rk8r0u9.c03";


        static public byte[] HexStringToBytes(string hex)
        {
            return Enumerable.Range(0, hex.Length).Where(x => x % 2 == 0).Select(x => Convert.ToByte(hex.Substring(x, 2), 16)).ToArray();
        }

        // 2.0.1.0 (2018-8-14)  Add pwd Optional
        static public string EncryptKey(string data, string pwd = null)
        {

            // 1.3.3.247 (2015-10-30)
            if (_salt_hex.Length < 22) {
                throw new ArgumentException("Salt length is not correct.");
            }

            // 2.0.1.0 (2018-8-14)
            if (string.IsNullOrEmpty(pwd)) {
                pwd = _pwd;
            }


            // Iterations
            byte[] salt = HexStringToBytes(_salt_hex).Skip(2).Take(9).ToArray();

            int Iterations = 1000;

            Rfc2898DeriveBytes k1 = new Rfc2898DeriveBytes(pwd, salt, Iterations);

            var encAlg = new AesManaged();
            encAlg.Key = k1.GetBytes(16);

            MemoryStream encryptionStream = new MemoryStream();

            encryptionStream.Write(encAlg.IV, 0, encAlg.IV.Length);


            CryptoStream encrypt = new CryptoStream(encryptionStream, encAlg.CreateEncryptor(), CryptoStreamMode.Write);
            byte[] utfD1 = new System.Text.UTF8Encoding(false).GetBytes(data);
            encrypt.Write(utfD1, 0, utfD1.Length);
            encrypt.FlushFinalBlock();
            encrypt.Close();
            byte[] edata = encryptionStream.ToArray();
            k1.Reset();

            return BitConverter.ToString(edata).Replace("-", "").ToLower();

        }

        // 2.0.1.0 (2018-8-14)  Add pwd Optional
        static public string DecryptKey(string data, string pwd = null)
        {

            // 1.3.3.247 (2015-10-30)
            if (_salt_hex.Length < 22) {
                throw new ArgumentException("Salt length is not correct.");
            }


            // 2.0.1.0 (2018-8-14)
            if (string.IsNullOrEmpty(pwd)) {
                pwd = _pwd;
            }


            byte[] salt = HexStringToBytes(_salt_hex).Skip(2).Take(9).ToArray();
            byte[] edata = HexStringToBytes(data);

            Rfc2898DeriveBytes k2 = new Rfc2898DeriveBytes(pwd, salt);
            var decAlg = new AesManaged();

            byte[] iv_data = edata.Take(decAlg.IV.Length).ToArray();
            byte[] d_data = edata.Skip(decAlg.IV.Length).ToArray();

            decAlg.Key = k2.GetBytes(16);
            decAlg.IV = iv_data;

            MemoryStream decryptionStreamBacking = new MemoryStream();
            CryptoStream decrypt = new CryptoStream(decryptionStreamBacking, decAlg.CreateDecryptor(), CryptoStreamMode.Write);
            decrypt.Write(d_data, 0, d_data.Length);
            decrypt.Flush();
            decrypt.Close();
            k2.Reset();

            return new UTF8Encoding(false).GetString(decryptionStreamBacking.ToArray());

        }

    }
}