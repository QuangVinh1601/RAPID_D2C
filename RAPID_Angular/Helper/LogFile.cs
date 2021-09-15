using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Diagnostics;
using UAParser;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;


// Insert various event records LogFile Table
// e.g. Commence Session, End Session, Simple Search....

namespace RAPID_Angular.Helper
{
    public partial class LogFile
    {


        static public string RapidVersionLine()
        {
            //var str = BuildDetail.SourceGetVersion;

            Assembly asm = Assembly.GetExecutingAssembly();

            // Get ProjectName
            string strProj = string.Empty;
            try {
                var db_r = new RL2_Entities();
                strProj = db_r.Scr_SystemSetting.Where(c => c.Argument == "ProjectName").FirstOrDefault().ControlValue;
            }
            catch {
                strProj = Resource.lbl_CannotConnectDB;
            }
           

            // Get Company
            AssemblyCompanyAttribute _com = (AssemblyCompanyAttribute)asm.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false)[0];
            string strCompany = _com.Company.ToString();


            // Get Copyright
            AssemblyCopyrightAttribute _cp = (AssemblyCopyrightAttribute)asm.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false)[0];
            string strCopyRight = _cp.Copyright.ToString();

            // Get Version
            char[] det = { ',' };
            string[] part = asm.FullName.Split(det);
            string strVersion = part[1].ToString();
            string strOp = " Version=";
            if (string.Compare(strVersion, " Version=") != -1) {
                strVersion = strVersion.Substring(strOp.Length, strVersion.Length - strOp.Length);
            }


            return string.Format(Resource.txt_FooterBar_Left, strProj.Trim(), strVersion.Trim(), strCompany.Trim(), strCopyRight.Trim());
        }

        static public string GetVersion()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            char[] det = { ',' };
            string[] part = asm.FullName.Split(det);
            string str_ver = part[1].ToString();
            string strOp = " Version=";
            if (string.Compare(str_ver, " Version=") != -1) {
                str_ver = str_ver.Substring(strOp.Length, str_ver.Length - strOp.Length);
            }
            return str_ver;
        }


        //  Insert record into LogFile as Commence Session Type and return SessionId.
        //
        //  Description example: User: OFS New Business 01; IP Address: 10.160.10.32; Browser: Chrome 59.0; OS: Windows 10; RAPID: 1.5.0.0; Device: Other
        static public int WriteCommenceSession(int user_id, string user_name)
        {
            
            // ------------------------------------------------------------------------
            // Insert LogFile Record
            int SessionId = -1;
            var auth = new Authentication();
            IEnumerable<r2_LogFile_CommenceSessionResult> result = auth.LogFile_CommenceSession(user_id, user_name);
            if (result != null) {
                SessionId = result.FirstOrDefault().SessionId.Value;
            }

            return SessionId;
        }


       

        // 2.1.4.0 (2021-6-7)
        static public void WriteSearchQuery(int? session_id, int? user_id, string log_type, string proc_desc)
        {
            var auth = new Authentication();
            auth.LogFile_Insert(session_id, user_id, log_type, proc_desc);
        }

        static public void WriteEndSession(int? UserId, int? SessionId)
        {
            // Log End of Session
            var auth = new Authentication();
            auth.LogFile_EndSession(UserId, SessionId);
        }
    }
}