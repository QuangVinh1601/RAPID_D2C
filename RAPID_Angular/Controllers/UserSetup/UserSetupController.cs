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
using System.Diagnostics;
using System.DirectoryServices;

namespace RAPID_Angular.Controllers
{

    // Devired by RapidBaseController
    [Permission(form_name = Permission.UserSetup, form_name2 = Permission.UserSetup)]
    public partial class UserSetupController : RapidBaseController
    {
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(UserSetupModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "UserSetup";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var partial_views = new List<string>();

            var rs = SessionManager.Get<RapidSession>("rapid_session");
            partial_views.Add((rs._RoleBased) ? "partial_user_details_roled_based" : "partial_user_details_non_roled_based");


            var tabMaster_lst = LoadTabMaster();
            if (tabMaster_lst.Count > 0) {
                partial_views.AddRange(tabMaster_lst.Select(c => c.pane));
            }

            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                partial_views.AddRange(tab_lst.Select(c => c.pane));
            }

            if (rs._RoleBased) {
                var tabRole_lst = RoleController.LoadTab();
                partial_views.AddRange(tabRole_lst.Select(c => c.pane));
            }

            ViewBag.PartialViews = partial_views;

            // 2.2.0.0 (2021-9-30)  Load data from UploadFileExtension Table and then set value to ViewBag.AcceptFileType
            LoadUploadFileExtension("USER");


            if (model.id.HasValue)
            {
                var par = new SimpleSearchModel()
                {
                    page_num = 1,
                    type = "DoubleOrInt32",
                    field = "UserId",
                    parameter = model.id.ToString(),
                    display_field = SearchField.StringRemoveColon(Resource.lbl_UserId),
                    display_parameter = model.id.ToString()
                };
                SaveSearchQuery_SimpleSearch(Entities.UserAdmin, par);
            } else {
                SaveSearchQuery_AllRecords(Entities.UserAdmin);        // Reset to Show All Records every time when load page
            }

            // Reset to Show All Records every time when load page
            if (rs._RoleBased) {
                SaveSearchQuery_AllRecords(Entities.UserAdmin_History);    
            }
            else {
                SaveSearchQuery_AllRecords(Entities.UserAdmin_Template);    
            }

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
            var perm = SessionManager.LoadPermission(Permission.UserSetup);

            //// TEST
            //perm.c = true;
            //perm.d = true;
            //perm.r = true;
            //perm.u = true;



            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var exclude_lst = new List<string>();
            exclude_lst.Add("Description");
            exclude_lst.Add("Local_LastLoginDate");
            exclude_lst.Add("Local_LastPasswordChangedDate");
            exclude_lst.Add("FirstLogon");                          // 1.9.2.0 (2018-4-18)
            exclude_lst.Add("FistLogon");                           // 2.1.3.0 (2021-3-30)

            if (rs._AuthMode != AuthenticationMode.Forms_SQLMember) {
                exclude_lst.Add("IsLockedOut");
                exclude_lst.Add("LastLoginDate");
                exclude_lst.Add("LastPasswordChangedDate");
            }
            if (!rs._RoleBased) {                                   // 2.1.3.0 (2021-4-7)
                exclude_lst.Add("EmailAddress");
            }


            var search = LoadEntity_DataField(new Scr_Users(), exclude_lst.ToArray());




            // --------------------------------------------------------------------------------------------------------
            // Children
            var partial_permission = new
            {
                dgc = LoadDgcInfo_Permission(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, Permission.UserSetup + "_Permission")

            };

            dynamic children = new
            {
                partial_permission = partial_permission,
            };

            // 1.9.1.0 (2018-4-11)  Support Role-Based
            if (rs._RoleBased) {

                var partial_correspondence = new
                {
                    dgc = LoadDgcInfo_Correspondence(),
                    perm = SessionManager.LoadPermission(Permission.UserSetup, "User_Correspondence")
                };

                var partial_report = new
                {
                    dgc = LoadDgcInfo_Report(),
                    perm = SessionManager.LoadPermission(Permission.UserSetup, "User_Report")
                };

                var partial_role = new
                {
                    dgc = LoadDgcInfo_Role(),
                    perm = SessionManager.LoadPermission(Permission.UserSetup, Permission.UserSetup + "_Role"),
                    cxtMnu = LoadCxtMenu_Role()
                };


                var childen_role_based = new
                {
                    partial_correspondence = partial_correspondence,
                    partial_report = partial_report,
                    partial_role = partial_role
                };
                children = TypeMerger.Merger.Merge(children, childen_role_based);

            }
            Customize_LoadConfig_Children(ref children);


