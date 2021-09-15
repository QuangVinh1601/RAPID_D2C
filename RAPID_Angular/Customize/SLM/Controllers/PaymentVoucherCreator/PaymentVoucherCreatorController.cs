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
using System.Text;
using System.Web;
using System.Web.Mvc;
 
namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.PaymentVoucher_Creator)]
    public class PaymentVoucherCreatorController : RapidBaseController
    {
        public ActionResult Index()
        { 
            // These 2 ViewBag Variables must be included.
            ViewBag.ControllerName = "PaymentVoucherCreator";
            ViewBag.WidgetConfig = LoadConfig();

            var rs = SessionManager.Get<RapidSession>("rapid_session");
            ViewBag.PVCreatorInfo = Resource.info_PaymentVoucher_Submit  + string.Format(Resource.info_PaymentVoucher_Creator, rs._UserName);


            // Reset to Show All Records every time when load page
            SaveSearchQuery_AllRecords(Entities.PaymentVoucher_Creator);

            return View();
        }

        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 

            // Permission
            var perm = SessionManager.LoadPermission(Permission.PaymentVoucher_Creator);
            dynamic result = new
            {
                perm = perm,
                dgc = LoadDgcInfo(),
                search = LoadEntity_DataField(new Scr_PaymentVoucher_Creator()),
                lov_ofspaymentmethod = LoadOFSPaymentMethod(),
                rsx = LoadRsx()
            };

            result = TypeMerger.Merger.Merge(result, basic);
            return JsonSerialization(result);
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {
            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_OFS_InvoiceNumber, binding="OFS_InvoiceNumber", width="200", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_Selected, binding="Selected_", width="100", readOnly= SessionManager.CheckPermission(Permission.PaymentVoucher_Creator, CRUD.Update) ? "false" : "true"},
                new dgcInfo { order=3, header=Resource.dgc_PaymentVoucherCreator, binding="PaymentVoucherCreator", width="200", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_PV_StartDate, binding="PV_StartDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=5, header=Resource.dgc_PV_Status, binding="PaymentVoucherStatus", width="100", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_PaymentVoucherType, binding="PaymentVoucherType", width=null, readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_OFS_PaymentMethod, binding="OFS_PaymentMethod", width=null, readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_BillingType, binding="BillingType", width=null, readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Amount, binding="Amount", width="100", readOnly="true", datatype="Number", format="n2"},

                // 1.4.1.323 (2017-1-26)  Surrender Value shown empty is null => "#,##0.00;-#,##0.00; "  , handle later
                new dgcInfo { order=11, header=Resource.dgc_SurrenderFeeTotal, binding="SurrenderFeeTotal", width="100", readOnly="true", datatype="Number", format="n2"},

                new dgcInfo { order=12, header=Resource.dgc_ClaimNumber , binding="ClaimNumber", width="150", readOnly="true"},

                new dgcInfo { order=13, header=Resource.dgc_Tabarru_Fund, binding="Tabarru_Fund", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=14, header=Resource.dgc_PA_Fund, binding="PA_Fund", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=15, header=Resource.dgc_ShareHolder_Fund, binding="ShareHolder_Fund", width="150", readOnly="true", datatype="Number", format="n2" },


                new dgcInfo { order=16, header=Resource.dgc_AccountHolder, binding="AccountHolder", width="150", readOnly="true"},
                new dgcInfo { order=17, header=Resource.dgc_AccountHolderId, binding="AccountHolderId", width="150", readOnly="true"},
                new dgcInfo { order=18, header=Resource.dgc_AccountNumber, binding="AccountNumber", width="150", readOnly="true" },

                new dgcInfo { order=19, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=20, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},


                new dgcInfo { order=21, header=Resource.dgc_PaymentVoucherApprover, binding="PaymentVoucherApprover", width="200", readOnly="true" },
                new dgcInfo { order=22, header=Resource.dgc_PV_EndDate, binding="PV_EndDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},


                new dgcInfo { order=23, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=24, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Revise Order and Width 
            SetDgcOrder_Width(ref dgci, Permission.PaymentVoucher_Creator);


            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Claim)) {
                var col = dgci.Where(c => c.binding == "ClaimNumber").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }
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

        #region "LoadProcessingMethod"
        static public List<LOV_GenericResult> LoadOFSPaymentMethod()
        {
            var lv = new LOV_Entities();
            return lv.LOV_OFSPaymentMethod
                     .OrderBy(c => c.SortOrder)
                     .Select(c => new LOV_GenericResult { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                     .ToList();
        }
        #endregion

        #region "GetAltAccount"
        [ValidateFormToken]
        public ActionResult GetAltAccount(int? billingId = null, int? claimPaymentOFSId = null)
        {
            string result = "";
            var db = new RL2_Entities();

            // Found by BillingId
            if (billingId.HasValue) {
                var altId1 = db.Scr_PolicyBilling.Where(c => c.BillingId == billingId).Select(c => c.OFS_PolicyAltAccountId).FirstOrDefault();
                if (altId1 != null) {
                    if (altId1.HasValue) {
                        var alt = db.Scr_PolicyAltAccount.Where(c => c.PolicyAltAccountId == altId1).FirstOrDefault();
                        if (alt != null) {
                            result = PolicyBillingController.FormatAccountValue(alt);
                        }
                    }
                }
            }

            // Found by ClaimPaymentOFSId
            if (claimPaymentOFSId.HasValue && string.IsNullOrWhiteSpace(result)) {
                var altId2 = db.Scr_ClaimPayment_OFS.Where(c => c.id == claimPaymentOFSId).Select(c => c.PolicyAltAccountId).FirstOrDefault();
                if (altId2 != null) {
                    if (altId2.HasValue) {
                        var alt = db.Scr_PolicyAltAccount.Where(c => c.PolicyAltAccountId == altId2).FirstOrDefault();
                        if (alt != null) {
                            result = PolicyBillingController.FormatAccountValue(alt);
                        }
                    }
                }
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion


        #region  "Data Action"



        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_PaymentVoucher_Creator()), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "By PageId"
        [ValidateFormToken]
        public ActionResult Page(int id = 1, bool show_rec_created_only = true, bool show_all_rec = false)
        {
           

            // Find whenever there is saved search query before
            var das = (!show_all_rec) ? LoadSearchQuery(Entities.PaymentVoucher_Creator) : null;
            if (das != null) {
                switch (das.FetchDataMode) {
                    case FetchDataModes.AllRecords:
                        return AllRecords_Data(id, show_rec_created_only);
                    case FetchDataModes.SimpleSearch:
                        var sp = das.SearchParameters.FirstOrDefault();
                        var par = new SimpleSearchModel()
                        {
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
                            new AdvancedSearchModel
                            {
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
        #endregion

        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int page_num = 1, bool show_rec_created_only = true)
        {
            // Save Search Query
            SaveSearchQuery_AllRecords(Entities.PaymentVoucher_Creator);


            var rs = SessionManager.Get<RapidSession>("rapid_session");

            var lst = new List<SearchParameter>();


            // ViewerId 
            lst.Add(new SearchParameter
            {
                field = "Viewer_Id_",
                parameter = rs._UserId.ToString(),
                type = "DoubleOrInt32",
                oper = "="
            });


            // Show Record Created Only 
            string qry = Resource.tooltip_AllRecords;
            if (show_rec_created_only) {

                
                var qry_lst = new List<SearchParameter>();
                var sp1 = new SearchParameter
                {
                    field = "CreatorId_",
                    parameter = rs._UserId.ToString(),
                    type = "DoubleOrInt32",
                    oper = "=",
                    display_field = Resource.lbl_CreatorId_,
                    display_oper = Resource.op_DoubleOrInt32_EqualTo,
                    display_parameter = rs._UserId.ToString()

                };
                lst.Add(sp1);
                qry_lst.Add(sp1);

                var lv = new LOV_Entities();
                string pv_status = lv.LOV_PaymentVoucherStatus.Where(c => c.LookupKey == "IDX_PAYMENTVOUCHERSTATUS_RECORDCREATED").Select(c => c.LookupValue).FirstOrDefault();
                var sp2 = new SearchParameter
                {
                    field = "PaymentVoucherStatus",
                    parameter = pv_status,
                    type = "String",
                    oper = "eq",
                    display_field = Resource.lbl_PaymentVoucherStatus,
                    display_oper = Resource.op_String_EqualTo,
                    display_parameter = pv_status
                };

                lst.Add(sp2);
                qry_lst.Add(sp2);

                // Formating query string of RaPID footer
                qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(qry_lst));

            }

            // Screen Data
            var db = new RL2_Entities();
            var objContext = ((IObjectContextAdapter)db).ObjectContext;
            var query = new ObjectQuery<Scr_PaymentVoucher_Creator>("RL2_Entities.Scr_PaymentVoucher_Creator", objContext);
            IOrderedQueryable<Scr_PaymentVoucher_Creator> ioq = Entity_AdvancedSearchQuery(query, lst);
            ioq = ioq.OrderBy(c => c.id_);


            var data = GetQueryData(ioq, page_num);
            var count = GetQueryCount(ioq);

            var result = new
            {
                paging = Paging.Calc(page_num, count),
                data = data,
                qry = qry
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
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
                    SaveHitCount(new Scr_PaymentVoucher_Creator(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.PaymentVoucher_Creator, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.PaymentVoucher_Creator, par);

                }

                // ------------------------------------------------------------------------------------------------------------------
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var lst = new List<SearchParameter>();

                // ViewerId 
                lst.Add(new SearchParameter
                {
                    field = "Viewer_Id_",
                    parameter = rs._UserId.ToString(),
                    type = "DoubleOrInt32",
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
                // ------------------------------------------------------------------------------------------------------------------


                // Screen Data
                var db = new RL2_Entities();
                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_PaymentVoucher_Creator>("RL2_Entities.Scr_PaymentVoucher_Creator", objContext);
                IOrderedQueryable<Scr_PaymentVoucher_Creator> ioq = Entity_AdvancedSearchQuery(query, lst);
                ioq = ioq.OrderBy(c => c.id_);


                var data = GetQueryData(ioq, page_num);
                var count = GetQueryCount(ioq);

                var result = new
                {
                    paging = Paging.Calc(page_num, count),
                    data = data,
                    qry = string.Format(Resource.tooltip_SimpleSearch, par.display_field, par.display_parameter)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, ex.Message);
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

        private ActionResult _AdvancedSearch_Count(AdvancedSearchModel model)
        {

            // ---------------------------------------------------------------------------------------
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var lst = new List<SearchParameter>();

            // ViewerId 
            lst.Add(new SearchParameter
            {
                field = "Viewer_Id_",
                parameter = rs._UserId.ToString(),
                type = "DoubleOrInt32",
                oper = "="
            });

            // Insert Advance Search Data
            lst.AddRange(model.par.ToList());

            // ---------------------------------------------------------------------------------------
            // Screen Data
            var db = new RL2_Entities();
            var objContext = ((IObjectContextAdapter)db).ObjectContext;
            var query = new ObjectQuery<Scr_PaymentVoucher_Creator>("RL2_Entities.Scr_PaymentVoucher_Creator", objContext);
            IOrderedQueryable<Scr_PaymentVoucher_Creator> ioq = Entity_AdvancedSearchQuery(query, lst);
          
            var count = GetQueryCount(ioq);

            var json = JsonConvert.SerializeObject(new { count = count });
            return new ContentResult { Content = json, ContentType = "application/json" };


        }


        private ActionResult _AdvancedSearch_Data(AdvancedSearchModel model)
        {
            if (model.bSaveRequest.Value) {
                // Save Hit Count
                foreach (SearchParameter p in model.par) {
                    SaveHitCount(new Scr_PaymentVoucher_Creator(), p.field);
                }
                // Save Search Query
                SaveSearchQuery_AdvancedSearch(Entities.PaymentVoucher_Creator, model.par.ToList());

                // Write Search Query to LogFile Table
                LogFile_WriteSearchQuery_AdvancedSearch(Permission.PaymentVoucher_Creator, model.par.ToList());
            }


            // ---------------------------------------------------------------------------------------
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            var lst = new List<SearchParameter>();

            // ViewerId 
            lst.Add(new SearchParameter
            {
                field = "Viewer_Id_",
                parameter = rs._UserId.ToString(),
                type = "DoubleOrInt32",
                oper = "="
            });


            // Insert Advance Search Data
            lst.AddRange(model.par.ToList());


            // Screen Data
            var db = new RL2_Entities();
            var objContext = ((IObjectContextAdapter)db).ObjectContext;
            var query = new ObjectQuery<Scr_PaymentVoucher_Creator>("RL2_Entities.Scr_PaymentVoucher_Creator", objContext);
            IOrderedQueryable<Scr_PaymentVoucher_Creator> ioq = Entity_AdvancedSearchQuery(query, lst);
            ioq = ioq.OrderBy(c => c.id_);


            var data = GetQueryData(ioq, model.page_num.Value);
            var count = GetQueryCount(ioq);

            var result = new
            {
                paging = Paging.Calc(model.page_num.Value, count),
                data = data,
                qry = string.Format(Resource.tooltip_AdvancedSearch, ParseAdvSearch(model.par.ToList()))
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        #endregion

        #endregion

        #region "Submit"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Submit(ValidateModel<IEnumerable<Scr_PaymentVoucher_Creator>, IEnumerable<Options>> data)
        {
            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            try {

                // Format PVIds
                string pv_ids = string.Empty;
                foreach (var r in data.rec1.Where(c => c.Selected_)) {
                    pv_ids = pv_ids + r.id_.ToString() + "|";
                }
                if (pv_ids.Length > 0) {
                    pv_ids = pv_ids.Substring(0, pv_ids.Length - 1);
                }

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();


                // Validate Record 
                var res_val = sv.PaymentVoucher_Creator_Validate(rs._UserId.Value, pv_ids);
                if (res_val.Count > 0) {
                    isOK = false;
                    foreach(string r in res_val) {
                        strErr.AppendLine("- " + r);
                    }
                } else {
                    // Do Submit Record
                    var res_sub = sv.PaymentVoucher_Creator_Submit(rs._UserId.Value, pv_ids);
                    if (!string.IsNullOrWhiteSpace(res_sub)) {
                        isOK = false;
                        strErr.AppendLine(res_sub);
                    }
                }


            }
            catch (Exception ex) {
                isOK = true;
                strErr.AppendLine(ex.Message);
            }



            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_PaymentVoucher_Invalid,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Void"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Void(ValidateModel<IEnumerable<Scr_PaymentVoucher_Creator>, IEnumerable<Options>> data)
        {
            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            try {

                // Format PVIds
                string pv_ids = string.Empty;
                foreach (var r in data.rec1.Where(c => c.Selected_)) {
                    pv_ids = pv_ids + r.id_.ToString() + "|";
                }
                if (pv_ids.Length > 0) {
                    pv_ids = pv_ids.Substring(0, pv_ids.Length - 1);
                }

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();


                // Validate Record 
                var res_val = sv.PaymentVoucher_Creator_Validate(rs._UserId.Value, pv_ids);
                if (res_val.Count > 0) {
                    isOK = false;
                    foreach (string r in res_val) {
                        strErr.AppendLine("- " + r);
                    }
                }
                else {
                    // Do Void Record
                    var res_sub = sv.PaymentVoucher_Creator_Void(rs._UserId.Value, pv_ids);
                    if (!string.IsNullOrWhiteSpace(res_sub)) {
                        isOK = false;
                        strErr.AppendLine(res_sub);
                    }
                }


            }
            catch (Exception ex) {
                isOK = true;
                strErr.AppendLine(ex.Message);
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_PaymentVoucher_Invalid,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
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
        public ActionResult Transfer(ValidateModel<IEnumerable<Scr_PaymentVoucher_Creator>, IEnumerable<Options>> data)
        {
            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            try {

                // Format PVIds
                string pv_ids = string.Empty;
                foreach (var r in data.rec1.Where(c => c.Selected_)) {
                    pv_ids = pv_ids + r.id_.ToString() + "|";
                }
                if (pv_ids.Length > 0) {
                    pv_ids = pv_ids.Substring(0, pv_ids.Length - 1);
                }

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();


                // Validate Record 
                var res_val = sv.PaymentVoucher_Creator_Transfer_Validate(rs._UserId.Value, pv_ids);
                if (res_val.Count > 0) {
                    isOK = false;
                    foreach (string r in res_val) {
                        strErr.AppendLine("- " + r);
                    }
                }
                else {
                    // Do Transfer Record
                    var res_sub = sv.PaymentVoucher_Creator_Transfer(rs._UserId.Value, pv_ids);
                    if (!string.IsNullOrWhiteSpace(res_sub)) {
                        isOK = false;
                        strErr.AppendLine(res_sub);
                    }
                }


            }
            catch (Exception ex) {
                isOK = true;
                strErr.AppendLine(ex.Message);
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_PaymentVoucher_Invalid,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion
    }
}