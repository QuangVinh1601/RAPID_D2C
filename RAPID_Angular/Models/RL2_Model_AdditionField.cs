using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Resources;

// Addition Fields inserted into existing RL2 Class
namespace RAPID_Angular.Models
{

    #region "Scr_DDProcess_StagingTable"
    // Missing PolicyId at original RecordSet
    public partial class Scr_DDProcess_StagingTable
    {
        public int? PolicyId { get; set; }
    }
    #endregion
    
    #region "Scr_Followup"
    public partial class Scr_Followup
    {
        public bool? Completed
        {
            get {
                return (Status_LookupKey == "IDX_FOLLOWUPSTATUS_COMPLETED");
            }
           
        }
    }
    #endregion

    #region "Scr_ClaimAssessment"
    public partial class Scr_ClaimAssessment
    {
        // ---------------------------------------------------------------------------
        // boolean values for radio buttons 
        public bool? rbNone
        {
            get
            {
                bool is_refunded = (IsRefundPremium.HasValue) ? IsRefundPremium.Value : false;
                bool is_deducted = (IsDeductedPremium.HasValue) ? IsDeductedPremium.Value : false;
                return !(is_refunded || is_deducted);
            }

        }

        public bool? rbDeductPrem
        {
            get
            {
                return (IsDeductedPremium.HasValue) ? IsDeductedPremium.Value : false;
            }

        }

        public bool? rbRefundPrem
        {
            get
            {
                return (IsRefundPremium.HasValue) ? IsRefundPremium.Value : false;
            }

        }

       

    }
    #endregion

    #region "Scr_SalesUpload_StagingTable"
    public partial class Scr_SalesUpload_StagingTable
    {
        public IEnumerable<Scr_SalesUpload_StagingTable> _children { get; set; } = null;
        public bool _isDelete { get; set; } = false;             // 1.9.5.0 (2018-6-1)
    }
    #endregion

    #region "Scr_CorrespondenceHistory"
    public partial class Scr_CorrespondenceHistory
    {
        public string FileExtension
        {
            // Don't Use Path.GetExtension , it will perform extremely slow when record size is large for Release Mode.
            get
            {
                int pos = this.FileName.LastIndexOf('.');
                string ext = this.FileName;
                if (pos > -1 && pos < ext.Length) {
                    ext = ext.Substring(pos, ext.Length - pos);
                }
                return ext;
            }
        }
    }
    #endregion

    #region "Scr_SystemSetting"
    public partial class Scr_SystemSetting
    {
        public bool isEdited { get; set; } = false;
    }
    #endregion

    #region "Scr_Reconciliation"
    public partial class Scr_Reconciliation
    {
        public string info_
        {
            get
            {
                return " (" + PolicyNumber + ", " + Resource.info_BillPeriod + ": " + string.Format("{0:MM/yyyy}", BillPeriod) + ")";
            }
        }
    }
    #endregion

    #region "Scr_LookupValue_Details"
    public partial class Scr_LookupValue_Details
    {
        public string CRUD { get; set; } = "u";     // default: u;  u/c/d;
    }
    #endregion

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "Scr_Users"
    public partial class Scr_Users
    {
        [StringLength(255)]              // 2022-3-13
        public string AuthText_
        {
            get {
                string ret = string.Empty;
                if (AuthMode_.HasValue) {
                    switch ((AuthenticationMode)AuthMode_.Value) {
                        case AuthenticationMode.None:
                            ret = AuthMode_DisplayText.BuiltIn;
                            break;
                        case AuthenticationMode.Forms_SQLMember:
                            ret = AuthMode_DisplayText.SQLProvider;
                            break;
                        case AuthenticationMode.Forms_ADMember:
                            ret = AuthMode_DisplayText.ADProvider;
                            break;
                        case AuthenticationMode.Windows:
                            ret = AuthMode_DisplayText.WindowsAuth;
                            break;
                    }
                }
                return ret;
            }
        }

        public bool AuthBuiltInAcc_
        {
            get {
                bool ret = false;
                if (AuthMode_.HasValue) {
                    ret = ((AuthenticationMode)AuthMode_.Value == AuthenticationMode.None) ? true : false;
                }
                return ret;
            }
        }

        public DateTime? Local_LastPasswordChangedDate
        {
            get {
                DateTime? ret = null;
                if (LastPasswordChangedDate.HasValue) {
                    ret = LastPasswordChangedDate.Value.ToLocalTime();
                }
                return ret;
            }
        }


        public DateTime? Local_LastLoginDate
        {
            get {
                DateTime? ret = null;
                if (LastLoginDate.HasValue) {
                    ret = LastLoginDate.Value.ToLocalTime();
                }
                return ret;
            }
        }
    }
    #endregion

    #region "Scr_User_Permission"
    public partial class Scr_User_Permission
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "Scr_User_Role"
    public partial class Scr_User_Role
    {
        [StringLength(20)]              // 2022-3-13
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u/d;
        public int? RoleId_Org { get; set; } = null;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    #region "Scr_User_Correspondence"
    public partial class Scr_User_Correspondence
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    #region "Scr_User_Report"
    public partial class Scr_User_Report
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "Scr_Role_Permission"
    public partial class Scr_Role_Permission
    {
        [StringLength(10)]
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    #region "Scr_Role_Correspondence"
    public partial class Scr_Role_Correspondence
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.1.0 (2018-4-10)
    #region "Scr_Role_Report"
    public partial class Scr_Role_Report
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u;
    }
    #endregion

    // 1.9.2.0 (2018-5-10)
    #region "Scr_PolicyBilling_PaidDebit"
    public partial class Scr_PolicyBilling_PaidDebit
    {
        public bool? IsRefunded { get; set; } = false;
        public double? ActualAmount { get; set; } = 0.0;
    }
    #endregion

    // 1.9.8.0 (2018-8-3)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "Scr_Policy"
    public partial class Scr_Policy
    {
        [StringLength(9000)]
        public string _pv_status_lk
        {
            get
            {
                return Status_LookupKey;
            }
        }
    }
    #endregion

    // 2.0.8.0 (2019-7-11)   Add Clone Method
    #region "Scr_PolicyAttachment"
    public partial class Scr_PolicyAttachment : ICloneable
    {
        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    #endregion

    // 2.0.8.0 (2019-7-11)   Add Clone Method
    #region "Scr_Contact_Attachment"
    public partial class Scr_Contact_Attachment : ICloneable
    {
        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    #endregion

    // 2.0.8.0 (2019-7-11)   Add Clone Method
    #region "Scr_ClaimAttachment"
    public partial class Scr_ClaimAttachment : ICloneable
    {
        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    #endregion

}

