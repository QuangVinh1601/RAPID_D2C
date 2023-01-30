using Newtonsoft.Json;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.UserSetup, form_name2 = Permission.UserSetup)]
    public partial class UserHistoryController : RapidBaseController
    {

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                 new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                 new dgcInfo { order=2, header=Resource.dgc_UserName, binding="UserName", width="125", readOnly="true"},
                 new dgcInfo { order=3, header=Resource.dgc_RoleName, binding="RoleName", width="200", readOnly="true"},
                 new dgcInfo { order=4, header=Resource.dgc_ActivityType, binding="ActivityType", width="150", readOnly="true"},
                 new dgcInfo { order=5, header=Resource.dgc_SubType, binding="SubType", width="200", readOnly="true" },
                 new dgcInfo { order=6, header=Resource.dgc_FieldName, binding="Field", width="250", readOnly="true"},
                 new dgcInfo { order=7, header=Resource.dgc_OldValue, binding="OldValue", width="150", readOnly="true"},
                 new dgcInfo { order=8, header=Resource.dgc_NewValue, binding="NewValue", width="150", readOnly="true"},
                 new dgcInfo { order=9, header=Resource.dgc_ProcessDate, binding="ProcessDate", width="100", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                 new dgcInfo { order=10, header=Resource.dgc_ProcessBy, binding="ProcessBy", width="200", readOnly="true" }

            };

            // Revise Order and Width based on UserProfile
            string edit_form = "User_History";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form()
        {

            string[] exclude_lst = { "LogId"};
            var rename_lst = new List<RenameDisplayNameModel>();
            rename_lst.Add(new RenameDisplayNameModel { field = "Field", new_display_field = Resource.lbl_FieldName });
            var search = LoadEntity_DataField(new Scr_UserLog(), exclude_lst, rename_lst);

            var result = new
            {
                formId = "history",
                dgc = LoadDgcInfo(),
                search = search,
                perm = SessionManager.LoadPermission(Permission.UserSetup, "User_History")

            };
            return result;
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
                var das = LoadSearchQuery(Entities.UserAdmin_History);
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
                SaveSearchQuery_AllRecords(Entities.UserAdmin_History);

                // Screen Data
                var db = new RL2_Entities();
                var data = db.Scr_UserLog.OrderByDescending(c => c.LogId).Take(500).ToList();       // 2.2.4.0 (2023-1-19)
                DoEncryptTextFieldList(data);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var count = data.Count();

                var scr = new {
                    paging = Paging.Calc(0, count),
                    data = data,
                    qry = Resource.tooltip_AllRecords
                };

                return new ContentResult { Content = JsonSerialization(scr), ContentType = "application/json" };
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
                    SaveHitCount(new Scr_UserLog(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.UserAdmin_History, par);

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_SimpleSearch(Permission.UserSetup, par);

                }



                var db = new RL2_Entities();
                //  db.Configuration.ProxyCreationEnabled = false;
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_UserLog> query = new ObjectQuery<Scr_UserLog>("RL2_Entities.Scr_UserLog", objContext);
                IOrderedQueryable<Scr_UserLog> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderByDescending(c => c.LogId);      // 2.2.4.0 (2023-1-19)


                var data = GetQueryData(ioq, 0).Take(500);
                var count = data.Count();

                var scr = new
                {
                    paging = Paging.Calc(0, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };
                return new ContentResult { Content = JsonSerialization(scr), ContentType = "application/json" };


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
                // Get Count
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_UserLog> query = new ObjectQuery<Scr_UserLog>("RL2_Entities.Scr_UserLog", objContext);
                IOrderedQueryable<Scr_UserLog> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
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
                        SaveHitCount(new Scr_UserLog(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.UserAdmin_History, model.par.ToList());

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_AdvancedSearch(Permission.UserSetup, model.par.ToList());
                }

            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_UserLog> query = new ObjectQuery<Scr_UserLog>("RL2_Entities.Scr_UserLog", objContext);
            IOrderedQueryable<Scr_UserLog> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
            ioq = ioq.OrderByDescending(c => c.Created);

            var data = GetQueryData(ioq, 0).Take(500);


            var count = data.Count();

            var scr = new
            {
                paging = Paging.Calc(0, count),
                data = data,
                qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
            };
      

                return new ContentResult { Content = JsonSerialization(scr), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        #endregion

        #endregion
    }
}