            // ---------------------------------------------------------------------------------
            // Basic + Core
            dynamic result = new
            {
                perm = perm,
                rsx = LoadRsx(),
                cxtMnu = LoadCxtMenu(),
                tab = LoadTab(),
                tabMaster = LoadTabMaster(),
                dgc = LoadDgcInfo(),
                children = children,
                search = search,
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // ---------------------------------------------------------------------------------
            // Other Forms
            if (rs._RoleBased) {
                dynamic cfg1 = new
                {
                    history = UserHistoryController.LoadConfig_Form(),
                    role = RoleController.LoadConfig_Form()
                };
                result = TypeMerger.Merger.Merge(result, cfg1);


            } else {
                dynamic cfg2 = new
                {
                    // Other Forms
                    template = TemplateController.LoadConfig_Form()
                };
                result = TypeMerger.Merger.Merge(result, cfg2);
            }

            Customize_LoadConfig(ref result);       // 1.9.6.0 (2018-7-9)



            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        // 1.9.6.0 (2018-7-9)
        partial void Customize_LoadConfig(ref object result);

        partial void Customize_LoadConfig_Children(ref object children);
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.UserAdmin);


            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {

                new dgcInfo { order=1, header=Resource.dgc_UserName, binding="UserName", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_FullName, binding="FullName", width="300", readOnly="true"},
                new dgcInfo { order=3, header=Resource.dgc_Department, binding="Department", width="300", readOnly="true"},
                new dgcInfo { order=4, header=Resource.dgc_Function, binding="Function", width="250", readOnly="true"},
                new dgcInfo { order=5,
                              header = (rs._AltProvider) ? Resource.dgc_AuthMode : Resource.dgc_BuiltInAcc,
                              binding = (rs._AltProvider) ? "AuthText_" : "AuthBuiltInAcc_" ,
                              width = "150",
                              readOnly ="true"},
                new dgcInfo { order=6, header=Resource.dgc_Administrator, binding="Administrator", width="150", readOnly="true"},

            };

            int order = 6;

            switch (rs._AuthMode) {
                case AuthenticationMode.Forms_SQLMember:

                    order = order + 1;
                    dgci.Add(new dgcInfo { order = order, header = Resource.dgc_AccountLockedOut, binding = "IsLockedOut", width = "150", readOnly = "true" });

                    order = order + 1;
                    dgci.Add(new dgcInfo { order = order, header = Resource.dgc_LastLoginDate, binding = "Local_LastLoginDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    order = order + 1;
                    dgci.Add(new dgcInfo { order = order, header = Resource.dgc_LastPasswordChangedDate, binding = "Local_LastPasswordChangedDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    break;
                case AuthenticationMode.Forms_ADMember:
                    order = order + 1;
                    dgci.Add(new dgcInfo { order = order, header = Resource.dgc_LastLoginDate, binding = "Local_LastLoginDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });
                    break;
                case AuthenticationMode.Windows:
                    break;
            }

            order = order + 1;
            dgci.Add(new dgcInfo { order = order, header = Resource.dgc_Updated, binding = "Updated", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

            order = order + 1;
            dgci.Add(new dgcInfo { order = order, header = Resource.dgc_UpdatedBy, binding = "UpdatedBy", width = "200", readOnly = "true" });


            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.UserSetup;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region"LoadDgcInfo_Permission"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Permission()
        {

            // Permission
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            var readOnly = (!(SessionManager.CheckPermission(Permission.UserSetup, CRUD.Update) && rs._Administrator)).ToString().ToLower();
            if (rs._RoleBased) {
                readOnly = "true";      // For Role Base, this is read only.
            }


            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_EditForm, binding="EditForm", width="250", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_View, binding="View", width="100", readOnly=readOnly },
              new dgcInfo { order=3, header=Resource.dgc_Edit, binding="Edit", width="100", readOnly=readOnly },
              new dgcInfo { order=4, header=Resource.dgc_AddNew, binding="Add", width="100", readOnly=readOnly },
              new dgcInfo { order=5, header=Resource.dgc_Delete, binding="Delete", width="100", readOnly=readOnly },

            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.UserSetup + "_Permission";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Correspondence"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Correspondence()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_ProductType, binding="ProductType", width="200", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_CorrespondenceType, binding="CorrespondenceType", width="200", readOnly="true"},
              new dgcInfo { order=3, header=Resource.dgc_Selected, binding="Selected", width="100", readOnly="true"},
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "User_Correspondence";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Report"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Report()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_ReportName, binding="ReportName", width="300", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Selected, binding="Selected", width="100", readOnly="true"},
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "User_Report";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Role"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Role()
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            string readOnly = (SessionManager.CheckPermission(Permission.UserSetup, CRUD.Update) && rs._Administrator) ? "false" : "true";  // 2.0.0 (2018-8-10)

            var db = new RL2_Entities();

            var mappingData = db.Scr_Role.OrderBy(c => c.RoleName)
                                           .Select(c => new MappingData { id = c.RoleId, value = c.RoleName })
                                           .ToList();


            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_RoleName, binding="RoleId", width="500" , readOnly=readOnly, mappingData=mappingData}
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.UserSetup + "_Role";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadTab"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_UserSetup();
        }
        #endregion

        #region "LoadTabMaster"
        public List<tabInfo> LoadTabMaster()
        {
            var lst = new tabInfo();
            return lst.Load_UserSetupMaster();
        }
        #endregion

        // 2.1.3.0 (2021-3-30)
        // 2.1.3.0 (2021-7-17)
        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();
            dynamic usr = new {
                status_UserInsert_PreparingData = Resource.status_UserInsert_PreparingData,     // 2.1.3.0 (2021-3-30)
                status_Searching_EmailAddress = Resource.status_Searching_EmailAddress          // 2.1.3.0 (2021-7-17)
            };
            rsx = TypeMerger.Merger.Merge(rsx, usr);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region  "Data Action"

      
        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Users()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.UserAdmin);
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
        //        field = "UserId",
        //        parameter = id.ToString(),
        //        display_field = SearchField.StringRemoveColon(Resource.lbl_UserId),
        //        display_parameter = id.ToString()
        //    };
        //    return SimpleSearch_Data(par, true);
        //}
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1)
        {
            try {
                if(!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.UserAdmin);

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter {
                    field = "Template_",
                    parameter = "false",
                    type = "Boolean",
                    oper = "="
                });

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Users>("RL2_Entities.Scr_Users", objContext);
                IOrderedQueryable<Scr_Users> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.AuthMode_).ThenBy(c => c.UserName);

                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("AccountCreated", typeof(bool), false, true));
                d_lst.Add(new DefaultValues("IsLockedOut", typeof(bool), false, true));

                var data = GetQueryData(ioq, 0, d_lst);

                // Further Filter Data per Auth Mode
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!rs._AltProvider) {
                    data = data.Where(c => (c.AuthMode_.Value == 0) || (c.AuthMode_ == (int)rs._AuthMode)).ToList();
                }

                var count = data.Count();

                var scr = new {
                    paging = Paging.Calc(0, count),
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
                var utc_field = new List<string>(new string[] { "LastLoginDate", "LastPasswordChangedDate" });
                if (par.type == "DateTime")
                {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");

                    // DateTime -> DateTimeUTC
                    if (utc_field.Any(c => c == par.field)) {
                        par.type = "DateTimeUTC";
                    }

                }



                if (bSaveRequest)
                {
                    // Save Hit Count
                    SaveHitCount(new Scr_Users(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.UserAdmin, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.UserSetup, par);

                }

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter
                {
                    field = "Template_",
                    parameter = "false",
                    type = "Boolean",
                    oper = "="
                });


                // ------------------------------------------------------------------------------------------------------------------
                // Simply Search Criertia  ** => Convert to Advance Search
                lst.Add(new SearchParameter
                {
                    field = par.field,
                    parameter = par.parameter,
                    type = par.type,
                    oper = AdvSearchOper(par.type, par.parameter)
                });


                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Users>("RL2_Entities.Scr_Users", objContext);
                IOrderedQueryable<Scr_Users> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.AuthMode_).ThenBy(c => c.UserName);



                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("AccountCreated", typeof(bool), false, true));
                d_lst.Add(new DefaultValues("IsLockedOut", typeof(bool), false, true));

                var data = GetQueryData(ioq, 0, d_lst);

                // Further Filter Data per Auth Mode
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!rs._AltProvider) {
                    data = data.Where(c => (c.AuthMode_.Value == 0) || (c.AuthMode_ == (int)rs._AuthMode)).ToList();
                }

