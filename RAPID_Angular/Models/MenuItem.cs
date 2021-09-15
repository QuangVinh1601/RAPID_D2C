using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Web.Configuration;
using RAPID_Angular.Controllers;
using System.Web.Security;

namespace RAPID_Angular.Models
{
    public partial class MenuItem
    {
        public string group { get; set; }
        public string display { get; set; }
        public string href { get; set; } = "#";
        public string type { get; set; } = "m";
        public string click { get; set; }                   // overwrite href and then compile ng-click
        //public string token { get; set; }                   // 2.1.5.0 (2021-9-1)
        public IEnumerable<MenuItem> children { get; set; } = null;


        // 2.1.5.0 (2021-9-1)
        static public List<MenuItem> LoadData(string contentPath, HttpRequestBase request)      
        {
            var mi = new MenuItem();
            var ret = new List<MenuItem>();
            ret.AddRange(mi.Load_Main(contentPath));
            ret.AddRange(mi.Load_Billing(contentPath));
            ret.AddRange(mi.Load_Admin(contentPath));
            MenuAddTokens(ret, request);                             // 2.1.5.0 (2021-9-1)
            return ret;
        }

        // 2.1.5.0 (2021-9-1)
        static public void MenuAddTokens(List<MenuItem> lst, HttpRequestBase request) 
        {
            foreach(var r in lst) {
              //  Debug.WriteLine("1) - hef:" + r.href + "; gr:" + r.group + " ; type:" + r.type);
                GenerateToken(r, request);

                if (r.children != null) {
                    foreach(var s in r.children) {
                     //   Debug.WriteLine("2) - hef:" + s.href + "; gr:" + s.group + "; type:" + s.type);
                        GenerateToken(s, request);
                    }
                }
            }
        }

        static public void GenerateToken(MenuItem mi, HttpRequestBase request) 
        { 
            if(mi.type == "m" && !mi.href.Contains("#")) {
                string token = PathToken.Generate(request, mi.href);
                mi.href = mi.href + "?t=" + HttpUtility.UrlEncode(token);
            }
        }



