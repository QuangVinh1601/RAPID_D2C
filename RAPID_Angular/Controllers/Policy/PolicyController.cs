using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
 
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System.Web.Http;
using System.Net;
using System.Dynamic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Data.Entity;
using System.Diagnostics;
using System.Data.SqlClient;
using Microsoft.Security.Application;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]     // 2.1.4.0 (2021-7-21)
    public partial class PolicyController : RapidBaseController
    {
        static public string[] bplac_clients = { "bpi-pl", "bplac_citi", "philam" };        // 2.2.1.0 (2021-11-6)

        // 1.9.5.0 (2018-6-12)  Use PolicyModel as input parameter
        // 2.2.2.0 (2022-1-27)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(PolicyModel model)
        {
            // 2.2.2.0 (2022-1-27)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            // 1.9.5.0 (2018-6-12)  Handle Customize Task (if exists) before loading index page.
            dynamic reminder = null;
            Customize_Initialize(model, ref reminder);

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "policy";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = (reminder != null) ? JSON_to_BASE64(reminder) : LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                ViewBag.PartialViews = tab_lst.Select(c => c.pane);
            }


            // Search Records if id or prod_code is set
            if (model.id.HasValue) {
                // Save Search Query by PolicyId
                var par = new SimpleSearchModel()
                {
                    page_num = 1,
                    type = "DoubleOrInt32",
                    field = "PolicyId",
                    parameter = model.id.ToString(),
                    display_field = SearchField.StringRemoveColon(Resource.lbl_PolicyId),
                    display_parameter = model.id.ToString()
                };
                SaveSearchQuery_SimpleSearch(Entities.Policy, par);
            }
            else {
                if (!string.IsNullOrEmpty(model.prod_code)) {
                    // Save Search Query by ProductCode
                    var par = new SimpleSearchModel()
                    {
                        page_num = 1,
                        type = "String",
                        field = "ProductCode",
                        parameter = model.prod_code,
                        display_field = SearchField.StringRemoveColon(Resource.lbl_ProductCode),
                        display_parameter = model.prod_code
                    };
                    SaveSearchQuery_SimpleSearch(Entities.Policy, par);
                }
            }


            return View();
        }

        partial void Customize_Initialize(PolicyModel model, ref dynamic reminder);

        // 2.1.3.0 (2021-6-23)
        private string JSON_to_BASE64(string json_str) 
        {
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }


        #region  "Data Action"

        #region "LOV"
        private dynamic Load_LOV(List<Scr_Policy> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Policy(items);
        }
        #endregion

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Policy()), JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.3.0 (2022-8-31)      AppScan Fix: API Mass Assignment
        // 2.2.3.0 (2022-9-6)       Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(PageModel data)
        {
            // 2.2.3.0 (2022-9-6)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<PageModel>();

                if (!data.id.HasValue || data.id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                // Find whenever there is saved search query before
                var das = LoadSearchQuery(Entities.Policy);
                if (das != null) {
                    switch (das.FetchDataMode) {
                        case FetchDataModes.AllRecords:
                            return AllRecords_Data(data.id);
                        case FetchDataModes.SimpleSearch:
                            var sp = das.SearchParameters.FirstOrDefault();
                            var par = new SimpleSearchModel() {
                                page_num = data.id,
                                type = sp.type,
                                field = sp.field,
                                parameter = sp.parameter,
                                display_field = sp.display_field,
                                display_parameter = sp.display_parameter
                            };
                            return SimpleSearch_Data(par, false);
                        case FetchDataModes.AdvancedSearch:
                            return _AdvancedSearch_Data(
                                new AdvancedSearchModel() {
                                    par = das.SearchParameters,
                                    page_num = data.id,
                                    bSaveRequest = false
                                });
                        default:
                            return AllRecords_Data(data.id);
                    }
                }
                else {
                    return AllRecords_Data(data.id);
                }
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion
      

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1)
        {
            try {
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.Policy);

                // Screen Data
                dynamic data = null;
                int? count = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> query = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        IOrderedQueryable<Scr_Policy> ioq = query;
                        ioq = ioq.OrderBy(c => c.PolicyId);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("AccountNumPrev", typeof(string), null, true, "AccountNum"));     // Copy Value from AccountNum

                        data = GetQueryData(ioq, page_num.Value, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                var scr = new {
                    paging = Paging.Calc(page_num.Value, count.Value),
                    data = data,
                    qry = Resource.tooltip_AllRecords
                };
                dynamic lov = Load_LOV(data);
                dynamic result = TypeMerger.Merger.Merge(scr, lov);

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            } catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SimpleSearch_Mode"
        [ValidateFormToken]
        public ActionResult SimpleSearch_Data(SimpleSearchModel par, bool bSaveRequest = true)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // Convert DateTime
                if (par.type == "DateTime") {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }

                if (bSaveRequest) {
                    // Save Hit Count
                    SaveHitCount(new Scr_Policy(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.Policy, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.Policy, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                dynamic data = null;
                int? count = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> query = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        IOrderedQueryable<Scr_Policy> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                        ioq = ioq.OrderBy(c => c.PolicyId);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("AccountNumPrev", typeof(string), null, true, "AccountNum"));     // Copy Value from AccountNum

                        data = GetQueryData(ioq, page_num, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                var scr = new
                {
                    paging = Paging.Calc(page_num, count.Value),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };
                dynamic lov = Load_LOV(data);
                dynamic result = TypeMerger.Merger.Merge(scr, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        #endregion

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AdvancedSearch_Mode"
        [ValidateFormToken]
        public ActionResult AdvancedSearch_Count(AdvancedSearchModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return _AdvancedSearch_Count(model);
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult AdvancedSearch_Data(AdvancedSearchModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return _AdvancedSearch_Data(model);
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        private ActionResult _AdvancedSearch_Count(AdvancedSearchModel model)
        {
            ContentResult result = null;
            try {
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> query = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        IOrderedQueryable<Scr_Policy> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                        result = GetQueryCount_ContentResult(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }
            } catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            return result;
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        private ActionResult _AdvancedSearch_Data(AdvancedSearchModel model)
        {
            
            try {
                if (model.bSaveRequest.Value) {
                    // Save Hit Count
                    foreach (SearchParameter p in model.par) {
                        SaveHitCount(new Scr_Policy(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.Policy, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.Policy, model.par.ToList());
                }

                // Screen Data
                dynamic data = null;
                int? count = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> query = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        IOrderedQueryable<Scr_Policy> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                        ioq = ioq.OrderBy(c => c.PolicyId);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("AccountNumPrev", typeof(string), null, true, "AccountNum"));     // Copy Value from AccountNum

                        data = GetQueryData(ioq, model.page_num.Value, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }


                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count.Value),
                    data = data,
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
                };
                dynamic lov = Load_LOV(data);
                dynamic result = TypeMerger.Merger.Merge(scr, lov);

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            } catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        #endregion

        #endregion

        #region "LoadConfig"
        // 1.9.2.0  (2018-4-19)  System Configuration (ServiceRequest_CancelDisable, ServiceRequest_CallerName)
        // 1.9.2.0  (2018-5-4)   Add permission for Policy: Reinstatement: Calculation
        // 2.0.7.0  (2019-6-3)   Add Reinstatement PreCalc DgcInfo
        // 2.0.12.0 (2020-4-7)   Add permission for Policy: Reinstatement - Processing
        // 2.1.1.0  (2020-9-17)  Add Policy_Attachment_SendEmail
        // 2.1.1.0  (2020-10-21) Add Policy Attachment Use PDF Viewer
        // 2.1.3.0  (2021-4-21)  Add ChangePlanOption
        // 2.1.3.0  (2021-6-23)  Output BASE64
        public override dynamic LoadConfig()
        {


            var lv = new LOV_Entities();
            var type = lv.LOV_ServiceType.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICETYPE_POLICYENQUIRY").Select(c => c.ServiceType).FirstOrDefault();
            var subtype_benf = lv.LOV_ServiceSubType
                                      .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_BENEFICIARYUPDATE")
                                      .Select(c => c.ServiceSubType)
                                      .FirstOrDefault();
            //var subtype_acct_update = lv.LOV_ServiceSubType
            //                          .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_ACCOUNTUPDATE")
            //                          .Select(c => c.ServiceSubType)
            //                          .FirstOrDefault();


            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.Policy);

            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();

            // Search
            var exclude_lst = new List<string>();
            exclude_lst.Add("_pv_status_lk");                   // 2.0.1.0 (2018-8-16)
            var rename_lst = new List<RenameDisplayNameModel>();
            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var search = LoadEntity_DataField(new Scr_Policy(), exclude_lst.ToArray(), rename_lst);         // 1.9.2.0 (2018-4-30)

            // Service Request Type and SubType Default
            var sr = new { type = type };

            // Insured and Beneficiary
            var pol_insured = new
            {
                dgc = PolicyInsuredController.LoadDgcInfo(),
                cxtMnu = PolicyInsuredController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.Policy_Insured),
                sr = sr

            };


            var pol_beneficiary = new
            {
                dgc = PolicyBeneficiaryController.LoadDgcInfo(),
                cxtMnu = PolicyBeneficiaryController.LoadCxtMenu(),
                dgc_grp = PolicyBeneficiaryController.LoadDgcInfo_Grp(),
                perm = SessionManager.LoadPermission(Permission.Policy_Beneficiary),
                sr = new
                {
                    type = type,
                    subtype = subtype_benf
                }

            };


            // Benefit
            var pol_ben = new
            {
                dgc = PolicyBenefitController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_Benefit)

            };


            // Billing
            var pol_billing = new
            {
                dgc = PolicyBillingController.LoadDgcInfo(),
                cxtMnu = PolicyBillingController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.Policy_Billing)

            };


            var pol_takaful = new
            {
                dgc = PolicyTakafulController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_Billing, "Policy: Billing_TakafulAllocation")

            };


            // Transaction
            var pol_transaction = new
            {
                dgc = PolicyTransactionController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_Transaction)

            };


            // DD Process
            var pol_dd = new
            {
                dgc = PolicyDirectDebitProcessController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_DDProcess),
                cxtMnu = PolicyDirectDebitProcessController.LoadCxtMenu()

            };

            // Customer Service
            var pol_csr = new
            {
                dgc = PolicyServiceRequestsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_ServiceRequest),
                cxtMnu = PolicyServiceRequestsController.LoadCxtMenu()
            };


            // Activities
            var pol_actv = new
            {
                dgc = PolicyActivityController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_Activity)

            };

           
            // Attachment
            var pol_att = new
            {
                dgc = PolicyAttachmentController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_Attachment),
                cxtMnu = PolicyAttachmentController.LoadCxtMenu()
            };


         
            // Claims
            var pol_claim = new
            {
                dgc = PolicyClaimController.LoadDgcInfo(),
                cxtMnu = PolicyClaimController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.Policy_Claim)

            };




            dynamic children = new
            {
                partial_ben = pol_ben,
                partial_insured = pol_insured,
                partial_beneficiary = pol_beneficiary,
                partial_billing = pol_billing,
                partial_takaful = pol_takaful,
                partial_transaction = pol_transaction,
                partial_dd = pol_dd,
                partial_actv = pol_actv,
                partial_att = pol_att ,
                partial_claim = pol_claim,
                partial_csr = pol_csr,

            };
            Customize_LoadConfig_Children(ref children);


            // 1.9.2.0 (2018-4-19)  System Configuration (ServiceRequest_CancelDisable, ServiceRequest_CallerName, Beneficiary_CNS_ShowAddNew)
            // System Configuration
            // 2.1.1.0  (2020-10-21) Add Policy Attachment Use PDF Viewer
            bool att_pdf_viewer = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentUsePDFViewer" && c.ControlValue == "1");
            // 2.1.3.0  (2021-4-21)  Add ChangePlanOption
            string chg_plan_opt = null;
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "ChangePlanOption")) {
                chg_plan_opt = lv.LOV_SystemConfiguration.Where(c => c.Argument == "ChangePlanOption").FirstOrDefault().ControlValue;
            }

            dynamic syscfg = new {

                servicerequest_canceldisable = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CancelDisable" && c.ControlValue == "1"),
                servicerequest_callername = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CallerName" && c.ControlValue == "1"),

                claimnumber_manualinput = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ClaimNumber_ManualInput" && c.ControlValue == "1"),
                benef_grpmode = lv.LOV_SystemConfiguration.Any(c => c.Argument == "Beneficiary_GroupUpdate" && c.ControlValue == "1"),
                paymentfreq_readonly = lv.LOV_SystemConfiguration.Any(c => c.Argument == "Policy_PaymentFreq_ReadOnly" && c.ControlValue == "1"),
                benefitlevel_readonly = lv.LOV_SystemConfiguration.Any(c => c.Argument == "Policy_BenefitLevel_ReadOnly" && c.ControlValue == "1"),

                // 2.0.2.0 (2018-8-29)  ControlValue = 1 (Default)
                prodcode_readonly = !lv.LOV_SystemConfiguration.Any(c => c.Argument == "Policy_ProdCode_ReadOnly" && c.ControlValue == "0"),

                // 1.9.7.0 (2018-7-24) 
                refund_by_paid_debit = lv.LOV_SystemConfiguration.Any(c => c.Argument == "OperatingBilling_RefundPaidDebit" && c.ControlValue == "1"),

                // 1.9.2.0 (2018-5-4) This one is tricky
                benef_cns_show_addnew = !lv.LOV_SystemConfiguration.Any(c => c.Argument == "Beneficiary_CNS_ShowAddNew" && c.ControlValue == "0"),

                // 2.0.8.0 (2019-7-11)
                att_multi_file = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentMultiFile" && c.ControlValue == "1"),

                // 2.1.1.0 (2020-9-22)
                att_not_dl = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentNotAllowDL" && c.ControlValue == "1"),

                // 2.1.1.0 (2020-10-21)
                att_pdf_viewer = att_pdf_viewer,

                // 2.1.3.0 (2021-4-21)
                chg_plan_opt = chg_plan_opt,

                // 2.1.3.0 (2021-4-26)
                insured_grpmode = lv.LOV_SystemConfiguration.Any(c => c.Argument == "Insured_GroupUpdate" && c.ControlValue == "1")


            };
            Customize_LoadConfig_SysCfg(ref syscfg);            // 1.9.3.0 (2018-5-28)


            // 2.1.1.0 (2020-10-21)
            dynamic permAttSendEmail = (att_pdf_viewer) ? SessionManager.LoadPermission(Permission.Policy_Attachment_SendEmail) : 
                                                          SessionManager.LoadPermission(Permission.Policy_Attachment);


            dynamic result = new
            {
                
                syscfg = syscfg,

                sr = sr,
                perm = perm,
                permCorr = SessionManager.LoadPermission(Permission.WFC_Correspondences, "WFC_CorrespondenceGenerate"),     // For Print Hyperlink
                permReins = SessionManager.LoadPermission(Permission.Policy_Reinstatement_Calc),                            // 1.9.2.0
                permReinsProc = SessionManager.LoadPermission(Permission.Policy_Reinstatement_Proc),                        // 2.0.12.0
                permLapseToInforce = SessionManager.LoadPermission(Permission.Policy_Lapse_To_Inforce),                     // 2.0.12.0
                permCnt = SessionManager.LoadPermission(Permission.Contact),                                                // 1.9.2.0
                permAttSendEmail = permAttSendEmail,                                                                        // 2.1.1.0
                permEmpInfo = SessionManager.LoadPermission(Permission.Employee_Info),                                      // 2.1.1.0
                rsx = LoadRsx(),
                tab = tab,
                dgc = dgc,
                dgc_reins = ReinsLoadDgcInfo(),                                                                             // 2.0.7.0
                children = children,
                search = search
                
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);

        }

        partial void Customize_LoadConfig_SysCfg(ref object syscfg);

        partial void Customize_LoadConfig_Children(ref object children);

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.Policy);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_ProductCode , binding="ProductCode", width="100", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_PolicyHolderName, binding="PolicyHolderName", width="300", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_AccountNumber, binding="AccountNum", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_EffectiveDate, binding="EffectiveDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_PolicyStatus, binding="Status", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=10, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 1.9.2.0 (2018-4-27)

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Product)) {
                var col = dgci.Where(c => c.binding == "ProductCode").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "PolicyHolderName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 1.9.2.0 (2018-4-27)
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "Load Tab Info"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_Policy();
        }
        #endregion

        // 1.9.2.0 (2018-5-3)   Add msg_msg_ReinstatementPreCalculation
        // 2.1.3.0 (2021-4-27)
        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            var lv = new LOV_Entities();
            dynamic pol = new
            {
                msg_msg_ReinstatementPreCalculation = Resource.msg_msg_ReinstatementPreCalculation,
                status_reinstate = lv.LOV_PolicyStatus.Where(c => c.LookupKey == "IDX_POLICYSTATUS_REINSTATE").Select(c => c.LookupValue).FirstOrDefault(),
                str_Add_Removed_Insured_Person_Count = Resource.str_Add_Removed_Insured_Person_Count
            };
            rsx = TypeMerger.Merger.Merge(rsx, pol);


            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region "Update"
        //  ---------------------------------------------------------------------------
        //  Validation  Options

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Policy, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            bool isOK = true;
            bool isAccOK = true;
            bool isRefundRemind = false;
            var strErr = new StringBuilder();
            string strTitle = string.Empty;

            // 0. Decrypt record
            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);
            if (isOK) {
                // 2. Validate Account Number
                isOK = ValidateAccountNumber(data.rec1, data.rec2, ref strErr);
                isAccOK = isOK;
                // 3. Validate Cancel Refund (if only set following options)
                if (isOK) {
                    try {
                        string prev_status = data.rec2.Where(c => c.key == "status_prev").Select(c => c.value).FirstOrDefault();
                        string prev_status_lk = data.rec2.Where(c => c.key == "status_lk_prev").Select(c => c.value).FirstOrDefault();
                        string cancel_refund = data.rec2.Where(c => c.key == "cancel_refund").Select(c => c.value).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(cancel_refund) && !string.IsNullOrWhiteSpace(prev_status) && !string.IsNullOrWhiteSpace(prev_status_lk)) {   // 2.2.2.0 (2022-4-25)
                            if (cancel_refund.ToLower() == "true")
                               isRefundRemind = Validate_CancelRefund(data.rec1, prev_status, prev_status_lk, ref strTitle, ref strErr);
                        }
                    }
                    catch {

                    }
                }
            }

            // 4.0 Encrypt Record
            DoEncryptTextField(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                isRefundRemind = isRefundRemind,
                rec = data.rec1                // Return Policy Record that may have some values changed
            };

            if (!isOK) {
                string title = (!isAccOK) ? Resource.msg_title_Invalid_AccountNum : Resource.msg_title_Invalid_Policy;
                string msg = strErr.ToString();

                // 2.1.4.0 (2021-6-7) Validation Error Log
                LogFile_WriteValidationError(Permission.Policy, GetMethodName(), data.rec1.PolicyId, msg);


                // --------------------------------------------------------------------
                dynamic dlg = new
                { 
                    title = title,
                    icon = (!isAccOK) ? "warning" : "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            else if (isOK && isRefundRemind) {

                dynamic reminder = new
                {
                   
                    icon = "warning",
                    title = strTitle,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, reminder);


            }
           
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        // 1.9.2.0 (2018-5-4)       Add rec4: ReinstatementModel
        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Policy, Scr_PolicyServiceRequest, IEnumerable<PolicyRerateIndvCalculateResult>, ReinstatementModel> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            bool isOK = true;
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {

                        var rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 0) Decrypt record
                        DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection

                        int? newSRId = null;

                        // 1) Save Service Request (if exists)
                        if (data.rec2 != null) {

                            db.Scr_PolicyServiceRequest.Add(data.rec2);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.ServiceRequestId != 0) {
                                newSRId = data.rec2.ServiceRequestId;
                            }
                        }

                        // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
                        // 2) Update LastEndorsementDate and UpdateIndividualPremiums 
                        if (data.rec3 != null) {
                            UpdateIndividualPremiums(db, data.rec1, data.rec3, rs._UserId.Value);
                        }


                        // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
                        // 3) Additional Data Update per project
                        Customize_Update(db, data);


                        // 4) Save Policy
                        // If newSRId has value , it should update this to @ServiceRequestId when save Policy.
                        // Of course, not all version has ServiceRequestId_ value in Scr_Policy.
                        PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null && newSRId.HasValue) {
                            pi.SetValue(data.rec1, newSRId, null);
                        }
                        // Updated By 
                        data.rec1.UpdatedBy = rs._UserName;


                        // Save Changes
                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                        db.Entry(data.rec1).State = EntityState.Modified;
                        db.SaveChanges();

                        // 2.0.8.0 (2019-7-26)
                        // 5) Additional Data Update per project  after issuing r2_Policy_Update()
                        Customize_Update_AfterSave(db, data);


                        // Commit all Transactions
                        tx.Commit();


                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }



            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {

                // 2.1.4.0 (2021-6-7) Validation Error Log
                LogFile_WriteValidationError(Permission.Policy, GetMethodName(), data.rec1.PolicyId, msg);


                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Policy,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 1.9.2.0 (2018-5-4)
        // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
        partial void Customize_Update(RL2_Entities db, SaveModel<Scr_Policy, Scr_PolicyServiceRequest, IEnumerable<PolicyRerateIndvCalculateResult>, ReinstatementModel> data);

        // 2.0.8.0 (2019-7-26)
        partial void Customize_Update_AfterSave(RL2_Entities db, SaveModel<Scr_Policy, Scr_PolicyServiceRequest, IEnumerable<PolicyRerateIndvCalculateResult>, ReinstatementModel> data);

        #endregion

        #region "ReCalculatePremium"

        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.3.0 (2022-12-10)     AppScan Fix: API Mass Assignment
        // 2.2.3.0 (2022-12-10)     AppScan Fix: Blind XPath Injection
        // 2.2.4.0 (2023-05-03)     Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ReCalculatePremium([Bind(Include = "rec")] EncryptedStringModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<EncryptedStringModel>();

                
                // 2.2.3.0 (2022-12-10)   
                // 2.2.4.0 (2023-05-03)   Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()
                var cjs = new CryptoJS();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var json_text = cjs.OpenSSLDecrypt(model.rec, rs._JWT_Secret);
                var data = JsonConvert.DeserializeObject<ValidateModel<Scr_Policy, IEnumerable<Options>>>(
                                    json_text,
                                    new JsonSerializerSettings {
                                        DateFormatHandling = DateFormatHandling.IsoDateFormat,
                                        DateTimeZoneHandling = DateTimeZoneHandling.Local,
                                        DateParseHandling = DateParseHandling.DateTimeOffset
                                    }
                                );

                bool isOK = true;
                string err_msg = string.Empty;

                DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Changed Value from Policy
                dynamic new_values = null;

                // Do ReCalculatePremium
                IEnumerable<PolicyRerateIndvCalculateResult> lst_prem = null;
                var pol_rerate = ReCalculatePremium(data.rec1, ref err_msg);
                if (pol_rerate != null) {
                    var pol = GetPolicy(data.rec1.PolicyId, false);     // 2.2.3.0 (2022-12-10)
                    lst_prem = pol_rerate.lst_insured;
                    new_values = new {
                        changed = pol_rerate.prems,
                        eff = ReCalcEffective(pol)                      // 2.2.3.0 (2022-12-10)
                    };
                }
                else {
                    isOK = false;           // Fail
                }

                // Output Result 
                dynamic result = new {
                    isOK = isOK
                };
                if (isOK) {
                    result = TypeMerger.Merger.Merge(result, new_values);
                    dynamic lst = new { lst_prem = lst_prem };
                    result = TypeMerger.Merger.Merge(result, lst);
                }
                else {

                    // 2.1.4.0 (2021-6-7) Validation Error Log
                    LogFile_WriteValidationError(Permission.Policy, GetMethodName(), data.rec1.PolicyId, err_msg);

                    dynamic fail_result = new {
                        title = Resource.msg_title_InvalidPremiumCalc,
                        icon = "error",
                        content = TextToHtml(err_msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, fail_result);
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }


        // Shared with PolicyInsuredController
        // 2.0.5.0 (2019-1-31)      Support Commit/Rollback
        // 2.2.1.0 (2021-10-13)     VeraCode Fix:  SQL Injection
        // 2.2.1.0 (2021-11-6)      VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
        static public PolicyRerateResult ReCalculatePremium(Scr_Policy pol, ref string strErr, RL2_Entities db = null)
        {
            PolicyRerateResult result = null;

            if (db == null) {
                db = new RL2_Entities();
            }

            // 2.2.1.0 (2021-10-13)     VeraCode Fix:  SQL Injection
            // Calculate Individual Premium
            var lv = new LOV_Entities();

            // Product
            int product_id = db.Scr_Product.Where(c => c.ProductCode == pol.ProductCode).Select(c => c.ProductId).FirstOrDefault();

            // Coverage
            int coverage_id = lv.LOV_CoverCode.Where(c => c.LookupValue == pol.Coverage).Select(c => c.LookupId).FirstOrDefault();

            // Payment Freq
            int paymentfreq_id = lv.LOV_CoverDuration.Where(c => c.LookupValue == pol.PaymentFrequency).Select(c => c.LookupId).FirstOrDefault();

            // Benefit Level
            int benefitlevel_id = lv.LOV_BenefitLevel.Where(c => c.BenefitLevel == pol.BenefitLevel && c.ProductCode == pol.ProductCode).Select(c => c.BenefitLevelId).FirstOrDefault();

            var tp = new PolicyRerateIndvCalculateParameter
            {
                PolicyId = pol.PolicyId,
                ProductId = product_id,
                Coverage = coverage_id,
                PaymentFreq = paymentfreq_id,
                BenefitLevel = benefitlevel_id
            };
            const string sql = "[r2_PolicyRerate_Indv_Calculate] @PolicyId = @PolicyId_P, @ProductId = @ProductId_P, @Coverage = @Coverage_P, @PaymentFreq = @PaymentFreq_P, @BenefitLevel = @BenefitLevel_P";
            var prems = db.Database.SqlQuery<PolicyRerateIndvCalculateResult>(sql, ConvertSQLParams(tp).ToArray());
            List<PolicyRerateIndvCalculateResult> lst_prem = null;
            if (prems != null) {
                lst_prem = prems.Where(c => c.NetPremium.HasValue && !c.TerminationDate.HasValue && c.PolicyContactsId > 0).ToList();
                if (lst_prem.Any(r => Convert.ToDouble(r.NetPremium.Value) < 0.0)) {

                    // 2.2.1.0 (2021-10-13)     VeraCode Fix:  SQL Injection
                    // Error
                    var rec = lst_prem.Where(r => Convert.ToDouble(r.NetPremium.Value) < 0.0).FirstOrDefault();
                    int err = Convert.ToInt32(rec.NetPremium.Value);
                    string insure_type = lv.LOV_InsuredType.Where(c => c.InsuredTypeId == rec.RelationType.Value).Select(c => c.InsuredType).FirstOrDefault();
                    strErr = string.Format(Resource.msg_msg_PolicyRerate_ErrorMsg,
                                            insure_type, 
                                            RerateErrorMessage(err));
                }
                else {
                    // 2.0.5.0 (2019-1-31)
                    // Result 
                    if(lst_prem.Count == 0) {
                        // Error
                        strErr = Resource.msg_msg_PolicyRerate_ErrorMsg_CannotCalc;
                    } else {
                        result = new PolicyRerateResult();
                        result.lst_insured = lst_prem;                  // New Insured Person Premiums
                        result.prems = ReCalcNewPremiums(lst_prem);     // New Premiums
                    }
                }

            }


            return result;
        }

        // New Policy Premiums (This part is different from all projects) ******
        // Calculate GrossPremium, NetPremium, TaxAmount, TaxablePremiumAmount
        static public NewPremiums ReCalcNewPremiums(List<PolicyRerateIndvCalculateResult> lst_prem)
        {
            if (lst_prem == null)
                return null;

            var prems = new NewPremiums();

            var sum = lst_prem.GroupBy(c => 1)
                            .Select(d => new
                            {
                                net_prem = d.Sum(e => Convert.ToDouble(e.NetPremium.Value)),
                                tax_amt = d.Sum(e => Convert.ToDouble(e.TaxAmount)),
                            })
                            .FirstOrDefault();

            if (sum != null) {
                prems.NetPremium = sum.net_prem;
                prems.TaxAmount = sum.tax_amt;
                prems.GrossPremium = sum.net_prem + sum.tax_amt;
            }

            Customize_ReCalcNewPremiums(ref prems, lst_prem);           // SLM , D2C (Calculate TaxablePremium Amount)
            return prems;
        }

        static partial void Customize_ReCalcNewPremiums(ref NewPremiums prems, List<PolicyRerateIndvCalculateResult> lst_prem);


        // 2.1.3.0 (2021-4-20)
        // 2.1.3.0 (2021-5-6)    Change Plan Anniversary Date counting from BillToDate
        static public ReCalcEffData ReCalcEffective(Scr_Policy pol)
        {
            var db = new RL2_Entities();
            var result = new ReCalcEffData();

            // Policy Anniversary Mode            
            if (db.Scr_SystemSetting.Any(c => c.Argument == "ChangePlanOption" && c.ControlValue == "1")) {
                int num_year = ((pol.BillToDate.Value.Month - pol.EffectiveDate.Value.Month) + 12 * (pol.BillToDate.Value.Year - pol.EffectiveDate.Value.Year) - 1) / 12 + 1;
                result.date = pol.EffectiveDate.Value.AddYears(num_year);
                result.reminder = string.Format(Resource.str_ChangePlan_EffDate_Reminder, result.date);
            }

            Customize_ReCalcEffective(pol, result);
            return result;
        }

        // 2.1.3.0 (2021-4-20)
        public partial class ReCalcEffData
        {
            public DateTime? date { get; set; } = null;
            public string reminder { get; set; } = null;
        }


        // 2.1.3.0 (2021-4-20)
        static partial void Customize_ReCalcEffective(Scr_Policy pol, ReCalcEffData result);
        #endregion

        // 2.0.5.0 (2019-1-30)
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.1.0 (2021-10-27)     Fix App Scan: Blind XPath Injection
        // 2.2.3.0 (2022-12-19)     VeraCode Scan: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.4.0 (2023-05-03)     Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()
        #region "ChangeBenefitLevel"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ChangeBenefitLevel([Bind(Include = "rec")] EncryptedStringModel model)
        {

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<EncryptedStringModel>();

                //
                // 2.2.1.0 (2021-10-27)   
                // 2.2.4.0 (2023-05-03)      Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()

                var cjs = new CryptoJS();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var json_text = cjs.OpenSSLDecrypt(model.rec, rs._JWT_Secret);
                var pol = JsonConvert.DeserializeObject<Scr_Policy>(
                                json_text,
                                new JsonSerializerSettings {
                                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                                    DateTimeZoneHandling = DateTimeZoneHandling.Local,
                                    DateParseHandling = DateParseHandling.DateTimeOffset
                                }
                          );
                

                DoDecryptTextField(pol);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var val = ValidateBenefitLevel(pol);

                bool isOK = val.is_ok;
                bool isBack = val.is_back;
                string err_msg = val.err_msg;

                // Output Result 
                dynamic result = new {
                    isOK = isOK
                };
                if (!isOK) {

                    // 2.1.4.0 (2021-6-7) Validation Error Log
                    //LogFile_WriteValidationError(Permission.Policy, GetMethodName(), pol.PolicyId, err_msg);


                    dynamic fail_result = new {
                        isBack = isBack,
                        title = Resource.msg_title_ChangeBenefitLevel,
                        icon = "error",
                        content = TextToHtml(err_msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, fail_result);
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }

        // 2.0.5.0 (2019-1-30)
        public partial class ValidateBenefitLevelResult
        {
            public bool is_ok { get; set; } = true;
            public bool is_back { get; set; } = false;
            public string err_msg { get; set; }
        }

        // 2.0.5.0 (2019-1-30)
        // 2.1.2.0 (2021-4-1)
        static public ValidateBenefitLevelResult ValidateBenefitLevel(Scr_Policy rec)
        {
            var ret = new ValidateBenefitLevelResult();

            var lv = new LOV_Entities();
            var sv = new StoredProcedure_SV();

            // -----------------------------------------------------------------------
            // check whenever Coverage exist after Benefit Level change
            if (!lv.LOV_Coverage.Any(c => c.BenefitLevel == rec.BenefitLevel &&
                                          c.Coverage == rec.Coverage &&
                                          c.PaymentFrequency == rec.PaymentFrequency &&
                                          c.ProductCode == rec.ProductCode)) {
                // -------------------------------------------------------
                // Not Exists
                ret.is_ok = false;
                ret.is_back = true;
                ret.err_msg = string.Format(Resource.msg_msg_ChangeBenefitLevel_NoCoverage, rec.Coverage, rec.BenefitLevel);
            }
            else {
                // ------------------------------------------------------
                // Exist: Then check Product Allow to change Benefit Level
                string err_key = sv.Validate_BL_PF_Change(rec.ProductId_.Value, rec.PolicyId);
                if (!string.IsNullOrWhiteSpace(err_key)) {
                    ret.is_ok = false;
                    ret.err_msg = lv.LOV_SystemMessagingTable.Where(c => c.MsgKey == err_key).Select(c => c.DisplayMsg).FirstOrDefault();
                }
            }

            // 2.1.2.0 (2021-4-1)
            Customize_ValidateBenefitLevel(rec, ret);

            return ret;
        }

        static partial void Customize_ValidateBenefitLevel(Scr_Policy rec, ValidateBenefitLevelResult ret);
        #endregion

        #region "ChangePolicyStatus"

        // 2.2.2.0 (2022-02-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.3.0 (2022-11-17)      AppScan Fix: API Mass Assignment
        // 2.2.3.0 (2022-11-28)      AppScan Fix: Blind Xpath Injection
        // 2.2.4.0 (2023-05-03)      Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ChangePolicyStatus([Bind(Include = "rec")] EncryptedStringModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<EncryptedStringModel>();

                // 2.2.1.0 (2021-10-27)   
                // 2.2.4.0 (2023-05-03)   Fix Bug that DateTime is not correct due to sonConvert.DeserializeObject()
                var cjs = new CryptoJS();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var json_text = cjs.OpenSSLDecrypt(model.rec, rs._JWT_Secret);
                var data = JsonConvert.DeserializeObject<ValidateModel<Scr_Policy, IEnumerable<Options>>>(
                                    json_text,
                                    new JsonSerializerSettings {
                                        DateFormatHandling = DateFormatHandling.IsoDateFormat,
                                        DateTimeZoneHandling = DateTimeZoneHandling.Local,
                                        DateParseHandling = DateParseHandling.DateTimeOffset
                                    }
                                );

                DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                bool isOK = true;
                var lv = new LOV_Entities();

                string str_title = string.Empty;
                string str_msg = string.Empty;

                // Changed Value from Policy
                dynamic new_values = null;

                // ValueChanged Reminder
                dynamic valuechanged_reminder = null;


                // Premium Waived
                bool isPremWaived = false;

                // Cancel Refund
                bool isRefund = false;


                // Previous Status and LookupKey
                string prev_status = data.rec2.Where(c => c.key == "status_prev").Select(c => c.value).FirstOrDefault();
                string prev_status_lk = data.rec2.Where(c => c.key == "status_lk_prev").Select(c => c.value).FirstOrDefault();

                // Current Status
                string curr_status = data.rec1.Status;


                var psm = (from t1 in lv.LOV_PolicyStatusMovement
                           join t2 in lv.LOV_PolicyStatus
                           on t1.Prev_Status equals t2.LookupKey
                           join t3 in lv.LOV_PolicyStatus
                           on t1.Cur_Status equals t3.LookupKey
                           where t2.LookupKey == prev_status_lk && t2.LookupValue == prev_status && t3.LookupValue == curr_status
                           select t1).FirstOrDefault();

                if (psm != null) {

                    // Title and Message
                    try {
                        str_title = Resource.ResourceManager.GetString(psm.Msg_Title);
                        str_msg = Resource.ResourceManager.GetString(psm.Msg_Msg);

                    }
                    catch {

                    }

                    // --------------------------------------------------------------------------
                    // New Value Changed

                    // Cancel Reason
                    Parse_CancelReason(lv, psm, ref new_values);

                    // Cancel Date
                    Parse_CancelDate(data.rec1, psm, ref new_values);

                    // Cancel Notification Date
                    Parse_CancelNotificationDate(data.rec1, psm, ref new_values);

                    // Correspondence Type
                    Parse_CorrespondenceType(lv, psm, ref new_values);


                    // Premium Waived
                    isPremWaived = Parse_PremiumWaived(data.rec1, psm, ref new_values);


                    // ---------------------------------------------------------------------------
                    // Reminder Message (If necessary)
                    Parse_ReminderMessage(psm, ref valuechanged_reminder);

                    // ---------------------------------------------------------------------------
                    // Cancel Refund
                    isRefund = Parse_CancelRefund(psm);


                }

                // Output Result 
                dynamic result = new {
                    isOK = isOK
                };

                // Change New Values
                if (new_values != null) {
                    dynamic changed = new {
                        changed = new_values
                    };
                    result = TypeMerger.Merger.Merge(result, changed);
                }
                // Reminder after confirmation
                if (valuechanged_reminder != null) {
                    dynamic reminder = new {
                        reminder = valuechanged_reminder
                    };
                    result = TypeMerger.Merger.Merge(result, reminder);
                }

                // Cancel Refund
                if (isRefund) {
                    dynamic is_refund = new {
                        isRefundValidate = true
                    };
                    result = TypeMerger.Merger.Merge(result, is_refund);
                }

                // Premium Waived
                if (isPremWaived) {
                    dynamic prem_waived = new { isPremWaived = true };
                    result = TypeMerger.Merger.Merge(result, prem_waived);
                }


                // Prompt Message Box 
                if (!string.IsNullOrWhiteSpace(str_title) && !string.IsNullOrWhiteSpace(str_msg)) {
                    dynamic dlg = new {
                        isPrompt = true,
                        icon = "warning",
                        title = str_title,
                        content = TextToHtml(str_msg),
                        button1 = Resource.btn_Yes,
                        button2 = Resource.btn_No
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }


           
        }

        private void Parse_CancelReason(LOV_Entities lv, LOV_PolicyStatusMovement psm, ref dynamic new_values)
        {
            if (!string.IsNullOrWhiteSpace(psm.CancelReason)) {
                string CancelReason = lv.LOV_CancelReason.Where(c => c.LookupKey == psm.CancelReason).Select(c => c.LookupValue).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(CancelReason) || psm.CancelReason == "IDX_POLICYCANCELREASON_NULL") {
                    var values = new
                    {
                        CancelReason = CancelReason
                    };
                    new_values = TypeMerger.Merger.Merge(new_values, values);
                }
            }
        }

        private void Parse_CancelDate(Scr_Policy pol, LOV_PolicyStatusMovement psm, ref dynamic new_values)
        {
            if (!string.IsNullOrWhiteSpace(psm.CancelDate)) {
                var pd = Parse_PolicyDate(pol, psm, "CancelDate");
                if (pd.is_parse) {
                    var values = new
                    {
                        CancelDate = pd.date
                    };
                    new_values = TypeMerger.Merger.Merge(new_values, values);
                }
            }
        }

        private void Parse_CancelNotificationDate(Scr_Policy pol, LOV_PolicyStatusMovement psm, ref dynamic new_values)
        {
            if (!string.IsNullOrWhiteSpace(psm.CancelNotificationDate)) {
                var pd = Parse_PolicyDate(pol, psm, "CancelNotificationDate");
                if (pd.is_parse) {
                    var values = new
                    {
                        CancelNotificationDate = pd.date
                    };
                    new_values = TypeMerger.Merger.Merge(new_values, values);
                }
            }
        }

        private void Parse_CorrespondenceType(LOV_Entities lv, LOV_PolicyStatusMovement psm, ref dynamic new_values)
        {
            if (!string.IsNullOrWhiteSpace(psm.CorrespondenceType)) {
                string CorrespondenceType = lv.LOV_CorrespondenceType.Where(c => c.LookupKey == psm.CorrespondenceType).Select(c => c.LookupValue).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(CorrespondenceType)) {
                    var values = new
                    {
                        CorrespondenceType = CorrespondenceType
                    };
                    new_values = TypeMerger.Merger.Merge(new_values, values);
                }
            }
        }

        private void Parse_ReminderMessage(LOV_PolicyStatusMovement psm, ref dynamic reminder)
        {
            if (!string.IsNullOrWhiteSpace(psm.Reminder_Msg_Title) && !string.IsNullOrWhiteSpace(psm.Reminder_Msg_Msg)) {
                var values = new
                {
                    icon = "info",
                    title = Resource.ResourceManager.GetString(psm.Reminder_Msg_Title),
                    content = TextToHtml(Resource.ResourceManager.GetString(psm.Reminder_Msg_Msg)),
                    button1 = Resource.btn_OK
                };
                reminder = TypeMerger.Merger.Merge(reminder, values);
            }
        }

        private bool Parse_CancelRefund(LOV_PolicyStatusMovement psm)
        {

            bool ret = false;
            if (!string.IsNullOrWhiteSpace(psm.CancelRefund)) {
                if (psm.CancelRefund.ToLower() == "true") {
                    ret = true;
                }
            }

            return ret;
        }


        private bool Parse_PremiumWaived(Scr_Policy pol, LOV_PolicyStatusMovement psm, ref dynamic new_values)
        {
            bool ret = false;

            // epPremiumWaived_Expanded (odd field name) but this is condition for having premium waived 
            if (!string.IsNullOrWhiteSpace(psm.epPremiumWaived_Expanded)) {
                if (psm.epPremiumWaived_Expanded.ToLower() == "true") {

                    ret = true;

                    // PremiumWaivedDateFrom
                    var prem_waived_datefrom = Parse_PolicyDate(pol, psm, "PremiumWaived_DateFrom");

                    // PremiumWaivedDateTo
                    var prem_waived_dateto = Parse_PolicyDate(pol, psm, "PremiumWaived_DateTo");

                    // PremiumWaivedTabarruDebit
                    double? prem_waived_tab_dr = 0.0;
                    if (!string.IsNullOrWhiteSpace(psm.PremiumWaived_TabarruDebit)) {
                        try {
                            prem_waived_tab_dr = Convert.ToDouble(psm.PremiumWaived_TabarruDebit);
                        }
                        catch {
                        }
                    }

                    // PremiumWaivedTabarruCredit
                    double? prem_waived_tab_cr = 0.0;
                    if (!string.IsNullOrWhiteSpace(psm.PremiumWaived_TabarruCredit)) {
                        try {
                            prem_waived_tab_cr = Convert.ToDouble(psm.PremiumWaived_TabarruCredit);
                        }
                        catch {
                        }
                    }

                    // PremiumWaivedTabarruBillToDate
                    var prem_waived_tab_billtodate = Parse_PolicyDate(pol, psm, "PremiumWaived_TabarruBillToDate");

                    // PremiumWaivedTabarruPaidToDate
                    var prem_waived_tab_paidtodate = Parse_PolicyDate(pol, psm, "PremiumWaived_TabarruPaidToDate");


                    // Insert Result 
                    dynamic values = new
                    {
                        PremiumWaivedDateFrom = prem_waived_datefrom.date,
                        PremiumWaivedDateTo = prem_waived_dateto.date,
                        PremiumWaivedTabarruDebit = prem_waived_tab_dr,
                        PremiumWaivedTabarruCredit = prem_waived_tab_cr,
                        PremiumWaivedTabarruBillToDate = prem_waived_tab_billtodate.date,
                        PremiumWaivedTabarruPaidToDate = prem_waived_tab_paidtodate.date

                    };
                    new_values = TypeMerger.Merger.Merge(new_values, values);
                }
            }
            return ret;


        }


        #region "Parse Policy Date"
        public class PolicyDate
        {
            public DateTime? date { get; set; } = null;
            public bool is_parse { get; set; } = false;
        }

        private PolicyDate Parse_PolicyDate(Scr_Policy pol, LOV_PolicyStatusMovement psm, string field)
        {
            var ret = new PolicyDate();

            var value = psm.GetType().GetProperty(field).GetValue(psm, null);
            if (value != null) {
                switch (value.ToString().ToLower()) {
                    case "set null":
                        // Set Null
                        ret.is_parse = true;
                        ret.date = null;
                        break;
                    case "paidtodate":
                        // PaidToDate
                        ret.is_parse = true;
                        ret.date = pol.PaidToDate;
                        break;
                    case "effectivedate":
                        // EffectiveDate
                        ret.is_parse = true;
                        ret.date = pol.EffectiveDate;
                        break;
                    case "salesorderdate":
                        // SalesOrderDate
                        ret.is_parse = true;
                        ret.date = pol.SalesOrderDate;
                        break;
                    case "today":
                        // Today
                        ret.is_parse = true;
                        ret.date = DateTime.Today;
                        break;

                }
            }

            // Customize Result as per other project
            Customize_Parse_PolicyDate(pol, psm, field, ref ret);


            return ret;
        }

        partial void Customize_Parse_PolicyDate(Scr_Policy pol, LOV_PolicyStatusMovement psm, string field, ref PolicyDate pd);


        #endregion



        #endregion

        #region "Validation Rule"

        #region "Validate Record"
        //  ---------------------------------------------------------------------------
        //  Validation  Options
        //
        //  options =  {  key: 'skip_acc_num_validate', value: 'true' } =>   Skip AccountNum Validate; 
        //

        private bool ValidateRecord(Scr_Policy rec, IEnumerable<Options> options, ref StringBuilder strErr,  CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // 1.9.5.0 (2018-7-5)
            // Validation Options
            bool bSkipAccountNumValidate = false;
            if (options != null) {
                bSkipAccountNumValidate = options.Any(c => c.key == "skip_acc_num_validate" && c.value == "true");
            }

            // --------------------------------------------------------------------------------------------------------------------------------
            // PolicyHolder (Name, ID No & Birth Date)
            var chk_ph = db.Scr_SystemSetting.Where(c => c.Argument == "PolicyHolder_Validate").Select(c => c.ControlValue).FirstOrDefault();
            switch (chk_ph) {
                case "0":
                    if (string.IsNullOrEmpty(rec.PolicyHolderName) || string.IsNullOrEmpty(rec.IntegrationId) || !rec.BirthDate.HasValue) {
                        strErr.AppendLine(Resource.msg_msg_NullPolicyHolder);
                        ret = false;
                    }
                    break;
                case "1":
                    if (string.IsNullOrEmpty(rec.PolicyHolderName) || !rec.BirthDate.HasValue) {
                        strErr.AppendLine(Resource.msg_msg_NullPolicyHolder1);
                        ret = false;
                    }
                    break;
                case "2":
                    if (string.IsNullOrEmpty(rec.PolicyHolderName) || string.IsNullOrEmpty(rec.IntegrationId)) {
                        strErr.AppendLine(Resource.msg_msg_NullPolicyHolder2);
                        ret = false;
                    }
                    break;
                case "3":
                    // 1.3.3.241 (2016-4-7)  Skip Validate
                    break;
                default:
                    if (string.IsNullOrEmpty(rec.PolicyHolderName) || string.IsNullOrEmpty(rec.IntegrationId) || !rec.BirthDate.HasValue) {
                        strErr.AppendLine(Resource.msg_msg_NullPolicyHolder);
                        ret = false;
                    }
                    break;
            }

            // -------------------------------------------------------------------------------------------------------------------------------
            // Sale Date & Effective Date
            if (rec.SalesOrderDate > rec.EffectiveDate) {
                strErr.AppendLine(Resource.msg_msg_SalesOrderDateGreaterThanEffectiveDate);
                ret = false;
            }

            // --------------------------------------------------------------------------------------------------------------------------------
            // Application Date
            if (rec.ApplicationDate != null) {
                if (rec.ApplicationDate < rec.SalesOrderDate) {
                    strErr.AppendLine(Resource.msg_msg_ApplicationDate_Later_SalesDate);
                    ret = false;
                }
            }

            //--------------------------------------------------------------------------------------------------------------------------------
            // Product Code
            if (string.IsNullOrEmpty(rec.ProductCode)) {
                strErr.AppendLine(Resource.msg_msg_NullProductCode);
                ret = false;
            }

            // Benefit Level
            if (string.IsNullOrEmpty(rec.BenefitLevel)) {
                strErr.AppendLine(Resource.msg_msg_NullBenefitLevel);
                ret = false;
            }

            // Coverage 
            if (string.IsNullOrEmpty(rec.Coverage)) {
                strErr.AppendLine(Resource.msg_msg_NullCoverageOption);
                ret = false;
            }

            // Payment Freq
            if (string.IsNullOrEmpty(rec.PaymentFrequency)) {
                strErr.AppendLine(Resource.msg_msg_NullPaymentFrequency);
                ret = false;
            }

            // Campaign
            if (string.IsNullOrEmpty(rec.CampaignCode)) {
                strErr.AppendLine(Resource.msg_msg_NullCampaignCode);
                ret = false;
            }

            // ---------------------------------------------------------------------------------------------------------------------------
            // AccountType
            if (string.IsNullOrEmpty(rec.AccountType)) {
                strErr.AppendLine(Resource.msg_msg_NullAccountType);
                ret = false;
            }

            // ----------------------------------------------------------------------------------------------------------------------------
            // AccountHolder
            if (db.Scr_SystemSetting.Any(c => c.Argument == "AccHolderName_Validate" && c.ControlValue == "1")) {
                // 1.2.0.66 (2012-11-14)
                if (GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) != "IDX_CARDTYPE_CASH" && string.IsNullOrEmpty(rec.AccountHolder)) {
                    strErr.AppendLine(Resource.msg_msg_NullAccountHolder);
                    ret = false;
                }
            }

            // -------------------------------------------------------------------------------------------------------------------------------
            // AccountHolderId
            if (db.Scr_SystemSetting.Any(c => c.Argument == "AccHolderID_Validate" && c.ControlValue == "1")) {
                // 1.2.0.66 (2012-11-14)
                if (GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) != "IDX_CARDTYPE_CASH" && string.IsNullOrEmpty(rec.AccountHolderId)) {
                    strErr.AppendLine(Resource.msg_msg_NullAccountHolderId);
                    ret = false;
                }
            }

            // ----------------------------------------------------------------------------------------------------------------------------------
            // AccountNum
            bool isDigitOnly = false;                   // 1.4.1.351
            if (string.IsNullOrEmpty(rec.AccountNum)) {
                // 1.2.0.66 (2012-11-14)
                if (GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) != "IDX_CARDTYPE_CASH") {
                    strErr.AppendLine(Resource.msg_msg_NullAccountNum);
                    ret = false;
                }
            }
            else {

                // Digital ONLY
                // 1.4.1.351 (2018-7-3)  Support SLM Tokenization Phase 2
                isDigitOnly = Regex.IsMatch(rec.AccountNum, "^[0-9]+$");
                if (!bSkipAccountNumValidate && !isDigitOnly && (GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) != "IDX_CARDTYPE_TOKEN")) {
                    strErr.AppendLine(Resource.msg_msg_AcceptOnlyDigitAccountNum);
                    ret = false;
                }

                // 2.2.2.0 (2022-6-29)  Obsolute
                //// Over 25 chars 
                //if (rec.AccountNum.Trim().Length > 25) {
                //    strErr.AppendLine(string.Format(Resource.msg_msg_ExceedMaxLengthAccountNum, "25"));
                //    ret = false;
                //}

            }

            // -------------------------------------------------------------------------------------------------------------------
            // Credit Card Type Validate
            // Do Validate for some particular status since 1.1.0.33
            if (lv.LOV_PolicyStatus_CCValidate.Any(c => c.Status_LookupKey == rec.Status_LookupKey) && !string.IsNullOrEmpty(rec.AccountNum)) {

                // Exact 16 digits if it is Credit Card Type
                if (rec.AccountNum.Trim().Length != 16 && GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) == "IDX_CARDTYPE_CREDITCARD") {
                    strErr.AppendLine(string.Format(Resource.msg_msg_ExactLengthAccountNum, "16"));
                    ret = false;
                }

                // 1.4.1.351 (2018-7-3)  Support SLM Tokenization Phase 2
                // When 16 digit and it is Credit Card Type (Validate Credit Card Number) (Optional)
                // Add Account Type LookupKey not contains "PURGE"
                if (db.Scr_SystemSetting.Any(c => c.Argument == "CreditCard_Validate" &&  c.ControlValue == "1") &&
                    rec.AccountNum.Trim().Length == 16 &&
                    isDigitOnly &&
                    !bSkipAccountNumValidate &&
                    !lv.LOV_AccountType_Product.Any(c => c.LookupValue == rec.AccountType && c.LookupKey.ToUpper().Contains("PURGE")) &&
                    GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) == "IDX_CARDTYPE_CREDITCARD") {
                    if (!ValidateCreditCardNumber(rec.AccountNum)) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_Invaild_CreditCardNumber, rec.AccountNum));
                        ret = false;
                    }
                }
            }

            // ----------------------------------------------------------------------------------------------------------------------
            // Card Expiry Date 
            // 1.2.3.105 (2012-11-29) Add AMEX Card
            string strCardType = GetCardTypeLookupKey(rec.ProductCode, rec.AccountType);
            if (!rec.CardExpDate.HasValue && (strCardType == "IDX_CARDTYPE_CREDITCARD" || strCardType == "IDX_CARDTYPE_AMEX") && GetCardExpiredDateMandatory()) {
                strErr.AppendLine(Resource.msg_msg_NullCardExpiryDate);
                ret = false;
            }

            // -----------------------------------------------------------------------------------------------------------------------
            // BankCode
            // 1.2.2.83  Check Bank Code (not consider case sensitive)
            if (!string.IsNullOrEmpty(rec.BankCode) && db.Scr_SystemSetting.Any(c => c.Argument == "BankCodeValidate" && c.ControlValue == "1")) {
                if (!lv.LOV_BankCode.Any(c => c.LookupValue.ToLower() == rec.BankCode.ToLower())) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_InvalidBankCode, rec.BankCode));
                    ret = false;
                }
            }

            // -------------------------------------------------------------------------------------------------------------------------
            // Policy Status
            // string strStatusKey = lv.LOV_PolicyStatus.Where(c => c.LookupValue == rec.Status).Select(c => c.LookupKey).FirstOrDefault();
            string strStatusKey = rec.Status_LookupKey;     // 2.0.12.0 (2020-4-24)

            //--------------------------------------------------------------------
            // Check Whenever Cancel Fields empty if Status changed as 'Cancel' like
            if (lv.LOV_PolicyStatusCancelFields.Any(c => c.PolicyStatus_Key == strStatusKey)) {
                // check Cancel Date
                if (!rec.CancelDate.HasValue) {
                    strErr.AppendLine(Resource.msg_msg_NullCancelDate);
                    ret = false;
                }

                // check Cancel Reason
                if (string.IsNullOrWhiteSpace(rec.CancelReason)) {
                    strErr.AppendLine(Resource.msg_msg_NullCancelReason);
                    ret = false;
                }

                // check Cancel Notification Date
                if (!rec.CancelNotificationDate.HasValue) {
                    strErr.AppendLine(Resource.msg_msg_NullCancelNotificationDate);
                    ret = false;
                }

            }

            // -----------------------------------------------------------------------------------------------------------------------------
            // Cancel Date and Status = 'Cancel' or 'NTU (Policy)' or 'NTU (Sales)'
            // 
            // CR: Eff Date/Sale Date >  Cancel Date > Paid to Date (1.0.0.5)
            //
            // 1.0.4.40 (2016-2-3)  
            if (rec.CancelDate.HasValue) {
                if ((strStatusKey == "IDX_POLICYSTATUS_NTUSALES" || strStatusKey == "IDX_POLICYSTATUS_NTUPOLICY")) {

                    // -- NTU
                    if (rec.SalesOrderDate < rec.EffectiveDate) {
                        if (rec.CancelDate < rec.SalesOrderDate) {
                            strErr.AppendLine(Resource.msg_msg_CancelDate_Later_SalesDate);
                            ret = false;
                        }
                    }
                    else {
                        if (rec.CancelDate < rec.EffectiveDate) {
                            strErr.AppendLine(Resource.msg_msg_CancelDate_Later_EffectiveDate);
                            ret = false;
                        }
                    }

                    if (rec.CancelDate > rec.PaidToDate) {
                        strErr.AppendLine(Resource.msg_msg_CancelDate_Earlier_PaidToDate);
                        ret = false;
                    }
                }
                else if (strStatusKey == "IDX_POLICYSTATUS_CANCEL") {

                    // -- Cancel
                    if (rec.CancelDate < rec.EffectiveDate) {
                        strErr.AppendLine(Resource.msg_msg_CancelDate_Later_EffectiveDate);
                        ret = false;
                    }

                    if (rec.CancelDate > rec.PaidToDate) {
                        strErr.AppendLine(Resource.msg_msg_CancelDate_Earlier_PaidToDate);
                        ret = false;
                    }
                }
            }

            //-----------------------------------------------------------------------
            // Premium Waived Validate Ver 1.0.1.8
            //
            if (rec.PremiumWaivedDateFrom != null && strStatusKey == "IDX_POLICYSTATUS_ACTIVEBENEFIT") {
                if (rec.SalesOrderDate < rec.EffectiveDate) {
                    if (rec.PremiumWaivedDateFrom < rec.SalesOrderDate) {
                        strErr.AppendLine(Resource.msg_msg_PremiumWaivedDateFrom_Later_SalesDate);
                        ret = false;
                    }
                }
                else {
                    if (rec.PremiumWaivedDateFrom < rec.EffectiveDate) {
                        strErr.AppendLine(Resource.msg_msg_PremiumWaivedDateFrom_Later_EffectiveDate);
                        ret = false;
                    }
                }

                if (rec.PremiumWaivedDateFrom > rec.PaidToDate) {
                    strErr.AppendLine(Resource.msg_msg_PremiumWaivedDateFrom_Earlier_PaidToDate);
                    ret = false;
                }
                if (rec.PremiumWaivedDateTo != null) {
                    if (rec.PremiumWaivedDateFrom >= rec.PremiumWaivedDateTo) {
                        strErr.AppendLine(Resource.msg_msg_PremiumWaivedDateTo_Eariler_DateFrom);
                        ret = false;
                    }
                }

            }

            // ----------------------------------------------------------------------------------------------------
            // Customization
            Customize_ValidateRecord(rec, options, ref strErr, ref ret, operation_mode);          // 1.4.1.311 (2016-8-19)

            return ret;
        }

        partial void Customize_ValidateRecord(Scr_Policy rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode = CRUD.Update);          // 1.4.1.311 (2016-8-19)
        #endregion

        #region "Validate AccountNumber"
        private bool ValidateAccountNumber(Scr_Policy rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            if (GetCardTypeLookupKey(rec.ProductCode, rec.AccountType) != "IDX_CARDTYPE_CASH") {
                var van = Convert_VAN(rec, options);    // Preparing input parameters
                var sv = new StoredProcedure_SV();
                var result = sv.Validate_AccountNumber(van);
                if (result != null) {
                    var r = (r2_Validate_AccNumber_TblResult)result.FirstOrDefault();
                    var lv = new LOV_Entities();

                    // HANDLE LATER
                    // Set Current Account as Prev Account Number
                    //rec.AccountNumPrev = rec.AccountNum;

                    // Detect Account Type should be changed
                    if (r.NewAccountId.Value > 0) {
                        var new_acc = lv.LOV_AccountType_Product.Where(c => c.LookupId == r.NewAccountId.Value).FirstOrDefault();
                        if (new_acc != null) {
                            rec.AccountType = new_acc.LookupValue;
                            rec.AccountType_LookupKey = new_acc.LookupKey;
                        }
                    }

                    // Detect Bank Code should be changed
                    if (!string.IsNullOrWhiteSpace(r.NewBankCode)) {
                        rec.BankCode = r.NewBankCode;
                    }

                    // Warning Message
                    if (!string.IsNullOrWhiteSpace(r.ReturnMsg)) {
                        ret = false;
                        strErr.AppendLine(r.ReturnMsg);
                    }


                }
            }



           return ret;
        }


        // 1.3.3.247 (2015-11-12)
        #region "Convert Validate AccountNumber"
        partial void Customize_Convert_VAN(Scr_Policy rec, IEnumerable<Options> options, ref StoredProcedure_SV.Validate_AccNumber_InputParameters van);

        private StoredProcedure_SV.Validate_AccNumber_InputParameters Convert_VAN(Scr_Policy rec, IEnumerable<Options> options)
        {
            var lv = new LOV_Entities();
            var db = new RL2_Entities();
            var van = new StoredProcedure_SV.Validate_AccNumber_InputParameters();
            van.PolicyId = rec.PolicyId;                        // 1.9.2.0 (2018-5-2)  Missing?
            van.ProdId = db.Scr_Product.Where(c => c.ProductCode == rec.ProductCode).Select(c => c.ProductId).FirstOrDefault();
            van.AccTypeId = lv.LOV_AccountType_Product.Where(c => c.LookupValue == rec.AccountType).Select(c => c.LookupId).FirstOrDefault();
            van.BankCode = rec.BankCode;
            van.BranchCode = rec.BranchCode;
            van.AccountNum = rec.AccountNum;



            Customize_Convert_VAN(rec, options, ref van);        // 1.3.3.247 (2015-11-12)

            return van;
        }
        #endregion

        #endregion

        #region "Validate Cancel Refund"
        private bool Validate_CancelRefund(Scr_Policy pol, string prev_status, string prev_status_lk, ref string strTitle, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = false;

            var lv = new LOV_Entities();

            string curr_status = pol.Status;

            var psm = (from t1 in lv.LOV_PolicyStatusMovement
                       join t2 in lv.LOV_PolicyStatus
                       on t1.Prev_Status equals t2.LookupKey
                       join t3 in lv.LOV_PolicyStatus
                       on t1.Cur_Status equals t3.LookupKey
                       where t2.LookupKey == prev_status_lk && t2.LookupValue == prev_status && t3.LookupValue == curr_status
                       select t1).FirstOrDefault();
            // In past, there are "Set-Refund, "Set-Reminder" but we only set Reminder only.
            if (psm != null) {
                // Check Condition for Refund
                if (Eval_CancelDate_UserChange(pol, psm.CancelDate_UserChange) &&
                    Eval_Refund_Condition(pol, psm.Refund_Condition) &&
                    Eval_CancelReason_UserChange(pol, psm.CancelReason_UserChange)) {

                    ret = true;
                    strTitle = Resource.ResourceManager.GetString(psm.Refund_Reminder_Msg_Title);
                    strErr.AppendLine(Resource.ResourceManager.GetString(psm.Refund_Reminder_Msg_Msg));

                    // 2.0.12.0 (2020-4-23)
                    Customize_Validate_CancelRefund(psm, ref ret, pol, prev_status, prev_status_lk, ref strTitle, ref strErr, operation_mode);
                }
            }
            return ret;
        }

        // 2.0.12.0 (2020-4-23)
        partial void Customize_Validate_CancelRefund(LOV_PolicyStatusMovement psm, ref bool isRefund, Scr_Policy pol, string prev_status, string prev_status_lk, ref string strTitle, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update);


        #region "Eval Function"

        // 1.3.3.247 (2015-10-30)  Prepare C# Translate
        private bool Eval_Refund_Condition(Scr_Policy rec, string condition)
        {
            bool bBool = false;
            condition = condition.ToLower();
            string option = "anyone";
            if (rec != null) {
                System.Nullable<double> p = rec.TotalPaidAmount;
                System.Nullable<double> r = rec.TotalRefundAmount;
                if (p.HasValue == false) {
                    p = 0.0;
                }
                if (r.HasValue == false) {
                    r = 0.0;
                }
                // TotalPaidAmount-Greater-Than-Zero
                if (p - r > 0.0) {
                    option = "totalpaidamount-greater-than-zero";
                }
            }
            if (option == condition)
                bBool = true;

            return bBool;
        }

        private bool Eval_CancelDate_UserChange(Scr_Policy rec, string condition)
        {
            bool bBool = false;
            condition = condition.ToLower();
            if (rec != null && !string.IsNullOrEmpty(condition)) {
                switch (condition) {
                    case "equal-to-effectivedate":
                        // Equal-To-EffectiveDate
                        if (rec.CancelDate == rec.EffectiveDate) {
                            bBool = true;
                        }
                        break;
                    case "equal-to-paidtodate":
                        // Equal-To-PaidToDate
                        if (rec.CancelDate == rec.PaidToDate) {
                            bBool = true;
                        }
                        break;
                    case "between-effectivedate-and-paidtodate":
                        // Between-EffectiveDate-And-PaidToDate
                        if (rec.CancelDate > rec.EffectiveDate && rec.CancelDate < rec.PaidToDate) {
                            bBool = true;
                        }
                        break;
                    case "between-effectivedate-and-paidtodate_and_equal-to-effectivedate":
                        // >= >
                        if (rec.CancelDate >= rec.EffectiveDate && rec.CancelDate < rec.PaidToDate) {
                            bBool = true;
                        }
                        break;
                }
            }

            // 2.0.3.0 (2018-12-5)
            Customize_Eval_CancelDate_UserChange(rec, condition, ref bBool);

            return bBool;

        }

        // 2.0.3.0 (2018-12-5)
        partial void Customize_Eval_CancelDate_UserChange(Scr_Policy rec, string condition, ref bool bBool);


        private bool Eval_CancelReason_UserChange(Scr_Policy rec, string condition)
        {

            bool bBool = false;
            condition = condition.ToLower();
            if (condition == "anyone")
                bBool = true;
            
            return bBool;
        }

        public string Eval_CoolingOffPeriod(Scr_Policy rec)
        {
            string ret = "false";
            if (rec != null) {
                //long diffDay = DateTime.DateDiff(DateInterval.Day, rec.EffectiveDate.Value, System.DateTime.Today);
                int diffDay = (DateTime.Today - rec.EffectiveDate.Value).Days;
                if (diffDay <= rec.CoolingOffPeriod_) {
                    ret = "true";
                }
            }
            return ret;
        }

        #endregion


        #endregion

        #endregion

        #region "GetCardTypeLookupKey"
        public string GetCardTypeLookupKey(string prod_code, string acc_type)
        {
            string ret = string.Empty;
            var lv = new LOV_Entities();
            ret = lv.LOV_AccountType.Where(c => c.ProductCode == prod_code && c.AccountType == acc_type).Select(c => c.LookupKey_CardType).FirstOrDefault();
            return ret;
        }
        #endregion
       
        #region "GetCardExpiredDateMandatory"
        public bool GetCardExpiredDateMandatory()
        {
            bool ret = false;
            int sfu_recordtype = (int)SFU_RecordType.MainInsured;
            try {
                var lv = new LOV_Entities();
                ret = lv.LOV_SFU_RecordStructure.Where(c => c.RecordType == sfu_recordtype && c.Field == "ExpiryDate").Select(c => c.Mandatory.Value).FirstOrDefault();
            }
            catch {

            }
            return ret;
        }
        #endregion

        #region "Credit Card Number Validation"
        public bool ValidateCreditCardNumber(string acc_num)
        {
            int i = 0;
            string strSubResult = null;
            int j = 0;
            int intSubResult = 0;
            int intResult = 0;

            const int ACCOUNT_NUMBER_LENGTH = 16;

            intResult = 0;

            //If Credit Card Number Is Not 16 Chars Long The Function Will Return False
            if (acc_num.Length == ACCOUNT_NUMBER_LENGTH) {
                for (i = 1; i <= 15; i++) {
                    if (i % 2 == 0) {
                        //Even Placed Digit
                        intSubResult = int.Parse(acc_num.Substring(i - 1, 1));
                    }
                    else {
                        //Odd Placed Digit. Multiply By 2 And Add Resulting Digits Together. i.e. 5: 5 x 2 = 10; 1 + 0 = 1
                        strSubResult = Convert.ToString(Convert.ToInt32(acc_num.Substring(i - 1, 1)) * 2);
                        intSubResult = 0;
                        for (j = 1; j <= strSubResult.Length; j++) {
                            intSubResult = intSubResult + Convert.ToInt32(strSubResult.Substring(j - 1, 1));
                        }
                    }
                    //Keep Running Total
                    intResult = intResult + intSubResult;
                }

                //Take Total Divide By 10; Round To Integer; Add 1; Multiply By 10; Subtract Original Total
                if (intResult % 10 != 0) {
                    intResult = ((Convert.ToInt32(intResult / 10) + 1) * 10) - intResult;
                }
                else {
                    intResult = 0;
                }

                //If intResult Matches Check Digit On Card (16th Char) This Is A Valid Card Number. Else It Is A False One.
                if (intResult == Convert.ToInt32(acc_num.Substring(15, 1))) {
                    return true;
                }
                else {
                    return false;
                }
            }
            else {
                //Credit Card Number Is Not 16 Chars Long
                return false;
            }
        }
        #endregion

        #region "Rerate Error Message"
        // 2.1.3.0 (2021-5-27)
        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string RerateErrorMessage(int errno, PolicyInsuredController.PolicyRerate_IB ib = null)
        {
            string strErr = string.Empty;
            switch (errno) {
                case -1:
                    strErr = Resource.msg_msg_DOBChange_Err1;
                    break;
                case -2:
                    strErr = Resource.msg_msg_DOBChange_Err2;
                    break;
                case -3:
                    strErr = Resource.msg_msg_DOBChange_Err3;
                    break;
                case -4:
                    strErr = Resource.msg_msg_DOBChange_Err4;
                    break;
                case -5:        // Not Coverage
                    string cvg = (ib != null) ? ib.Coverage : "";
                    strErr = string.Format(Resource.msg_msg_DOBChange_Err5, cvg);
                    break;
                default:
                    strErr = string.Format(Resource.msg_msg_DOBChange_Err_ErrNo, errno);
                    break;
            }
            return Sanitizer.GetSafeHtmlFragment(strErr);       // 2.2.2.0 (2022-1-24)
        }
        #endregion

        // 2.2.0.0 (2021-9-29)    Change to PolicyId
        #region "CheckCorrespondence"
        [ValidateFormToken]
        public ActionResult CheckCorrespondence(int? policyId)
        {

            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // 2.2.0.0 (2021-9-29)
                var db = new RL2_Entities();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
                var ret = FindDocByPolicyId(pol, db);


                // Output Result 
                dynamic result = new {
                    isOK = ret.isOK,
                    indv_corr = ret.indv_corr
                };

                if (!ret.isOK) {
                    dynamic dlg = new {
                        title = Resource.msg_title_PrintCorrespondence,
                        icon = "error",
                        content = TextToHtml(ret.msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

          

        }

        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
        static public FindDocByPolicyIdModel FindDocByPolicyId(Scr_Policy pol, RL2_Entities db) 
        {
            var ret = new FindDocByPolicyIdModel();

            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                var tp = new FindDocByPolicyIdParam {
                    PolicyId = pol.PolicyId
                };
                const string sql = "[r2_WFC_WS_FindDoc_ByPolicyId] @PolicyId = @PolicyId_P";
                var docs = db.Database.SqlQuery<FindDocByPolicyIdResult>(sql, ConvertSQLParams(tp).ToArray()).ToList();

                if (docs != null) {

                    if (docs.Count == 0) {
                        // No Document Setup
                        ret.isOK = false;
                        ret.msg = string.Format(Resource.msg_msg_Correspondence_NoIndividualPrinting_Setup, pol.PolicyNumber, pol.CorrespondenceType);
                    }
                    else {
                        var doc = docs.FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(doc.CorrType) && !string.IsNullOrWhiteSpace(doc.ProdType)) {

                            // Validate whenever the user has permission for access specified doc
                            if (rs._RoleBased) {
                                if (!db.Scr_User_Correspondence.Any(c => c.UserId == rs._UserId.Value && c.CorrespondenceType == doc.CorrType && c.ProductType == doc.ProdType)) {
                                    ret.isOK = false;
                                    ret.msg = string.Format(Resource.msg_msg_Correspondence_NoPermission, doc.CorrType, doc.ProdType);
                                }
                            }

                            // 2.2.0.0 (2021-9-29)
                            // Finally, fill Individual Correspondence Information
                            if (ret.isOK) {
                                ret.indv_corr = new IndvCorrespondenceModel {
                                    id = pol.PolicyId,
                                    policy = pol.PolicyNumber,
                                    corr = doc.CorrType,
                                    prod = doc.ProdType
                                };
                            }

                        }
                        else {
                            // No Document Setup
                            ret.isOK = false;
                            ret.msg = string.Format(Resource.msg_msg_Correspondence_NoIndividualPrinting_Setup, pol.PolicyNumber, pol.CorrespondenceType);
                        }
                    }

                }

            }
            catch (InvalidOperationException ex) {
                Debug.WriteLine("CheckCorrespondence: {0}.", ParseException(ex, GetMethodName()));

                // If this is InvalidOperationException => no document setup
                ret.isOK = false;
                ret.msg = string.Format(Resource.msg_msg_Correspondence_NoIndividualPrinting_Setup, pol.PolicyNumber, pol.CorrespondenceType);
            }
            catch (Exception ex) {
                ret.isOK = false;
                ret.msg = ParseException(ex, GetMethodName());       // 2.1.4.0 (2021-8-4)
            }

            return ret;
        }
        #endregion

        // 2.0.7.0 (2019-6-3)    Add Customize Version of ReinstatementCalc
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
        // 2.2.2.0 (2022-2-22)   Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Reinstatement"
        [ValidateFormToken]
        public ActionResult ReinstatememtCalc(ReinstatementModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!bplac_clients.Any(c => rs._OperatingClient.ToLower().Contains(c))) {
                    if (!data.premium_waived.Value) {
                        var sv = new StoredProcedure_SV();
                        var res = sv.ReinstatementPrecalculation(data.policy_id.Value, data.reinstatement_date.Value, rs._UserId.Value).FirstOrDefault();
                        if (res != null) {
                            data.total_outstanding_amt = res.TotalReinstatedAmount;
                        }
                    }
                    else {
                        // If Premium Waived, Total OutStanding Amount = Gross Premium
                        var db = new RL2_Entities();
                        data.total_outstanding_amt = db.Scr_Policy.Where(c => c.PolicyId == data.policy_id).Select(c => c.GrossPremium).FirstOrDefault();
                    }
                }
                else {
                    // Customize_Client
                    Customize_ReinstatementCalc(data, rs);
                }

                return new ContentResult { Content = JsonSerialization(data), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }


        }

        partial void Customize_ReinstatementCalc(ReinstatementModel data, RapidSession rs);
        #endregion

        // 2.0.7.0 (2019-6-3)
        #region"ReinsLoadDgcInfo"
        public List<dgcInfo> ReinsLoadDgcInfo() {

            List<dgcInfo> dgci = new List<dgcInfo>();

            // Customization
            Customize_ReinsLoadDgcInfo(ref dgci);       

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Reinstatement_Calc;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        partial void Customize_ReinsLoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        // 2.0.4.0 (2019-1-10)   Support Account Number Encrypt
        // 2.2.0.0 (2021-9-21)   Bug Fix
        #region "GetPolicy"
        static public Scr_Policy GetPolicy(int? policy_id, bool bEncrypt = true)
        {

            Scr_Policy pol = null;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    // Open Symmetric Key
                    OpenSymKeyPAN(db);

                    // Query Request
                    pol = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();

                    // Set Default Values
                    List<DefaultValues> d_lst = new List<DefaultValues>();
                    d_lst.Add(new DefaultValues("AccountNumPrev", typeof(string), null, true, "AccountNum"));     // Copy Value from AccountNum
                    DoSetRecordDefaultValue(pol, d_lst);

                    // Close Symmetric Key
                    CloseSymKeyPAN(db);
                }
            }

            if (bEncrypt)
               DoEncryptTextField(pol);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
    
            return pol;
        }
        #endregion

        // 2.0.5.0 (2019-1-30)
        // 2.1.3.0 (2021-4-20)   Support ChangePlanOption   0: immediately; 1: next policy anniversary date
        // Update LastEndorsementDate and UpdateIndividualPremiums 
        #region "UpdateIndividualPremiums"
        static public void UpdateIndividualPremiums(RL2_Entities db, Scr_Policy pol, IEnumerable<PolicyRerateIndvCalculateResult> lst_insured, int user_id)
        {
           
            if(!db.Scr_SystemSetting.Any(c => c.Argument == "ChangePlanOption" && c.ControlValue == "1")) {
                
                // Update LastEndorsementDate 
                var tp = new UpdateLastEndorsementDateParameter {
                    PolicyId = pol.PolicyId,
                    EndorsementDate = pol.BillToDate,
                    UpdatedById = user_id
                };
                UpdateLastEndorsementDate(db, tp);

                // Update Individual Premiums
                UpdateIndvPolicyRerate(db, lst_insured, user_id);
            }

        }


        // 2.0.5.0 (2019-1-30)  Support Commit/Rollback that uses EfSqlCommand
        #region "UpdateIndvPolicyRerate"

        public partial class UpdateIndvPolicyRerateParameter
        {
            public int? PolicyContactsId { get; set; }
            public int? ProductRateId { get; set; }
            public double? GrossPremium { get; set; }
            public double? TaxAmount { get; set; }
            public double? NetPremium { get; set; }
            public int? UpdatedById { get; set; }
        }

        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        static public void UpdateIndvPolicyRerate(RL2_Entities db, IEnumerable<PolicyRerateIndvCalculateResult> lst_prem, int user_id)
        {
            string stored_proc = "r2_PolicyRerate_Indv_Update";
           
            foreach (var r in lst_prem) {

                var prems = CalcNewIndvPremiums(r);
                var tp = new UpdateIndvPolicyRerateParameter
                {
                    PolicyContactsId = r.PolicyContactsId,
                    ProductRateId = r.ProductRatesId,
                    GrossPremium = prems.GrossPremium,
                    TaxAmount = prems.TaxAmount,
                    NetPremium = prems.NetPremium,
                    UpdatedById = user_id

                };

                Customize_UpdateIndvPolicyRerate(ref stored_proc, r, prems, tp);      // Update Stored Proc name or Input Param


                // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
                // For Non-BPLAC Version, call [r2_PolicyRerate_Indv_Update_SLM] and @TaxablePremiumAmount 
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                

                const string sql1 = "[r2_PolicyRerate_Indv_Update] @PolicyContactsId = @PolicyContactsId_P, @ProductRateId = @ProductRateId_P, @GrossPremium = @GrossPremium_P, @TaxAmount = @TaxAmount_P, @NetPremium = @NetPremium_P, @UpdatedById = @UpdatedById_P";
                const string sql2 = "[r2_PolicyRerate_Indv_Update_SLM] @PolicyContactsId = @PolicyContactsId_P, @ProductRateId = @ProductRateId_P, @GrossPremium = @GrossPremium_P, @TaxAmount = @TaxAmount_P, @NetPremium = @NetPremium_P, @UpdatedById = @UpdatedById_P, @TaxablePremiumAmount = @TaxablePremiumAmount_P";
                
                if(bplac_clients.Any(c => rs._OperatingClient.ToLower().Contains(c))) {
                    db.Database.ExecuteSqlCommand(sql1, ConvertSQLParams(tp).ToArray());
                } else {
                    db.Database.ExecuteSqlCommand(sql2, ConvertSQLParams(tp).ToArray());
                }
  
               // EfSqlCommand(db, stored_proc, tp);
            }
        }

        static partial void Customize_UpdateIndvPolicyRerate(ref string stored_proc, PolicyRerateIndvCalculateResult r, NewPremiums prems, UpdateIndvPolicyRerateParameter tp);

        #region "CalcNewIndvPremiums"
        static public NewPremiums CalcNewIndvPremiums(PolicyRerateIndvCalculateResult r)
        {
            var prems = new NewPremiums
            {
                GrossPremium = Convert.ToDouble(r.NetPremium.Value) + Convert.ToDouble(r.TaxAmount.Value),
                TaxAmount = Convert.ToDouble(r.TaxAmount.Value),
                NetPremium = Convert.ToDouble(r.NetPremium)
            };
            Customize_CalcNewIndvPremiums(r, prems);

            return prems;
        }

        static partial void Customize_CalcNewIndvPremiums(PolicyRerateIndvCalculateResult r, NewPremiums prems);
        #endregion

        #endregion


        // 2.0.5.0 (2019-1-30)  Support Commit/Rollback that uses EfSqlCommand
        #region "UpdateLastEndorsementDate"

        public partial class UpdateLastEndorsementDateParameter
        {
            public int? PolicyId { get; set; }
            public DateTime? EndorsementDate { get; set; }
            public int? UpdatedById { get; set; }
        }

        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        // 2.2.1.0 (2021-11-16)  Fix bug: call wrong stored proc
        static public void UpdateLastEndorsementDate(RL2_Entities db,  UpdateLastEndorsementDateParameter tp)
        {
            try {

                // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
                // 2.2.1.0 (2021-11-16)  Fix bug: Call wrong stored proc
                const string sql = "[r2_Policy_LastEndorsementDate_Update] @PolicyId = @PolicyId_P, @EndorsementDate = @EndorsementDate_P, @UpdatedById = @UpdatedById_P";
                db.Database.ExecuteSqlCommand(sql, RapidBaseController.ConvertSQLParams(tp).ToArray());

            } catch(Exception ex) {

            }

        

        }
        #endregion

        #endregion

        // 2.1.3.0 (2021-4-1)
        // 2.1.3.0 (2021-5-6)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.1.0 (2021-10-13) VeraCode Fix: SQL Injection
        #region "ChangePlanDetails"
        [ValidateFormToken]
        public ActionResult ChangePlanDetails(int? policyId)
        {

            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                dynamic result = null;
                var db = new RL2_Entities();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
                if (pol != null) {
                    string sql1 = "select PendingChangeBenefitLevelEffectiveDate, PendingChangeBenefitLevelId, PendingChangeCoverageId, BenefitLevelId, CoverageId from [Policy] where PolicyId = @PolicyId";
                    var pblr = db.Database.SqlQuery<PendingBenefitLevelResult>(sql1, new SqlParameter("@PolicyId", policyId)).FirstOrDefault();
                    if (pblr.PendingChangeBenefitLevelEffectiveDate.HasValue &&
                       pblr.PendingChangeBenefitLevelId.HasValue &&
                       pblr.PendingChangeCoverageId.HasValue &&
                       !string.IsNullOrEmpty(pol.PendingChangeBenefitLevel_)) {
                        string sum_assured = string.Empty;

                        //  2.1.3.0 (2021-5-6)
                        int? prod_id = pol.ProductId_;
                        int? bl_id_old = pblr.BenefitLevelId;
                        int? bl_id_new = pblr.PendingChangeBenefitLevelId;

                        // Benefit Amount
                        string sql2 = "select ItemSize from BenefitLevel where ProductId = @ProductId and BenefitLevelId = @BenefitLevelId";
                        var si_2 = db.Database.SqlQuery<double?>(sql2, new SqlParameter("@ProductId", prod_id.Value), new SqlParameter("@BenefitLevelId", bl_id_old.Value)).FirstOrDefault();
                        string sql3 = "select ItemSize from BenefitLevel where ProductId = @ProductId and BenefitLevelId = @BenefitLevelId";
                        var si_3 = db.Database.SqlQuery<double?>(sql3, new SqlParameter("@ProductId", prod_id.Value), new SqlParameter("@BenefitLevelId", bl_id_new.Value)).FirstOrDefault();
                        if (si_2.HasValue && si_3.HasValue) {
                            sum_assured = (si_2.Value != si_3.Value) ?
                                            string.Format(Resource.str_Change_Plan_Details4, si_2, si_3) :
                                            string.Format("{0:#,##0.00;-#,##0.00;0.00}", si_3);
                        }
                        string sql4 = "select top 1 LookupValue from LookupList where LookupId = @LookupId";
                        string coverage_new = db.Database.SqlQuery<string>(sql4, new SqlParameter("@LookupId", pblr.PendingChangeCoverageId.Value)).FirstOrDefault();

                        string coverage_desc = (!pol.Coverage.Equals(coverage_new)) ?
                                               string.Format(Resource.str_Change_Plan_Details3, pol.Coverage, coverage_new) :
                                               coverage_new;


                        // 2.1.3.0 (2021-5-6)
                        Customize_ChangePlanDetails(db, pol, pblr, ref sum_assured);

                        var lst = db.Scr_PolicyInsuredPending.Where(c => c.PolicyId == policyId).OrderBy(c => c.InsuredId).ToList();
                        DoEncryptTextFieldList(lst);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                        result = new {
                            benlv = new {
                                chgdetails1 = string.Format(Resource.str_Change_Plan_Details1, pol.PendingChangeBenefitLevel_, pblr.PendingChangeBenefitLevelEffectiveDate),
                                chgdetails2 = string.Format(Resource.str_Change_Plan_Details2, pol.BenefitLevel, pol.PendingChangeBenefitLevel_, pblr.PendingChangeBenefitLevelEffectiveDate),
                                chgdetails3 = new {
                                    benefit_level = string.Format(Resource.str_Change_Plan_Details3, pol.BenefitLevel, pol.PendingChangeBenefitLevel_),
                                    coverage = coverage_desc,
                                    sum_assured = sum_assured,
                                    eff_date = pblr.PendingChangeBenefitLevelEffectiveDate
                                }
                            },
                            lst = lst,
                            cfg = new {
                                dgc = LoadDgcInfo_InsuredPending(),
                                perm = SessionManager.LoadPermission(Permission.Policy, "Policy_Insured_Pending")
                            }

                        };
                    }
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        partial void Customize_ChangePlanDetails(RL2_Entities db, Scr_Policy pol, PendingBenefitLevelResult pblr, ref string sum_assured);

        public class PendingBenefitLevelResult
        {
            public DateTime? PendingChangeBenefitLevelEffectiveDate { get; set; }
            public int? PendingChangeBenefitLevelId { get; set; }
            public int? PendingChangeCoverageId { get; set; }
            public int? BenefitLevelId { get; set; }
            public int? CoverageId { get; set; }
        }

        public class ChangePlanRuleResult
        {
            public double? ItemSize_Old { get; set; }
            public double? ItemSize_New { get; set; }
        }

        #endregion

        // 2.1.3.0 (2021-4-19)
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        // 2.2.2.0 (2022-2-22)   Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "CancelChangePlan"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult CancelChangePlan(Scr_PolicyServiceRequest data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                bool isOK = true;
                string msg = string.Empty;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        try {

                            var rs = SessionManager.Get<RapidSession>("rapid_session");

                            //int? newSRId = null;


                            // 1) Save Service Request (if exists)
                            db.Scr_PolicyServiceRequest.Add(data);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            //if (data.ServiceRequestId != 0) {
                            //    newSRId = data.ServiceRequestId;
                            //}

                            // 2) Cancel Change Plan
                            var tp = new CancelChangePlanParameter {
                                PolicyId = data.PolicyId,
                                UserId = rs._UserId
                            };

                            // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
                            const string sql = "[r2_Policy_ChangePlan_Cancel] @PolicyId = @PolicyId_P, @UserId = @UserId_P";
                            db.Database.ExecuteSqlCommand(sql, RapidBaseController.ConvertSQLParams(tp).ToArray());

                            //EfSqlCommand(db, "r2_Policy_ChangePlan_Cancel", tp);



                            // Commit all Transactions
                            tx.Commit();

                        }
                        catch (Exception ex) {
                            isOK = false;
                            msg = ParseException(ex, GetMethodName());

                            // Rollback all transactions
                            tx.Rollback();
                        }
                    }
                }

                // Output Result 
                dynamic result = new {
                    isOK = isOK
                };

                if (!isOK) {

                    // 2.1.4.0 (2021-6-7) Validation Error Log
                    LogFile_WriteValidationError(Permission.Policy, GetMethodName(), data.PolicyId.Value, msg);


                    dynamic dlg = new {
                        title = Resource.msg_title_Update_Policy,
                        icon = "error",
                        content = TextToHtml(msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        public partial class CancelChangePlanParameter
        {
            public int? PolicyId { get; set; }
            public int? UserId { get; set; }
        }

        #endregion

        // 2.1.3.0 (2021-5-3)
        #region "LoadDgcInfo_InsuredPending"
        private List<dgcInfo> LoadDgcInfo_InsuredPending()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                 new dgcInfo { order=1, header=Resource.dgc_ActivityType, binding="OperationMode", width="150", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_InsuredType, binding="InsuredType", width="150", readOnly="true"},
                new dgcInfo { order=3, header=Resource.dgc_Name, binding="InsuredName", width="250", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_AlternativeID, binding="AlternativeId", width="125", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_CurrentAge, binding="Age", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_BirthDate, binding="BirthDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=8, header=Resource.dgc_InceptionDate, binding="InceptionDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=9, header=Resource.dgc_TerminationDate, binding="TerminationDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };



            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "InsuredName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = "Policy_Insured_Pending";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion
    }

}