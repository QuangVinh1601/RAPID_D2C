using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Text;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Net;
using System.Globalization;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.UserSetup, form_name2 = Permission.UserSetup)]
    public class TemplateController : RapidBaseController
    {

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_ProfileName, binding="FullName", width="250", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Description, binding="Description", width="500", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=4, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Template";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion

        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form()
        {

            string[] exclude_lst = { "DefaultForms", "LastLoginDate", "IsLockedOut",
                                     "UserName", "LastPasswordChangedDate", "Administrator",
                                     "ResignedFlag", "Department", "Function",
                                     "Local_LastLoginDate", "Local_LastPasswordChangedDate"
                                   };
            var rename_lst = new List<RenameDisplayNameModel>();
            rename_lst.Add(new RenameDisplayNameModel { field= "FullName", new_display_field = Resource.lbl_ProfileName });
            var search = LoadEntity_DataField(new Scr_Users(), exclude_lst, rename_lst);

            var partial_permission = new
            {
                dgc = LoadDgcInfo_Permission(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Template_Permission")

            };

            var children = new
            {

                partial_permission = partial_permission
            };

            var result = new
            {
                formId = "template",
                cxtMnu = LoadCxtMenu(),
                dgc = LoadDgcInfo(),
                search = search,
                perm = SessionManager.LoadPermission(Permission.UserSetup, "Template"),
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
            string edit_form = "Template_Permission";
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
                var das = LoadSearchQuery(Entities.UserAdmin_Template);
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
                SaveSearchQuery_AllRecords(Entities.UserAdmin_Template);

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter {
                    field = "Template_",
                    parameter = "true",
                    type = "Boolean",
                    oper = "="
                });

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Users>("RL2_Entities.Scr_Users", objContext);
                IOrderedQueryable<Scr_Users> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.FullName);


                var data = GetQueryData(ioq, 0);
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

            try {

                // Convert DateTime
                if (par.type == "DateTime") {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }



                if (bSaveRequest) {
                    // Save Hit Count
                    SaveHitCount(new Scr_Users(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.UserAdmin_Template, par);

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_SimpleSearch(Permission.UserSetup, par);

                }

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter
                {
                    field = "Template_",
                    parameter = "true",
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
                ioq = ioq.OrderBy(c => c.FullName);


                var data = GetQueryData(ioq, 0);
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
                    parameter = "true",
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
                    SaveSearchQuery_AdvancedSearch(Entities.UserAdmin_Template, model.par.ToList());

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_AdvancedSearch(Permission.UserSetup, model.par.ToList());
                }

                var lst = new List<SearchParameter>();

                // Template_ 
                lst.Add(new SearchParameter {
                    field = "Template_",
                    parameter = "true",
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
                ioq = ioq.OrderBy(c => c.FullName);

                var data = GetQueryData(ioq, 0);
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

        #region "LOV"
        private dynamic Load_LOV(List<Scr_Users> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Template(items);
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
                var lv = new LOV_Entities();

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // New Record
                var rec = new Scr_Users();

                rec.UserID_ = 0;
                rec.AuthMode_ = 0;

                rec.Template_ = true;

                // 1.4.1.324 (2017-2-24)
                rec.UserName = "";

                // 1.3.3.237 (2016-3-3)
                rec.Administrator = false;

                // 1.2.3.93 (2012-9-4)
                rec.ResignedFlag = false;

                SetRecordDefaultValue(ref rec);         // Handle Customize ????

                // Permission
                IEnumerable<Scr_User_Permission> permissions = GetPermissionsFrom(0, 0);         // Read ONLY


                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // 2.0.9.0 (2019-11-29)
                var result = new {
                    rec = rec,
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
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
        public ActionResult ValidateAddNew(ValidateModel<Scr_Users, IEnumerable<Options>> data)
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
            isOK = ValidateRecord(data.rec1, ref strErr, CRUD.Create);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = Resource.msg_title_Invalid_Templates;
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
        public ActionResult AddNew(SaveModel<Scr_Users, IEnumerable<Scr_User_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_user_id = -1;
            string msg = string.Empty;
            List<GenericResult> lov_permissiontemplate = null;
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 0) Trim Profile Name and Description
                data.rec1.Description = data.rec1.Description.Trim();
                data.rec1.FullName = data.rec1.FullName.Trim();
                data.rec1.UserName = Guid.NewGuid().ToString("n").Substring(0, 8);  // 2019-10-14   Workaround 


                // 1) Insert Scr_User 
                var db = new RL2_Entities();

                db.Scr_Users.Add(data.rec1);
                db.SaveChanges();


                // Get New User Id
                new_user_id = data.rec1.UserID_;


                // 2) Save Permissions
                if (data.rec2 != null) {
                    if (data.rec2.Count() > 0) {
                        foreach (var p in data.rec2) {
                            p.UserId = new_user_id;
                            p.UpdatedBy = rs._UserName;
                            db.Scr_User_Permission.Add(p);
                        }
                        db.SaveChanges();
                    }
                }

                lov_permissiontemplate = db.Scr_Users.Where(c => c.Template_.Value).OrderBy(c => c.FullName)
                                        .Select(c => new GenericResult { id = c.UserID_, value = c.FullName })
                                        .ToList();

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
                lov_permissiontemplate = lov_permissiontemplate,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Insert_Templates,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_TemplateInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Users, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, ref strErr);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Templates,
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
        public ActionResult Update(SaveModel<Scr_Users, IEnumerable<Scr_User_Permission>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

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

                db.Entry(data.rec1).State = EntityState.Modified;
                db.SaveChanges();

                // Update Permission
                UpdatePermissions(db, data.rec2);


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
                    title = Resource.msg_title_Invalid_Templates,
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
        public ActionResult Delete(Scr_Users rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            List<GenericResult> lov_permissiontemplate = null;
            try {
                var db = new RL2_Entities();

                db.Entry(rec).State = EntityState.Deleted;
                db.SaveChanges();

                lov_permissiontemplate = db.Scr_Users.Where(c => c.Template_.Value).OrderBy(c => c.FullName)
                                       .Select(c => new GenericResult { id = c.UserID_, value = c.FullName })
                                       .ToList();
            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                lov_permissiontemplate = lov_permissiontemplate
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Delete_Templates,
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
        private bool ValidateRecord(Scr_Users rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            //var rs = SessionManager.Get<RapidSession>("rapid_session");



            // Profile Name
            if (string.IsNullOrEmpty(rec.FullName)) {
                strErr.AppendLine(Resource.msg_msg_NullProfileName);
                ret = false;
            }
            else {
                // Check whenever Profile Name is already existed.
                bool dupWholeName = (operation_mode == CRUD.Create) ?
                                    db.Scr_Users.Any(c => c.FullName == rec.FullName) :
                                    db.Scr_Users.Any(c => c.FullName == rec.FullName && c.UserID_ != rec.UserID_);
                if (dupWholeName) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_ExistProfileName, rec.FullName));
                    ret = false;
                }
            }

            // Description
            if (string.IsNullOrEmpty(rec.Description)) {
                strErr.AppendLine(Resource.msg_msg_NullDescription);
                ret = false;
            }
            

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        //  partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret);          // 1.4.1.311 (2016-8-19)
        #endregion


        #endregion


        #region "Permission"

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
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
                    permissions = permissions.OrderBy(c => c.EditForm).ToList()
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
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

        // 2.0.12.0 (2020-6-4)     Bugfix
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

                // 2.0.12.0 (2020-6-4)     Bugfix
                // Insert Missing Permission
                foreach (var s in lv.LOV_Permission) {
                    if (!permissions.Exists(c => c.EditFormId == s.EditFormId)) {
                        permissions.Add(new Scr_User_Permission {
                            UserId = user_id,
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


            }

            return permissions;
        }



        [ValidateFormToken]
        public ActionResult GetPermissionsFromTemplate(int user_id = 0, int template_id = 0)
        {

            var permissions = GetPermissionsFrom(user_id, template_id);

            var result = new
            {
                permissions = permissions.OrderBy(c => c.EditForm).ToList()
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion
    }
}