        public List<MenuItem> Load_Main(string contentPath)
        {
            var lst = new List<MenuItem>();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            string group = Resource.menu_Main;


            // Load Full Menu if not in Password Reset Mode
            if (!IsResetPasswordMode()) {   // 1.9.3.0 (2018-5-30)
                bool bAddSeperator;


                //-------------------------------------------------------------------------------------
                // Policies, Contacts,  Claims
                bAddSeperator = false;
                bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.Policy, group, PathToMenuName("policy"), contentPath + "policy") != null) ? true : false);
                bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.Contact, group, PathToMenuName("contact"), contentPath + "contact") != null) ? true : false);
                bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.Claim, group, PathToMenuName("claim"), contentPath + "claim") != null) ? true : false);
                if (bAddSeperator)
                    AddSeperator(ref lst, group, "#1");

                // -------------------------------------------------------------------------------------
                // Product
                bAddSeperator = ((AddMenuItem(ref lst, Permission.Product, group, PathToMenuName("product"), contentPath + "product") != null) ? true : false);
                if (bAddSeperator)
                    AddSeperator(ref lst, group, "#2");

                // -------------------------------------------------------------------------------------
                // WFC 
                if (CheckPermission(Permission.WFC_Correspondences) || CheckPermission(Permission.WFC_Reports)) {
                    List<MenuItem> sub_lst = new List<MenuItem>();
                    MenuItem mi = AddSubMenuItem(ref lst, group, Resource.menu_WorkflowCenter, sub_lst);
                    if (mi != null && sub_lst != null) {
                        AddMenuItem(ref sub_lst, Permission.WFC_Reports, group, PathToMenuName("report"), contentPath + "report");
                        AddMenuItem(ref sub_lst, Permission.WFC_Correspondences, group, PathToMenuName("correspondence"), contentPath + "correspondence");
                        AddSeperator(ref lst, group, "#3");
                    }
                }

                // ----------------------------------------------------------------------------------------
                // DD Process and SFU
                if (CheckPermission(Permission.DDProcess) || CheckPermission(Permission.SalesFileUpload)) {
                    AddMenuItem(ref lst, Permission.DDProcess, group, PathToMenuName("ddprocess"), contentPath + "ddprocess");
                    AddMenuItem(ref lst, Permission.SalesFileUpload, group, PathToMenuName("salesfileupload"), contentPath + "salesfileupload");
                    AddSeperator(ref lst, group, "#4");
                }
            }

               
            // ----------------------------------------------------------------------------------------  
            // Log out  
            AddMenuItem(ref lst, null, group, Resource.menu_Logout, "#", "logout");


            // ----------------------------------------------------------------------------------------
            // Customize
            Customize_Load_Main(contentPath, group, ref lst);


            return lst;
        }

        // 1.9.1.0 (2018-4-10)
        partial void Customize_Load_Main(string contentPath, string group, ref List<MenuItem> lst);


        public List<MenuItem> Load_Billing(string contentPath)
        {
            var lst = new List<MenuItem>();

            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Load Full Menu if not in Password Reset Mode
            if (!IsResetPasswordMode()) {       // 1.9.3.0 (2018-5-30)

                string group = Resource.menu_Billing;
                bool bAddSeperator;

                //-------------------------------------------------------------------------------------
                // Execute Billing, Post Recon
                AddMenuItem(ref lst, Permission.Execute_Billing, group, PathToMenuName("execbilling"), contentPath + "execbilling");
                AddMenuItem(ref lst, Permission.Post_Recon, group, PathToMenuName("postrecon"), contentPath + "postrecon");


                // -------------------------------------------------------------------------------------
                // Export Bill Files, Import Recon Files
                bAddSeperator = CheckPermission(Permission.Export_BillFile) || CheckPermission(Permission.Import_ReconFile);
                if (bAddSeperator)
                    AddSeperator(ref lst, group);
                AddMenuItem(ref lst, Permission.Export_BillFile, group, PathToMenuName("exportbillfile"), contentPath + "exportbillfile");
                AddMenuItem(ref lst, Permission.Import_ReconFile, group, PathToMenuName("importreconfile"), contentPath + "importreconfile");


                // ----------------------------------------------------------------------------------------  
                // All Transactions
                bAddSeperator = CheckPermission(Permission.All_Transactions);
                if (bAddSeperator)
                    AddSeperator(ref lst, group);
                AddMenuItem(ref lst, Permission.All_Transactions, group, PathToMenuName("alltransaction"), contentPath + "alltransaction");

            }

            return lst;
        }

        // 2.1.1.0 (2021-2-17)
        // 2.1.4.0 (2021-8-13)
        public List<MenuItem> Load_Admin(string contentPath)
        {
            var lst = new List<MenuItem>();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Load Full Menu if not in Password Reset Mode
            if (!IsResetPasswordMode()) {       // 1.9.3.0 (2018-5-30)

                string group = Resource.menu_Admin;
                bool bAddSeperator;

                //-------------------------------------------------------------------------------------
                // User Setup, Password Reset
                bAddSeperator = false;
                bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.UserSetup, group, PathToMenuName("usersetup"), contentPath + "usersetup") != null) ? true : false);
                if (rs != null) {
                    if (rs._AuthMode == RAPID_Angular.Helper.AuthenticationMode.Forms_SQLMember) {
                        bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.PasswordReset, group, PathToMenuName("passwordreset"), contentPath + "passwordreset") != null) ? true : false);
                    }
                }
                if (bAddSeperator)
                    AddSeperator(ref lst, group, "#1");

                // -------------------------------------------------------------------------------------
                // Scheduled Tasks
                bAddSeperator = CheckPermission(Permission.ScheduledTasks);
                bAddSeperator = bAddSeperator | ((AddMenuItem(ref lst, Permission.ScheduledTasks, group, PathToMenuName("scheduledtasklog"), contentPath + "scheduledtasklog") != null) ? true : false);
                if (bAddSeperator)
                    AddSeperator(ref lst, group, "#2");

                // ----------------------------------------------------------------------------------------  
                // Lookup Values Setup, System Setting Setup
                //  bAddSeperator = CheckPermission(Permission.LookupLists) || CheckPermission(Permission.SystemSettings);
                AddMenuItem(ref lst, Permission.LookupLists, group, PathToMenuName("lookupvalue"), contentPath + "lookupvalue");
                AddMenuItem(ref lst, Permission.SystemSettings, group, PathToMenuName("systemsetting"), contentPath + "systemsetting");


                // ----------------------------------------------------------------------------------------
                // Customize
                Customize_Load_Admin(contentPath, group, ref lst);

            }

            return lst;
        }

        // 2.1.4.0 (2021-8-13)
        partial void Customize_Load_Admin(string contentPath, string group, ref List<MenuItem> lst);


        // 1.9.3.0 (2018-5-30)
        // 2.1.3.0 (2021-6-3)    Fix Bug
        #region "IsResetPasswordMode"
        private bool IsResetPasswordMode()
        {
            bool ret = false;

            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    ret = ((rs._PasswordExpired || rs._PasswordReset || rs._FirstLogon) && rs._EnforcePasswordChange);
                }
            }
            catch (Exception ex) {

            }
            return ret;
        }
        #endregion


        // url path and menu item mapping
        #region "PathToMenuName"
        static public string PathToMenuName(string path)
        {
            string ret = "";

            switch (path.ToLower()) {

                // ---------------------------------------------------------------
                // Main
                case "policy":
                    ret = Resource.menu_Policies;
                    break;
                case "contact":
                    ret = Resource.menu_Contacts;
                    break;
                case "claim":
                    ret = Resource.menu_Claims;
                    break;
                case "product":
                    ret = Resource.menu_Products;
                    break;
                case "ddprocess":
                    ret = Resource.menu_DDProcess;
                    break;
                case "ccmapping":
                    ret = Resource.menu_CCM;
                    break;
                case "salesfileupload":
                    ret = Resource.menu_SalesFileUpload;
                    break;
                case "report":
                    ret = Resource.menu_WFC_Reports;
                    break;
                case "correspondence":
                case "individualcorrespondence":
                    ret = Resource.menu_WFC_Correspondences;
                    break;

                // ----------------------------------------------------------------
                // Billing
                case "execbilling":
                    ret = Resource.menu_ExecuteBilling;
                    break;
                case "postrecon":
                    ret = Resource.menu_PostRecon;
                    break;
                case "exportbillfile":
                    ret = Resource.menu_ExportBillFiles;
                    break;
                case "importreconfile":
                    ret = Resource.menu_ImportReconFiles;
                    break;
                case "alltransaction":
                    ret = Resource.menu_AllTransactions;
                    break;

                // -----------------------------------------------------------------
                // Admin
                case "usersetup":
                    ret = Resource.menu_UserSetup;
                    break;
                case "passwordreset":
                    ret = Resource.menu_PasswordReset;
                    break;
                case "scheduledtasklog":
                    ret = Resource.menu_ScheduledTasks;
                    break;
                case "lookupvalue":
                    ret = Resource.menu_LookupValueSetup;
                    break;
                case "systemsetting":
                    ret = Resource.menu_SystemSetting;
                    break;

            }
            Customize_PathToMenuName(path, ref ret);    // 2.0.7.0 (2019-6-5)
            return ret;
        }

        // 2.0.7.0 (2019-6-5)
        static partial void Customize_PathToMenuName(string path, ref string ret);
        #endregion


        #region "Utilities"
        // 1.9.1.0 (2018-4-10)    Add Insert after index
        private MenuItem AddMenuItem(ref List<MenuItem> lst, string edit_form, string group, string display, string href, string click = null, int index = -1)
        {
            MenuItem mi = null;
            bool permission = (string.IsNullOrWhiteSpace(edit_form)) ? true : CheckPermission(edit_form);
            if (permission && lst != null) {
                mi = new MenuItem { group = group, display = display, href = href, type = "m" };
                if (!string.IsNullOrWhiteSpace(click)) {
                    mi.click = click;
                }
                if (index < 0)
                    lst.Add(mi);
                else
                    lst.Insert(index, mi);
            }
            return mi;
        }

        // 1.9.1.0 (2018-4-10)    Add Insert after index
        private MenuItem AddSubMenuItem(ref List<MenuItem> lst, string group, string display, List<MenuItem> sub_lst, int index = -1)
        {
            MenuItem mi = null;
            if (lst != null) {
                mi = new MenuItem { group = group, display = display, type = "sm", children = sub_lst };
                if (index < 0)
                    lst.Add(mi);
                else
                    lst.Insert(index, mi);
            }
            return mi;
        }

        // 1.9.1.0 (2018-4-10)    Add Insert after index
        // 1.9.1.0 (2018-4-10)    Add href
        private void AddSeperator(ref List<MenuItem> lst, string group, string href = "#", int index = -1)
        {
            if (lst != null) {
                var mi = new MenuItem { group = group, type = "s", href = href };
                if (index < 0)
                    lst.Add(mi);
                else
                    lst.Insert(index, mi);
            }
        }
        #endregion

        #region "CheckPermission"
        private bool CheckPermission(string FormName, CRUD crud = CRUD.Read)
        {
            return SessionManager.CheckPermission(FormName, crud);
        }
        #endregion


    }
}