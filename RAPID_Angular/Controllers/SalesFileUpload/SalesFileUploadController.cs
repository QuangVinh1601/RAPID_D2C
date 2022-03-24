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
using RAPID_Angular.Hubs;
using Microsoft.AspNet.SignalR;
using System.Diagnostics;
using System.IO;
using System.Web.Hosting;
using System.Data.Entity;
using static RAPID_Angular.Helper.StoredProcedure_SV;
using System.Security.Principal;

using SimpleImpersonation;

namespace RAPID_Angular.Controllers
{

    // Devired by RapidBaseController
    [Permission(form_name = Permission.SalesFileUpload, form_name2 = Permission.SalesFileUpload)]
    public partial class SalesFileUploadController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "SalesFileUpload";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);        // 1.9.5.0 (2018-6-8)

            // 2.1.5.0 (2021-8-19)  Load data from UploadFileExtension Table and then set value to ViewBag.AcceptFileType
            LoadUploadFileExtension("SFU");

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var partial_views = new List<string>();

            var tabMaster_lst = LoadTabMaster();
            if (tabMaster_lst.Count > 0) {
                partial_views.AddRange(tabMaster_lst.Select(c => c.pane));
            }

            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                partial_views.AddRange(tab_lst.Where(c => ViewExists(c.pane)).Select(c => c.pane));     // Verify existing of partial view 
            }
           
            // we need to also cache various claim details subforms here....
            partial_views.AddRange(LoadSubForm());

            ViewBag.PartialViews = partial_views;


            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {

            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();


            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.SalesFileUpload, "Sales File Upload_Staging");


            // 1.9.2.0 (2018-4-24)
            // Search
            var exclude_lst = new List<string>();
            var rename_lst = new List<RenameDisplayNameModel>();

            exclude_lst.Add("_isDelete");       // 1.9.7.0 (2018-7-24)

            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var search = LoadEntity_DataField(new Scr_SalesUpload_StagingTable(), exclude_lst.ToArray(), rename_lst);

            var partial_salesuploaderrordetails = new
            {
                dgc = SalesFileUploadErrorDetailsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.SalesFileUpload, "Sales File Upload_Error Details")

            };
  
            var children = new
            {
                partial_salesuploaderrordetails = partial_salesuploaderrordetails
            };

            // 1.9.5.0 (2018-6-4)
            var dgc = LoadDgcInfo();
            var dgcDelete = LoadDgcInfo_Delete(dgc);


            dynamic result = new
            {
                formId = "sfu_staging",
                perm = perm,
                dgc = dgc,
                dgcDelete = dgcDelete,          // 1.9.5.0 (2018-6-4)
                tab = LoadTab(),
                tabMaster = LoadTabMaster(),
                search = search,
                cxtMnu = LoadCxtMenu(),
                children = children,

                // Other Forms
                task_event = SalesFileUploadUploadEventsController.LoadConfig_Form(HttpContext.Session.SessionID),      // 2.1.4.0 (2021-7-14)
                precheck_upload = SalesFileUploadPreCheckUploadController.LoadConfig_Form(),

                rsx = LoadRsx()

            };
            result = TypeMerger.Merger.Merge(result, basic);


            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);

        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.SalesFileUpload);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_FileName , binding="FileName", width="300", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_SequenceNumber, binding="SequenceNo", width="200", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_RecordType, binding="RecordType", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Error, binding="ErrorReason", width="200", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_Name, binding="Name", width="200", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_Gender, binding="Sex", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_BirthDate, binding="DOB", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_Race, binding="Race", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=13, header=Resource.dgc_PostalCode, binding="PostCode", width="100", readOnly="true" },
                new dgcInfo { order=14, header=Resource.dgc_HomeNum, binding="HomeTel", width="150", readOnly="true" },
                new dgcInfo { order=15, header=Resource.dgc_MobileNum, binding="MobileNumber", width="150", readOnly="true" },
                new dgcInfo { order=16, header=Resource.dgc_EmailAddress, binding="EmailAddress", width="150", readOnly="true" },
                new dgcInfo { order=17, header=Resource.dgc_IntegrationID, binding="PersonalId", width="150", readOnly="true" },
                new dgcInfo { order=18, header=Resource.dgc_AccountNumber, binding="AccountNo", width="150", readOnly="true" },
                new dgcInfo { order=19, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true" },
                new dgcInfo { order=20, header=Resource.dgc_SalesOrderDate, binding="SalesOrderDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=21, header=Resource.dgc_EffectiveDate, binding="PolicyEffectiveDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=22, header=Resource.dgc_ProductCode, binding="ProductCode", width="100", readOnly="true" },
                new dgcInfo { order=23, header=Resource.dgc_BenefitLevel, binding="BenefitLevel", width="150", readOnly="true" },
                new dgcInfo { order=24, header=Resource.dgc_Coverage, binding="CoverCode", width="150", readOnly="true" },
                new dgcInfo { order=25, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true" },
                new dgcInfo { order=26, header=Resource.dgc_CampaignName, binding="CampaignCode", width="250", readOnly="true" },
                new dgcInfo { order=27, header=Resource.dgc_TMCode, binding="TMCode", width="250", readOnly="true" },
                new dgcInfo { order=28, header=Resource.dgc_XRefCode, binding="XReferencePolicyNumber", width="200", readOnly="true" },

                new dgcInfo { order=29, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
                new dgcInfo { order=30, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},

                new dgcInfo { order=31, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" },
                new dgcInfo { order=32, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate}
            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 2.0.2.0 (2018-10-11)


            // Revise Order and Width based on UserProfile
            string edit_form = "Sales File Upload_Staging";
            SetDgcOrder_Width(ref dgci, edit_form);

            // 1.9.5.0 (2018-6-5)  Enforce FileName, SequenceNo, RecordType, ErrorReason, Name should be at front position.
            string[] bindings = { "FileName" , "SequenceNo", "RecordType", "ErrorReason", "Name" };
            int order = 1;
            foreach(string binding in bindings) {
                var dgc = dgci.Where(c => c.binding == binding).FirstOrDefault();
                if (dgc != null) {
                    dgc.order = order;
                    order = order + 1;
                }
            }
            foreach(var r in dgci.Where(c => !bindings.Contains(c.binding)).OrderBy(c => c.order)) {
                r.order = order;
                order = order + 1;
            }


            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 2.0.2.0 (2018-10-11)
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadDcgInfo_Delete"
        public List<dgcInfo> LoadDgcInfo_Delete(List<dgcInfo> dgci)
        {
            var dgciDelete = new List<dgcInfo>();

            if(dgci != null) {
                dgciDelete.AddRange(dgci);
                var seqno = dgci.Where(c => c.binding == "SequenceNo").FirstOrDefault();
                int pos = (seqno != null) ? seqno.order.Value : dgci.Count;
                dgciDelete.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_Selected, binding = "_isDelete", width = "100", readOnly="false" });

               
            }
            int order = 1;
            foreach (var r in dgciDelete.OrderBy(c => c.order)) {
                r.order = order;
                order = order + 1;
            }

            return dgciDelete.OrderBy(c => c.order).ToList(); 
        }
        #endregion

        #region "LoadTab"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_SalesFileUpload();
        }
        #endregion

        #region "LoadTabMaster"
        public List<tabInfo> LoadTabMaster()
        {
            var lst = new tabInfo();
            return lst.Load_SalesFileUploadMaster();
        }
        #endregion

        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            dynamic sfu = new
            {
                info_SequenceNumber = Resource.info_SequenceNumber,
                lbl_SalesFileUpload = Resource.lbl_SalesFileUpload,
                lbl_SalesFileUploadStatus = Resource.lbl_SalesFileUploadStatus,
                status_DeleteSalesRecordInProgress = Resource.status_DeleteSalesRecordInProgress,
                status_ImportSalesFile = Resource.status_ImportSalesFile,
                msg_msg_SalesRecordNotVaidatedYet = Resource.msg_msg_SalesRecordNotVaidatedYet
            };
            rsx = TypeMerger.Merger.Merge(rsx, sfu);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region "LoadSubForm"
        private List<string> LoadSubForm()
        {

            var result = new List<string>();

            // Include Partial View for Subform
            var dir = Directory.GetFiles(string.Format("{0}/Views/SalesFileUpload", HostingEnvironment.ApplicationPhysicalPath),
                            "partial_subform*.cshtml", SearchOption.AllDirectories);
            foreach (string file in dir) {
                string partial_view = FileUtilities.GetFileNameWithoutExtension(file);
                result.Add(partial_view);
            }

            return result.Where(c => ViewExists(c)).ToList();           // Include Partial View which exists
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.SalesFileUpload );
            if (perm != null) {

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

        #region  "Data Action"

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_SalesUpload_StagingTable()), JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 1.9.5.0 (2018-6-4)
        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(int? id = 1, bool? show_all_users = false, bool? show_all_rec = false, bool? delete_mode = false)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_all_users.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_all_rec.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!delete_mode.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // for show all record mode, id must be = 1
                id = (!show_all_rec.Value) ? id : 1;

                // Find whenever there is saved search query before
                var das = (!show_all_rec.Value) ? LoadSearchQuery(Entities.SalesFileUpload) : null;
                if (das != null) {
                    switch (das.FetchDataMode) {
                        case FetchDataModes.AllRecords:
                            return AllRecords_Data(id, show_all_users, delete_mode);    // 1.9.5.0 (2018-6-4)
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
                            return SimpleSearch_Data(par, false, show_all_users.Value);
                        case FetchDataModes.AdvancedSearch:
                            return _AdvancedSearch_Data(
                                new AdvancedSearchModel {
                                    par = das.SearchParameters,
                                    page_num = id,
                                    bSaveRequest = false,
                                    show_all_users = show_all_users
                                });
                        default:
                            return AllRecords_Data(id, show_all_users, delete_mode);    // 1.9.5.0 (2018-6-4)
                    }
                }
                else {
                    return AllRecords_Data(id, show_all_users, delete_mode);            // 1.9.5.0 (2018-6-4)
                }
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion

       

        // 1.9.5.0 (2018-6-4)       Add DeleteMode  for All Records Mode ONLY
        // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1, bool? show_all_users = false, bool? delete_mode = false)
        {

            try {
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_all_users.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!delete_mode.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.SalesFileUpload);

                var lst = new List<SearchParameter>();

                // Main Insured 
                lst.Add(new SearchParameter {
                    field = "RecordTypeId",
                    parameter = "1",
                    type = "DoubleOrInt32",
                    oper = "="
                });

                // Record owner
                if (!show_all_users.Value) {
                    lst.Add(new SearchParameter {
                        field = "CreatedBy",
                        parameter = _UserName,
                        type = "String",
                        oper = "eq"
                    });
                }

                // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
                dynamic result = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var objContext = ((IObjectContextAdapter)db).ObjectContext;
                        var query = new ObjectQuery<Scr_SalesUpload_StagingTable>("RL2_Entities.Scr_SalesUpload_StagingTable", objContext);
                        query = Entity_AdvancedSearchQuery(query, lst);

                        List<string> SeqNo = query.OrderBy(c => c.SequenceNo)
                                                .Select(c => c.SequenceNo)
                                                .ToList();

                        // 1.9.5.0 (2018-6-4)
                        int count = SeqNo.Count;

                        var data = GetQueryData(db, SeqNo, (delete_mode.Value) ? -1 : page_num.Value);
                        if (delete_mode.Value) {
                            result = new {
                                data = data,
                                qry = Resource.tooltip_AllRecords
                            };
                        }
                        else {
                            var scr = new {
                                paging = Paging.Calc(page_num.Value, count),
                                data = data,
                                qry = Resource.tooltip_AllRecords
                            };
                            dynamic lov = Load_LOV(data);
                            result = TypeMerger.Merger.Merge(scr, lov);
                        }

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

        // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SimpleSearch_Mode"
        [ValidateFormToken]
        public ActionResult SimpleSearch_Data(SimpleSearchModel par, bool bSaveRequest = true, bool show_all_users = false)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                // ---------------------------------------------------------------------------------------------------------------
                // Convert DateTime
                if (par.type == "DateTime") {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }

                // Save Request
                if (bSaveRequest) {
                    // Save Hit Count
                    SaveHitCount(new Scr_SalesUpload_StagingTable(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.SalesFileUpload, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.SalesFileUpload, par);

                }

                // ------------------------------------------------------------------------------------------------------------------
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;


                var lst = new List<SearchParameter>();

                // Main Insured 
                lst.Add(new SearchParameter
                {
                    field = "RecordTypeId",
                    parameter = "1",
                    type = "DoubleOrInt32",
                    oper = "="
                });


                // Record owner
                if (!show_all_users) {
                    lst.Add(new SearchParameter
                    {
                        field = "CreatedBy",
                        parameter = _UserName,
                        type = "String",
                        oper = "eq"
                    });
                }

                // ------------------------------------------------------------------------------------------------------------------
                // Simply Search Criertia  ** => Convert to Advance Search
                lst.Add(new SearchParameter
                {
                    field = par.field,
                    parameter = par.parameter,
                    type = par.type, 
                    oper = AdvSearchOper(par.type, par.parameter)
                });
                // ------------------------------------------------------------------------------------------------------------------


                // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
                // Screen Data
                dynamic result = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var objContext = ((IObjectContextAdapter)db).ObjectContext;
                        var query = new ObjectQuery<Scr_SalesUpload_StagingTable>("RL2_Entities.Scr_SalesUpload_StagingTable", objContext);
                        query = Entity_AdvancedSearchQuery(query, lst);

                        List<string> SeqNo = query.OrderBy(c => c.SequenceNo)
                                                .Select(c => c.SequenceNo)
                                                .ToList();

                        int count = SeqNo.Count;
                        var data = GetQueryData(db, SeqNo, page_num);
                        var scr = new
                        {
                            paging = Paging.Calc(page_num, count),
                            data = data,
                            qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                        };
                        dynamic lov = Load_LOV(data);
                        result = TypeMerger.Merger.Merge(scr, lov);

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

        // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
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

        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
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
                // ---------------------------------------------------------------------------------------
                var lst = new List<SearchParameter>();

                // Main Insured 
                lst.Add(new SearchParameter {
                    field = "RecordTypeId",
                    parameter = "1",
                    type = "DoubleOrInt32",
                    oper = "="
                });


                // Record owner
                if (!model.show_all_users.Value) {
                    lst.Add(new SearchParameter {
                        field = "CreatedBy",
                        parameter = _UserName,
                        type = "String",
                        oper = "eq"
                    });
                }

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // ---------------------------------------------------------------------------------------
                // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
                string json = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var objContext = ((IObjectContextAdapter)db).ObjectContext;
                        var query = new ObjectQuery<Scr_SalesUpload_StagingTable>("RL2_Entities.Scr_SalesUpload_StagingTable", objContext);
                        query = Entity_AdvancedSearchQuery(query, lst);
                        int count = query.Count();
                        json = JsonConvert.SerializeObject(new { count = count });

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return new ContentResult { Content = json, ContentType = "application/json" };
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
                        SaveHitCount(new Scr_SalesUpload_StagingTable(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.SalesFileUpload, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.SalesFileUpload, model.par.ToList());
                }

                var lst = new List<SearchParameter>();

                // Main Insured 
                lst.Add(new SearchParameter {
                    field = "RecordTypeId",
                    parameter = "1",
                    type = "DoubleOrInt32",
                    oper = "="
                });


                // Record owner
                if (!model.show_all_users.Value) {
                    lst.Add(new SearchParameter {
                        field = "CreatedBy",
                        parameter = _UserName,
                        type = "String",
                        oper = "eq"
                    });
                }

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());


                // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
                // Screen Data
                dynamic result = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var objContext = ((IObjectContextAdapter)db).ObjectContext;
                        var query = new ObjectQuery<Scr_SalesUpload_StagingTable>("RL2_Entities.Scr_SalesUpload_StagingTable", objContext);
                        query = Entity_AdvancedSearchQuery(query, lst);

                        List<string> SeqNo = query.OrderBy(c => c.SequenceNo)
                                                .Select(c => c.SequenceNo)
                                                .ToList();

                        int count = SeqNo.Count;
                        var data = GetQueryData(db, SeqNo, model.page_num.Value);
                        var scr = new {
                            paging = Paging.Calc(model.page_num.Value, count),
                            data = data,
                            qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
                        };
                        dynamic lov = Load_LOV(data);
                        result = TypeMerger.Merger.Merge(scr, lov);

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

        // 1.9.5.0 (2018-6-4)    Add page_num = 1 => Load All Records
        #region "GetQueryData"
        public List<Scr_SalesUpload_StagingTable> GetQueryData(RL2_Entities db, List<string> SeqNo, int page_num = -1)
        {
            int start = 0;
            if (page_num > 1) {
                start = (page_num - 1) * _PageSize;
            }

            // 1.9.5.0 (2018-6-4)
            var data = (page_num == -1) ?
                        db.Scr_SalesUpload_StagingTable
                          .AsEnumerable()
                          .Where(c => SeqNo.Contains(c.SequenceNo))
                          .OrderBy(c => c.SequenceNo).ThenBy(c => c.RecordType_SortOrder)
                          .ToList() :
                        db.Scr_SalesUpload_StagingTable
                          .AsEnumerable()
                          .Where(c => SeqNo.Skip(start).Take(_PageSize).Contains(c.SequenceNo))
                          .OrderBy(c => c.SequenceNo).ThenBy(c => c.RecordType_SortOrder)
                          .ToList();


            // set default value if null
            List<DefaultValues> d_lst = GetDefaultValues();

            var data_grp = new List<Scr_SalesUpload_StagingTable>();
            foreach (var s in data.Where(c => c.RecordTypeId == 1).OrderBy(c => c.SequenceNo)) {
                DoSetRecordDefaultValue(s, d_lst);  // Set Default if null
                DoEncryptTextField(s);              // 2.1.5.0 (2021-8-30)

                var children = data.Where(c => c.RecordTypeId != 1 && c.SequenceNo == s.SequenceNo).OrderBy(c => c.RecordType_SortOrder).ToList();
                if (children.Count() > 0) {
                    foreach(var t in children) {
                        DoSetRecordDefaultValue(t, d_lst);  // Set Default if null
                        DoEncryptTextField(t);              // 2.1.5.0 (2021-8-30)
                    }
                    s._children = children;
                }
                data_grp.Add(s);
            }
            return data_grp;
        }
        #endregion

        #region "GetDefaultValues"
        public List<DefaultValues> GetDefaultValues()
        {
            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("CustomerValueIndicator", typeof(string), "0", true));                  // Set default Value = false if null value
            d_lst.Add(new DefaultValues("DependantsNumberOtherDependants", typeof(string), "0", true));           // Set default Value = false if null value
            return d_lst;
        }
        #endregion

        #endregion

        #region "LOV"
        private dynamic Load_LOV(List<Scr_SalesUpload_StagingTable> items)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_SalesUploadFiles(items);
        }
        #endregion

        #region "LOV_ProductPaymemt"
        [ValidateFormToken]
        public ActionResult LOV_ProductPayment(IEnumerable<string> prod_codes)
        {
            var lovs = new LoadLOV();
            var result = lovs.LOV_SalesUploadFiles_Product_Payment(prod_codes);
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "GetOtherUsers"

        public partial class SfuUser
        {
            public int? user_id { get; set; }
            public string user_name { get; set; }
            public int? rec_size { get; set; }
            public string desc { get; set; }
        }


        [ValidateFormToken]
        public ActionResult GetOtherUsers()
        {
            bool isOK = true;
            string errmsg = null;
            var lst = new List<SfuUser>();
            try {

                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                foreach (var r in sv.SalesRecord_OtherUsersList(rs._UserId.Value)) {
                    lst.Add(new SfuUser
                    {
                        user_id = r.UserID,
                        user_name = r.UserName,
                        rec_size = r.RecSize,
                        desc = string.Format("{0} ({1:#,###;(#,###);0})", r.UserName, r.RecSize)
                    });
                }
        
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                lst = lst
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUploadError,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Transfer"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Transfer(int transfer_user_id)
        {
            bool isOK = true;
            string msg = string.Empty;

            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();
                sv.SalesRecord_TransferRecord(rs._UserId.Value, transfer_user_id);

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_TransferSalesUploadRec,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_SalesUpload_StagingTable, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            try {
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                var db = new RL2_Entities();

                data.rec1.UpdatedBy = rs._UserName;
                db.Entry(data.rec1).State = EntityState.Modified;

                //if (data.rec1._children != null) {
                //    foreach(var r in data.rec1._children) {
                //        r.UpdatedBy = rs._UserName;
                //        db.Entry(r).State = EntityState.Modified;
                //    }
                //}

                db.SaveChanges();

            } catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUpload,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(SaveModel<Scr_SalesUpload_StagingTable, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            try {
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                var db = new RL2_Entities();

                if (data.rec1._children != null) {
                    foreach (var r in data.rec1._children) {
                        r.UpdatedBy = rs._UserName;
                        db.Entry(r).State = EntityState.Deleted;
                    }
                }
                data.rec1.UpdatedBy = rs._UserName;
                db.Entry(data.rec1).State = EntityState.Deleted;

                db.SaveChanges();

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUpload,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 1.9.5.0 (2018-6-5)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "DeleteBatch"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult DeleteBatch(SaveModel<IEnumerable<int>, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            bool isOK = true;
            string msg = string.Empty;

            try {
                var sv = new StoredProcedure_SV();

                // SFU ID Array
                string sfu_id_arr = string.Empty;
                foreach (int r in data.rec1) {
                    sfu_id_arr = sfu_id_arr + r.ToString() + ",";
                }
                if (sfu_id_arr.Length > 0) {
                    sfu_id_arr = sfu_id_arr.Substring(0, sfu_id_arr.Length - 1);
                }

                msg = sv.DeleteBatchSalesFileRecords(sfu_id_arr);
                if (!string.IsNullOrEmpty(msg))
                    isOK = false;

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUpload,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 1.9.5.0 (2018-6-5)
        #region "DeleteAll"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult DeleteAll()
        {
            bool isOK = true;
            string msg = string.Empty;

            try {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                msg = sv.DeleteAllSalesFileRecords(rs._UserId);
                if (!string.IsNullOrEmpty(msg))
                    isOK = false;

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_SalesFileUpload,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        #endregion

    }

}
