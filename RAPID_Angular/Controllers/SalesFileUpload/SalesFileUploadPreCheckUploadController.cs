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
using System.Globalization;
using System.Net;
using Newtonsoft.Json;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.SalesFileUpload, form_name2 = Permission.SalesFileUpload)]
    public partial class SalesFileUploadPreCheckUploadController : RapidBaseController
    {

        #region  "Data Action"

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "IsPreCheck"
        [ValidateFormToken]
        public ActionResult IsPreCheck()
        {
            try {
                var db = new RL2_Entities();
                bool is_precheck = db.Scr_PSC_ErrorList.Any(c => c.CreatedBy == _UserName);
                var json = JsonConvert.SerializeObject(new { is_precheck = is_precheck });
                return new ContentResult { Content = json, ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(int? id = 1, bool? show_all_rec = false)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_all_rec.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // for show all record mode, id must be = 1
                id = (!show_all_rec.Value) ? id : 1;

                // Find whenever there is saved search query before
                var das = (!show_all_rec.Value) ? LoadSearchQuery(Entities.SalesFileUpload_PreCheck) : null;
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
                                new AdvancedSearchModel {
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
                SaveSearchQuery_AllRecords(Entities.SalesFileUpload_PreCheck);

                var lst = new List<SearchParameter>();

                // Record owner
                lst.Add(new SearchParameter {
                    field = "CreatedBy",
                    parameter = _UserName,
                    type = "String",
                    oper = "eq"
                });

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PSC_ErrorList> query = new ObjectQuery<Scr_PSC_ErrorList>("RL2_Entities.Scr_PSC_ErrorList", objContext);
                IOrderedQueryable<Scr_PSC_ErrorList> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.ID_);
                var data = GetQueryData(ioq, page_num.Value);
                var count = GetQueryCount(ioq);

                var scr = new {
                    paging = Paging.Calc(page_num.Value, count),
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
                    SaveHitCount(new Scr_PSC_ErrorList(), par.field);                   // 2.0.3.0 (2018-11-20)  Fix Bug

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.SalesFileUpload_PreCheck, par);

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_SimpleSearch(Permission.SalesFileUpload, par);

                }

                // ------------------------------------------------------------------------------------------------------------------
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                var lst = new List<SearchParameter>();
              
                // Record owner
                lst.Add(new SearchParameter
                {
                    field = "CreatedBy",
                    parameter = _UserName,
                    type = "String",
                    oper = "eq"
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

                // ------------------------------------------------------------------------------------------------------------------
                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PSC_ErrorList> query = new ObjectQuery<Scr_PSC_ErrorList>("RL2_Entities.Scr_PSC_ErrorList", objContext);
                IOrderedQueryable<Scr_PSC_ErrorList> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.ID_);
                var data = GetQueryData(ioq, page_num);
                var count = GetQueryCount(ioq);

                var scr = new
                {
                    paging = Paging.Calc(page_num, count),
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
                // ---------------------------------------------------------------------------------------
                var lst = new List<SearchParameter>();

                // Record owner
                lst.Add(new SearchParameter {
                    field = "CreatedBy",
                    parameter = _UserName,
                    type = "String",
                    oper = "eq"
                });

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // ---------------------------------------------------------------------------------------
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_PSC_ErrorList>("RL2_Entities.Scr_PSC_ErrorList", objContext);
                query = Entity_AdvancedSearchQuery(query, lst);


                int count = query.Count();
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
                        SaveHitCount(new Scr_PSC_ErrorList(), p.field);             // 2.0.3.0 (2018-11-20)
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.SalesFileUpload_PreCheck, model.par.ToList());

                    //// Write Search Query to LogFile Table
                    //LogFile_WriteSearchQuery_AdvancedSearch(Permission.SalesFileUpload, model.par.ToList());
                }

                var lst = new List<SearchParameter>();

                // Record owner
                lst.Add(new SearchParameter {
                    field = "CreatedBy",
                    parameter = _UserName,
                    type = "String",
                    oper = "eq"
                });

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // ------------------------------------------------------------------------------------------------------------------
                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PSC_ErrorList> query = new ObjectQuery<Scr_PSC_ErrorList>("RL2_Entities.Scr_PSC_ErrorList", objContext);
                IOrderedQueryable<Scr_PSC_ErrorList> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.ID_);
                var data = GetQueryData(ioq, model.page_num.Value);
                var count = GetQueryCount(ioq);

                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count),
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

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_FileName, binding="FileName", width="300", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Location, binding="Location", width="200", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_SequenceNumber, binding="SeqNo", width="200", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_FieldName, binding="FieldName", width="150", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_FieldValue, binding="FieldValue", width="150", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_Error, binding="ErrorMessage", width="350", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=8, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Sales File Upload_Precheck";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form()
        {
            var result = new
            {
                formId = "precheck_upload",
                dgc = LoadDgcInfo(),
                search = LoadEntity_DataField(new Scr_PSC_ErrorList()),
                perm = SessionManager.LoadPermission(Permission.SalesFileUpload, "Sales File Upload_Precheck")
            };
            return result;
        }
        #endregion
    }
}