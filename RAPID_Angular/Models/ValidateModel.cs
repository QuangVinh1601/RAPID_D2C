using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using static RAPID_Angular.Helper.StoredProcedure_SV;

namespace RAPID_Angular.Models
{

    // 2.0.9.0 (2019-11-22)
    public partial class QueryModel<T>
    {
        public IOrderedQueryable<T> ioq { get; set; }
        public string query_text { get; set; }
    }

    public partial class ValidateModel<T1, T2>
    {
        public T1 rec1 { get; set; }
        public T2 rec2 { get; set; }
       
    }

    public partial class ValidateModel<T1, T2, T3>
    {
        public T1 rec1 { get; set; }
        public T2 rec2 { get; set; }
        public T3 rec3 { get; set; }
    }

    public partial class SaveModel<T1, T2>
    {
        public T1 rec1 { get; set; }            //   This is main record. For example, Scr_Contact 
        public T2 rec2 { get; set; }            //   This is optional record. For examle, Scr_Contact_ServiceRequest
    }

    public partial class SaveModel<T1, T2, T3>
    {
        public T1 rec1 { get; set; }            //   This is main record. For example, Scr_Policy 
        public T2 rec2 { get; set; }            //   This is optional record. For examle, Scr_Policy_ServiceRequest
        public T3 rec3 { get; set; }            //   This is extra record For example, IEnumerable<r2_PolicyRerate_Indv_CalculateResult>
    }

    public partial class SaveModel<T1, T2, T3, T4>
    {
        public T1 rec1 { get; set; }            //   This is main record. For example, Scr_Policy 
        public T2 rec2 { get; set; }            //   This is optional record. For examle, Scr_Policy_ServiceRequest
        public T3 rec3 { get; set; }            //   This is extra record For example, IEnumerable<r2_PolicyRerate_Indv_CalculateResult>
        public T4 rec4 { get; set; }
    }