                var count = data.Count();

                var scr = new
                {
                    paging = Paging.Calc(0, count),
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
                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter {
                    field = "Template_",
                    parameter = "false",
                    type = "Boolean",
                    oper = "="
                });

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Users>("RL2_Entities.Scr_Users", objContext);
                IOrderedQueryable<Scr_Users> ioq = Entity_AdvancedSearchQuery(query, lst);

                var data = ioq.ToList();

                // Further Filter Data per Auth Mode
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!rs._AltProvider) {
                    data = data.Where(c => (c.AuthMode_.Value == 0) || (c.AuthMode_ == (int)rs._AuthMode)).ToList();
                }

                var count = data.Count();

                var json = JsonConvert.SerializeObject(new { count = count });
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
                        SaveHitCount(new Scr_Users(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.UserAdmin, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.UserSetup, model.par.ToList());
                }

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter {
                    field = "Template_",
                    parameter = "false",
                    type = "Boolean",
                    oper = "="
                });

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Users>("RL2_Entities.Scr_Users", objContext);
                IOrderedQueryable<Scr_Users> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.AuthMode_).ThenBy(c => c.UserName);

                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("AccountCreated", typeof(bool), false, true));
                d_lst.Add(new DefaultValues("IsLockedOut", typeof(bool), false, true));

                var data = GetQueryData(ioq, 0, d_lst);

                // Further Filter Data per Auth Mode
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!rs._AltProvider) {
                    data = data.Where(c => (c.AuthMode_.Value == 0) || (c.AuthMode_ == (int)rs._AuthMode)).ToList();
                }

                var count = data.Count();

                var scr = new {
                    paging = Paging.Calc(0, count),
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
        private dynamic Load_LOV(List<Scr_Users> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_User(items);
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.UserSetup);
            if (perm != null) {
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

        #region "LoadCxtMenu_Role"
        static public List<cxtMenu> LoadCxtMenu_Role()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.UserSetup);
            if (perm != null) {
                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddRole,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Edit
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuEditRole,
                    action = "edit",
                    isAllow = perm.Edit.Value
                });
                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuRemoveRole,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });
            }
            return cxtMenus;
        }
        #endregion

        // 1.9.6.0 (2018-7-10)
        // 2.0.5.0 (2019-3-6)   Fix bug if Authentication.QueryActiveDirectory() not work due to wrong user/password
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord()
        {
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // New Record
                var rec = new Scr_Users();

                rec.UserID_ = 0;
                rec.AuthMode_ = (int)(!rs._AltProvider ? rs._AuthMode : AuthenticationMode.Forms_ADMember);     // WC 2018-7-11

                rec.Template_ = false;

                // 1.4.1.324 (2017-2-24)
                rec.UserName = string.Empty;

                // 1.3.3.237 (2016-3-3)
                rec.Administrator = false;

                // 1.2.3.93 (2012-9-4)
                rec.ResignedFlag = false;

                SetRecordDefaultValue(ref rec);         // Handle Customize ????

                // Permission
                IEnumerable<Scr_User_Permission> permissions = GetPermissionsFrom(0, 0);         // Read ONLY

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                dynamic result = new {
                    rec = rec,
                    permissions = permissions
                };

                //// 1.9.6.0 (2018-7-10)
                //// 2.0.5.0 (2019-3-6)
                //List<ADUserInfo> lov_ad = null;
                //try {
                //    //var db = new RL2_Entities();
                //    //if (!string.IsNullOrEmpty(System.Configuration.ConfigurationManager.ConnectionStrings["ADConnectionString"].ConnectionString) &&
                //    //    !db.Scr_SystemSetting.Any(c => c.Argument == "SecurityDisableAD_AutoSearch" && c.ControlValue == "1")) {
                //    //    lov_ad = Authentication.QueryActiveDirectory().OrderBy(c => c.user_name).ToList();
                //    //}
                //}
                //catch {

                //}


                //dynamic role_based = new
                //{
                //    lov_ad = lov_ad
                //};
                //result = TypeMerger.Merger.Merge(result, role_based);


                // Output Result
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }
        #endregion

        #region "Update"
        // 1.9.1.0 (2018-4-17)    Add Role Based Support
        // 2.2.2.0 (2022-2-22)    Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // rec1: scr_users, rec2: IEnumerable<scr_user_role>
        [ValidateFormToken]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Users, IEnumerable<Scr_User_Role>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, ref strErr);

            // 2) Validate User Role (for Role Based)
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {
                isOK = isOK & ValidateRoles(data.rec2, ref strErr);
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Users,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 1.9.1.0 (2018-4-17)    Add Role Based Support
        // 2.2.2.0 (2022-2-22)    Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // rec1: scr_users, rec2: IEnumerable<scr_user_role>, rec3: IEnumerable<Scr_User_Permission>
        [ValidateFormToken]
        public ActionResult Update(SaveModel<Scr_Users, IEnumerable<Scr_User_Role>, IEnumerable<Scr_User_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            try {
                var db = new RL2_Entities();
                Scr_Users up = data.rec1;


                // Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    up.UpdatedBy = rs._UserName;
                }

                SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                db.Entry(data.rec1).State = EntityState.Modified;
                db.SaveChanges();

                if (rs._RoleBased) {
                    // Update Roles
                    UpdateRoles(db, data.rec2);
                } else {
                    // Update Permission
                    UpdatePermissions(db, data.rec3);
                }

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
                    title = Resource.msg_title_Invalid_Users,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "AddNew"

        #region "ValidateAddNew"
        // 1.9.1.0 (2018-4-17)    Add Role Based Support
        // 2.2.2.0 (2022-2-22)    Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // rec1: scr_users, rec2: IEnumerable<scr_user_role>
        [ValidateFormToken]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Users, IEnumerable<Scr_User_Role>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, ref strErr, CRUD.Create);

            // 2) Validate User Role (for Role Based)
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {
                isOK =  isOK & ValidateRoles(data.rec2, ref strErr, CRUD.Create);
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = Resource.msg_title_Invalid_Users;
                string msg = strErr.ToString();

                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "AddNew"
        // 1.9.1.0 (2018-4-17)    Add Role Based Support
        // 2.2.2.0 (2022-2-22)    Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // rec1: scr_users, rec2: IEnumerable<scr_user_role>, rec3: IEnumerable<Scr_User_Permission>
        [ValidateFormToken]
        public ActionResult AddNew(SaveModel<Scr_Users, IEnumerable<Scr_User_Role>, IEnumerable<Scr_User_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_user_id = -1;
            string msg = string.Empty;
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 0) Trim UserName and FullName
                data.rec1.UserName = data.rec1.UserName.Trim();
                data.rec1.FullName = data.rec1.FullName.Trim();


                // 1) Create Account first if SQL Auth Mode
                if(data.rec1.AuthMode_.Value == (int)AuthenticationMode.Forms_SQLMember) {
                    string result1 = Authentication.CreateAccount(data.rec1.UserName, rs._UserId.Value, rs._AltProvider);       // 1.9.6.0 (2018-7-11)
                    if (result1.Trim() != "Success") {
                        isOK = false;
                        msg = result1;
                    }
                }

                // 2) Insert Scr_User 
                if (isOK) {

                    var db = new RL2_Entities();

                    db.Scr_Users.Add(data.rec1);
                    db.SaveChanges();


                    // Get New Contact Id
                    new_user_id = data.rec1.UserID_;


                    if (rs._RoleBased) {
                        // Save Roles
                       if( data.rec2 != null) {
                            if(data.rec2.Where(c => c.CRUD == "c").Count() > 0) {
                                foreach(var r in data.rec2.Where(c => c.CRUD == "c")) {
                                    r.UserId = new_user_id;
                                    r.UpdatedBy = rs._UserName;
                                    db.Scr_User_Role.Add(r);
                                }
                                db.SaveChanges();
                            }
                        }
                    } else {
                        // Save Permissions
                        if (data.rec3 != null) {
                            if (data.rec3.Count() > 0) {
                                foreach (var p in data.rec3) {
                                    p.UserId = new_user_id;
                                    p.UpdatedBy = rs._UserName;
                                    db.Scr_User_Permission.Add(p);
                                }
                                db.SaveChanges();
                            }
                        }
                    }

                }
               




            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            var search = new
            {
                field = "UserID_",
                parameter = new_user_id,
                display_field = SearchField.StringRemoveColon(Resource.lbl_UserId),
                display_parameter = new_user_id.ToString(),
                type = "DoubleOrInt32",
                page_num = 1

            };

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                search = (!isOK) ? null : search,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Insert_User,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_UserInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #endregion

        // 1.9.6.0    (2018-7-11)   Add  AltProvider
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"

        [ValidateFormToken]
        public ActionResult Delete(Scr_Users rec)
        {

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // 1) Not Allow to edit own account.
            if (rec.UserID_ == rs._UserId) {
                msg = Resource.msg_msg_UserNotAllowEditOwnAccount;
                isOK = false;
            }



            // 2) Handle Built-in or SQL Auth Account
            if (isOK) {
                if (rec.AuthMode_ == (int)AuthenticationMode.None) {
                    // Built-in Account cannot be deleted.
                    isOK = false;
                    msg = string.Format(Resource.msg_msg_DeleteUser_Build_In_NotAllow, rec.UserName);
                }
                else if (rec.AuthMode_ == (int)AuthenticationMode.Forms_SQLMember) {
                    // For SQL Auth : Deactivate Account firstly
                    string result2 = Authentication.RemoveAccount(rec.UserName, rs._UserId.Value, rs._AltProvider);     // 1.9.6.0 (2018-7-11)
                    if (result2.Trim() != "Removed") {
                        isOK = false;
                        msg = result2;
                    }
                }
            }
           

            // 3)  Delete r2_scr_users
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    rec.UpdatedBy = rs._UserName;
                    db.Entry(rec).State = EntityState.Deleted;
                    db.SaveChanges();
                }
                catch (Exception ex) {
                    isOK = false;
                    msg = ParseException(ex, GetMethodName());
                }
            }
            

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Delete_Users,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "Validate Rule"

        #region "Validate Record"
        // 2.1.3.0 (2021-3-30)      Add EmailAddress
        private bool ValidateRecord(Scr_Users rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            DoDecryptTextField(rec);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection


            bool ret = true;

            var db = new RL2_Entities();
            var rs = SessionManager.Get<RapidSession>("rapid_session");


            // 1.2.4.132 (2013-2-26)
            // Not Allow to edit own account.
            if (rec.UserID_ == rs._UserId) {
                strErr.AppendLine(Resource.msg_msg_UserNotAllowEditOwnAccount);
                ret = false;
            }

            // Whole Name
            if (string.IsNullOrEmpty(rec.FullName)) {
                strErr.AppendLine(Resource.msg_msg_NullWholeName);
                ret = false;
            }
            else {
                // Check whenever WholeName is already existed.
                bool dupWholeName = (operation_mode == CRUD.Create) ? 
                                    db.Scr_Users.Any(c => c.FullName == rec.FullName) : 
                                    db.Scr_Users.Any(c => c.FullName == rec.FullName && c.UserID_ != rec.UserID_);
                if (dupWholeName) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_ExistFullName, rec.FullName));
                    ret = false;
                }
            }

            // EmailAddress
            if (!string.IsNullOrEmpty(rec.EmailAddress)) {
                if (!ContactController.ValidateEmailAddress(rec.EmailAddress)) {        // 2.1.3.0 (2021-3-30)
                    strErr.AppendLine(Resource.msg_msg_EMailInvalidFormat);
                    ret = false;
                }
                else {
                    // Check whenever Email Address is already existed.
                    // 2.1.5.0 (2021-8-26)  Bugfix
                    var lv = new LOV_Entities();
                    if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "UserEmailAddressDuplicateCheck" && c.ControlValue == "1")) {
                        if (db.Scr_Users.Any(c => c.EmailAddress.Trim() == rec.EmailAddress.Trim() && 
                                                  c.UserID_ != rec.UserID_ && 
                                                  c.AuthMode_ == rec.AuthMode_)) {
                            strErr.AppendLine(string.Format(Resource.msg_msg_EMail_Already_Exists, rec.EmailAddress));
                            ret = false;
                        }
                    }
                }
            } 


            if (operation_mode == CRUD.Create) {
                // Account Name
                if (string.IsNullOrEmpty(rec.UserName)) {
                    strErr.AppendLine(Resource.msg_msg_NullUserName);
                    ret = false;
                }
                else {

                    // 1.0.4.x   Check Length of UserName 
                    // 1.2.0.63 (2012-3-8) This is for Forms Auth + SQL Member Provider
                    // 1.2.1.72 (2012-4-3) Get AuthMode from rec.AuthMode_
                    if (rec.AuthMode_ == Convert.ToInt32(AuthenticationMode.Forms_SQLMember)) {
                        int len = 0;
                        try {
                            len = Convert.ToInt32(db.Scr_SystemSetting.Where(c => c.Argument == "SecurityUserNameLength").Select(c => c.ControlValue).FirstOrDefault());
                        } catch (Exception ex) {

                        }

                        if (rec.UserName.Length < len) {
                            strErr.AppendLine(string.Format(Resource.msg_msg_UserNameMinLength, len));
                            ret = false;
                        }
                    }

                    // Check whenever UserName is already existed (case insensitive) and Trim
                    if (db.Scr_Users.Any(c => c.UserName.ToLower().Trim() == rec.UserName.ToLower().Trim())) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_ExistUserName, rec.UserName));
                        ret = false;
                    }
                }
            }


            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        //  partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret);          // 1.4.1.311 (2016-8-19)
        #endregion


        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add user_id on response
        #region "Default Forms"
        [ValidateFormToken]
        public ActionResult GetDefaultForms(int? user_id)
        {
            try {
                if (!user_id.HasValue || user_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var forms = db.Scr_User_Permission.Where(c => c.UserId == user_id && c.View.Value).Select(c => c.EditForm).ToList();
                var all_forms = lv.LOV_DefaultEditForms.OrderBy(c => c.EditForm).Select(c => new { id = c.Id, value = c.EditForm }).ToList();

                var result = new {
                    user_id = user_id,
                    default_forms = all_forms.Where(c => forms.Contains(c.value)).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add user_id at response
        #region "Permissions"
        [ValidateFormToken]
        public ActionResult GetPermissions(int? user_id)
        {
            try {

                if (!user_id.HasValue || user_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var permissions = db.Scr_User_Permission.Where(c => c.UserId == user_id).ToList();

                // Insert Missing Permission
                foreach (var s in lv.LOV_Permission) {
                    if (!permissions.Exists(c => c.EditFormId == s.EditFormId)) {
                        permissions.Add(new Scr_User_Permission {
                            UserId = user_id.Value,
                            EditFormId = s.EditFormId,
                            EditForm = s.EditForm,
                            View = false,
                            Edit = false,
                            Add = false,
                            Delete = false,
                            CRUD = "c"                  // Add New
                        });
                    }
                }

                var result = new {
                    user_id = user_id,
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        [ValidateFormToken]
        public ActionResult GetPermissionsFromTemplate(int? user_id = 0, int? template_id = 0)
        {
            try {
                if (!user_id.HasValue || user_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!template_id.HasValue || template_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var permissions = GetPermissionsFrom(user_id.Value, template_id.Value);
                var result = new {
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        private IEnumerable<Scr_User_Permission> GetPermissionsFrom(int user_id = 0, int template_id = 0)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            var permissions = new List<Scr_User_Permission>();

            if (user_id == 0 && template_id == 0) {
                // For AddNew Mode (read only)
                foreach (var s in lv.LOV_Permission) {
                    permissions.Add(new Scr_User_Permission
                    {
                        UserId = user_id,
                        EditFormId = s.EditFormId,
                        EditForm = s.EditForm,
                        View = true,
                        Edit = false,
                        Add = false,
                        Delete = false,
                        CRUD = "c"                  // Add New
                    });
                }

            }
            else {
                // For Update Mode
                var user = db.Scr_User_Permission.Where(c => c.UserId == user_id).ToList();
                var template = db.Scr_User_Permission.Where(c => c.UserId == template_id).ToList();

                foreach (var t in template) {
                    t.UserId = user_id;
                    t.CRUD = (user.Exists(c => c.EditFormId == t.EditFormId) && user_id != 0) ? "u" : "c";
                    permissions.Add(t);
                }
            }

            return permissions.OrderBy(c => c.EditForm).ToList();       // 2.0.9.0 (2019-11-27)
        }


        private void UpdatePermissions(RL2_Entities db, IEnumerable<Scr_User_Permission> perms)
        {
            if (db != null && perms != null) {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // Update
                var updates = perms.Where(c => c.CRUD == "u");
                if (updates.Count() > 0) {
                    foreach (var u in updates) {
                        u.UpdatedBy = rs._UserName;
                        db.Entry(u).State = EntityState.Modified;
                    }
                    db.SaveChanges();
                }
                // NewAdd
                var adds = perms.Where(c => c.CRUD == "c");
                if (adds.Count() > 0) {
                    foreach (var a in adds) {
                        a.UpdatedBy = rs._UserName;
                        db.Scr_User_Permission.Add(a);
                    }
                    db.SaveChanges();
                }
            }
        }
        #endregion

        #region "Correspondences and Reports"
        // 1.9.1.0 (2018-4-11)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add user_id at response
        [ValidateFormToken]
        public ActionResult GetCorrespondencesReports(int? user_id)
        {

            try {

                if (!user_id.HasValue || user_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();


                // ----------------------------------------------------------------------------------------
                // Correspondences
                var correspondences = db.Scr_User_Correspondence.Where(c => c.UserId == user_id && c.CorrespondenceType != null && c.ProductType != null).ToList();     // 1.9.2.0 (2018-4-20)
                if (correspondences.Count > 0) {
                    correspondences.ForEach(c => c.Selected = true);
                }

                // Insert Missing Correspondences
                foreach (var d in lv.LOV_PrintCorrespondence) {
                    if (!correspondences.Exists(c => c.CorrId == d.CorrId)) {
                        correspondences.Add(new Scr_User_Correspondence {
                            UserId = user_id.Value,
                            CorrId = d.CorrId,
                            ProductType = d.ProductType,
                            CorrespondenceType = d.CorrespondenceType,
                            Selected = false,
                            CRUD = "c"                  // Add New
                        });
                    }

                }


                // -------------------------------------------------------------------------------------------
                // Reports
                var reports = db.Scr_User_Report.Where(c => c.UserId == user_id && c.ReportFile != null).ToList();
                if (reports.Count > 0) {
                    reports.ForEach(c => c.Selected = true);
                }


                // Insert Missing Reports
                foreach (var e in lv.LOV_PrintReport) {
                    if (!reports.Exists(c => c.RptId == e.RptID)) {
                        reports.Add(new Scr_User_Report {
                            UserId = user_id.Value,
                            RptId = e.RptID,
                            ReportName = e.ReportName,
                            Selected = false,
                            CRUD = "c"                  // Add New

                        });
                    }
                }



                var result = new {
                    user_id = user_id,
                    correspondences = correspondences.OrderBy(c => c.CorrespondenceType).ThenBy(c => c.ProductType).ToList(),       // 2.2.1.0 (2021-12-15)
                    reports = reports.OrderBy(c => c.ReportName).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        #endregion

        #region "Role"

        [ValidateFormToken]
        public ActionResult NewRole(int user_id)
        {
            var db = new RL2_Entities();
           
            var rec = new Scr_User_Role();

            rec.RoleId = db.Scr_Role.OrderBy(c => c.RoleName).Select(c => c.RoleId).FirstOrDefault();

            rec.UserId = user_id;
            rec.CRUD = "c";

            SetRecordDefaultValue(ref rec);         // Handle Customize ????

            return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add user_id at response
        [ValidateFormToken]
        public ActionResult GetRoles(int? user_id)
        {

            try {

                if (!user_id.HasValue || user_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var roles = db.Scr_User_Role.Where(c => c.UserId == user_id).ToList();
                foreach (var r in roles) {
                    r.RoleId_Org = r.RoleId;
                }
                var result = new {
                    user_id = user_id,
                    roles = roles.OrderBy(c => c.RoleId).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          
        }

        private bool ValidateRoles(IEnumerable<Scr_User_Role> lst, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            if(lst == null) {
                strErr.AppendLine(Resource.msg_msg_NullRoleAssigned);
                ret = false;
            } else {

                var roles = lst.Where(c => c.CRUD != "d");      // Check c/r/u  Only;
                if( roles.Count() == 0) {
                    strErr.AppendLine(Resource.msg_msg_NullRoleAssigned);
                    ret = false;
                } else {
                    // Check any duplicate roles
                    var dup = roles.GroupBy(c => c.RoleId).Where(grp => grp.Count() > 1).Select(grp => grp.Key);
                    if (dup.Count() > 0) {
                        ret = false;
                        var db = new RL2_Entities();
                        foreach(var d in dup) {
                            string role_name = db.Scr_Role.Where(c => c.RoleId == d).Select(c => c.RoleName).FirstOrDefault();
                            strErr.AppendLine(string.Format(Resource.msg_msg_DuplicateRoleName, role_name));
                        }
                    }
                }
            }

            return ret;
        }

        private void UpdateRoles(RL2_Entities db, IEnumerable<Scr_User_Role> roles)
        {
            if (db != null && roles != null) {

                var rs = SessionManager.Get<RapidSession>("rapid_session");


                // Delete
                var deletes = roles.Where(c => c.CRUD == "d");
                if(deletes.Count() > 0) {
                    foreach(var d in deletes) {
                        d.UpdatedBy = rs._UserName;
                        db.Entry(d).State = EntityState.Deleted;
                    }
                    db.SaveChanges();
                }


                // Update
                var updates = roles.Where(c => c.CRUD == "u" && c.RoleId != c.RoleId_Org.Value);
                if (updates.Count() > 0) {
                    foreach (var u in updates) {

                        // Track
                        u.NewRoleId = u.RoleId;
                        u.RoleId = u.RoleId_Org.Value;

                        u.UpdatedBy = rs._UserName;
                        db.Entry(u).State = EntityState.Modified;
                    }
                    db.SaveChanges();
                }

                // NewAdd
                var adds = roles.Where(c => c.CRUD == "c");
                if (adds.Count() > 0) {
                    foreach (var a in adds) {
                        a.UpdatedBy = rs._UserName;
                        db.Scr_User_Role.Add(a);
                    }
                    db.SaveChanges();
                }
            }
        }

        #endregion

        // 1.9.6.0    (2018-7-11)   Add  AltProvider
        #region "Reset Default Password"

        [ValidateFormToken]
        public ActionResult ResetDefaultPassword(int user_id)
        {
            bool isOK = true;
            string msg = string.Empty;


            try {

                var db = new RL2_Entities();
                var rec = db.Scr_Users.Where(c => c.UserID_ == user_id).FirstOrDefault();

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                msg = Authentication.ResetPassword(rec.UserName, "", "", 0, 0, rs._UserId.Value, rs._AltProvider);    // 1.9.6.0    (2018-7-11)   Add  AltProvider  
                if (string.IsNullOrWhiteSpace(msg)) {

                    // Reset Password Succeed
                    msg = Resource.msg_msg_ResetPassword_Succeeded;
                    isOK = true;

                    // Update Users Record
                    rec.UpdatedBy = rs._UserName;

                    db.Entry(rec).State = EntityState.Modified;
                    db.SaveChanges();
                }
                else {
                    // Reset Passsword Fail
                    isOK = false;
                }

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result (both isOK = false/true, there is response message box)
            dynamic result = new
            {
                isOK = isOK,
                title = Resource.msg_title_ResetPassword,
                icon = isOK ? "info" : "error",
                content = TextToHtml(msg),
                button1 = Resource.btn_OK
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Unlock Account"
        [ValidateFormToken]
        public ActionResult UnlockAccount(int user_id)
        {
            bool isOK = true;
            string msg = string.Empty;


            try {

                var db = new RL2_Entities();
                var rec = db.Scr_Users.Where(c => c.UserID_ == user_id).FirstOrDefault();

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                isOK = Authentication.UnlockAccount(rec.UserName, rs._UserId.Value, rs._AltProvider);       // 1.9.6.0 (2018-7-11)

                msg = (isOK) ? Resource.msg_msg_AccountUnlockout_Succeed : Resource.msg_msg_AccountUnlockout_Fail;

                // Update Users Record
                rec.UpdatedBy = rs._UserName;

                db.Entry(rec).State = EntityState.Modified;
                db.SaveChanges();


            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result (both isOK = false/true, there is response message box)
            dynamic result = new
            {
                isOK = isOK,
                title = Resource.msg_title_ResetPassword,
                icon = isOK ? "info" : "error",
                content = TextToHtml(msg),
                button1 = Resource.btn_OK
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Activate/Deactivate Account"
        [ValidateFormToken]
        public ActionResult ActivateAccount(int user_id, bool activate)
        {
            bool isOK = true;
            string msg = string.Empty;


            try {

                var db = new RL2_Entities();
                var rec = db.Scr_Users.Where(c => c.UserID_ == user_id).FirstOrDefault();

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                if (activate) {
                    // Activate Account
                    string result1 = Authentication.CreateAccount(rec.UserName, rs._UserId.Value, rs._AltProvider);     // 1.9.6.0 (2018-7-11)
                    if (result1.Trim() != "Success") {
                        isOK = false;
                        msg = result1;
                    } else {
                        // Set ON Password Reset Flag
                        var sv = new StoredProdDataContext();
                        sv.r2_User_PasswordReset_SetFlag(rec.UserName, true);
                        
                    }
                } else {
                    // Deactivate Account
                    string result2 = Authentication.RemoveAccount(rec.UserName, rs._UserId.Value, rs._AltProvider);     // 1.9.6.0 (2018-7-11)
                    if (result2.Trim() != "Removed") {
                        isOK = false;
                        msg = result2;
                    }

                }


                // Update Users Record
                rec.UpdatedBy = rs._UserName;

                db.Entry(rec).State = EntityState.Modified;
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

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_UserSetupError,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.1.3.0 (2021-7-16)
        // 2.2.2.0 (2022-1-22)  FIX: Improper Neutralization of Special Elements used in an LDAP Query ('LDAP Injection') (CWE ID 90)  
        #region "QueryEmailAddress"
        [ValidateFormToken]
        public ActionResult QueryEmailAddress(string login_name = null) 
        {
            try {

                if (string.IsNullOrEmpty(login_name)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                string email = null;

                try {

                    // Search LOV_ADUserName directly.
                    var lv = new LOV_Entities();
                    email = lv.LOV_ADUserName.Where(c => c.UserName == login_name).Select(c => c.EmailAddress).FirstOrDefault();


                    //var db = new StoredProdDataContext();
                    //string username = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Name");
                    //string password = db.r2_SystemConfiguration_Query("CmdShellProxyAccount_Pwd");
                    //if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password)) {
                    //    db.r2_GetRaPIDCredential("Windows", ref username, ref password);
                    //}
                    //string path = System.Configuration.ConfigurationManager.ConnectionStrings["ADConnectionString"].ConnectionString;
                    //var de = new DirectoryEntry(path, username, password);
                    //var ds = new DirectorySearcher(de);
                    //ds.Filter = "(SAMAccountName=" + login_name + ")";// username is the loginid of the user
                    //ds.PropertiesToLoad.Add("name");                // full name
                    //var sr = ds.FindOne(); //finding the mail id        
                    //if (sr != null) {
                    //    if (sr.Properties["name"] != null) {
                    //        string full_name = sr.Properties["name"][0].ToString();
                    //        //  Debug.WriteLine("Name: " + sr.Properties["Name"][0].ToString());

                    //        if (!string.IsNullOrWhiteSpace(full_name))
                    //            email = Authentication.SearchEmailAddress(de, full_name);


                    //    }
                    //}
                }
                catch (Exception ex) {

                }

                // 2.1.5.0 (2021-9-1)   This field will be always encrpyted
                dynamic result = new {
                    email = EncryptText(email)   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                };
                if (string.IsNullOrEmpty(email)) {
                    dynamic dlg = new {
                        title = Resource.msg_title_SearchEmailAddress,
                        icon = "warning",
                        content = TextToHtml(Resource.msg_msg_NoEmailAddressFound),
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
        #endregion

        // 2.1.4.0 (2021-7-28)
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.1.0 (2021-10-13)     VeraCode Fix: SQL Injection
        #region "QueryADUser"
        [ValidateFormToken]
        public ActionResult QueryADUser(string name = null)
        {
            try {

                if (string.IsNullOrEmpty(name)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var lov_ad = new List<ADUserInfo>();

                try {
                    var lv = new LOV_Entities();
                    var data = lv.LOV_ADUserName.Where(c => c.UserName.StartsWith(name));
                    foreach(var r in data.OrderBy(c => c.UserName)) {
                        lov_ad.Add(new ADUserInfo {
                             email_address = r.EmailAddress,
                             full_name = r.FullName,
                             user_name = r.UserName
                        });
                    }
                }
                catch (Exception ex) {

                }

                var result = lov_ad.ToList();
                DoEncryptTextFieldList(result);     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion
    }


}
