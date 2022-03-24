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
using System.Data.Entity;
using System.Reflection;
using System.IO;
using System.Web.Hosting;
using System.Diagnostics;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim)]
    public partial class ClaimController : RapidBaseController
    {
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(ClaimModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "claim";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = (model.newInsert.HasValue) ? LoadReminder(model.newInsert) : LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                                                 // 1.9.5.0 (2018-6-8)

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var partial_views = new List<string>();
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                partial_views.AddRange(tab_lst.Where(c => ViewExists(c.pane)).Select(c => c.pane));     // Verify existing of partial view 
            }

            // For Claim ONLY
            // we need to also cache various claim details subforms here....
            partial_views.AddRange(LoadSubForm());

            ViewBag.PartialViews = partial_views;

            if (model.id.HasValue) {

                // Save Search Query by ClaimId or ClaimSeqNo
                var par = new SimpleSearchModel()
                {
                    page_num = 1,
                    type = "DoubleOrInt32"
                };

                if (model.related_case.HasValue) {
                    if (model.related_case.Value) {
                        var db = new RL2_Entities();
                        int? seq_no = db.Scr_Claim.Where(c => c.ClaimId == model.id).Select(c => c.ClaimSeqNo_).FirstOrDefault();

                        par.field = "ClaimSeqNo_";
                        par.parameter = seq_no.ToString();
                        par.display_field = SearchField.StringRemoveColon(Resource.lbl_ClaimSeqNo);
                        par.display_parameter = seq_no.ToString();
                    }
                }
                else {
                    par.field = "ClaimId";
                    par.parameter = model.id.ToString();
                    par.display_field = SearchField.StringRemoveColon(Resource.lbl_ClaimId);
                    par.display_parameter = model.id.ToString();
                }


                SaveSearchQuery_SimpleSearch(Entities.Claim, par);
            }

            return View();
        }

        #region "LoadConfig"
        // 2.1.3.0 (2021-6-23)  Output BASE64
        public override dynamic LoadConfig()
        {

            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.Claim);

            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();
            var cxtMnu = LoadCxtMenu();


            // Search
            var exclude_lst = new List<string>();
            var rename_lst = new List<RenameDisplayNameModel>();
            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var search = LoadEntity_DataField(new Scr_Claim(), exclude_lst.ToArray(), rename_lst);         // 1.9.3.0 (2018-5-16)

            var dgc_benef = LoadDgcInfo_Benef();


            // Children Tabs
            var clm_claimant = new
            {
                perm = SessionManager.LoadPermission(Permission.Claim_Claimant)
            };


            var clm_assessment = new
            {
                perm = SessionManager.LoadPermission(Permission.Claim_Assessment)
            };

            //var clm_payment = new
            //{
            //    perm = SessionManager.LoadPermission(Permission.Claim_Assessment, "Claim: Assessement_Payment_OFS"),
            //    dgc = ClaimPaymentController.LoadDgcInfo(),
            //    cxtMnu = ClaimPaymentController.LoadCxtMenu()
            //};

            var clm_policy = new
            {
                perm = SessionManager.LoadPermission(Permission.Claim_Assessment, "Claims_Code"),
                dgc = ClaimPolicyInformationController.LoadDgcInfo()
            };

            var clm_pendingitems = new
            {
                dgc = ClaimPendingItemsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Claim_PendingItems),
                cxtMnu = ClaimPendingItemsController.LoadCxtMenu()

            };

            var clm_customerservice = new
            {
                dgc = ClaimServiceRequestController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Claim_ServiceRequest),
                cxtMnu = ClaimServiceRequestController.LoadCxtMenu()

            };

            var clm_activity = new
            {
                dgc = ClaimActivityController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Claim_Activity)

            };

            var clm_attachment = new
            {
                dgc = ClaimAttachmentController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Claim_Attachment),
                cxtMnu = ClaimAttachmentController.LoadCxtMenu()

            };



            dynamic children = new
            {
                partial_csr = clm_customerservice,
                partial_actv = clm_activity,
                partial_att = clm_attachment,
                partial_pi = clm_pendingitems,
                partial_cln = clm_claimant,

                partial_assm = clm_assessment,
                //partial_pay = clm_payment,
                partial_pol = clm_policy
            };
            Customize_LoadConfig_Children(ref children);



            // 1.9.2.0 (2018-4-19)  System Configuration (ServiceRequest_CancelDisable, ServiceRequest_CallerName)
            // 1.9.3.0 (2018-5-15)  Add ClaimNumber_ManualInput
            var lv = new LOV_Entities();

            // 2.1.3.0 (2021-5-18)
            string clm_amt_pct_dp = lv.LOV_SystemConfiguration.Where(c => c.Argument == "ClaimAmountPercentage_RoundRule").Select(c => c.ControlValue).FirstOrDefault();
            if (string.IsNullOrEmpty(clm_amt_pct_dp)) {
                clm_amt_pct_dp = "2";
            }

            var syscfg = new
            {
                servicerequest_canceldisable = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CancelDisable" && c.ControlValue == "1"),
                servicerequest_callername = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CallerName" && c.ControlValue == "1"),
                claimnumber_manualinput = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ClaimNumber_ManualInput" && c.ControlValue == "1"),

                // 2.0.8.0 (2019-7-11)
                att_multi_file = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentMultiFile" && c.ControlValue == "1"),
                // 2.1.1.0 (2020-9-22)
                att_not_dl = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentNotAllowDL" && c.ControlValue == "1"),
                // 2.1.3.0 (2021-5-18)
                clm_amt_pct_dp = clm_amt_pct_dp

            };


            dynamic result = new
            {
                syscfg = syscfg,                // 1.9.2.0 (2018-4-19)
                perm = perm,
                cxtMnu = cxtMnu,
                rsx = LoadRsx(),
                tab = tab,
                dgc = dgc,
                dgc_benef = dgc_benef,
                children = children,
                search = search
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);

        partial void Customize_LoadConfig_Children(ref object children);
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.Claim);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_ClaimNumber , binding="ClaimNumber", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_ClaimReceiveDate, binding="ClaimReceiveDate", width="150",  readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=4, header=Resource.dgc_ClaimNature, binding="ClaimNature", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ClaimBenefit, binding="ClaimBenefit", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_AssessmentStatus, binding="AssessmentStatus", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_AssessmentDeclineReason, binding="AssessmentDeclineReason", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_AssessmentStartDate, binding="AssessmentStartDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=9, header=Resource.dgc_AssessorBy, binding="AssessorBy", width="200", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="200", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Policy))
            {
                var col = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();
                if (col != null)
                {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Claim;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadTab"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_Claim();
        }
        #endregion

        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();
            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Claim);
            if (perm != null) {

                // Copy
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuCopy,
                    action = "copy",
                    isAllow = perm.Add.Value
                });


                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });

                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuDelete,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });

            }
            return cxtMenus;
        }
        #endregion

        // 1.9.2.0 (2018-4-26)   Add clickAction1
        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadReminder"
        public dynamic LoadReminder(bool? bNewInsert = null)
        {
            dynamic dlg = null;

            // New Insert Reminder
            if (bNewInsert.HasValue) {
                if (bNewInsert.Value) {
                    dlg = new
                    {
                        title = Resource.msg_title_Insert_Claim,
                        icon = "info",
                        content = TextToHtml(Resource.msg_msg_ClaimNewRecordCreated),
                        button1 = Resource.btn_OK,
                        clickAction1 = "claim:newadded:done"
                    };
                }
            }


            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(dlg);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region  "Data Action"



        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Claim()), JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(int? id = 1)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Find whenever there is saved search query before
                var das = LoadSearchQuery(Entities.Claim);
                if (das != null) {
                    switch (das.FetchDataMode) {
                        case FetchDataModes.AllRecords:
                            return AllRecords_Data(id);
                        case FetchDataModes.SimpleSearch:
                            var sp = das.SearchParameters.FirstOrDefault();
                            var par = new SimpleSearchModel() {
                                page_num = id,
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
                                    page_num = id,
                                    bSaveRequest = false
                                });
                        default:
                            return AllRecords_Data(id);
                    }
                }
                else {
                    return AllRecords_Data(id);
                }
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          
        }
        #endregion

        #region "By RecordId"
        //[ValidateFormToken]
        //public ActionResult Record(int id = 1)
        //{
        //    var par = new SimpleSearchModel()
        //    {
        //        page_num = 1,
        //        type = "DoubleOrInt32",
        //        field = "ClaimId",
        //        parameter = id.ToString(),
        //        display_field = SearchField.StringRemoveColon(Resource.lbl_ClaimId),
        //        display_parameter = id.ToString()
        //    };
        //    return SimpleSearch_Data(par, true);
        //}
        #endregion

        #region "AllRecords_Mode"
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1)
        {
            try {
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.Claim);

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Claim> query = new ObjectQuery<Scr_Claim>("RL2_Entities.Scr_Claim", objContext);
                IOrderedQueryable<Scr_Claim> ioq = query;
                ioq = ioq.OrderBy(c => c.ClaimId);
                var data = GetQueryData(ioq, page_num.Value);
                var count = GetQueryCount(ioq);

                var scr = new {
                    paging = Paging.Calc(page_num.Value, count),
                    data = data,
                    qry = Resource.tooltip_AllRecords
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SimpleSearch_Mode"
        [ValidateFormToken]
        public ActionResult SimpleSearch_Data(SimpleSearchModel par, bool bSaveRequest = true)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try
            {
                // Convert DateTime
                if (par.type == "DateTime")
                {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }



                if (bSaveRequest)
                {
                    // Save Hit Count
                    SaveHitCount(new Scr_Claim(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.Claim, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.Claim, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                var db = new RL2_Entities();
                //  db.Configuration.ProxyCreationEnabled = false;
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Claim> query = new ObjectQuery<Scr_Claim>("RL2_Entities.Scr_Claim", objContext);
                IOrderedQueryable<Scr_Claim> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderBy(c => c.ClaimId);

                var data = GetQueryData(ioq, page_num);
                var count = GetQueryCount(ioq);


                var scr = new
                {
                    paging = Paging.Calc(page_num, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };
                dynamic lov = Load_LOV(data);
                dynamic result = TypeMerger.Merger.Merge(scr, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        #endregion

        #region "AdvancedSearch_Mode"
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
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
            try {
                // Get Count
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Claim> query = new ObjectQuery<Scr_Claim>("RL2_Entities.Scr_Claim", objContext);
                IOrderedQueryable<Scr_Claim> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                return GetQueryCount_ContentResult(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        private ActionResult _AdvancedSearch_Data(AdvancedSearchModel model)
        {

            try {
                if (model.bSaveRequest.Value) {
                    // Save Hit Count
                    foreach (SearchParameter p in model.par) {
                        SaveHitCount(new Scr_Claim(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.Claim, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.Claim, model.par.ToList());
                }

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Claim> query = new ObjectQuery<Scr_Claim>("RL2_Entities.Scr_Claim", objContext);
                IOrderedQueryable<Scr_Claim> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                ioq = ioq.OrderBy(c => c.ClaimId);
                var data = GetQueryData(ioq, model.page_num.Value);
                var count = GetQueryCount(ioq);


                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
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

        #endregion

        #region "LOV"
        private dynamic Load_LOV(List<Scr_Claim> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Claim(items);
        }
        #endregion

        #region"LoadDgcInfo_Benef"
        static public List<dgcInfo> LoadDgcInfo_Benef()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_BeneficiaryType, binding="BeneficiaryType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_BeneficiaryRelationship, binding="BeneficiaryRelationship", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Name, binding="BeneficiaryName", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Percentage, binding="BeneficiaryPercentage", width="150", readOnly="true" , datatype="Number", format="n2" },
                new dgcInfo { order=5, header=Resource.dgc_InceptionAge, binding="Age", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_InceptionDate, binding="InceptionDate", width="150", readOnly="true"  , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_BirthDate, binding="BirthDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=9, header=Resource.dgc_Gender, binding="Gender", width=null, readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=13, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=14, header=Resource.dgc_PostalCode, binding="PostCode", width="100", readOnly="true" },
                new dgcInfo { order=15, header=Resource.dgc_MobileNum, binding="CellPhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=16, header=Resource.dgc_HomeNum, binding="HomePhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=17, header=Resource.dgc_OfficeNum, binding="WorkPhoneNo", width=null, readOnly="true" }

            };

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "BeneficiaryName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Beneficiary;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadSubForm"
        private List<string> LoadSubForm()
        {
            var lv = new LOV_Entities();

            // Include Partial View from Details
            var result = lv.LOV_ClaimMappingForms.GroupBy(x => x.FormName).Select(c => "partial_details_" + c.Key.ToLower()).ToList();
            result.Add("partial_details_empty");                        // Include Dummy SubForms 
            

            // Include Partial View from Assessment
            var dir = Directory.GetFiles(string.Format("{0}/Views/Claim", HostingEnvironment.ApplicationPhysicalPath),
                            "partial_assessment*.cshtml", SearchOption.AllDirectories);
            foreach(string file in dir) {
                string partial_view = FileUtilities.GetFileNameWithoutExtension(file);
                if (partial_view != "partial_assessment") {
                    result.Add(partial_view);
                }
            }

            return result.Where(c => ViewExists(c)).ToList();           // Include Partial View which exists
        }
        #endregion

        // 2.0.7.0 (2019-5-10)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetDetails"
        // Get All Related Details
        [ValidateFormToken]
        public ActionResult GetDetails(int? claimId)
        {
            try {

                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                dynamic result = null;
                var lv = new LOV_Entities();
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request

                        // ---------------------------------------------------------------------------------------------------------
                        // Details
                        var details = db.Scr_ClaimDetails.Where(c => c.ClaimId == claimId).FirstOrDefault();

                        // ----------------------------------------------------------------------------------------------------------
                        // Beneficiary
                        var benef = db.Scr_ClaimDetailsBeneficiary.Where(c => c.ClaimId == claimId).ToList();

                        // ----------------------------------------------------------------------------------------------------------
                        // Related Case
                        var clm = db.Scr_Claim.Where(c => c.ClaimId == claimId).FirstOrDefault();

                        var claim_form = lv.LOV_ClaimMappingForms.Where(c => c.ClaimBenefit_Key == clm.ClaimBenefit_LookupKey && c.ClaimNature_Key == clm.CliamNature_LookupKey).Select(c => c.FormName).FirstOrDefault();
                        int? cb_id = lv.LOV_ClaimBenefit.Where(c => c.LookupKey == clm.ClaimBenefit_LookupKey).Select(c => c.LookupId).FirstOrDefault();
                        int? cn_id = lv.LOV_ClaimNature.Where(c => c.LookupKey == clm.CliamNature_LookupKey).Select(c => c.LookupId).FirstOrDefault();

                        var qry_related_case = (claim_form == ClaimForms.HIP) ?
                                                db.Scr_ClaimRelatedCase.Where(c => c.PolicyId == clm.PolicyId_ && c.ClaimId != clm.ClaimId && c.ClaimSeqNo == clm.ClaimSeqNo_ && c.ClaimBenefit == cb_id && c.ClaimNature == cn_id) :
                                                db.Scr_ClaimRelatedCase.Where(c => c.PolicyId == clm.PolicyId_ && c.ClaimId != clm.ClaimId && c.ClaimSeqNo == clm.ClaimSeqNo_ && c.ClaimSerialNo != clm.ClaimSerialNo_);

                        var related_case = new List<treeviewItem>();
                        foreach (Scr_ClaimRelatedCase r in qry_related_case) {
                            var tvi = new treeviewItem();

                            // Header
                            tvi.header = r.ClaimNumber;

                            // ------------------------------------------------------
                            // items
                            var items = new List<treeviewItem>();

                            // Sub Level #1
                            var stvi1 = new treeviewItem() { header = string.Format(Resource.tvi_ClaimRelatedCase_Status, r.ClaimReceiveDate, r.AssessmentStatus, r.DeclineReason) };
                            items.Add(stvi1);


                            // Sub Level #2
                            var stvi2 = new treeviewItem() { header = string.Format(Resource.tvi_ClaimRelatedCase_Amount, r.AmountPayable, r.TotalClaimsAmount, r.FinalAmountPayable, r.PaymentDate) };
                            items.Add(stvi2);


                            // -----------------------------------------------------
                            // Add Items
                            tvi.items = items;
                            related_case.Add(tvi);

                        }
                        var clm_related_case = qry_related_case.Select(c => new { c.ClaimId, c.ClaimNumber }).ToList();

                        DoEncryptTextField(details);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection


                        result = new {
                            details = details,
                            benef = benef,
                            related_case = related_case,
                            clm_related_case = clm_related_case
                        };

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }
        #endregion

        #region "Update"
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_ClaimDetails, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);


            // ---------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Claim,
                    icon =  "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ClaimDetails, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isDetectChanged = false;
            Scr_ClaimDetails selectedDetails = null;
            Scr_Claim selected = null;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                var sv = new StoredProcedure_SV();

                // 1. Detect Change
                var clm = sv.ClaimDetails_DetectChanged(data.rec1.ClaimId, data.rec1.ModificationNum_.Value).FirstOrDefault();
                if (clm != null) {

                    // Get Claim Records and error message
                    isOK = false;
                    isDetectChanged = true;
                    selected = db.Scr_Claim.Where(c => c.ClaimId == data.rec1.ClaimId).FirstOrDefault();
                    selectedDetails = db.Scr_ClaimDetails.Where(c => c.ClaimId == data.rec1.ClaimId).FirstOrDefault();
                    msg = string.Format(Resource.msg_msg_Claims_DetectChanged,
                                        selected.ClaimNumber,
                                        selectedDetails.UpdateBy,
                                        selectedDetails.Updated)
                              + Resource.msg_msg_Claims_DetectChanged_Details;

                }


                // -----------------------------------------------------------------------------------
                // 2. Save Record
                if (!isDetectChanged) {
                    // Updated By 
                    RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs != null) {
                        data.rec1.UpdateBy = rs._UserName;
                    }
                    SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                    db.Entry(data.rec1).State = EntityState.Modified;
                    db.SaveChanges();

                }
               
            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                isDetectChanged = isDetectChanged
            };
            if (isDetectChanged) {
                dynamic claim = new {
                    selected = selected,
                    selectedDetails = selectedDetails
                };
                result = TypeMerger.Merger.Merge(result, claim);
            }
            if (!isOK) {
                dynamic dlg = new
                {
                    title = (!isDetectChanged) ? Resource.msg_title_Update_Claim : Resource.msg_title_Claims_DetectChanged,
                    icon = (!isDetectChanged) ? "error" : "warning",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "Validation Rule"

        // 2.0.12.0 (2020-6-10)     Bug fix WIB forms
        #region "Validate Record"
        private bool ValidateRecord(Scr_ClaimDetails rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            string form = string.Empty;
            if (options != null) {
                form = options.Where(c => c.key == "form").Select(c => c.value).FirstOrDefault();
            }
            switch (form) {
                case "partial_details_death_forms":
                    ret = ValidateRecord_Death_Forms(rec, ref strErr);
                    break;
                case "partial_details_hip_forms":
                case "partial_details_dib_forms":
                    ret = ValidateRecord_HIP(rec, ref strErr);
                    break;
                case "partial_details_wib_forms":
                    // 1.2.4.136 (2013-4-20)    Skip Validation
                    break;
                default:
                    ret = ValidateRecord_Default(rec, ref strErr);
                    break;
            }

            return ret;
        }

        #region "ValidateRecord_HIP"
        private bool ValidateRecord_HIP(Scr_ClaimDetails rec, ref StringBuilder strErr)
        {
            bool ret = true;

            if (rec.HospitalizedStartDate.HasValue == true && rec.HospitalizedEndDate.HasValue == true) {
                if (rec.HospitalizedStartDate > rec.HospitalizedEndDate) {
                    strErr.AppendLine(Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date);
                    ret = false;
                }
                else {
                    // 1.0.4.26 (2012-12-14)
                    if (rec.DoubleHospitalization == true) {

                        if (rec.HospitalizedStartDate_Double.HasValue == true && rec.HospitalizedEndDate_Double.HasValue == true) {
                            if (rec.HospitalizedStartDate_Double > rec.HospitalizedEndDate_Double) {
                                if (IsICU(rec.ClaimId) == true) {
                                    strErr.AppendLine(Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date_ICU);
                                }
                                else {
                                    strErr.AppendLine(Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date_Double);
                                }
                                ret = false;
                            }

                            if (rec.HospitalizedStartDate_Double < rec.HospitalizedStartDate || rec.HospitalizedStartDate_Double > rec.HospitalizedEndDate) {
                                if (IsICU(rec.ClaimId) == true) {
                                    strErr.AppendLine(string.Format(Resource.msg_msg_HSD_WithinHS_ICU, rec.HospitalizedStartDate, rec.HospitalizedEndDate));
                                }
                                else {
                                    strErr.AppendLine(string.Format(Resource.msg_msg_HSD_WithinHS, rec.HospitalizedStartDate, rec.HospitalizedEndDate));
                                }
                                ret = false;
                            }
                            if (rec.HospitalizedEndDate_Double < rec.HospitalizedStartDate || rec.HospitalizedEndDate_Double > rec.HospitalizedEndDate) {
                                if (IsICU(rec.ClaimId) == true) {
                                    strErr.AppendLine(string.Format(Resource.msg_msg_HED_WithinHS_ICU, rec.HospitalizedStartDate, rec.HospitalizedEndDate));
                                }
                                else {
                                    strErr.AppendLine(string.Format(Resource.msg_msg_HED_WithinHS, rec.HospitalizedStartDate, rec.HospitalizedEndDate));
                                }
                                ret = false;
                            }
                        }
                    }
                }

            }

            if (rec.TotalClaimsAmount < 0.0) {
                strErr.AppendLine(Resource.msg_msg_ClaimAmountCannotLessThenZero);
                ret = false;
            }

            if (rec.TotalClaimsAmount > rec.AmountPayable) {
                strErr.AppendLine(Resource.msg_msg_TotalClaimsAmountCannotExcessPayableAmount);
                ret = false;
            }

           
            return ret;
        }
        #endregion

        #region "ValidateRecord_Death_Forms"
        private bool ValidateRecord_Death_Forms(Scr_ClaimDetails rec, ref StringBuilder strErr)
        {
            bool ret = true;

            if (rec.TotalClaimsAmount < 0.0) {
                strErr.AppendLine(Resource.msg_msg_ClaimAmountCannotLessThenZero);
                ret = false;
            }

            //If rec.TotalClaimsAmount > rec.AmountPayable Then
            //    strErr.AppendLine(Resource.msg_msg_TotalClaimsAmountCannotExcessPayableAmount)
            //    ret = False
            //End If
            
            return ret;
        }
        #endregion

        #region "ValidateRecord_Default"
        private bool ValidateRecord_Default(Scr_ClaimDetails rec, ref StringBuilder strErr)
        {
            bool ret = true;

            if (rec.TotalClaimsAmount < 0.0) {
                strErr.AppendLine(Resource.msg_msg_ClaimAmountCannotLessThenZero);
                ret = false;
            }

            if (rec.TotalClaimsAmount > rec.AmountPayable) {
                strErr.AppendLine(Resource.msg_msg_TotalClaimsAmountCannotExcessPayableAmount);
                ret = false;
            }

            return ret;
        }

        #endregion

        #endregion


        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "HIP"
        [ValidateFormToken]
        public ActionResult CalculateHIP(ValidateModel<Scr_ClaimDetails, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isCalc = false;
            string icon = "error";
            var strErr = new StringBuilder();
            dynamic hip = null;         // return result for HIP Calculation

            // --------------------------------------------------------------------------------------------
            if (data.rec1 != null) {
                if (data.rec1.HospitalizedStartDate.HasValue && data.rec1.HospitalizedEndDate.HasValue) {
                    // -----------------------------------------------------------------------------------
                    // Validate Date Range before Calculation

                    // Start Date and End Date
                    if (data.rec1.HospitalizedStartDate.Value > data.rec1.HospitalizedEndDate.Value) {
                        strErr.AppendLine(Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date);
                        isOK = false;
                    }

                    // Start Date and End Date (Double)
                    if (data.rec1.DoubleHospitalization.Value && 
                        data.rec1.HospitalizedStartDate_Double.HasValue && 
                        data.rec1.HospitalizedEndDate_Double.HasValue) {
                        if (data.rec1.HospitalizedStartDate_Double.Value > data.rec1.HospitalizedEndDate_Double.Value) {
                            strErr.AppendLine(IsICU(data.rec1.ClaimId) ? 
                                              Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date_ICU : 
                                              Resource.msg_msg_HospitalizedDateNot_StartDate_GreaterThan_End_Date_Double);
                            isOK = false;
                        }

                    }

                    // ----------------------------------------------------------------------------------------
                    // If no error, start HIP Calculation
                    if (isOK) {
                        isCalc = true;
                        var sv = new StoredProcedure_SV();
                        var cal = sv.Claim_HIP_Calculation(data.rec1.ClaimId,
                                                           data.rec1.HospitalizedStartDate,
                                                           data.rec1.HospitalizedEndDate,
                                                           data.rec1.DoubleHospitalization.Value,
                                                           data.rec1.HospitalizedStartDate_Double,
                                                           data.rec1.HospitalizedEndDate_Double).FirstOrDefault();
                        if (cal != null) {
                            // Warning Message
                            if (!string.IsNullOrWhiteSpace(cal.ReturnMsg)) {
                                icon = "warning";
                                strErr.AppendLine(cal.ReturnMsg);
                                isOK = false;
                            }

                            // Save Calculation Result (in sync with Scr_ClaimDetails field name
                            hip = new {
                                PeriodStartDate = cal.PeriodStartDate,
                                Unit_Benefit = cal.Unit_Benefit,
                                CalcDay = cal.HospitalizedDay,
                                CalcDay_Double = cal.HospitalizedDay_Double,
                                TotalClaimsAmount = cal.ClaimAmount
                            };

                        }
                    }

                }
            }

            // --------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (isOK) {

                dynamic calc_result = new { hip = hip };
                result = TypeMerger.Merger.Merge(result, hip);
            }
            else {
                dynamic fail_result = new
                {
                    title = (!isCalc) ? Resource.msg_title_Invalid_Claim : Resource.msg_title_HospitalizedDayCalc,
                    icon = icon,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, fail_result);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private bool IsICU(int claim_id)
        {

            bool ret = false;
            var db = new RL2_Entities();
            var rec = db.Scr_Claim.Where(c => c.ClaimId == claim_id).FirstOrDefault();
            if (rec != null) {
                ret = (rec.IsDouble_.Value && rec.ClaimAmountPercent_ == 300.0);
            }

            return ret;


        }
        #endregion

        #region "GetClaim"
        static public Scr_Claim GetClaim(int claim_id, RL2_Entities db)
        {
            var clm = db.Scr_Claim.Where(c => c.ClaimId == claim_id).FirstOrDefault();
            DoEncryptTextField(clm);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            return clm;
        }
        #endregion
    }
}