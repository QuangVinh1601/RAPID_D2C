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
    [Permission(form_name = Permission.UserSetup, form_name2 = Permission.UserSetup)]
    public class RoleController : RapidBaseController
    {
        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
               
                new dgcInfo { order=1, header=Resource.dgc_RoleName, binding="RoleName", width="250", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Description, binding="Description", width="500", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=4, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Revise Order and Width based on UserProfile
            string edit_form = "Role";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form()
        {

            string[] exclude_lst = { "RoleId" };
            var search = LoadEntity_DataField(new Scr_Role(), exclude_lst);


            // --------------------------------------------------------------------------------------------------------
            // Children
            var partial_permission = new
            {
                dgc = LoadDgcInfo_Permission(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Role_Permission")

            };

            var partial_correspondence = new
            {
                dgc = LoadDgcInfo_Correspondence(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Role_Correspondence")
            };

            var partial_report = new
            {
                dgc = LoadDgcInfo_Report(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Role_Report")
            };

            var partial_member = new
            {
                dgc = LoadDgcInfo_Member(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Role_Member"),
                cxtMnu = LoadCxtMenu_Member(),
            };

            dynamic children = new
            {
                partial_permission = partial_permission,
                partial_correspondence = partial_correspondence,
                partial_report = partial_report,
                partial_member = partial_member
            };

            var perm = SessionManager.LoadPermission(Permission.UserSetup, "Role");
            var cxtMnu = LoadCxtMenu();

            //// TEST
            //foreach (var x in cxtMnu) {
            //    x.isAllow = true;
            //}
            //// TEST
            //perm.c = true;
            //perm.d = true;
            //perm.r = true;
            //perm.u = true;

            var result = new
            {
                formId = "role",
                dgc = LoadDgcInfo(),
                search = search,
                tab = LoadTab(),
                cxtMnu = cxtMnu,
                perm = perm,
                children = children

            };
            return result;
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
                    header = Resource.popup_menuAddRole,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });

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

        #region "LoadCxtMenu_Member"
        static public List<cxtMenu> LoadCxtMenu_Member()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.UserSetup);
            if (perm != null) {
                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddMember,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });

                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuRemoveMember,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });
            }
            return cxtMenus;
        }
        #endregion

        #region "LoadTab"
        static public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_Role();
        }
        #endregion

        // 2.2.4.0 (2023-01-05)
        #region "LOV"
        private dynamic Load_LOV(List<Scr_Role> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Role(items);
        }
        #endregion

        #region"LoadDgcInfo_Permission"
        static public List<dgcInfo> LoadDgcInfo_Permission()
        {

            // Permission
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var readOnly = (!(SessionManager.CheckPermission(Permission.UserSetup, CRUD.Update) && rs._Administrator)).ToString().ToLower();
          


            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_EditForm, binding="EditForm", width="250", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_View, binding="View", width="100", readOnly=readOnly },
              new dgcInfo { order=3, header=Resource.dgc_Edit, binding="Edit", width="100", readOnly=readOnly },
              new dgcInfo { order=4, header=Resource.dgc_AddNew, binding="Add", width="100", readOnly=readOnly },
              new dgcInfo { order=5, header=Resource.dgc_Delete, binding="Delete", width="100", readOnly=readOnly },

            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Role_Permission";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Correspondence"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Correspondence()
        {


            // Permission
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var readOnly = (!(SessionManager.CheckPermission(Permission.UserSetup, CRUD.Update) && rs._Administrator)).ToString().ToLower();


            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_ProductType, binding="ProductType", width="200", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_CorrespondenceType, binding="CorrespondenceType", width="200", readOnly="true"},
              new dgcInfo { order=3, header=Resource.dgc_Selected, binding="Selected", width="100", readOnly=readOnly},
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Role_Correspondence";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Report"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        static public List<dgcInfo> LoadDgcInfo_Report()
        {
            // Permission
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var readOnly = (!(SessionManager.CheckPermission(Permission.UserSetup, CRUD.Update) && rs._Administrator)).ToString().ToLower();


            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_ReportName, binding="ReportName", width="300", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Selected, binding="Selected", width="100", readOnly=readOnly},
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Role_Report";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_Member"
        static public List<dgcInfo> LoadDgcInfo_Member()
        {

         

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_UserName, binding="UserName", width="200", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_FullName, binding="FullName", width="500", readOnly="true" },
            

            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Role_Member";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region  "Data Action"

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Role()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.UserAdmin_Role);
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
                SaveSearchQuery_AllRecords(Entities.UserAdmin_Role);

                // Screen Data
                var db = new RL2_Entities();

                var data = db.Scr_Role.OrderBy(c => c.RoleName).ToList();       // 2.2.4.0 (2023-01-05)
                DoEncryptTextFieldList(data);           // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var count = data.Count();

                var scr = new {
                    paging = Paging.Calc(0, count),
                    data = data,
                    qry = Resource.tooltip_AllRecords
                };
                dynamic lov = Load_LOV(data);                                   // 2.2.4.0 (2023-01-05)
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
                    SaveHitCount(new Scr_Role(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.UserAdmin_Role, par);

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_SimpleSearch(Permission.UserSetup, par);

                }



                var db = new RL2_Entities();
                //  db.Configuration.ProxyCreationEnabled = false;
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Role> query = new ObjectQuery<Scr_Role>("RL2_Entities.Scr_Role", objContext);
                IOrderedQueryable<Scr_Role> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderBy(c => c.RoleName);


                var data = GetQueryData(ioq, 0);
                var count = data.Count();

                var scr = new
                {
                    paging = Paging.Calc(0, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };

                dynamic lov = Load_LOV(data);                                   // 2.2.4.0 (2023-01-05)
                dynamic result = TypeMerger.Merger.Merge(scr, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };


            }
            catch (Exception ex) {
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
                ObjectQuery<Scr_Role> query = new ObjectQuery<Scr_Role>("RL2_Entities.Scr_Role", objContext);
                IOrderedQueryable<Scr_Role> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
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
                        SaveHitCount(new Scr_Role(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.UserAdmin_Role, model.par.ToList());

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_AdvancedSearch(Permission.UserSetup, model.par.ToList());
                }

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Role> query = new ObjectQuery<Scr_Role>("RL2_Entities.Scr_Role", objContext);
                IOrderedQueryable<Scr_Role> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                ioq = ioq.OrderBy(c => c.RoleName);

                var data = GetQueryData(ioq, 0);
                var count = data.Count();

                var scr = new {
                    paging = Paging.Calc(0, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
                };

                dynamic lov = Load_LOV(data);                                   // 2.2.4.0 (2023-01-05)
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
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord()
        {
            try {
                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_Role();

                SetRecordDefaultValue(ref rec);         // Handle Customize ????

                // Permission
                IEnumerable<Scr_Role_Permission> permissions = GetPermissionsFrom(0, 0);         // Read ONLY

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // 2.0.9.0 (2019-11-29)
                var result = new {
                    rec = rec,
                    permissions = permissions.OrderBy(c => c.EditForm).ToList(),
                    lov_permissiontemplate = db.Scr_Role.OrderBy(c => c.RoleName)
                                               .Select(c => new GenericResult { id = c.RoleId, value = c.RoleName })
                };

                // Output Result
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           

        }
        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ValidateAddNew"
        [ValidateFormToken]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Role, IEnumerable<Scr_Role_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = Resource.msg_title_Insert_Role;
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        public ActionResult AddNew(SaveModel<Scr_Role, IEnumerable<Scr_Role_Permission>, int?> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_role_id = -1;
            string msg = string.Empty;
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 0) Trim Profile Name and Description
                data.rec1.Description = data.rec1.Description.Trim();
                data.rec1.RoleName = data.rec1.RoleName.Trim();

                // 1) Insert Scr_User 
                var db = new RL2_Entities();

                db.Scr_Role.Add(data.rec1);
                db.SaveChanges();


                // Get New User Id
                new_role_id = data.rec1.RoleId;


                // 2) Save Permissions
                if (data.rec2 != null) {
                    if (data.rec2.Count() > 0) {
                        foreach (var p in data.rec2) {
                            p.RoleId = new_role_id;
                            p.UpdatedBy = rs._UserName;
                            db.Scr_Role_Permission.Add(p);
                        }
                        db.SaveChanges();
                    }
                }

                // 3) Copy Correspondence and Report Permission
                if (data.rec3.HasValue) {
                    var sv = new StoredProcedure_SV();
                    var res = sv.RoleCopyCorrRpt(data.rec3.Value, new_role_id, rs._UserId.Value);

                }


            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            var search = new
            {
                field = "RoleId",
                parameter = new_role_id,
                display_field = SearchField.StringRemoveColon(Resource.lbl_RoleId),
                display_parameter = new_role_id.ToString(),
                type = "DoubleOrInt32",
                page_num = 1

            };




            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                search = (!isOK) ? null : search,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Insert_Role,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_RoleInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ValidateUpdate"
        [ValidateFormToken]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Role, IEnumerable<Scr_Role_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = Resource.msg_title_Update_Role;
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        public ActionResult Update(SaveModel<Scr_Role, IEnumerable<Scr_Role_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 0) Trim Profile Name and Description
                data.rec1.Description = data.rec1.Description.Trim();
                data.rec1.RoleName = data.rec1.RoleName.Trim();

                // 1) Update
                var db = new RL2_Entities();

                data.rec1.UpdatedBy = rs._UserName;

                db.Entry(data.rec1).State = EntityState.Modified;
                db.SaveChanges();


                // 2) Save Permissions
                if (data.rec2 != null) {
                    UpdatePermissions(db, data.rec2);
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
                    title = Resource.msg_title_Update_Role,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #endregion

        #region "Delete"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult ValidateDelete(Scr_Role rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            try {
                var db = new RL2_Entities();

                // Check whenever this role still has members.
                isOK = ValidateRecord(rec, null, ref strErr, CRUD.Delete);

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Delete_Role,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult Delete(Scr_Role rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var db = new RL2_Entities();

                // Check whenever this role still has members.
                isOK = ValidateRecord(rec, null, ref strErr, CRUD.Delete);

                // Do Delete
                if (isOK) {
                    rec.UpdatedBy = rs._UserName;
                    db.Entry(rec).State = EntityState.Deleted;
                    db.SaveChanges();
                }

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ParseException(ex, GetMethodName()));
            }
         
            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Delete_Role,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

   

        #endregion

        #region "Validate Rule"

        #region "Validate Record"
        private bool ValidateRecord(Scr_Role rec, IEnumerable<Scr_Role_Permission> permissions, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            //var rs = SessionManager.Get<RapidSession>("rapid_session");


            if (operation_mode != CRUD.Delete) {

                // Role Name
                if (string.IsNullOrEmpty(rec.RoleName)) {
                    strErr.AppendLine(Resource.msg_msg_NullRoleName);
                    ret = false;
                }
                else {
                    // Check whenever Profile Name is already existed.
                    bool dupRoleName = (operation_mode == CRUD.Create) ?
                                        db.Scr_Role.Any(c => c.RoleName == rec.RoleName) :
                                        db.Scr_Role.Any(c => c.RoleName == rec.RoleName && c.RoleId != rec.RoleId);
                    if (dupRoleName) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_ExistRoleName, rec.RoleName));
                        ret = false;
                    }
                }

                // Description
                if (string.IsNullOrEmpty(rec.Description)) {
                    strErr.AppendLine(Resource.msg_msg_NullDescription);
                    ret = false;
                }

                // Default Form
                if (permissions != null && !string.IsNullOrWhiteSpace(rec.DefaultForms)) {
                    if(permissions.Any(c => c.EditForm == rec.DefaultForms && !c.View.Value) || !permissions.Any(c => c.EditForm == rec.DefaultForms)) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_RoleDefaultFormError, rec.DefaultForms));
                        ret = false;
                    }
                }

            } else {
                var count = db.Scr_User_Role.Where(c => c.RoleId == rec.RoleId).Count();
                if (count > 0) {
                    ret = false;
                    strErr.AppendLine(string.Format(Resource.msg_msg_DeleteRole_Error_ExistMember, rec.RoleName, count));
                }
            }

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        //  partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret);          // 1.4.1.311 (2016-8-19)
        #endregion


        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add role_id on response
        #region "Default Forms"
        [ValidateFormToken]
        public ActionResult GetDefaultForms(int? role_id)
        {
            try {
                if (!role_id.HasValue || role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var forms = db.Scr_Role_Permission.Where(c => c.RoleId == role_id && c.View.Value).Select(c => c.EditForm).ToList();
                var all_forms = lv.LOV_DefaultEditForms.OrderBy(c => c.EditForm).Select(c => new { id = c.Id, value = c.EditForm }).ToList();

                var result = new {
                    role_id = role_id,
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
        // 2.2.4.0 (2024-1-18)  Add role_id at response
        #region "Permissions"
        [ValidateFormToken]
        public ActionResult GetPermissions(int? role_id)
        {

            try {

                if (!role_id.HasValue || role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var permissions = db.Scr_Role_Permission.Where(c => c.RoleId == role_id).ToList();

                // Insert Missing Permission
                foreach (var s in lv.LOV_Permission) {
                    if (!permissions.Exists(c => c.EditFormId == s.EditFormId)) {
                        permissions.Add(new Scr_Role_Permission {
                            RoleId = role_id.Value,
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
                    role_id = role_id,
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }


        [ValidateFormToken]
        public ActionResult GetPermissionsFromRole(int? dsc_role_id = 0, int? src_role_id = 0)
        {

            try {
                if (!dsc_role_id.HasValue || dsc_role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!src_role_id.HasValue || src_role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                var permissions = GetPermissionsFrom(dsc_role_id.Value, src_role_id.Value);

                var result = new {
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        // 2.1.1.0 (2020-10-20) For inserting New Role Template, set all permissions false.
        private IEnumerable<Scr_Role_Permission> GetPermissionsFrom(int dsc_role_id = 0, int src_role_id = 0)
        {


            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            var permissions = new List<Scr_Role_Permission>();

            if (dsc_role_id == 0 && src_role_id == 0) {
                // For AddNew Mode (read only)
                foreach (var s in lv.LOV_Permission) {
                    permissions.Add(new Scr_Role_Permission
                    {
                        RoleId = dsc_role_id,
                        EditFormId = s.EditFormId,
                        EditForm = s.EditForm,
                        View = false,       // true,    -- WC 2.1.1.0 (2020-10-20) 
                        Edit = false,
                        Add = false,
                        Delete = false,
                        CRUD = "c"                  // Add New
                    });
                }

            }
            else {
                // For Update Mode
                var dsc = db.Scr_Role_Permission.Where(c => c.RoleId == dsc_role_id).ToList();
                var src = db.Scr_Role_Permission.Where(c => c.RoleId == src_role_id).ToList();

                foreach (var t in src) {
                    t.RoleId = dsc_role_id;
                    t.CRUD = (dsc.Exists(c => c.EditFormId == t.EditFormId) && dsc_role_id != 0) ? "u" : "c";
                    permissions.Add(t);
                }
            }

            return permissions;
        }


        private void UpdatePermissions(RL2_Entities db, IEnumerable<Scr_Role_Permission> perms)
        {
            if (db != null && perms != null) {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                var role_id = perms.Select(c => c.RoleId).FirstOrDefault();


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
                        db.Scr_Role_Permission.Add(a);
                    }
                    db.SaveChanges();
                }


                // Update All Member Permission after Role Update
                var sv = new StoredProcedure_SV();
                sv.RoleUpdateAllMembersPermission(role_id);
                

            }
        }
        #endregion

        #region "Correspondences and Reports"

        // 1.9.1.0 (2018-4-11)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add role_id at response
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetCorrespondencesReports(int? role_id)
        {
            try {

                if (!role_id.HasValue || role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                // ----------------------------------------------------------------------------------------
                // Correspondences
                var correspondences = db.Scr_Role_Correspondence.Where(c => c.RoleId == role_id && c.CorrespondenceType != null && c.ProductType != null).ToList();          // 1.9.2.0 (2018-4-20)
                if (correspondences.Count > 0) {
                    correspondences.ForEach(c => c.Selected = true);
                }

                // Insert Missing Correspondences
                foreach (var d in lv.LOV_PrintCorrespondence) {
                    if (!correspondences.Exists(c => c.CorrId == d.CorrId)) {
                        correspondences.Add(new Scr_Role_Correspondence {
                            RoleId = role_id.Value,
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
                var reports = db.Scr_Role_Report.Where(c => c.RoleId == role_id && c.ReportName != null).ToList();
                if (reports.Count > 0) {
                    reports.ForEach(c => c.Selected = true);
                }


                // Insert Missing Reports
                foreach (var e in lv.LOV_PrintReport) {
                    if (!reports.Exists(c => c.RptId == e.RptID)) {
                        reports.Add(new Scr_Role_Report {
                            RoleId = role_id.Value,
                            RptId = e.RptID,
                            ReportName = e.ReportName,
                            Selected = false,
                            CRUD = "c"                  // Add New

                        });
                    }
                }



                var result = new {
                    role_id = role_id,
                    correspondences = correspondences.OrderBy(c => c.CorrespondenceType).ThenBy(c => c.ProductType).ToList(),    // 2.2.1.0 (2021-12-15)
                    reports = reports.OrderBy(c => c.ReportName).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        public ActionResult UpdateCorrespondencesReports(SaveModel<IEnumerable<Scr_Role_Correspondence>, IEnumerable<Scr_Role_Report>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var strErr = new StringBuilder();
            Scr_Role selected = null;
            bool isOK = true;
            if (isOK) {
                try {


                    int? role_id = data.rec1.Select(c => c.RoleId).FirstOrDefault();


                    var db = new RL2_Entities();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");

                    // ----------------------------------------------------------------------------
                    // Correspondence
                    // Delete Unselected
                    var deletes1 = data.rec1.Where(c => c.CRUD == "u" && !c.Selected.Value);
                    if (deletes1.Count() > 0) {
                        foreach (var d in deletes1) {
                            d.UpdatedBy = rs._UserName;
                            db.Entry(d).State = EntityState.Deleted;
                        }
                        db.SaveChanges();
                    }
                    // NewAdd Selected
                    var adds1 = data.rec1.Where(c => c.CRUD == "c" && c.Selected.Value);
                    if (adds1.Count() > 0) {
                        foreach (var a in adds1) {
                            a.CreatedBy = rs._UserName;
                            a.UpdatedBy = rs._UserName;
                            db.Scr_Role_Correspondence.Add(a);
                        }
                        db.SaveChanges();
                    }


                    // ----------------------------------------------------------------------------
                    // Reports
                    // Delete Unselected
                    var deletes2 = data.rec2.Where(c => c.CRUD == "u" && !c.Selected.Value);
                    if (deletes2.Count() > 0) {
                        foreach (var d in deletes2) {
                            d.UpdatedBy = rs._UserName;
                            db.Entry(d).State = EntityState.Deleted;
                        }
                        db.SaveChanges();
                    }
                    // NewAdd Selected
                    var adds2 = data.rec2.Where(c => c.CRUD == "c" && c.Selected.Value);
                    if (adds2.Count() > 0) {
                        foreach (var a in adds2) {
                            a.CreatedBy = rs._UserName;
                            a.UpdatedBy = rs._UserName;
                            db.Scr_Role_Report.Add(a);
                        }
                        db.SaveChanges();
                    }

                    // Role Update All Member Correspondence and Report
                    if (role_id.HasValue) {

                        var sv = new StoredProcedure_SV();
                        sv.RoleUpdateAllMembersCorrespondence(role_id.Value);
                        sv.RoleUpdateAllMembersReport(role_id.Value);

                        selected = db.Scr_Role.Where(c => c.RoleId == role_id.Value).FirstOrDefault();
                   }

                }
                catch (Exception ex) {
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                    isOK = false;
                }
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
                    title = Resource.msg_title_Insert_Role,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            } else {
                dynamic dlg2 = new { selected = selected};
                result = TypeMerger.Merger.Merge(result, dlg2);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #endregion

        #region "Members"

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.4.0 (2023-1-18)  Add role_id at response
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetMembers(int? role_id)
        {

            try {
                if (!role_id.HasValue || role_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var members = db.Scr_User_Role.Where(c => c.RoleId == role_id).ToList();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (!rs._AltProvider) {
                    members = members.Where(c => c.AuthMode == (int)rs._AuthMode).ToList();
                }
                else {
                    members = members.Where(c => c.AuthMode != 0).ToList();
                }

                DoEncryptTextFieldList(members);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var result = new {
                    role_id = role_id,
                    members = members.OrderBy(c => c.UserName).ToList()
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }
        #endregion

        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewMember(int role_id)
        {
            var db = new RL2_Entities();

            // New Record
            var rec = new Scr_User_Role();

            rec.RoleId = role_id;

            rec.RoleName = db.Scr_Role.Where(c => c.RoleId == role_id).Select(c => c.RoleName).FirstOrDefault();

            SetRecordDefaultValue(ref rec);
            DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Output Result
            return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };

        }
        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult AddNew_Member(Scr_User_Role data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            bool isOK = ValidateMember(data, ref strErr, CRUD.Create);
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    db.Scr_User_Role.Add(data);
                    db.SaveChanges();

                }
                catch (Exception ex) {
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                    isOK = false;
                }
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
                    title = Resource.msg_title_Insert_Member,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult ValidateAddNew_Member(Scr_User_Role data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            bool isOK = ValidateMember(data, ref strErr, CRUD.Create);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Insert_Member,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private bool ValidateMember(Scr_User_Role rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool ret = true;

            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var db = new RL2_Entities();

            // 1.2.4.132 (2013-2-27)
            if (rec.UserId == rs._UserId) {
                strErr.AppendLine(Resource.msg_msg_RoleNotAllowEditOwnAccount);
                ret = false;
            }

            if (operation_mode == CRUD.Create) {
                if (db.Scr_User_Role.Any(c => c.UserId == rec.UserId && c.RoleId == rec.RoleId)) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_RoleUserNotRepeated, rec.UserName, rec.RoleName));
                    ret = false;
                }
            }
   
            return ret;
        }

        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        public ActionResult Delete_Member(Scr_User_Role data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            bool isOK = true;
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    db.Entry(data).State = EntityState.Deleted;
                    db.SaveChanges();

                }
                catch (Exception ex) {
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                    isOK = false;
                }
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
                    title = Resource.msg_title_Remove_Member,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "LoadAutoCompleteMember"
        public partial class AutoCompleteMemberData
        {
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string full_name { get; set; }
            public int auth_mode { get; set; }
        }



        [ValidateFormToken]
        public ActionResult LoadAutoCompleteMember(string filter = "")
        {


            var db = new RL2_Entities();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var qry = db.Scr_Users.Where(c => !c.Template_.Value && c.UserName.Contains(filter)).OrderBy(c => c.UserName).ToList();

            IEnumerable<AutoCompleteMemberData> result = null;
            if (!rs._AltProvider) {
                result = qry.Where(c => c.AuthMode_.Value == (int)rs._AuthMode)
                            .Select(c => new AutoCompleteMemberData
                            {
                                user_id = c.UserID_,
                                user_name = c.UserName,
                                full_name = c.FullName,
                                auth_mode = c.AuthMode_.Value
                            }).Take(50);
            }
            else {
                result = qry.Where(c => c.AuthMode_.Value != 0)
                           .Select(c => new AutoCompleteMemberData
                           {
                               user_id = c.UserID_,
                               user_name = c.UserName,
                               full_name = c.FullName,
                               auth_mode = c.AuthMode_.Value
                           }).Take(50);
            }

            return Json(result, JsonRequestBehavior.AllowGet);


        }
        #endregion

        #endregion
    }
}