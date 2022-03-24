using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.LookupLists, form_name2 = Permission.LookupLists)]
    public partial class LookupValueController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "lookupvalue";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                ViewBag.PartialViews = tab_lst.Select(c => c.pane);
            }
             
            return View();
        }

        #region "Load Tab Info"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_LookupValue();
        }
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            //var das = LoadSearchQuery(Entities.LookupValue);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {

                new dgcInfo { order=1, header=Resource.dgc_LookupType, binding="LookupListTypeName", width="200", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_Description, binding="LookupListDescription", width="500", readOnly="true" },


                new dgcInfo { order=3, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=4, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };



            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.LookupLists;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output
            return dgci.OrderBy(c => c.order).ToList();
        }


        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region"LoadDgcInfoLOV"
        public List<dgcInfo> LoadDgcInfoLOV()
        {

            var perm = SessionManager.LoadLOVPermission(Permission.LookupLists);
            string readOnly = (perm.Edit.Value) ? "false" : "true" ;

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {

                new dgcInfo { order=1, header=Resource.dgc_LookupValue, binding="LookupValue", width="200", readOnly=readOnly },
                new dgcInfo { order=2, header=Resource.dgc_LookupKey, binding="LookupKey", width="400", readOnly=readOnly },
                new dgcInfo { order=3, header=Resource.dgc_LookupVisible, binding="LookupVisible", width="150", readOnly=readOnly },

            };

            // Output
            return dgci.OrderBy(c => c.order).ToList();
        }


        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.LookupLists);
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


        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            var lv = new LOV_Entities();

            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.LookupLists);

            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();
            var search = LoadEntity_DataField(new Scr_LookupValue());

            // ------------------------------------------------------------------------------
            // Output Result
            dynamic result = new
            {
                rsx = LoadRsx(),
                perm = perm,
                tab = tab,
                dgc = dgc,
                dgcLOV = LoadDgcInfoLOV(),
                cxtMnu = LoadCxtMenu(),
                search = search,
                newRec = new Scr_LookupValue_Details { CRUD = "c", LookupVisible = false }                // New Record Template
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region  "Data Action"

        #region "Load_LOV"
        private dynamic Load_LOV()
        {
            return null;
        }
        #endregion

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_LookupValue()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.LookupValue);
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

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1)
        {
            try {

                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.LookupValue);

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_LookupValue> query = new ObjectQuery<Scr_LookupValue>("RL2_Entities.Scr_LookupValue", objContext);
                IOrderedQueryable<Scr_LookupValue> ioq = query;
                ioq = ioq.OrderBy(c => c.LookupListTypeName);

                var data = GetQueryData(ioq, page_num.Value);
                var count = GetQueryCount(ioq);

                var scr = new {
                    paging = Paging.Calc(page_num.Value, count),
                    data = data,
                    qry = Resource.tooltip_AllRecords
                };
                dynamic lov = Load_LOV();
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

            try {

                // Convert DateTime
                if (par.type == "DateTime") {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }

                if (bSaveRequest) {
                    // Save Hit Count
                    SaveHitCount(new Scr_LookupValue(), par.field);                     // 2.0.3.0 (2018-11-20)  Fix Bug

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.LookupValue, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.LookupLists, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                var db = new RL2_Entities();
                //  db.Configuration.ProxyCreationEnabled = false;
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_LookupValue> query = new ObjectQuery<Scr_LookupValue>("RL2_Entities.Scr_LookupValue", objContext);
                IOrderedQueryable<Scr_LookupValue> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderBy(c => c.LookupListTypeName);

               
                var data = GetQueryData(ioq, page_num);
                var count = GetQueryCount(ioq);


                var scr = new
                {
                    paging = Paging.Calc(page_num, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };
                dynamic lov = Load_LOV();
                dynamic result = TypeMerger.Merger.Merge(scr, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        //public ActionResult SimpleSearch_FetchCount(SimpleSearchParams par)
        //{
        //    try {

        //        // Save Hit Count
        //        SaveHitCount(new Scr_LookupValue(), par.field);

        //        // Save Search Query
        //        SaveSearchQuery_SimpleSearch(Entities.Contact, FetchDataModes.SimpleSearch, par);

        //        // Get Count
        //        var db = new RL2_Entities();
        //        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
        //        ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
        //        IOrderedQueryable<Scr_Contact> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
        //        return GetQueryCount_ContentResult(ioq);
        //    }
        //    catch (Exception ex) {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        //    }

        //}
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
                ObjectQuery<Scr_LookupValue> query = new ObjectQuery<Scr_LookupValue>("RL2_Entities.Scr_LookupValue", objContext);
                IOrderedQueryable<Scr_LookupValue> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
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
                        SaveHitCount(new Scr_LookupValue(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.LookupValue, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.LookupLists, model.par.ToList());
                }

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_LookupValue> query = new ObjectQuery<Scr_LookupValue>("RL2_Entities.Scr_LookupValue", objContext);
                IOrderedQueryable<Scr_LookupValue> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                ioq = ioq.OrderBy(c => c.LookupListTypeName);

                var data = GetQueryData(ioq, model.page_num.Value);
                var count = GetQueryCount(ioq);


                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
                };
                dynamic lov = Load_LOV();
                dynamic result = TypeMerger.Merger.Merge(scr, lov);

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }


        }

        #endregion

        #endregion


        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? id)
        {

            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_LookupValue_Details> query = new ObjectQuery<Scr_LookupValue_Details>("RL2_Entities.Scr_LookupValue_Details", objContext);
                IOrderedQueryable<Scr_LookupValue_Details> ioq = query.Where(c => c.LookupListTypeID == id).OrderByDescending(c => c.LookupVisible).ThenBy(c => c.SortOrder);
                return GetQuerySubData(ioq);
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
        public ActionResult ValidateUpdate(SaveModel<IEnumerable<Scr_LookupValue_Details>, IEnumerable<Scr_LookupValue_Details>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_LookupValue,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);


        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // data.rec1 :  Add & Update List
        // data.rec2 :  Delete List
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<IEnumerable<Scr_LookupValue_Details>, IEnumerable<Scr_LookupValue_Details>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            // 1) Validate Record
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");

                    // 2) Add & Update List
                    int i = 0;
                    int x = 0;
                    if (data.rec1 != null) {
                        if (data.rec1.Count() > 0) {

                            // Update UserName and SortOrder
                            foreach (var r in data.rec1) {
                                r.UpdatedBy = rs._UserName;
                                if (r.LookupVisible.Value) {
                                    r.SortOrder = i;
                                    i = i + 1;
                                }
                                else {
                                    r.SortOrder = null;
                                }

                                if (r.CRUD == "u") {
                                    db.Entry(r).State = EntityState.Modified;
                                }
                                else if (r.CRUD == "c") {
                                    r.LookupId = x;                 // Put temporary index
                                    x = x - 1;
                                    db.Scr_LookupValue_Details.Add(r);
                                }
                            }

                            db.SaveChanges();
                        }
                    }

                    // 3) Delete
                    if (data.rec2 != null) {
                        if (data.rec2.Count() > 0) {
                            foreach (var d in data.rec2) {
                                d.UpdatedBy = rs._UserName;
                                db.Entry(d).State = EntityState.Deleted;
                            }
                            db.SaveChanges();
                        }
                    }

                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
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
                    title = Resource.msg_title_Update_LookupValue,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "ValidateRule"
        private bool ValidateRecord(IEnumerable<Scr_LookupValue_Details> lst, IEnumerable<Scr_LookupValue_Details> lst_delete, ref StringBuilder strErr)
        {
            bool isOK = true;

            if (lst != null) {
                if(lst.Count() > 0) {

                    // Found Duplicate LookupKey 
                    var dup_key = from r in lst.Where(c => !string.IsNullOrEmpty(c.LookupKey))
                                  group r by r.LookupKey into grp
                                  where grp.Count() > 1
                                  select grp.Key;
                    if (dup_key.Count() > 0) {

                        isOK = false;
                        foreach(var s in dup_key) {
                            strErr.AppendLine(string.Format(Resource.str_LookupKey_Duplicate, s));
                        }
                    }


                    // Found Existing LookupKey in other LookupType
                    int? type_id = lst.Select(c => c.LookupListTypeID).FirstOrDefault();
                    var db = new RL2_Entities();
                    var all_exist_key = db.Scr_LookupValue_Details
                                          .Where(c => !string.IsNullOrEmpty(c.LookupKey) && (c.LookupListTypeID != type_id))
                                          .Select(c => c.LookupKey)
                                          .ToList();
                    var lst2 = (dup_key.Count() > 0) ? lst.Where(c => !string.IsNullOrEmpty(c.LookupKey) && all_exist_key.Contains(c.LookupKey) && !dup_key.Contains(c.LookupKey)) 
                                                     : lst.Where(c => !string.IsNullOrEmpty(c.LookupKey) && all_exist_key.Contains(c.LookupKey));
                    if(lst2.Count() > 0) {
                        isOK = false;
                        foreach (var t in lst2) {
                            strErr.AppendLine(string.Format(Resource.str_LookupKey_ExistsOtherLookupType, t.LookupKey));
                        }

                    }

                }
            }

            return isOK;
        }
        #endregion
    }
}