    // 2.1.4.0 (2021-7-14)  not use localFilePath, and use fileName
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class ImportFileModel
    {
        public int proc_id { get; set; }
        //   public string localFilePath { get; set; }           // Full Local File Path of the file located at Web Server. For example, C:\inetpub\wwwroot\rapid\dev\Uploads\sfu.txt
        [StringLength(2550)]
        public string fileName { get; set; }                  // Only fileName
        public TaskParameterModel data { get; set; } = null;
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class TaskParameterModel
    {
        [StringLength(2550)]
        public string processType { get; set; }
        [StringLength(2550)]
        public string processingMethod { get; set; }
        public bool? allProcessingMethod { get; set; } = false;
        [StringLength(2550)]
        public string fileName { get; set; }
        public DateTime? date1 { get; set; }
        public DateTime? date2 { get; set; }

    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public class ProcessLogModel
    {
        [StringLength(2550)]
        public string proctype_arg { get; set; }
        [StringLength(2550)]
        public string status_arg { get; set; }
        [StringLength(2550)]
        public string proc_path { get; set; } = null;
        [StringLength(2550)]
        public string processing_method { get; set; } = null;
    }


    public partial class Options
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    // 2.0.8.0 (2019-7-10)
    public partial class AttachmentOptions
    {
        public string key { get; set; }
        public IEnumerable<string> values { get; set; }
    }


    public partial class GenericResult
    {
        public int id { get; set; }
        public string value { get; set; }
    }

    // 2.0.8.0 (2019-8-12)
    public partial class LOVResult
    {
        public int id { get; set; }
        public string value { get; set; }
        public string key { get; set; }
        public int? order { get; set; }
    }

    // For WFC Report
    public partial class ReportFileName
    {
        public string file_name { get; set; }
        public string file_name_full { get; set; }

    }


    public partial class ReportParameter
    {
        public string parameter_name { get; set; }
        public string prompt_text { get; set; }
        public string parameter_kind { get; set; }

        public IEnumerable<string> lst_values { get; set; }         // Change List of String
        public Object value { get; set; }                   // Change Object that can accept any of kind parameter

        public bool is_combobox { get; set; } = false;

    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class GenerateReportModel
    {
        public ReportFileName report { get; set; }
        public IEnumerable<ReportParameter> parameter { get; set; }
        public ReportOutputFormat format { get; set; }
        [StringLength(2550)]
        public string file_name { get; set; }
    }

    public partial class IndvCorrespondenceModel
    {
        public int id { get; set; }
        public string policy { get; set; }
        public string prod { get; set; }
        public string corr { get; set; }
       
    }

    // 1.9.2.0 (2018-5-3)
    public partial class ReinstatementModel
    {
        public int? policy_id { get; set; }
        public DateTime? reinstatement_date { get; set; }
        public DateTime? scheduled_bill_date { get; set; }
        public bool? premium_waived { get; set; } = false;
        public double? total_outstanding_amt { get; set; }
    }

    //--------------------------------------------------------------------------------
    // 1.9.5.0 (2018-6-12)

    public partial class PolicyModel
    {
        public int? id { get; set; } = null;
        [StringLength(50)]                                   // 2.2.2.0 (2022-1-27)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public string prod_code { get; set; } = null;
    }

    public partial class ContactModel
    {
        public int? id { get; set; } = null;
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class ProductModel
    {
        public int? id { get; set; } = null;
        [StringLength(2550)]
        public string prod_code { get; set; } = null;
    }

    public partial class ClaimModel
    {
        public int? id { get; set; } = null;
        public bool? related_case { get; set; } = null;
        public bool? newInsert { get; set; } = null;

    }

    // 2.1.4.0 (2021-7-23)      
    public partial class IndividualCorrespondenceModel
    {
        public int? id { get; set; } = null;
        //public string policy { get; set; } = null;
        //public string corr { get; set; } = null;
        //public string prod { get; set; } = null;
    }

    public partial class PasswordResetModel
    {
        public int? mode { get; set; } = null;
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class ParamModel
    {
        [StringLength(10000)]
        public string param { get; set; } = null;           // 2.1.5.0 (2021-8-19)

       // public string module { get; set; } = null;
    }

    public partial class UserSetupModel
    {
        public int? id { get; set; } = null;
    }

    // 2.2.1.0 (2021-11-4)     BugFix AltProvider
    public class LoginModel
    {
        public string LoginName { get; set; }
        public string Password { get; set; }
        public bool AltProvider { get; set; } = false;
    }

    // 2.1.3.0 (2021-6-25)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public class ParameterModel 
    {
        [StringLength(10000)]
        public string Parameter { get; set; }
    }


    public class LoginResultModel
    {
        public bool isOK { get; set; }
        public string ReturnUrl { get; set; }

        // 1.9.6.0 (2018-7-10)
        public ResponseMsg msg { get; set; } = null;
       
    }

    public partial class ResponseMsg
    {
        // 1.9.6.0 (2018-7-10)
        public string title { get; set; }
        public string icon { get; set; }
        public string content { get; set; }

        public string button1 { get; set; }
        public string style_btn1 { get; set; }
        public string clickAction1 { get; set; }
        public string clickOption1 { get; set; }

        public string button2 { get; set; }
        public string style_btn2 { get; set; }
        public string clickAction2 { get; set; }
        public string clickOption2 { get; set; }

    }

    // 2.0.8.0 (2019-7-17)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class SystemSettingModel
    {
        [StringLength(2550)]
        public string arg { get; set; }
    }

    
    // 2.1.1.0 (2020-9-21)
    public partial  class ValidateResult
    {
      //  public bool? isOK { get; set; } = true;
        public StringBuilder strErr { get; set; } = new StringBuilder();
        public bool bWarning { get; set; } = false;
        public bool bYesNo { get; set; } = false;
        public string button1 { get; set; } = Resources.Resource.btn_OK;
        public string button2 { get; set; } = null;
        public string clickAction1 { get; set; } = null;
        public string clickAction2 { get; set; } = null;
    }

    // 2.1.1.0 (2020-9-28)
    public partial class PolicyActivityInsertParams
    {
        public int? PolicyId { get; set; }
        public int? ContactId { get; set; }
        public int? ActivityType { get; set; }
        public string Field { get; set; } = null;
        public string OldValue { get; set; } = null;
        public string NewValue { get; set; } = null;
        public int? CreatedBy { get; set; }
        public DateTime? TransEffDate { get; set; }
        public double? CurrentPremium { get; set; } = 0.0;
        public int? ServiceRequestId { get; set; } = null;
        public string Description { get; set; } = null;
    }

    // 2.1.4.0 (2021-8-12)
    public partial class LoadImageResult
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public byte[] DocumentImage { get; set; }

    }

    // 2.1.5.0 (2021-8-27)
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public class LoadPartialViewModel
    {
        [StringLength(2550)]
        public string form { get; set; }
        [StringLength(2550)]
        public string controller { get; set; }
    }


    // 2.2.3.0 (2022-11-28)
    public partial class EncryptedStringModel
    {
        [StringLength(100000)]
        public string rec { get; set; }
    }
}