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

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product)]
    public partial class ProductController : RapidBaseController
    {


        // 1.9.5.0 (2018-6-12)  Use PolicyModel as input parameter
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(ProductModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "product";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)


            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0)
            {
                ViewBag.PartialViews = tab_lst.Select(c => c.pane);
            }

            if (model.id.HasValue) {
                // Save Search Query by ProductId
                var par = new SimpleSearchModel()
                {
                    page_num = 1,
                    type = "DoubleOrInt32",
                    field = "ProductId",
                    parameter = model.id.ToString(),
                    display_field = SearchField.StringRemoveColon(Resource.lbl_ProductId),
                    display_parameter = model.id.ToString()
                };
                SaveSearchQuery_SimpleSearch(Entities.Product, par);
            }
            else {
                if (!string.IsNullOrEmpty(model.prod_code)) {
                    // Save Search Query by ProductCode
                    var par = new SimpleSearchModel()
                    {
                        page_num = 1,
                        type = "String",
                        field = "ProductCode",
                        parameter = model.prod_code,
                        display_field = SearchField.StringRemoveColon(Resource.lbl_ProductCode),
                        display_parameter = model.prod_code
                    };
                    SaveSearchQuery_SimpleSearch(Entities.Product, par);
                }
            }

            return View();
        }

        // 2.0.12.0 (2020-4-9)  Add extra_lst
        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {

            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();

            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 
            var lv = new LOV_Entities();

            // Permission
            var perm = SessionManager.LoadPermission(Permission.Product);

            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();
            var cxtMnu = LoadCxtMenu();

            // Search
            var exclude_lst = new List<string>();
            var rename_lst = new List<RenameDisplayNameModel>();
            var extra_lst = new List<SearchField>();
            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            Customize_LoadEntity_DataField_Extra(ref extra_lst);                    // 2.0.12.0 (2020-4-9)
           
            

            var search = LoadEntity_DataField(new Scr_Product(), exclude_lst.ToArray(), rename_lst, extra_lst);         // 2.0.12.0 (2020-4-9)  Add extra_lst


            var prd_ben = new
            {
                dgc = ProductBenefitLevelController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel),
                cxtMnu = ProductBenefitLevelController.LoadCxtMenu()

            };

            var prd_bencode = new
            {
                dgc = ProductBenefitCodeDescController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitCodeDesc),
                cxtMnu = ProductBenefitCodeDescController.LoadCxtMenu()

            };

            var prd_takaful = new
            {
                dgc = ProductTakafulController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_Takaful),
                cxtMnu = ProductTakafulController.LoadCxtMenu()

            };

            var prd_coverage = new
            {
                dgc = ProductCoverageOptionController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_CoverageOptions),
                cxtMnu = ProductCoverageOptionController.LoadCxtMenu()

            };

            var prd_individual = new
            {
                dgc = ProductIndividualRateController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_IndividualRate),
                cxtMnu = ProductIndividualRateController.LoadCxtMenu()
            };

            var prd_claimben = new
            {
                dgc = ProductClaimBenefitLevelController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel, "Product_ClaimSetup_BL")

            };
            var prd_claimclaim = new
            {
                dgc = ProductClaimClaimSetupController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel, "Product_ClaimSetup_Details")     // 2.1.4.0 (2021-7-25)

            };
            var prd_ncb = new
            {
                dgc = ProductNCBScheduleController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel, Permission.Product_NCBSchedule),
                cxtMnu = ProductNCBScheduleController.LoadCxtMenu()

            };

            var prd_campaign = new
            {
                dgc = ProductCampaignController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_Campaign),
                cxtMnu = ProductCampaignController.LoadCxtMenu()

            };

            // 1.9.7.0 (2018-7-26)
            var prd_questions = new
            {
                dgc = ProductQuestionsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_Campaign, Permission.Product_Campaign + "_Questions"),
                cxtMnu = ProductQuestionsController.LoadCxtMenu()

            };



            var prd_payment = new
            {
                dgc = ProductPaymentMethodController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_PaymentMethod),
                cxtMnu = ProductPaymentMethodController.LoadCxtMenu()

            };
            var prd_transaction = new
            {
                dgc = ProductTransactionChargesController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_TransactionCharges),
                cxtMnu = ProductTransactionChargesController.LoadCxtMenu()

            };
            var prd_reinsurance = new
            {
                dgc = ProductReinsuranceController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_Reinsurance),
                cxtMnu = ProductReinsuranceController.LoadCxtMenu()

            };


         


            dynamic children = new
            {
                partial_ben = prd_ben,
                partial_bencode = prd_bencode,
                partial_takaful = prd_takaful,
                partial_coverage = prd_coverage,
                partial_individual = prd_individual,
                partial_claimben = prd_claimben,
                partial_claimclaim = prd_claimclaim,
                partial_ncb = prd_ncb,
                partial_campaign = prd_campaign,
                partial_questions = prd_questions,          // 1.9.7.0 (2018-7-26)
                partial_payment = prd_payment,
                partial_transaction = prd_transaction,
                partial_reinsurance = prd_reinsurance,


            };
            Customize_LoadConfig_Children(ref children);


            // 1.9.7.0 (2018-7-26)
            // System Configuration
            dynamic syscfg = new
            {
                campaign_ques = lv.LOV_SystemConfiguration.Any(c => c.Argument == "Product_CampaignQuestion" && c.ControlValue == "1")
              
            };
            Customize_LoadConfig_SysCfg(ref syscfg);            // 1.9.3.0 (2018-5-28)

            dynamic result = new
            {
                syscfg = syscfg,
                cxtMnu = cxtMnu,
                perm = perm,
                rsx = LoadRsx(),
                tab = tab,
                dgc = dgc,
                children = children,
                search = search
            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);

        partial void Customize_LoadEntity_DataField_Extra(ref List<SearchField> extra_lst);        // 2.0.12.0 (2020-4-9)

        partial void Customize_LoadConfig_Children(ref object children);

        partial void Customize_LoadConfig_SysCfg(ref object syscfg);
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.Product);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Sponsor , binding="Sponsor", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_ProductCode, binding="ProductCode", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_ProductName, binding="ProductName", width="350", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_ProductType, binding="ProductType", width="200", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ProductRateType, binding="ProductRateType", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_RerateType, binding="RerateType", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=8, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Policy))      // 2.2.0.0 (2021-10-4)     Bug fix
            {
                var col = dgci.Where(c => c.binding == "ProductCode").FirstOrDefault();
                if (col != null)
                {
                    col.href = true;
                }
            }
        

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadTab"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_Product();
        }
        #endregion

        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            dynamic rsx_p = new
            {
                msg_title_ProductCopy_From = Resource.msg_title_ProductCopy_From
            };
            rsx = TypeMerger.Merger.Merge(rsx, rsx_p);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product);
            if (perm != null) {

                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuCopy,
                    action = "copy",
                    isAllow = perm.Add.Value
                });


                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });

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

        #region  "Data Action"

        #region "LOV"
        private dynamic Load_LOV(List<Scr_Product> items = null)
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Product(items);
        }
        #endregion

        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Product()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.Product);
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
                SaveSearchQuery_AllRecords(Entities.Product);

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product> query = new ObjectQuery<Scr_Product>("RL2_Entities.Scr_Product", objContext);
                IOrderedQueryable<Scr_Product> ioq = query;
                ioq = ioq.OrderBy(c => c.ProductCode);

                // 1.9.3.0 (2018-5-23), 1.9.7.0 (2018-7-26) 
                var data = GetQueryData(ioq, page_num.Value, SetDefaultValues());
                var count = GetQueryCount(ioq);

                var scr = new {
                    paging = Paging.Calc(page_num.Value, count),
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
                if (par.type == "DateTime")
                {
                    CultureInfo cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                    DateTime d1 = DateTime.Parse(par.parameter, cult);
                    par.display_parameter = d1.ToString("d");
                }


                if (bSaveRequest)
                {
                    // Save Hit Count
                    SaveHitCount(new Scr_Product(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.Product, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.Product, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                var db = new RL2_Entities();

                SimpleSearch_ConvertQueryParameter(db, par);   // 2.0.12.0 (2020-4-10)

                var objContext = ((IObjectContextAdapter)db).ObjectContext;
                var query = new ObjectQuery<Scr_Product>("RL2_Entities.Scr_Product", objContext);
                IOrderedQueryable<Scr_Product> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderBy(c => c.ProductCode);

                // 1.9.3.0 (2018-5-23), 1.9.7.0 (2018-7-26) 
                var data = GetQueryData(ioq, page_num, SetDefaultValues());
                var count = GetQueryCount(ioq);

                var scr = new
                {
                    paging = Paging.Calc(page_num, count),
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

        // 2.0.12.0 (2020-4-10)
        partial void SimpleSearch_ConvertQueryParameter(RL2_Entities db, SimpleSearchModel par);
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
                AdvancedSearch_ConvertQueryParameter(db, model.par);        // 2.0.12.0 (2020-4-10)
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product> query = new ObjectQuery<Scr_Product>("RL2_Entities.Scr_Product", objContext);
                IOrderedQueryable<Scr_Product> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());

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
                        SaveHitCount(new Scr_Product(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.Product, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.Product, model.par.ToList());
                }

                // Screen Data
                var db = new RL2_Entities();
                AdvancedSearch_ConvertQueryParameter(db, model.par);        // 2.0.12.0 (2020-4-10)
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product> query = new ObjectQuery<Scr_Product>("RL2_Entities.Scr_Product", objContext);
                IOrderedQueryable<Scr_Product> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                ioq = ioq.OrderBy(c => c.ProductCode);

                // 1.9.3.0 (2018-5-23), 1.9.7.0 (2018-7-26) 
                var data = GetQueryData(ioq, model.page_num.Value, SetDefaultValues());
                var count = GetQueryCount(ioq);


                var scr = new {
                    paging = Paging.Calc(model.page_num.Value, count),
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

        // 2.0.12.0 (2020-4-10)
        partial void AdvancedSearch_ConvertQueryParameter(RL2_Entities db, IEnumerable<SearchParameter> par);
        #endregion


        // 1.9.7.0 (2018-7-26)
        #region "SetDefaultValues"
        private List<DefaultValues> SetDefaultValues()
        {
            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("WaitingPeriod", typeof(int), 0, true));                      // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("MaxNumberOfChild", typeof(int), 0, true));                   // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("PolicyDuration", typeof(int), 0, true));                     // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("NumberFreeMonths", typeof(int), 0, true));                   // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("MinEntranceAge_Senior", typeof(int), 0, true));              // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("MaxRenewalAge_Senior", typeof(int), 0, true));               // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("MaxEntranceAge_Senior", typeof(int), 0, true));              // Set default Value = 0 if null value
            d_lst.Add(new DefaultValues("MaxNumberOfSenior", typeof(int), 0, true));                  // Set default Value = 0 if null value

            Customize_SetDefaultValues(d_lst);      // 2.0.8.0 (2019-7-8)

            return d_lst;

        }

        // 2.0.8.0 (2019-7-8)
        partial void Customize_SetDefaultValues(List<DefaultValues> d_lst);
        #endregion


        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult NewRecord()
        {
            try {
                // New Record
                var rec = new Scr_Product();

                SetRecordDefaultValue(ref rec);         // Handle Customize ????


                rec.ChildCoverage = false;
                rec.Indexation = false;
                rec.Refundable = false;
                rec.PolicyTax = false;

                rec.PolicyNumberDigits = 8;

                rec.MinEntranceAge = 18;
                rec.MaxEntranceAge = 55;
                rec.MaxRenewalAge = 55;

                rec.MinEntranceAge_Child = 0;
                rec.MaxEntranceAge_Child = 0;
                rec.MaxRenewalAge_Child = 0;

                rec.MinEntranceAge_Senior = 0;
                rec.MaxEntranceAge_Senior = 0;
                rec.MaxRenewalAge_Senior = 0;

                rec.PolicyTaxPercent = 0.0;
                rec.CoolingOffPeriod = 0;
                rec.GracePeriod = 60;
                rec.LapsedPeriod = 60;
                rec.NewBusinessValidPeriod = 60;

                rec.ReinsurancePercent = 0.0;
                rec.ReinsuranceCommissionRate = 0.0;
                rec.MinMonthInitialPremium = 1;

                rec.NumberFreeMonths = 0;
                rec.PolicyDuration = 0;


                rec.IndexBenefitPct = 0.0;
                rec.IndexPremiumPct = 0.0;
                rec.MaxIndexYears = 0;


                rec.PolicyNumberDigits = 0;

                rec.ChildProduct = false;
                rec.SeniorProduct = false;

                rec.Takaful = false;

                rec.MinMonthInitialPremium = 0;

                rec.CostPerPolicyIssue = 0.0;
                // rec.CoolingOffPeriod = 0.0
                //  rec.GracePeriod = 0.0
                // rec.LapsedPeriod = 0.0

                rec.PolicyTaxPercent = 0.0;

                rec.ReinsurancePercent = 0.0;
                rec.ReinsuranceCommissionRate = 0.0;

                rec.ChgPlanBackdateUnpaid = false;
                // 1.0.4.23 (2012-2-8)

                //rec.WakalahPercent = 0.0
                //rec.TabarruPercent = 0.0

                rec.PremiumWaivedTabarruContribution = false;

                rec.Surrender = false;
                rec.NoClaimBonus = false;


                // Customize
                Customize_NewRecord(ref rec);

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }

        partial void Customize_NewRecord(ref Scr_Product rec);          // 1.4.1.311 (2016-8-19)
        #endregion

        #region "Copy"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateCopy(ValidateModel<CopyProductModel, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            if (string.IsNullOrEmpty(data.rec1.dsc_prod_code)) {
                msg = Resource.msg_msg_NullProductCode;
                isOK = false;
            }
            else {
                var sv = new StoredProcedure_SV();
                var res = sv.ProductDedup2(data.rec1.dsc_prod_code).FirstOrDefault();
                if (res != null) {
                    if (res.Count.Value > 0) {
                        isOK = false;
                        msg = string.Format(Resource.msg_msg_ExistingProductCode, data.rec1.dsc_prod_code);
                    }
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
                    title = Resource.msg_title_Copy_Product,
                    icon = "error",
                    content = msg,
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Copy(SaveModel<CopyProductModel, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_product_id = -1;
            string msg = string.Empty;
            try {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                var prod = sv.Product_Copy(data.rec1.dsc_prod_code, data.rec1.scr_prod_code, rs._UserId.Value).FirstOrDefault();
                if (prod != null) {
                    new_product_id = prod.ProductId.Value;
                }
            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            var search = new
            {
                field = "ProductId",
                parameter = new_product_id,
                display_field = SearchField.StringRemoveColon(Resource.lbl_ProductId),
                display_parameter = new_product_id.ToString(),
                type = "DoubleOrInt32",
                page_num = 1

            };

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                search = (!isOK) ? null : search,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Copy_Product,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_ProductInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Product, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1, ref strErr, CRUD.Create);

            // 2) Product Dedup
            if (isOK) {
                isOK = ValidateProductDedup(data.rec1, ref strErr, CRUD.Create);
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
                    title = Resource.msg_title_Insert_Product,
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
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_Product, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_product_id = -1;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();

                db.Scr_Product.Add(data.rec1);
                db.SaveChanges();

                // Get New Product Id
                new_product_id = data.rec1.ProductId;

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            var search = new
            {
                field = "ProductId",
                parameter = new_product_id,
                display_field = SearchField.StringRemoveColon(Resource.lbl_ProductId),
                display_parameter = new_product_id.ToString(),
                type = "DoubleOrInt32",
                page_num = 1

            };

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                search = (!isOK) ? null : search,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Insert_Product,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_ProductInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Product, IEnumerable<Options>> data)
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

            // 2) Product Dedup
            if (isOK) {
                isOK = ValidateProductDedup(data.rec1, ref strErr);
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
                    title = Resource.msg_title_Update_Product,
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
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Product, IEnumerable<Options>> data)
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
                Scr_Product up = data.rec1;


                if (up.MaxRenewalAge_Child == 0 && up.MinEntranceAge_Child == 0 && up.MaxEntranceAge_Child == 0) {
                    up.ChildCoverage = false;
                }
                else {
                    up.ChildCoverage = true;
                }


                if (up.Indexation == false) {
                    up.IndexationOption = null;
                    up.IndexBenefitPct = 0.0;
                    up.IndexPremiumPct = 0.0;
                    up.MaxIndexYears = 0;
                }
                if (up.PolicyTax == false) {
                    up.PolicyTaxPercent = 0.0;
                }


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
                    title = Resource.msg_title_Update_Product,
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
        public ActionResult Delete(SaveModel<Scr_Product, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Delete_Product,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "Validation Rule"

        #region "Validate Record"
        private bool ValidateRecord(Scr_Product rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // Product Code 
            if (string.IsNullOrEmpty(rec.ProductCode)) {
                strErr.AppendLine(Resource.msg_msg_NullProductCode);
                ret = false;
            }
            else {
                if (db.Scr_Product.Where(c => c.ProductCode == rec.ProductCode).Count() > 1) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedProductCode, rec.ProductCode));
                    ret = false;
                }
            }

            // Description 
            if (string.IsNullOrEmpty(rec.ProductName)) {
                strErr.AppendLine(Resource.msg_msg_NullProductName);
                ret = false;
            }

            // Sponsor
            if (string.IsNullOrEmpty(rec.Sponsor)) {
                strErr.AppendLine(Resource.msg_msg_NullSponsor);
                ret = false;
            }

            // Product Type
            if (string.IsNullOrEmpty(rec.ProductType)) {
                strErr.AppendLine(Resource.msg_msg_NullProductType);
                ret = false;
            }

            // Product Rate Type
            if (string.IsNullOrEmpty(rec.ProductRateType)) {
                strErr.AppendLine(Resource.msg_msg_NullProductRateType);
                ret = false;
            }

            // Free Rate Plan
            if (string.IsNullOrEmpty(rec.FreeRatePlan)) {
                strErr.AppendLine(Resource.msg_msg_NullFreeRatePlan);
                ret = false;
            }
            else {
                // Number of Initial free months
                if (lv.LOV_RatePlanOption.Any(c => c.LookupKey == "IDX_RATEPLANOPTION_NUMBEROFINITIALFREEMONTHS" && c.LookupValue == rec.FreeRatePlan)) {
                    if (rec.NumberFreeMonths < 1) {
                        strErr.AppendLine(Resource.msg_msg_NullNumberFreeMonths);
                        ret = false;
                    }
                }
            }

            // Prem Tax Spec
            if (string.IsNullOrEmpty(rec.PremiumTaxSpec)) {
                strErr.AppendLine(Resource.msg_msg_NullPremiumTaxSpec);
                ret = false;
            }

            // Rerate Type
            if (string.IsNullOrEmpty(rec.RerateType)) {
                strErr.AppendLine(Resource.msg_msg_NullRerateType);
                ret = false;
            }

            if (string.IsNullOrEmpty(rec.RerateType)) {
                if (rec.MaxEntranceAge <= rec.MinEntranceAge) {
                    strErr.AppendLine(Resource.msg_msg_NullRerateType);
                    ret = false;
                }
            }

            // Max & Min Entrance Age & Max Renewal Age
            if (rec.MaxEntranceAge != null && rec.MinEntranceAge != null) {
                if (rec.MaxEntranceAge <= rec.MinEntranceAge) {
                    strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxEntAge);
                    ret = false;
                }
            }
            if (rec.MaxRenewalAge != null && rec.MinEntranceAge != null) {
                if (rec.MaxRenewalAge <= rec.MinEntranceAge) {
                    strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxRenewalAge);
                    ret = false;
                }
            }
            if (rec.MaxRenewalAge != null && rec.MaxEntranceAge != null) {
                if (rec.MaxRenewalAge < rec.MaxEntranceAge) {
                    strErr.AppendLine(Resource.msg_msg_MaxEntAgeNotGreaterThanMaxRenewalAge);
                    ret = false;
                }
            }

            // Children Max & Min Entrance Age & Max Renewal Age
            if (rec.MaxRenewalAge_Child == 0 && rec.MinEntranceAge_Child == 0 && rec.MaxEntranceAge_Child == 0) {
            }
            else {
                if (rec.MaxEntranceAge_Child != null && rec.MinEntranceAge_Child != null) {
                    if (rec.MaxEntranceAge_Child <= rec.MinEntranceAge_Child) {
                        strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxEntAge_Child);
                        ret = false;
                    }
                }
                if (rec.MaxRenewalAge_Child != null && rec.MinEntranceAge_Child != null) {
                    if (rec.MaxRenewalAge_Child <= rec.MinEntranceAge_Child) {
                        strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxRenewalAge_Child);
                        ret = false;
                    }
                }
                if (rec.MaxRenewalAge_Child != null && rec.MaxEntranceAge_Child != null) {
                    if (rec.MaxRenewalAge_Child < rec.MaxEntranceAge_Child) {
                        strErr.AppendLine(Resource.msg_msg_MaxEntAgeNotGreaterThanMaxRenewalAge_Child);
                        ret = false;
                    }
                }
            }


            // Senior Max & Min Entrance Age & Max Renewal Age
            if (rec.MaxRenewalAge_Senior == 0 && rec.MinEntranceAge_Senior == 0 && rec.MaxEntranceAge_Senior == 0) {
            }
            else {
                if (rec.MaxEntranceAge_Senior != null && rec.MinEntranceAge_Senior != null) {
                    if (rec.MaxEntranceAge_Senior <= rec.MinEntranceAge_Senior) {
                        strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxEntAge_Senior);
                        ret = false;
                    }
                }
                if (rec.MaxRenewalAge_Senior != null && rec.MinEntranceAge_Senior != null) {
                    if (rec.MaxRenewalAge_Senior <= rec.MinEntranceAge_Senior) {
                        strErr.AppendLine(Resource.msg_msg_MinEntAgeNotGreaterThanMaxRenewalAge_Senior);
                        ret = false;
                    }
                }
                if (rec.MaxRenewalAge_Senior != null && rec.MaxEntranceAge_Senior != null) {
                    if (rec.MaxRenewalAge_Senior < rec.MaxEntranceAge_Senior) {
                        strErr.AppendLine(Resource.msg_msg_MaxEntAgeNotGreaterThanMaxRenewalAge_Senior);
                        ret = false;
                    }
                }
            }


            // Indexation
            if (rec.Indexation == true) {
                if (string.IsNullOrEmpty(rec.IndexationOption)) {
                    strErr.AppendLine(Resource.msg_msg_NullIndexationOption);
                    ret = false;
                }
            }



            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        //  partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret);          // 1.4.1.311 (2016-8-19)
        #endregion


        #region "Vaidate ProductDedup"
        private bool ValidateProductDedup(Scr_Product rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var sv = new StoredProcedure_SV();

            int? prod_id = null;
            if (operation_mode == CRUD.Update) {
                prod_id = rec.ProductId;
            }
            string prod_code = rec.ProductCode;

            var result = sv.ProductDedup(prod_id, prod_code).FirstOrDefault();
            if (result != null) {
                if (result.Count > 0) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_ExistingProduct, rec.ProductCode, rec.ProductName));
                    ret = false;
                }
            }


            return ret;
        }
        #endregion

        #endregion

        #region "GetProduct"
        static public Scr_Product GetProduct(int? product_id, RL2_Entities db) 
        { 
            var result = db.Scr_Product.Where(c => c.ProductId == product_id).FirstOrDefault();  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoEncryptTextField(result);
            return result;
        }
        #endregion

    }
}