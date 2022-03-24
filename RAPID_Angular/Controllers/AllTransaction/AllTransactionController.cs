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
    [Permission(form_name = Permission.All_Transactions, form_name2 = Permission.All_Transactions)]
    public partial class AllTransactionController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "alltransaction";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();                                    // 1.9.3.0 (2018-5-29)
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
            return lst.Load_AllTransaction();
        }
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.AllTransactions);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {


                new dgcInfo { order=1, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_PolicyHolderName, binding="MainInsured", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_BillPeriod, binding="BillPeriod", width="100", readOnly="true", datatype="Date", format="MM/yyyy"},
                new dgcInfo { order=4, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true"},

                new dgcInfo { order=5, header=Resource.dgc_TransactionCycle, binding="TransactionCycle", width="150", readOnly="true"},
                new dgcInfo { order=6, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="100", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="100", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},

                new dgcInfo { order=9, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Amount, binding="BillAmount", width="100", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?

                new dgcInfo { order=11, header=Resource.dgc_PaymentStatus, binding="PaymentStatus", width="150", readOnly="true"},
                new dgcInfo { order=12, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true"},
                new dgcInfo { order=13, header=Resource.dgc_ReconciliationDate, binding="ReconciliationDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=14, header=Resource.dgc_PremiumDeductedDate, binding="PremiumDeductedDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=15, header=Resource.dgc_BankRejectReason, binding="BankRejectReason", width="200", readOnly="true"},
                new dgcInfo { order=16, header=Resource.dgc_BankTransactionAmount, binding="BankTransactionAmount", width="175", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=17, header=Resource.dgc_CardExpiryDate, binding="CardExpiryDate", width="150", readOnly="true"},
                new dgcInfo { order=18, header=Resource.dgc_Sponsor, binding="Sponsor", width="150", readOnly="true"},
                new dgcInfo { order=19, header=Resource.dgc_BillMethod, binding="BillMethod", width="100", readOnly="true"},

                new dgcInfo { order=20, header=Resource.dgc_TransactionFee, binding="TransactionFee", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=21, header=Resource.dgc_TransactionRate, binding="TransactionRate", width="150", readOnly="true",  datatype="Number", format="n2"},
                new dgcInfo { order=22, header=Resource.dgc_CommissionFee, binding="CommissionAmount", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=23, header=Resource.dgc_CommissionRate, binding="CommissionRate", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=24, header=Resource.dgc_PolicyAge, binding="PolicyAge", width="125", readOnly="true" },

                new dgcInfo { order=25, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=26, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
            };



            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.All_Transactions;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output
            return dgci.OrderBy(c => c.order).ToList();
        }


        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion


        // 1.9.7.0 (2018-7-25)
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
            var perm = SessionManager.LoadPermission(Permission.All_Transactions);


            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();

            // Search
            var exclude_lst = new List<string>();
            var rename_lst = new List<RenameDisplayNameModel>();
            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var search = LoadEntity_DataField(new Scr_Reconciliation(), exclude_lst.ToArray(), rename_lst);


            // ------------------------------------------------------------------------------
            // Output Result
            dynamic result = new
            {
                rsx = LoadRsx(),
                perm = perm,
                tab = tab,
                dgc = dgc,
                search = search
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);
        #endregion

        #region  "Data Action"

        #region "Load_LOV"
        private dynamic Load_LOV()
        {
            var lovs = new LoadLOV();
            return lovs.LOV_AllTransaction();

        }
        #endregion

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Reconciliation()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.AllTransactions);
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


        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "AllRecords_Mode"
        [ValidateFormToken]
        public ActionResult AllRecords_Data(int? page_num = 1)
        {
            try {
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.AllTransactions);

                // Screen Data
                dynamic data = null;
                int? count = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Reconciliation> query = new ObjectQuery<Scr_Reconciliation>("RL2_Entities.Scr_Reconciliation", objContext);
                        IOrderedQueryable<Scr_Reconciliation> ioq = query;
                        ioq = ioq.OrderBy(c => c.PolicyNumber).ThenBy(c => c.BillPeriod).ThenBy(c => c.TransactionCycle);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BankTransactionAmount", typeof(double), 0.00, true));

                        data = GetQueryData(ioq, page_num.Value, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }


                var scr = new {
                    paging = Paging.Calc(page_num.Value, count.Value),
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

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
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
                    SaveHitCount(new Scr_Reconciliation(), par.field);                  // 2.0.3.0 (2018-11-20)  Fix Bug

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.AllTransactions, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.All_Transactions, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                dynamic data = null;
                int? count = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Reconciliation> query = new ObjectQuery<Scr_Reconciliation>("RL2_Entities.Scr_Reconciliation", objContext);
                        IOrderedQueryable<Scr_Reconciliation> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                        ioq = ioq.OrderBy(c => c.PolicyNumber).ThenBy(c => c.BillPeriod).ThenBy(c => c.TransactionCycle);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BankTransactionAmount", typeof(double), 0.00, true));
                        data = GetQueryData(ioq, page_num, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                var scr = new
                {
                    paging = Paging.Calc(page_num, count.Value),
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
        //        SaveHitCount(new Scr_Reconciliation(), par.field);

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

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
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
            ContentResult result = null;

            try {
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Reconciliation> query = new ObjectQuery<Scr_Reconciliation>("RL2_Entities.Scr_Reconciliation", objContext);
                        IOrderedQueryable<Scr_Reconciliation> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                        result = GetQueryCount_ContentResult(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
            return result;
        }


        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        private ActionResult _AdvancedSearch_Data(AdvancedSearchModel model)
        {

            try {
                if (model.bSaveRequest.Value) {
                    // Save Hit Count
                    foreach (SearchParameter p in model.par) {
                        SaveHitCount(new Scr_Reconciliation(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.AllTransactions, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.All_Transactions, model.par.ToList());
                }

                // Screen Data
                dynamic data = null;
                int? count = null;
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Reconciliation> query = new ObjectQuery<Scr_Reconciliation>("RL2_Entities.Scr_Reconciliation", objContext);
                        IOrderedQueryable<Scr_Reconciliation> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                        ioq = ioq.OrderBy(c => c.PolicyNumber).ThenBy(c => c.BillPeriod).ThenBy(c => c.TransactionCycle);

                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BankTransactionAmount", typeof(double), 0.00, true));
                        data = GetQueryData(ioq, model.page_num.Value, d_lst);
                        count = GetQueryCount(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }


                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count.Value),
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Reconciliation, IEnumerable<Options>> data)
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
                Scr_Reconciliation up = data.rec1;

                // Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    up.UpdatedBy = rs._UserName;
                }
                db.Entry(data.rec1).State = EntityState.Modified;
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
                    title = Resource.msg_title_Update_Reconciliation,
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