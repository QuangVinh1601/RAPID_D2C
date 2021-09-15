using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;

// 1.3.3.247 (2015-12-17)  Init Class
namespace RAPID_Angular.Helper
{
    public class PasswordUtil
    {
        public string GenerateSalt()
        {
            byte[] data = new byte[0x10];
            new RNGCryptoServiceProvider().GetBytes(data);
            return Convert.ToBase64String(data);
        }

        private bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }


        public string EncodePassword(string pass, string salt, bool CurrentHashAlgorithm = true)
        {
            string ret64 = string.Empty;

            byte[] bPass = Encoding.Unicode.GetBytes(pass);
            byte[] bSalt = Convert.FromBase64String(salt);
            byte[] bRet = null;

            string hat = GetHashAlgorithm(CurrentHashAlgorithm);
            HashAlgorithm hm = HashAlgorithm.Create(hat);
            if (hm != null) {
                if (hm is KeyedHashAlgorithm) {
                    KeyedHashAlgorithm kha = (KeyedHashAlgorithm)hm;
                    if (kha.Key.Length == bSalt.Length) {
                        kha.Key = bSalt;
                    } else if (kha.Key.Length < bSalt.Length) {
                        byte[] bKey = new byte[kha.Key.Length];
                        Buffer.BlockCopy(bSalt, 0, bKey, 0, bKey.Length);
                        kha.Key = bKey;
                    } else {
                        byte[] bKey = new byte[kha.Key.Length];
                        for (int iter = 0; iter < bKey.Length; ) {
                            int len = Math.Min(bSalt.Length, bKey.Length - iter);
                            Buffer.BlockCopy(bSalt, 0, bKey, iter, len);
                            iter += len;
                        }
                        kha.Key = bKey;
                    }
                    bRet = kha.ComputeHash(bPass);
                    ret64 = Convert.ToBase64String(bRet);
                } else {
                    byte[] bAll = new byte[bSalt.Length + bPass.Length];
                    System.Buffer.BlockCopy(bSalt, 0, bAll, 0, bSalt.Length);
                    System.Buffer.BlockCopy(bPass, 0, bAll, bSalt.Length, bPass.Length);
                    bRet = hm.ComputeHash(bAll);
                    ret64 = Convert.ToBase64String(bRet);
                }
            }

            return ret64;
        }



        // If not setup "PreviousHashAlgorithmType" at AppSettings, Hash Algorithm Type should be default that RaPID uses since day 1
        // which is "SHA1". However, if there is no "hashAlgorithmType" setting at "membership", MemberShip.HashAlgorithmType 
        // will return "HMACSHA256" under .NET Framework 4.0. 
        public string GetHashAlgorithm(bool CurrentHashAlgorithm = true)
        {
            string ret = string.Empty;
            string phat = ConfigurationManager.AppSettings["PreviousHashAlgorithmType"];
            string hat = Membership.HashAlgorithmType;

            if (string.IsNullOrEmpty(phat)) {
                hat = "SHA1";
            }

            if (CurrentHashAlgorithm) {
                ret = hat;
            } else {
                ret = phat;
            }
            return ret;
        }

    }
}