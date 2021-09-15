using Newtonsoft.Json;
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
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Data.SqlClient;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.ChangeRequest, form_name2 = Permission.ChangeRequest)]
    public partial class ChangeRequestController : RapidBaseController
    {

        private List<string> lst_token_acc_type_lk = new List<string>
        {
            "IDX_ACCOUNTTYPE_PAYMENTEXPRESS",
            "IDX_ACCOUNTTYPE_MOLPAY"
        };

        [IndexView]
        public ActionResult Index()
        {
            // 1.9.5.0 (2018-6-12)  Handle Customize Task (if exists) before loading index page.
            dynamic reminder = null;
        

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "changerequest";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = (reminder != null) ? reminder : LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);


            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var partial_views = new List<string>();
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                partial_views.AddRange(tab_lst.Where(c => ViewExists(c.pane)).Select(c => c.pane));     // Verify existing of partial view 
            }
            partial_views.Add("partial_details_pendingitems");
            partial_views.Add("partial_details_processeditems");
            ViewBag.PartialViews = partial_views;

            // Reset to Show All Records every time when load page
            SaveSearchQuery_AllRecords(Entities.ChangeRequest);

            return View();
        }

        #region "Load Tab Info"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_ChangeRequest();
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

            var tab = LoadTab();

            // Search
            var exclude_lst = new List<string>();
            exclude_lst.Add("PolicyId");
            exclude_lst.Add("RecStatusID");
            exclude_lst.Add("ApproverID");
            exclude_lst.Add("SubmissionStatus_lk");
            var rename_lst = new List<RenameDisplayNameModel>();
            rename_lst.Add(new RenameDisplayNameModel { field = "RowID", new_display_field = Resource.lbl_PolicyId });
            rename_lst.Add(new RenameDisplayNameModel { field = "RecID", new_display_field = Resource.lbl_AppcoRecID });

            var search = LoadEntity_DataField(new Scr_ChangeRequest(), exclude_lst.ToArray(), rename_lst);        

            // Permission
            var perm = SessionManager.LoadPermission(Permission.ChangeRequest);

            // System Config
            dynamic syscfg = new
            {
                sub_type_addr_id = lv.LOV_ChangeRequestSubType.Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_ADDRESS").Select(c => c.LookupId).FirstOrDefault(),
                sub_type_payment_id = lv.LOV_ChangeRequestSubType.Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_PAYMENT_DETAILS").Select(c => c.LookupId).FirstOrDefault()
            };

            dynamic result = new
            {
                syscfg = syscfg,
                tab = tab,
                perm = perm,
                dgc = LoadDgcInfo(),
                search = search,
                rsx = LoadRsx()
            };

            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {
            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_AppcoRecID, binding="RecID", width="200", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_SubmissionID, binding="SubmissionID", width="350", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_SubmitDate, binding="SubmitDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=5, header=Resource.dgc_SubmissionStatus, binding="SubmissionStatus", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_AssessmentDate, binding="AssessmentDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},

                new dgcInfo { order=7, header=Resource.dgc_AssessorBy, binding="AssessorBy", width="200", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_Updated, binding="Updated", width="200", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=9, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Revise Order and Width 
            SetDgcOrder_Width(ref dgci, Permission.ChangeRequest);


           
            if (SessionManager.CheckPermission(Permission.Policy)) {
                var col = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            dynamic cr = new
            {
                tooltip_GoTo_Appco_Id = Resource.tooltip_GoTo_Appco_Id,
                lbl_AppcoRecID = SearchField.StringRemoveColon(Resource.lbl_AppcoRecID)
            };
            rsx = TypeMerger.Merger.Merge(rsx, cr);

            return rsx;

        }
        #endregion

        #region  "Data Action"


        #region "LOV"
        private dynamic Load_LOV()
        {
            var lv = new LOV_Entities();
            return new
            {
               lov_changerequeststatus = lv.LOV_ChangeRequestStatus
                                           .OrderBy(c => c.LookupValue)
                                           .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                           .ToList()
            };
        }
        #endregion

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_ChangeRequest()), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(int? id = 1, bool? show_rec_created_only = true, bool? show_all_rec = false)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_rec_created_only.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_all_rec.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Find whenever there is saved search query before
                var das = (!show_all_rec.Value) ? LoadSearchQuery(Entities.ChangeRequest) : null;
                if (das != null) {
                    switch (das.FetchDataMode) {
                        case FetchDataModes.AllRecords:
                            return AllRecords_Data(id, show_rec_created_only);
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
                            return AllRecords_Data(id, show_rec_created_only);
                    }
                }
                else {
                    return AllRecords_Data(id, show_rec_created_only);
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
        public ActionResult AllRecords_Data(int? page_num = 1, bool? show_rec_created_only = true)
        {

            try {
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!show_rec_created_only.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.PaymentVoucher_Creator);

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                var lst = new List<SearchParameter>();

                // Show Record Created Only 
                string qry = Resource.tooltip_AllRecords;
                if (show_rec_created_only.Value) {

                    var qry_lst = new List<SearchParameter>();

                    var lv = new LOV_Entities();
                    string submission_status = lv.LOV_ChangeRequestStatus.Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBMISSION_RECORD_CREATED").Select(c => c.LookupValue).FirstOrDefault();
                    var sp1 = new SearchParameter {
                        field = "SubmissionStatus",
                        parameter = submission_status,
                        type = "String",
                        oper = "eq",
                        display_field = Resource.lbl_SubmissionStatus,
                        display_oper = Resource.op_String_EqualTo,
                        display_parameter = submission_status
                    };

                    lst.Add(sp1);
                    qry_lst.Add(sp1);

                    // Formating query string of RaPID footer
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(qry_lst));

                }

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_ChangeRequest>("RL2_Entities.Scr_ChangeRequest", objContext);
                IOrderedQueryable<Scr_ChangeRequest> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.RowID);


                var data = GetQueryData(ioq, page_num.Value);
                var count = GetQueryCount(ioq);

                dynamic result = new {
                    paging = Paging.Calc(page_num.Value, count),
                    data = data,
                    qry = qry
                };

                dynamic lov = Load_LOV();
                result = TypeMerger.Merger.Merge(result, lov);

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }
        #endregion

        #region "SimpleSearch_Mode"
        [ValidateFormToken]
        public ActionResult SimpleSearch_Data(SimpleSearchModel par, bool bSaveRequest = true)
        {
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
                    SaveHitCount(new Scr_ChangeRequest(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.ChangeRequest, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.ChangeRequest, par);

                }

                // ------------------------------------------------------------------------------------------------------------------
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var lst = new List<SearchParameter>();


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
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_ChangeRequest>("RL2_Entities.Scr_ChangeRequest", objContext);
                IOrderedQueryable<Scr_ChangeRequest> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.RowID);


                var data = GetQueryData(ioq, page_num);
                var count = GetQueryCount(ioq);

                dynamic result = new
                {
                    paging = Paging.Calc(page_num, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };

                dynamic lov = Load_LOV();
                result = TypeMerger.Merger.Merge(result, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        #endregion

        #region "AdvancedSearch_Mode"
        [ValidateFormToken]
        public ActionResult AdvancedSearch_Count(AdvancedSearchModel model)
        {
            return _AdvancedSearch_Count(model);
        }

        [ValidateFormToken]
        public ActionResult AdvancedSearch_Data(AdvancedSearchModel model)
        {
            return _AdvancedSearch_Data(model);
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        private ActionResult _AdvancedSearch_Count(AdvancedSearchModel model)
        {
            try {
                // ---------------------------------------------------------------------------------------
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var lst = new List<SearchParameter>();

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // ---------------------------------------------------------------------------------------
                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_ChangeRequest>("RL2_Entities.Scr_ChangeRequest", objContext);
                IOrderedQueryable<Scr_ChangeRequest> ioq = Entity_AdvancedSearchQuery(query, lst);

                var count = GetQueryCount(ioq);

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
                        SaveHitCount(new Scr_ChangeRequest(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.ChangeRequest, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.ChangeRequest, model.par.ToList());
                }

                // ---------------------------------------------------------------------------------------
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var lst = new List<SearchParameter>();

                // Insert Advance Search Data
                lst.AddRange(model.par.ToList());

                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_ChangeRequest>("RL2_Entities.Scr_ChangeRequest", objContext);
                IOrderedQueryable<Scr_ChangeRequest> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.RowID);

                var data = GetQueryData(ioq, model.page_num.Value);
                var count = GetQueryCount(ioq);

                dynamic result = new {
                    paging = Paging.Calc(model.page_num.Value, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
                };

                dynamic lov = Load_LOV();
                result = TypeMerger.Merger.Merge(result, lov);


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        #endregion

        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetDetails"
        [ValidateFormToken]
        public ActionResult GetDetails(ChangeRequestGetDetailsModel model)
        {
            try {
                var result = new {
                    items = (model.status_lk == "IDX_APPCO_CHANGE_SUBMISSION_RECORD_CREATED") ? GetPendingItems(model) : GetProcessedItems(model)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

        private List<ChangeRequestItem> GetPendingItems(ChangeRequestGetDetailsModel model)
        {
            var items = new List<ChangeRequestItem>();

            var sv = new StoredProcedure_SV();
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // Policy
            var pol = db.Scr_Policy.Where(c => c.PolicyId == model.policy_id).FirstOrDefault();


            // Main Insured
            int? main_insured_id = db.Scr_PolicyInsured
                                  .Where(c => c.InsuredType_Key == "IDX_INSUREDTYPE_INSURED-MAIN" && !c.TerminationDate.HasValue && c.PolicyId == model.policy_id)
                                  .Select(c => c.ContactId)
                                  .FirstOrDefault();
            Scr_Contact main_insured = (main_insured_id.HasValue) ? db.Scr_Contact.Where(c => c.ContactId == main_insured_id).FirstOrDefault() : null;


            // Spouse
            int? spouse_id = db.Scr_PolicyInsured
                                 .Where(c => c.InsuredType_Key == "IDX_INSUREDTYPE_INSURED-SPOUSE" && !c.TerminationDate.HasValue && c.PolicyId == model.policy_id)
                                 .Select(c => c.ContactId)
                                 .FirstOrDefault();
            Scr_Contact spouse = (spouse_id.HasValue) ? db.Scr_Contact.Where(c => c.ContactId == spouse_id).FirstOrDefault() : null;


            // Activity Type
            string field_modf = db.Scr_LookupValue_Details
                                  .Where(c => c.LookupKey == "IDX_ACTIVITYTYPE_FIELDMODIFICATION")
                                  .Select(c => c.LookupValue)
                                  .FirstOrDefault();

            string field_add_rmv_addr = db.Scr_LookupValue_Details
                                           .Where(c => c.LookupKey == "IDX_ACTIVITYTYPE_ADDREMOVEADDRESS")
                                           .Select(c => c.LookupValue)
                                           .FirstOrDefault();


            // Change Request Sub Type
            int? cr_subtype_addr = lv.LOV_ChangeRequestSubType
                                     .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_ADDRESS")
                                     .Select(c => c.LookupId)
                                     .FirstOrDefault();

            int? cr_subtype_dob = lv.LOV_ChangeRequestSubType
                                   .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_BIRTH_DATE")
                                   .Select(c => c.LookupId)
                                   .FirstOrDefault();

            int? cr_subtype_payment = lv.LOV_ChangeRequestSubType
                                    .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_PAYMENT_DETAILS")
                                    .Select(c => c.LookupId)
                                    .FirstOrDefault();


            foreach (var r in sv.ChangeRequestGetPendingItems(model.id)) {

                var item = new ChangeRequestItem
                {
                    id = model.id,
                    request_item_id = r.RequestItemId,
                    type_id = r.TypeId,
                    type = r.Type,
                    sub_type_id = r.SubTypeId,
                    sub_type = r.SubType,
                    approve = r.Approve,
                    comment = r.Comment,
                    old_value = r.OldValue,
                    new_value = r.NewValue
                };


                if (r.SubTypeId == cr_subtype_dob) {

                    // For Birth Date, change Date Format as system date
                    try {
                        item.old_value = DateTime.ParseExact(r.OldValue, "yyyy-MM-dd", null).ToString(ValueFormat.AngularShortDate);
                    }
                    catch (Exception ex) {

                    }
                    try {
                        var new_dob = DateTime.ParseExact(r.NewValue, "yyyy-MM-dd", null);
                        item.new_value = new_dob.ToString(ValueFormat.AngularShortDate);
                        
                        // Validation DOB
                        int? contact_id = null;
                        if (lv.LOV_ChangeRequestType.Any(c => c.LookupId == r.TypeId && c.LookupKey == "IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST") && main_insured_id.HasValue) {
                            contact_id = main_insured_id;
                        }
                        else if (lv.LOV_ChangeRequestType.Any(c => c.LookupId == r.TypeId && c.LookupKey == "IDX_APPCO_CHANGE_TYPE_SPOUSE_REQUEST") && spouse_id.HasValue) {
                            contact_id = spouse_id;
                        }
                        item.validation = ValidateDOB(sv, contact_id, new_dob);
                    }
                    catch (Exception ex) {

                    }


                } else if (r.SubTypeId == cr_subtype_payment) {

                    // For Payment Details, Formating Card Expiry Date
                    item.old_value = PaymentDetailsFormatExpDate(r.OldValue);
                    item.new_value = PaymentDetailsFormatExpDate(r.NewValue);

                }



                // Policy
                Get_LastChange_Policy(db,
                                         lv,
                                         field_modf,
                                         cr_subtype_payment,
                                         model.submit_date,
                                         r,
                                         item,
                                         model.policy_id,
                                         pol);

                // Main Insured
                Get_LastChange_Insured(db,
                                          lv,
                                          field_modf,
                                          field_add_rmv_addr,
                                          cr_subtype_addr,
                                          cr_subtype_dob,
                                          model.submit_date,
                                          r,
                                          item,
                                          model.policy_id,
                                          main_insured_id,
                                          main_insured,
                                          "IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST");


                // Spouse
                Get_LastChange_Insured(db,
                                          lv,
                                          field_modf,
                                          field_add_rmv_addr,
                                          cr_subtype_addr,
                                          cr_subtype_dob,
                                          model.submit_date,
                                          r,
                                          item,
                                          model.policy_id,
                                          spouse_id,
                                          spouse,
                                          "IDX_APPCO_CHANGE_TYPE_SPOUSE_REQUEST");





                // -------------------------------------------------------------------------------------------------------------
                items.Add(item);
            }


            // Validate if either Payment freq or Benefit Level Request Change
            ValidateBenefitLevelPaymentFreq(lv, pol, items);


            return items;
        }

        private void ValidateBenefitLevelPaymentFreq(LOV_Entities lv,
                                                     Scr_Policy policy,
                                                     List<ChangeRequestItem> items)
        {
            // Change Request Sub Type
            int? cr_subtype_benefitlevel = lv.LOV_ChangeRequestSubType
                                   .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_BENEFIT_LEVEL")
                                   .Select(c => c.LookupId)
                                   .FirstOrDefault();

            int? cr_subtype_paymentfreq = lv.LOV_ChangeRequestSubType
                                 .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_PAYMENT_FREQUENCY")
                                 .Select(c => c.LookupId)
                                 .FirstOrDefault();

            // Change Request item
            var item_benefitlevel = items.Where(c => c.sub_type_id == cr_subtype_benefitlevel).FirstOrDefault();

            var item_paymentfreq = items.Where(c => c.sub_type_id == cr_subtype_paymentfreq).FirstOrDefault();


            // Validate if either Payment freq or Benefit Level Request Change
            if ((item_benefitlevel != null) || (item_paymentfreq != null)) {

                if(item_benefitlevel != null) {
                    policy.BenefitLevel = item_benefitlevel.new_value;
                }

                if (item_paymentfreq != null) {
                    policy.PaymentFrequency = item_paymentfreq.new_value;
                }

                var val = PolicyController.ValidateBenefitLevel(policy);
                if (!string.IsNullOrEmpty(val.err_msg)) {
                    if (item_benefitlevel != null) {
                        item_benefitlevel.validation = val.err_msg;
                    }
                    if (item_paymentfreq != null) {
                        item_paymentfreq.validation = val.err_msg;
                    }
                }
            }

        }


        private List<ChangeRequestItem> GetProcessedItems(ChangeRequestGetDetailsModel model)
        {
            var items = new List<ChangeRequestItem>();
            var sv = new StoredProcedure_SV();

            foreach (var r in sv.ChangeRequestGetProcessedItems(model.id)) {

                var item = new ChangeRequestItem
                {
                    id = model.id,
                    request_item_id = Convert.ToInt32(r.RequestItemId),
                    type_id = r.TypeId,
                    type = r.Type,
                    sub_type_id = r.SubTypeId,
                    sub_type = r.SubType,
                    approve = r.Approve,
                    comment = r.Comment,
                    old_value = r.OldValue,
                    new_value = r.NewValue
                };

                items.Add(item);
            }


           return items;
        }


        private string PaymentDetailsFormatExpDate(string value)
        {
            string ret = value;
            try {
                var lst = new List<string>(value.Split('|'));
                if (lst.Count >= 5) {
                    if (!string.IsNullOrEmpty(lst[2])) {
                        lst[2] = DateTime.ParseExact(lst[2], "yyyy-MM-dd", null).ToString(ValueFormat.CardExpiryDate);
                        ret = string.Empty;
                        foreach(string r in lst) {
                            ret = ret + r + '|';
                        }
                        if (ret.Length > 1) {
                            ret = ret.Substring(0, ret.Length - 1);
                        }
                    }
                }
            } catch(Exception ex) {

            }
            return ret;
        }


        private void Get_LastChange_Policy(RL2_Entities db,
                                       LOV_Entities lv,
                                       string field_modf,
                                       int? cr_subtype_payment,
                                       DateTime? submit_date,
                                       r2_ChangeRequest_GetPendingItemsResult r,
                                       ChangeRequestItem item,
                                       int? policy_id,
                                       Scr_Policy policy)
        {
            // Policy Activity Log
            if (lv.LOV_ChangeRequestType.Any(c => c.LookupId == r.TypeId && c.LookupKey == "IDX_APPCO_CHANGE_TYPE_POLICY_REQUEST")
                && policy_id.HasValue) {

                item.policy_id = policy_id;

                var sub_type_lst = new List<string>();

                if (r.SubTypeId == cr_subtype_payment) {
                    string[] pay_fields = {
                        "Account Holder",
                        "Account No",
                        "Account Type",
                        "Card Exp Date",
                        "Bank Code"
                    };
                    sub_type_lst.AddRange(pay_fields);
                } else {
                    sub_type_lst.Add(r.SubType);
                }

                Scr_PolicyActivity actv = db.Scr_PolicyActivity
                         .Where(c => c.PolicyId == policy_id && c.ActivityType == field_modf && sub_type_lst.Contains(c.FieldName))
                         .OrderByDescending(c => c.Created)
                         .FirstOrDefault();


                if (actv != null) {
                    item.last_change_date = actv.Created;
                    item.last_change_by = actv.UpdatedBy;
                }
                else if (policy != null) {
                    // If No Activity Log found, use Policy.Created and Policy.CreatedBy
                    item.last_change_date = policy.Created;
                    item.last_change_by = policy.CreatedBy;
                }
                if (item.last_change_date.HasValue) {
                    var diff = DateDiff(submit_date, item.last_change_date);
                    item.last_change_date_wordphase = diff.text;
                    item.last_change_after_submit = diff.end_later_start;
                }

            }

        }


        // appco_change_type_lk : IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST, IDX_APPCO_CHANGE_TYPE_SPOUSE_REQUEST
        private void Get_LastChange_Insured(RL2_Entities db, 
                                               LOV_Entities lv,
                                               string field_modf,
                                               string field_add_rmv_addr,
                                               int? cr_subtype_addr,
                                               int? cr_subtype_dob,
                                               DateTime? submit_date,
                                               r2_ChangeRequest_GetPendingItemsResult r, 
                                               ChangeRequestItem item,
                                               int? policy_id,
                                               int? contact_id,
                                               Scr_Contact contact,
                                               string appco_change_type_lk = "IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST")
        {

            // Contact Activity Log
            if (lv.LOV_ChangeRequestType.Any(c => c.LookupId == r.TypeId && c.LookupKey == appco_change_type_lk)
                && contact_id.HasValue) {

                item.policy_id = policy_id;
                item.insured_id = contact_id;


                Scr_Contact_Activities actv = null;
                var sub_type_lst = new List<string>();

                if (r.SubTypeId == cr_subtype_addr) {

                    string[] addr_fields = {
                        "Address 1",
                         "Address 2",
                         "Address 3",
                         "Address 4",
                         "City",
                         "State",
                         "Post Code"
                    };
                    sub_type_lst.AddRange(addr_fields);
                    actv = db.Scr_Contact_Activities
                             .Where(c => c.ContactId == contact_id &&
                                         (
                                           (c.ActivityType == field_modf && sub_type_lst.Contains(c.FieldName)) ||
                                           (c.ActivityType == field_add_rmv_addr)
                                         )
                                    )
                             .OrderByDescending(c => c.Created)
                             .FirstOrDefault();
                }
                else {
                    sub_type_lst.Add(r.SubType);
                    actv = db.Scr_Contact_Activities
                             .Where(c => c.ContactId == contact_id && c.ActivityType == field_modf && sub_type_lst.Contains(c.FieldName))
                             .OrderByDescending(c => c.Created)
                             .FirstOrDefault();
                }



                if (actv != null) {
                    item.last_change_date = actv.Created;
                    item.last_change_by = actv.UpdatedBy;
                }
                else if (contact != null) {
                    // If No Activity Log found, use Contact.Created and Contact.CreatedBy
                    item.last_change_date = contact.Created;
                    item.last_change_by = contact.CreatedBy;
                }
                if (item.last_change_date.HasValue) {
                    var diff = DateDiff(submit_date, item.last_change_date);
                    item.last_change_date_wordphase = diff.text;
                    item.last_change_after_submit = diff.end_later_start;
                }


            }

        }



        private DateDiffResult DateDiff(DateTime? start , DateTime? end)
        {

            var result = new DateDiffResult();

            if (start.HasValue && end.HasValue) {

                result.end_later_start = (end.Value >= start.Value) ? true : false;

                int years, months, days, hours, minutes, seconds;

                if (end.Value < start.Value)
                    TimeSpanToDateParts(start.Value, end.Value, out years, out months, out days, out hours, out minutes, out seconds);
                else
                    TimeSpanToDateParts(end.Value, start.Value, out years, out months, out days, out hours, out minutes, out seconds);

                result.text = Format_WordPhrase(years, months, days, hours, minutes, seconds, result.end_later_start.Value);

            }

            return result;
        }

        private string Format_WordPhrase(int years, int months, int days, int hours, int minutes, int seconds, bool change_after_submit)
        {

            string str1 = (change_after_submit) ? Resource.str_date_after_RequestSubmission : Resource.str_date_before_RequestSubmission;
            string str2 = string.Empty;


            if (years > 0 || months > 0) {
                str2 = Format_YMD(years, months, days);
            }
            else {
                if (days > 0) 
                    str2 = string.Format(Resource.str_date_days, Convert.ToInt32(days));
                else if (days == 0 && hours > 0)
                    str2 = string.Format(Resource.str_date_hours, Convert.ToInt32(hours));
                else if (days == 0 && hours == 0 && minutes > 0)
                    str2 = string.Format(Resource.str_date_mins, Convert.ToInt32(minutes));
                else if (days == 0 && hours == 0 && minutes == 0 && seconds > 0)
                    str2 = string.Format(Resource.str_date_secs, Convert.ToInt32(seconds));

            }

            return string.Format(str1, str2);

        }


        private string Format_YMD(int years, int months, int days)
        {
            string ret = string.Empty;

            if (years > 0)
                ret = ret + string.Format(Resource.str_date_years, years);

            if (months > 0)
                ret = ret + string.Format(Resource.str_date_months, months);

            if (days > 0)
                ret = ret + string.Format(Resource.str_date_days, days);

            return ret;
        }


        private void TimeSpanToDateParts(DateTime d1, DateTime d2, out int years, out int months, out int days, out int hours, out int minutes, out int seconds)
        {
            years = 0;
            months = 0;
            days = 0;
            hours = 0;
            minutes = 0;
            seconds = 0;

          
            TimeSpan diff = d1.Subtract(d2);

            if (diff.Days <= 30) {
                days = diff.Days;
                hours = diff.Hours;
                minutes = diff.Minutes;
                seconds = diff.Seconds;
            }
            else {
                // Measure per year, month, day
                TimeSpanToDate(d1, d2, out years, out months, out days);
            }
        }

        private void TimeSpanToDate(DateTime d1, DateTime d2, out int years, out int months, out int days)
        {
            // compute & return the difference of two dates,
            // returning years, months & days
            // d1 should be the larger (newest) of the two dates
            // we want d1 to be the larger (newest) date
            // flip if we need to
            if (d1 < d2) {
                DateTime d3 = d2;
                d2 = d1;
                d1 = d3;
            }

            // compute difference in total months
            months = 12 * (d1.Year - d2.Year) + (d1.Month - d2.Month);

            // based upon the 'days',
            // adjust months & compute actual days difference
            if (d1.Day < d2.Day) {
                months--;
                days = DateTime.DaysInMonth(d2.Year, d2.Month) - d2.Day + d1.Day;
            }
            else {
                days = d1.Day - d2.Day;
            }
            // compute years & actual months
            years = months / 12;
            months -= years * 12;
        }


        // For D2C, there is no Rerate Product and it should only validate invalid age.
        private string ValidateDOB(StoredProcedure_SV sv, int? contact_id, DateTime? dob)
        {
            string ret = null;
            if (contact_id.HasValue && dob.HasValue) {
                var par = new StoredProcedure_SV.ContactDOB_Calculate_InputParameters
                {
                     ContactId = contact_id.Value,
                     BirthDate = dob
                };
                var result = sv.ContactDOB_Calculate(par).ToList();
                if (result.Count > 0) {
                    int err = ContactController.DOB_Calculate_ErrNum(result.FirstOrDefault());
                    if (err < 0) {
                        int new_age = sv.CalculateAge(dob.Value, DateTime.Today);
                        ret = string.Format(Resource.str_ChangeRequest_Validate_DOB_NewAge, 
                                            new_age, 
                                            ContactController.DOBChange_Parse_InvalidAge_ErrMsg(err));
                    }
                }

            }

            return ret;
        }


        public partial class DateDiffResult
        {
            public string text { get; set; } = "";
            public bool? end_later_start { get; set; }
        }

        public partial class ChangeRequestGetDetailsModel
        {
            public int id { get; set; }
            public int policy_id { get; set; }
            public DateTime? submit_date { get; set; }
            public string status_lk { get; set; }
        }
        
        public partial class ChangeRequestItem
        {
            public int? id { get; set; }

            public int? policy_id { get; set; }
            public int? insured_id { get; set; }

            public int? request_item_id { get; set; }
            public int? type_id { get; set; }
            public string type { get; set; }
            public int? sub_type_id { get; set; }
            public string sub_type { get; set; }
            public bool? approve { get; set; } 
            public string comment { get; set; }
            public string old_value { get; set; }
            public string new_value { get; set; }
               
            public DateTime? last_change_date { get; set; }
            public string last_change_date_wordphase { get; set; }
            public bool? last_change_after_submit { get; set; }
            public string last_change_by { get; set; }

            public string validation { get; set; }

        }

        #endregion


        // 2.0.4.0 (2019-1-24)      Support Commit/Rollback
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ChangeRequest, IEnumerable<ChangeRequestItem>> data)
        {
            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);
            if (isOK) {

                // Prepare Data firstly if there is Benefit Level or Payment Frequency Change Request
                BLPF_Data blpf = Prepare_Policy_BenefitLevelPaymentFreq(data.rec2);


                // Update Change Requests
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {

                        try {

                            var lv = new LOV_Entities();
                            var rs = SessionManager.Get<RapidSession>("rapid_session");

                            // ---------------------------------------------------------------------------------------------
                            // 1. Insert ServiceRequest
                            int? sr_id = InsertServiceRequest(db, data.rec1, data.rec2);
                            if (sr_id.HasValue) {

                                // ----------------------------------------------------------------------------------------
                                // 2. Insert ChangeRequest
                                int? request_id = InsertChangeRequest(db, rs, data.rec1);

                                // ----------------------------------------------------------------------------------------
                                // 3. Insert ChangeRequestItems 
                                InsertChangeRequestItems(db, lv, request_id, data.rec2);

                                // ----------------------------------------------------------------------------------------
                                // 4. Update Change

                                // Main Insured
                                Update_Insured(db, lv, rs, data.rec2, sr_id, "IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST");
                                
                                // Spouse
                                Update_Insured(db, lv, rs, data.rec2, sr_id, "IDX_APPCO_CHANGE_TYPE_SPOUSE_REQUEST");

                                // Policy
                                Update_Policy(db, lv, rs, data.rec2, blpf, sr_id);

                                // ----------------------------------------------------------------------------------------
                                // 5. Update ChangeRequest
                                UpdateChangeRequest(db, rs, data.rec1);

                            }


                            // Commit all Transactions
                            tx.Commit();

                        }
                        catch (Exception ex) {
                            isOK = false;
                            strErr.AppendLine(ParseException(ex, GetMethodName()));

                            // Rollback all transactions
                            tx.Rollback();
                        }

                    }
                }
              
            }


            // -------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_ChangeRequest,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private void UpdateChangeRequest(RL2_Entities db, RapidSession rs, Scr_ChangeRequest rec)
        {
            var tp = new UpdateChangeRequestParameter
            {
                RecId = rec.RecID,
                ApproverId = rs._UserId,
                Comment = null,                         // Handle Later
                Status_lk = rec.SubmissionStatus_lk
            };

            EfSqlCommand(db, "r2_ChangeRequest_Update", tp);
        }

        private int? InsertChangeRequest(RL2_Entities db, RapidSession rs, Scr_ChangeRequest rec)
        {
           
            var tp = new InsertChangeRequestParameter
            {
                RecId = rec.RecID,
                SubmissionId = rec.SubmissionID,
                CreatedById = rs._UserId
            };
            return EfSqlQuery<InsertChangeRequestParameter, InsertChangeRequestResult>(db, "r2_ChangeRequest_Insert", tp)
                            .ToList().FirstOrDefault().NewRequestId;

        }

        private void InsertChangeRequestItems(RL2_Entities db, LOV_Entities lv, int? request_id, IEnumerable<ChangeRequestItem> items)
        {
            if (request_id.HasValue) {
                foreach (var r in items) {

                    // Convert to yyyy-mm-dd for DOB
                    string old_value = r.old_value;
                    string new_value = r.new_value;
                    if (lv.LOV_ChangeRequestSubType.Any(c => c.LookupId == r.sub_type_id.Value
                            && c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_BIRTH_DATE")) {
                        try {
                            old_value = DateTime.ParseExact(r.old_value, ValueFormat.AngularShortDate, null).ToString("yyyy-MM-dd");
                        }
                        catch (Exception ex) {

                        }
                        try {
                            new_value = DateTime.ParseExact(r.new_value, ValueFormat.AngularShortDate, null).ToString("yyyy-MM-dd");
                        }
                        catch (Exception ex) {

                        }
                    }

                    var item = new InsertChangeRequestItemParameter
                    {
                        RequestId = request_id,
                        PolicyId = r.policy_id,
                        InsuredId = r.insured_id,
                        TypeId = r.type_id,
                        SubTypeId = r.sub_type_id,
                        Approve = r.approve,
                        Comment = r.comment,
                        OldValue = old_value,
                        NewValue = new_value
                    };

                    EfSqlCommand(db, "r2_ChangeRequest_InsertItem", item);

                }
            }
        }

        private int? InsertServiceRequest(RL2_Entities db, Scr_ChangeRequest rec, IEnumerable<ChangeRequestItem> items)
        {

            int? ret = null;

            if(db != null) {
                var sr = PolicyServiceRequestsController.GetServiceRequest(rec.PolicyId,
                       "IDX_CUSTOMERSERVICETYPE_POLICYENQUIRY", "IDX_CUSTOMERSERVICESUBTYPE_APPCO_CHANGE_REQUEST");

                // ---------------------------------------------------------------------------------------------------------
                // Description
                var desc = new StringBuilder();

                int total_rec = items.Count();
                int total_approve = items.Where(c => c.approve.Value).Count();
                int total_rejected = items.Where(c => !c.approve.Value).Count();
                desc.AppendLine(string.Format(Resource.str_ChangeRequest_SR_Count, rec.RecID, total_rec, total_approve, total_rejected));

                if (total_approve > 0) {
                    string item_approve = string.Empty;
                    foreach (var r in items.Where(c => c.approve.Value)) {
                        item_approve = item_approve + r.type + " - " + r.sub_type + ", ";
                    }
                    desc.AppendLine(string.Format(Resource.str_ChangeRequest_SR_Item_Approve, item_approve.Substring(0, item_approve.Length - 2)));
                }

                if (total_rejected > 0) {
                    string item_rejected = string.Empty;
                    foreach (var r in items.Where(c => !c.approve.Value)) {
                        item_rejected = item_rejected + r.type + " - " + r.sub_type + ", ";
                    }
                    desc.AppendLine(string.Format(Resource.str_ChangeRequest_SR_Item_Rejected, item_rejected.Substring(0, item_rejected.Length - 2)));
                }

                sr.Description = desc.ToString();


                // Save
                db.Scr_PolicyServiceRequest.Add(sr);
                db.SaveChanges();

                ret = sr.ServiceRequestId;
            }
         
            return ret;
        }

        private void Update_Insured(RL2_Entities db, LOV_Entities lv, RapidSession rs, IEnumerable<ChangeRequestItem> items, int? sr_id, string appco_change_type_lk = "IDX_APPCO_CHANGE_TYPE_MAIN_INSURED_REQUEST")
        {
            int? cr_type = lv.LOV_ChangeRequestType
                                   .Where(c => c.LookupKey == appco_change_type_lk)
                                   .Select(c => c.LookupId)
                                   .FirstOrDefault();
            string[] seg_sub_types = { "IDX_APPCO_CHANGE_SUBTYPE_NO_OF_CHILDREN", "IDX_APPCO_CHANGE_SUBTYPE_OCCUPATIONAL_CATEGORY" };
            List<int> seg_sub_type_ids = lv.LOV_ChangeRequestSubType.Where(c => seg_sub_types.Contains(c.LookupKey)).Select(c => c.LookupId).ToList();

            string[] addr_sub_types = { "IDX_APPCO_CHANGE_SUBTYPE_ADDRESS" };
            List<int> addr_sub_type_ids = lv.LOV_ChangeRequestSubType.Where(c => addr_sub_types.Contains(c.LookupKey)).Select(c => c.LookupId).ToList();


            // ----------------------------------------------------------------------------------------------------------------------------------
            // 1. Update Contact (expect Address, No.of Chldren, Occupational Category)
            Update_Contact(db, lv, rs, items, sr_id, cr_type, seg_sub_type_ids, addr_sub_type_ids);

            // --------------------------------------------------------------------------------------------------------------------------------
            // 2. Update Segmentation Data (No.of Chldren, Occupational Category)
            Update_SegData(db, lv, rs, items, sr_id, cr_type, seg_sub_type_ids);

            // ---------------------------------------------------------------------------------------------------------
            //  3. Update Address (Insert)
            Update_Address(db, lv, rs, items, sr_id, cr_type, addr_sub_type_ids);


        }

        // Update Contact (expect Address, No.of Chldren, Occupational Category)
        private void Update_Contact(RL2_Entities db, 
                                    LOV_Entities lv, 
                                    RapidSession rs, 
                                    IEnumerable<ChangeRequestItem> items, 
                                    int? sr_id, 
                                    int? cr_type, 
                                    List<int> seg_sub_type_ids,
                                    List<int> addr_sub_type_ids)
        {
           

            var exclude_lst = new List<int>();
            exclude_lst.AddRange(seg_sub_type_ids);
            exclude_lst.AddRange(addr_sub_type_ids);
            var qry = items.Where(c => c.approve.Value && c.type_id == cr_type && !exclude_lst.Contains(c.sub_type_id.Value));
            if (qry.Count() > 0) {

                int? cnt_id = qry.Select(c => c.insured_id).FirstOrDefault();

             //   Debug.WriteLine("update_contact: " + cnt_id.ToString());

                var cnt = db.Scr_Contact.Where(c => c.ContactId == cnt_id).FirstOrDefault();
                if (cnt != null) {

                    // Update Field
                    foreach (var r in qry) {
                        string lk = lv.LOV_ChangeRequestSubType
                                      .Where(c => c.LookupId == r.sub_type_id)
                                      .Select(c => c.LookupKey)
                                      .FirstOrDefault();
                        switch (lk) {
                            case "IDX_APPCO_CHANGE_SUBTYPE_TITLE":
                                cnt.Title = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_NAME":
                                cnt.WholeName = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_NRIC":
                                cnt.IntegrationId = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_GENDER":
                                cnt.Gender = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_BIRTH_DATE":
                                try {
                                    cnt.BirthDate = DateTime.ParseExact(r.new_value, ValueFormat.AngularShortDate, null);
                                }
                                catch (Exception ex) {

                                }
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_RACE":
                                cnt.Race = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_MARITAL_STATUS":
                                cnt.MaritalStatus = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_MOBILE_NO":
                                cnt.CellPhoneNo = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_HOME_NO":
                                cnt.HomePhoneNo = r.new_value;
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_EMAIL_ADDRESS":
                                cnt.EmailAddress = r.new_value;
                                break;
                        }
                    }

                    // Update ServiceRequestId if exists
                    PropertyInfo pi = cnt.GetType().GetProperty("ServiceRequestId_");
                    if (pi != null) {
                        pi.SetValue(cnt, sr_id, null);
                    }

                    // Effective Date 
                    cnt.TransEffDate_ = DateTime.Today;

                    // Updated By 
                    if (rs != null) {
                        cnt.UpdatedBy = rs._UserName;
                    }

                    // Change Null field to Empty Space field
                    SetNullStringEmpty(cnt);      // 2.0.2.0 (2018-10-24)

                    // Save
                    db.Entry(cnt).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
        }

        // Update Segmentation Data (No.of Chldren, Occupational Category)
        private void Update_SegData(RL2_Entities db,
                                   LOV_Entities lv,
                                   RapidSession rs,
                                   IEnumerable<ChangeRequestItem> items,
                                   int? sr_id,
                                   int? cr_type,
                                   List<int> seg_sub_type_ids)
        {
            var qry = items.Where(c => c.approve.Value && c.type_id == cr_type && seg_sub_type_ids.Contains(c.sub_type_id.Value));
            if (qry.Count() > 0) {
                int? cnt_id = qry.Select(c => c.insured_id).FirstOrDefault();

                Debug.WriteLine("update_segdata: " + cnt_id.ToString());

                var seg = db.Scr_Contact_SegmentationData.Where(c => c.ContactId == cnt_id).FirstOrDefault();
                if (seg != null) {

                    // Update Field
                    foreach (var r in qry) {

                        string lk = lv.LOV_ChangeRequestSubType
                                      .Where(c => c.LookupId == r.sub_type_id)
                                      .Select(c => c.LookupKey)
                                      .FirstOrDefault();
                        switch (lk) {
                            case "IDX_APPCO_CHANGE_SUBTYPE_NO_OF_CHILDREN":
                                try {
                                    seg.NumberChildren = Convert.ToInt32(r.new_value);
                                }
                                catch (Exception ex) {

                                }
                                break;
                            case "IDX_APPCO_CHANGE_SUBTYPE_OCCUPATIONAL_CATEGORY":
                                seg.OccupationalCategory = r.new_value;
                                break;
                        }
                    }


                    // Update ServiceRequestId if exists
                    PropertyInfo pi = seg.GetType().GetProperty("ServiceRequestId_");
                    if (pi != null) {
                        pi.SetValue(seg, sr_id, null);
                    }

                    // Effective Date 
                    seg.TransEffDate_ = DateTime.Today;

                    // Updated By 
                    if (rs != null) {
                        seg.UpdatedBy = rs._UserName;
                    }

                    // Change Null field to Empty Space field
                    SetNullStringEmpty(seg);      // 2.0.2.0 (2018-10-24)

                    // Save
                    db.Entry(seg).State = EntityState.Modified;
                    db.SaveChanges();

                }

            }

        }


        // Update Address (Insert)
        private void Update_Address(RL2_Entities db,
                                  LOV_Entities lv,
                                  RapidSession rs,
                                  IEnumerable<ChangeRequestItem> items,
                                  int? sr_id,
                                  int? cr_type,
                                  List<int> addr_sub_type_ids)
        {
            var qry = items.Where(c => c.approve.Value && c.type_id == cr_type && addr_sub_type_ids.Contains(c.sub_type_id.Value));
            if (qry.Count() > 0) {

                int? cnt_id = qry.Select(c => c.insured_id).FirstOrDefault();

                Debug.WriteLine("update_addr: " + cnt_id.ToString());

                var new_addr = ContactAddressController.GetNewAddress(cnt_id.Value);
                var cnt = db.Scr_Contact.Where(c => c.ContactId == cnt_id).FirstOrDefault();
                var addrs = db.Scr_Contact_Addresses.Where(c => c.ContactId == cnt_id).ToList();
                var cr = qry.FirstOrDefault();

                if (new_addr != null && cnt != null && addrs != null && cr != null) {
                    var arr = cr.new_value.Split('|');
                    if (arr.Length >= 7) {

                        // ------------------------------------------------------------------------------------------------------
                        // Update Value from Change Request
                        new_addr.Address1 = arr[0];
                        new_addr.Address2 = arr[1];
                        new_addr.Address3 = arr[2];
                        new_addr.County = arr[3];
                        new_addr.Address4 = arr[4];
                        new_addr.PostCode = arr[5];
                        new_addr.State = arr[6];

                        // Update ServiceRequestId if exists
                        ContactAddressController.SetServiceRequestId(new_addr, sr_id);

                        // Modification Num
                        new_addr.Modification_Num = ContactAddressController.GetModificationNum(
                                            addrs,
                                            new List<Options> { new Options { key = "addr_modification_num", value = cnt.AddrModification_Num_.ToString() } });

                        // Effective Date 
                        new_addr.TransEffDate_ = DateTime.Today;

                        // Updated By 
                        if (rs != null) {
                            new_addr.UpdatedBy = rs._UserName;
                        }

                        // Change Null field to Empty Space field
                        SetNullStringEmpty(new_addr);               // 2.0.2.0 (2018-10-24)

                        // Save New Address
                        db.Scr_Contact_Addresses.Add(new_addr);
                        db.SaveChanges();


                        // ------------------------------------------------------------------------------------------------------------
                        // Save ContactAddress Existing if New Record is Primary Address
                        ContactAddressController.AddNew_Update_PrimaryAddress(db, sr_id, rs, new_addr, addrs);

                    }
                }
            }

        }

        // Update Policy
        private void Update_Policy(RL2_Entities db,
                                   LOV_Entities lv,
                                   RapidSession rs,
                                   IEnumerable<ChangeRequestItem> items,
                                   BLPF_Data blpf,
                                   int? sr_id)
        {
            int? cr_type = lv.LOV_ChangeRequestType
                                  .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_TYPE_POLICY_REQUEST")
                                  .Select(c => c.LookupId)
                                  .FirstOrDefault();

            var qry = items.Where(c => c.approve.Value && c.type_id == cr_type);
            if (qry.Count() > 0) {

                int? pol_id = qry.Select(c => c.policy_id).FirstOrDefault();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == pol_id).FirstOrDefault();
                if (pol != null) {

                    bool is_update = false;

                    // Update Benefit Level or Payment Freq
                    is_update = is_update | Update_Policy_BenefitLevelPaymentFreq(db, rs, blpf, pol);

                    // Update Payment Details
                    is_update = is_update | Update_Policy_PaymentDetails(db, lv, rs, items, pol);
       
                    // Make sure there are fields updating for Policy
                    if (is_update) {

                        // Update ServiceRequestId if exists
                        PropertyInfo pi = pol.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null) {
                            pi.SetValue(pol, sr_id, null);
                        }

                        // Effective Date 
                        pol.TransEffDate_ = DateTime.Today;

                        // Updated By 
                        if (rs != null) {
                            pol.UpdatedBy = rs._UserName;
                        }

                        // Change Null field to Empty Space field
                        SetNullStringEmpty(pol);      // 2.0.2.0 (2018-10-24)

                        // Save
                        db.Entry(pol).State = EntityState.Modified;
                        db.SaveChanges();

                    }

                }

            }

        }

        public partial class BLPF_Data
        {
            public ChangeRequestItem item_benefitlevel { get; set; }
            public ChangeRequestItem item_paymentfreq { get; set; }
            public PolicyRerateResult pol_rerate { get; set; }
        }

        private BLPF_Data Prepare_Policy_BenefitLevelPaymentFreq(IEnumerable<ChangeRequestItem> items)
        {
            BLPF_Data ret = null;

            var lv = new LOV_Entities();

            // Change Request Sub Type
            int? cr_subtype_benefitlevel = lv.LOV_ChangeRequestSubType
                                   .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_BENEFIT_LEVEL")
                                   .Select(c => c.LookupId)
                                   .FirstOrDefault();

            int? cr_subtype_paymentfreq = lv.LOV_ChangeRequestSubType
                                 .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_PAYMENT_FREQUENCY")
                                 .Select(c => c.LookupId)
                                 .FirstOrDefault();

            // Change Request item
            var item_benefitlevel = items.Where(c => c.approve.Value && c.sub_type_id == cr_subtype_benefitlevel).FirstOrDefault();

            var item_paymentfreq = items.Where(c => c.approve.Value && c.sub_type_id == cr_subtype_paymentfreq).FirstOrDefault();


            // ReCalculate Premium if either Payment freq or Benefit Level Request Change
            if ((item_benefitlevel != null) || (item_paymentfreq != null)) {

                var db = new RL2_Entities();

                int pol_id = items.Where(c => c.approve.Value && (c.sub_type_id == cr_subtype_paymentfreq || c.sub_type_id == cr_subtype_benefitlevel))
                                  .Select(c => c.policy_id.Value)
                                  .FirstOrDefault();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == pol_id).FirstOrDefault();
                if (pol != null) {
                    ret = new BLPF_Data();

                    if (item_benefitlevel != null) {
                        ret.item_benefitlevel = item_benefitlevel;
                        pol.BenefitLevel = item_benefitlevel.new_value;
                    }

                    if (item_paymentfreq != null) {
                        ret.item_paymentfreq = item_paymentfreq;
                        pol.PaymentFrequency = item_paymentfreq.new_value;
                    }

                    // ReCalculate Premium
                    string err_msg = null;
                    ret.pol_rerate = PolicyController.ReCalculatePremium(pol, ref err_msg);

                    // Throw Exception if error
                    if (!string.IsNullOrEmpty(err_msg)) {
                        throw new Exception(err_msg);
                    }

                }

            }

            return ret;
        }

        private bool Update_Policy_BenefitLevelPaymentFreq(RL2_Entities db, RapidSession rs, BLPF_Data blpf, Scr_Policy pol)
        {
            bool ret = false;
            
            if (blpf != null) {
                if ((blpf.item_benefitlevel != null) || (blpf.item_paymentfreq != null)) {

                    ret = true;

                    if (blpf.item_benefitlevel != null) {
                        pol.BenefitLevel = blpf.item_benefitlevel.new_value;
                    }

                    if (blpf.item_paymentfreq != null) {
                        pol.PaymentFrequency = blpf.item_paymentfreq.new_value;
                    }


                    // Update New Premium to Policy and save later
                    if (blpf.pol_rerate.prems != null) {
                        foreach (PropertyInfo r in blpf.pol_rerate.prems.GetType().GetProperties()) {
                            PropertyInfo pi1 = blpf.pol_rerate.prems.GetType().GetProperty(r.Name);
                            PropertyInfo pi2 = pol.GetType().GetProperty(r.Name);
                            if (pi1 != null & pi2 != null) {
                                pi2.SetValue(pol, pi1.GetValue(blpf.pol_rerate.prems, null), null);
                            }
                        }
                    }

                    // Save Individual Premium
                    PolicyController.UpdateIndividualPremiums(db, pol, blpf.pol_rerate.lst_insured, rs._UserId.Value);


                }
            }

           

            return ret;
        }

        private bool Update_Policy_PaymentDetails(RL2_Entities db, LOV_Entities lv, RapidSession rs, IEnumerable<ChangeRequestItem> items, Scr_Policy pol)
        {
            bool ret = false;

            int? cr_subtype_paymentdetails = lv.LOV_ChangeRequestSubType
                                .Where(c => c.LookupKey == "IDX_APPCO_CHANGE_SUBTYPE_PAYMENT_DETAILS")
                                .Select(c => c.LookupId)
                                .FirstOrDefault();

            var item = items.Where(c => c.approve.Value && c.sub_type_id == cr_subtype_paymentdetails).FirstOrDefault();

            if (item != null) {

                ret = true;

                var arr = item.new_value.Split('|');
                if (arr.Length >= 5) {
                    pol.AccountHolder = arr[0];
                    pol.AccountType = arr[1];
                    try {
                        pol.CardExpDate = null;
                        if (!string.IsNullOrEmpty(arr[2])) {
                            var exp_date = arr[2].Split(ValueFormat.CardExpiryDate_Delimiter.ToCharArray());
                            if (exp_date.Length >= 2) {
                                // Note: Assuming Year format is YYYY, if not enhance later.
                                pol.CardExpDate = new DateTime(
                                        Convert.ToInt32(exp_date[ValueFormat.CardExpiryDate_Year_Pos]),
                                        Convert.ToInt32(exp_date[ValueFormat.CardExpiryDate_Month_Pos]),
                                        1
                                    );
                            }
                        }
                    }
                    catch (Exception ex) {

                    }
                    pol.AccountNum = arr[3];
                    pol.BankCode = arr[4];

                    // Update AccountNumMasked if Account Type is Token Type
                    if(lv.LOV_AccountType_Product.Any(c => c.LookupValue == pol.AccountType && lst_token_acc_type_lk.Contains(c.LookupKey))) {
                        var tp = new UpdateAccountNumMaskedParameter
                        {
                             RowID = item.id,
                             PolicyId = pol.PolicyId,
                             UpdatedById = rs._UserId
                        };

                        EfSqlCommand(db, "r2_ChangeRequest_AccountNumMasked_Update", tp);
                    }

                }
            }

            return ret;

        }

        public partial class UpdateAccountNumMaskedParameter
        {
            public int? RowID { get; set; }
            public int? PolicyId { get; set; }
            public int? UpdatedById { get; set; }
        }


        public partial class UpdateChangeRequestParameter
        {
            public string RecId { get; set; }
            public int? ApproverId { get; set; }
            public string Comment { get; set; }
            public string Status_lk { get; set; }
        }

        public partial class InsertChangeRequestParameter
        {
            public string RecId { get; set; }
            public string SubmissionId { get; set; }
            public int? CreatedById { get; set; }
        }

        public partial class InsertChangeRequestResult
        {
            public int? NewRequestId { get; set; }
        }

        public partial class InsertChangeRequestItemParameter
        {
            public int? RequestId { get; set; }
            public int? PolicyId { get; set; }
            public int? InsuredId { get; set; }
            public int? TypeId { get; set; }
            public int? SubTypeId { get; set; }
            public bool? Approve { get; set; }
            public string Comment { get; set; }
            public string OldValue { get; set; }
            public string NewValue { get; set; }
        }

        #endregion

        #region "Validation Rules"
        private bool ValidateRecord(Scr_ChangeRequest rec, IEnumerable<ChangeRequestItem> items, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool isOK = true;

            // Validate no. of items  reviewed
            if (items != null) {
                int num_items = items.Count();
                int num_items_reviewed = items.Where(c => c.approve.HasValue).Count();
                if (num_items_reviewed < num_items) {
                    isOK = false;
                    strErr.AppendLine(string.Format(Resource.msg_msg_ChangeRequest_Review_Incomplete, num_items_reviewed, num_items));
                }
            }
            


            return isOK;
        }
        #endregion



    }
}