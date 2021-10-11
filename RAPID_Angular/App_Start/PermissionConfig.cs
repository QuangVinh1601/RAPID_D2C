using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// 2.1.4.0 (2021-7-22)
namespace RAPID_Angular
{
    public partial class PermissionConfig
    {
        public static void LoadData(List<PermissionData> lst) 
        {
            var data = new List<PermissionData> { 

                // Policy
                new PermissionData( Permission.Policy, "changebenefitlevel", CRUD.Update ),
                new PermissionData( Permission.Policy, "changepolicystatus", CRUD.Update ),
                new PermissionData( Permission.Policy, "changeplandetails", CRUD.Update ),
                new PermissionData( Permission.Policy, "cancelchangeplan", CRUD.Update ),
                new PermissionData( Permission.Policy, "checkcorrespondence", CRUD.Update, Permission.WFC_Correspondences ),
                new PermissionData( Permission.Policy_Beneficiary, "grpedit", CRUD.Update ),
                new PermissionData( Permission.Policy_Beneficiary, "grpterminate", CRUD.Update ),
                new PermissionData( Permission.Policy_Beneficiary, "validategrpedit", CRUD.Update ),
                new PermissionData( Permission.Policy_Billing, "void", CRUD.Update ),
                new PermissionData( Permission.Policy_Insured, "grpmodifyinsured", CRUD.Update ),
                new PermissionData( Permission.Policy_Insured, "addinsured", CRUD.Create ),
                new PermissionData( Permission.Policy_Insured, "removeinsured", CRUD.Delete),
                //new PermissionData( Permission.Policy_Attachment, "validateuploadfile", CRUD.Create),
                new PermissionData( Permission.Policy_Attachment, "get_emailinfo", CRUD.Update, Permission.Policy_Attachment_SendEmail),
                new PermissionData( Permission.Policy_Attachment, "send_email", CRUD.Update, Permission.Policy_Attachment_SendEmail),
                new PermissionData( Permission.Policy, "sendsms", CRUD.Update),
                new PermissionData( Permission.Policy, "generatecorrespondence", CRUD.Update ),         // 2.2.0.0 (2021-9-17)

                // Correspondence
                new PermissionData( Permission.WFC_Correspondences, "generatecorrespondence", CRUD.Update ),
                new PermissionData( Permission.WFC_Correspondences, "clearcorrespondencehistory", CRUD.Update ),

                // Report
                new PermissionData( Permission.WFC_Reports, "generatereport", CRUD.Update ),
                new PermissionData( Permission.WFC_Reports, "getoutputfilename", CRUD.Update ),
                new PermissionData( Permission.WFC_Reports, "getparameters", CRUD.Update ),
                new PermissionData( Permission.WFC_Reports, "getsetting", CRUD.Update ),

                // Sales File Upload
                new PermissionData( Permission.SalesFileUpload, "transfer", CRUD.Update ),
                new PermissionData( Permission.SalesFileUpload, "salesrecordupload", CRUD.Update ),
                new PermissionData( Permission.SalesFileUpload, "salesfileimport", CRUD.Update ),
                new PermissionData( Permission.SalesFileUpload, "salesrecorddelete", CRUD.Delete ),
                
                // Exec Billing
                new PermissionData( Permission.Execute_Billing, "doexec", CRUD.Update ),

                // Post Recon
                new PermissionData( Permission.Post_Recon, "doexec", CRUD.Update ),

                // Export Bill File
                //new PermissionData( Permission.Export_BillFile , "exportfile", CRUD.Update),

                // Import Recon File
                //new PermissionData( Permission.Import_ReconFile , "importfile", CRUD.Update),

                // Reset Password
                //new PermissionData( Permission.PasswordReset, "getuserinfo", CRUD.Update ),
                //new PermissionData( Permission.PasswordReset, "changepassword", CRUD.Update ),

                // User Module
                new PermissionData( Permission.UserSetup, "newrecord", CRUD.Create ),
                new PermissionData( Permission.UserSetup, "newrole", CRUD.Create ),
                new PermissionData( Permission.UserSetup, "newmember", CRUD.Create ),
                new PermissionData( Permission.UserSetup, "addnew_member", CRUD.Create ),
                new PermissionData( Permission.UserSetup, "validateaddnew_member", CRUD.Create ),
                new PermissionData( Permission.UserSetup, "getpermissionsfromrole", CRUD.Create ),

                new PermissionData( Permission.UserSetup, "delete_member", CRUD.Delete ),

                new PermissionData( Permission.UserSetup, "updatecorrespondencesreports", CRUD.Create ),

                new PermissionData( Permission.UserSetup, "unlockaccount", CRUD.Update ),
                new PermissionData( Permission.UserSetup, "resetdefaultpassword", CRUD.Update ),
                new PermissionData( Permission.UserSetup, "queryemailaddress", CRUD.Update ),
                new PermissionData( Permission.UserSetup, "queryaduser", CRUD.Update ),
            };

            Customize_LoadData(data);           // 2.2.0 (2021-9-17)

            lst.AddRange(data);


        }

        static partial void Customize_LoadData(List<PermissionData> data);
    }
    
    
    public partial class PermissionData
    {
        public string form_name { get; set; }
        public string form_name_act { get; set; }
        public string path { get; set; }
        public CRUD crud { get; set; }

        public PermissionData(string form_name, string path, CRUD crud, string form_name_act = null ) 
        {
            this.form_name = form_name;
            this.form_name_act = (string.IsNullOrEmpty(form_name_act)) ? form_name : form_name_act;
            this.path = path;
            this.crud = crud;
        }
    }
}