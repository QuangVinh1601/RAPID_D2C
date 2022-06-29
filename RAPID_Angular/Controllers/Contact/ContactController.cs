using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
//using System.Reflection;

using System.Web.Http;
using System.Diagnostics;
using System.Text;
using System.Globalization;
using System.Data.Entity;
using System.Web.Security;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact)]
    public partial class ContactController : RapidBaseController
    {

        // 1.9.5.0 (2018-6-12)  Use PolicyModel as input parameter
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [IndexView]
        public ActionResult Index(ContactModel model)
        {

            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //// 2.1.5.0 (2021-8-25) Validate id
            //if (model.id.HasValue) {
            //    if(model.id.Value < 0) {
            //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            //    }
            //}


            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "contact";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

            // Loading and Rendering Partial View into Index Page that angularjs can cache them into $templateCache
            // load information for partial view being cached
            var tab_lst = LoadTab();
            if (tab_lst.Count > 0) {
                ViewBag.PartialViews = tab_lst.Select(c => c.pane);
            }
            
            if (model.id.HasValue) {
                // Save Search Query by ContactId
                var par = new SimpleSearchModel()
                {
                    page_num = 1,
                    type = "DoubleOrInt32",
                    field = "ContactId",
                    parameter = model.id.ToString(),
                    display_field = SearchField.StringRemoveColon(Resource.lbl_ContactId),
                    display_parameter = model.id.ToString()
                };
                SaveSearchQuery_SimpleSearch(Entities.Contact, par);
            }
                      
           return View();
        }

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult NewRecord()
        {
            try {
                // 2.0.11.0 (2019-12-9)
                // Output Result
                return new ContentResult { Content = JsonSerialization(NewContact()), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
       
        }

        // 2.0.11.0 (2019-12-9)
        private Scr_Contact NewContact()
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // New Record
            var rec = new Scr_Contact();

            SetRecordDefaultValue(ref rec);         // Handle Customize ????

            // Address Type
            rec.AddressType_ = lv.LOV_AddressType.Where(c => c.LookupKey == "IDX_ADDRESSTYPE_HOME").Select(c => c.LookupValue).FirstOrDefault();

            // State
            var key1 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingState").Select(c => c.ControlValue).FirstOrDefault();
            rec.State = lv.LOV_State.Where(c => c.LookupKey == key1).Select(c => c.LookupValue).FirstOrDefault();

            // Country
            var key2 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingCountry").Select(c => c.ControlValue).FirstOrDefault();
            rec.Country = lv.LOV_Country.Where(c => c.LookupKey == key2).Select(c => c.LookupValue).FirstOrDefault();

            DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            return rec;
        }

        #endregion

        #region  "Data Action"

        #region "Load_LOV"
        private dynamic Load_LOV()
        {
            var lovs = new LoadLOV();
            return lovs.LOV_Contact();
        }
        #endregion
        
        #region "Load Search Fields"
        [ValidateFormToken]
        public ActionResult LoadSearchFields()
        {
            return Json(LoadEntity_DataField(new Scr_Contact()), JsonRequestBehavior.AllowGet);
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
                var das = LoadSearchQuery(Entities.Contact);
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
    //    [ValidateFormToken]
        //public ActionResult Record(int id = 1)
        //{
        //    var par = new SimpleSearchModel() {
        //        page_num = 1,
        //        type = "DoubleOrInt32",
        //        field = "ContactId",
        //        parameter = id.ToString(),
        //        display_field = SearchField.StringRemoveColon(Resource.lbl_ContactId),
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
                if (!page_num.HasValue || page_num.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Save Search Query
                SaveSearchQuery_AllRecords(Entities.Contact);

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
                IOrderedQueryable<Scr_Contact> ioq = query;
                ioq = ioq.OrderBy(c => c.ContactId);
                var data = GetQueryData(ioq, page_num.Value);
                ConvertData(data);        // 2.0.2.0 (2018-10-9)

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
                    SaveHitCount(new Scr_Contact(), par.field);

                    // Save Search Query
                    SaveSearchQuery_SimpleSearch(Entities.Contact, par);

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_SimpleSearch(Permission.Contact, par);

                }
                int page_num = (par.page_num.HasValue) ? par.page_num.Value : 1;

                // Screen Data
                var db = new RL2_Entities();
                //  db.Configuration.ProxyCreationEnabled = false;
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
                IOrderedQueryable<Scr_Contact> ioq = Entity_SimpleSearchQuery(query, par.field, par.parameter, par.type);
                ioq = ioq.OrderBy(c => c.ContactId);

                var data = GetQueryData(ioq, page_num);
                ConvertData(data);        // 2.0.2.0 (2018-10-9)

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
        //        SaveHitCount(new Scr_Contact(), par.field);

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
                ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
                IOrderedQueryable<Scr_Contact> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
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
                        SaveHitCount(new Scr_Contact(), p.field);
                    }
                    // Save Search Query
                    SaveSearchQuery_AdvancedSearch(Entities.Contact, model.par.ToList());

                    // Write Search Query to LogFile Table
                    LogFile_WriteSearchQuery_AdvancedSearch(Permission.Contact, model.par.ToList());
                }

                // Screen Data
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
                IOrderedQueryable<Scr_Contact> ioq = Entity_AdvancedSearchQuery(query, model.par.ToList());
                ioq = ioq.OrderBy(c => c.ContactId);
                var data = GetQueryData(ioq, model.page_num.Value);
                ConvertData(data);        // 2.0.2.0 (2018-10-9)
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

        // 2.0.2.0 (2018-10-9)
        #region "ConvertData"
        public void ConvertData(List<Scr_Contact> data)
        {
            if (data != null) {
                var cvrt = new ConvertData();
                foreach (Scr_Contact r in data) {
                    cvrt.Convert_Contact(r);
                }
            }
        }
        #endregion


        #endregion

        #region "Load Tab Info"
        public List<tabInfo> LoadTab()
        {
            var lst = new tabInfo();
            return lst.Load_Contact();
        }
        #endregion

        #region"LoadDgcInfo"
        public List<dgcInfo> LoadDgcInfo()
        {
            // Load Previous Saved Search Query
            var das = LoadSearchQuery(Entities.Contact);

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Name, binding="WholeName", width="300", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_BirthDate, binding="BirthDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=4, header=Resource.dgc_MobileNum, binding="CellPhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_HomeNum, binding="HomePhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_OfficeNum, binding="WorkPhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_PostalCode, binding="PostCode", width=null, readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=13, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 1.9.2.0 (2018-4-18)

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Output
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 1.9.2.0 (2018-4-18)
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadConfig"
        // 1.9.2.0 (2018-4-19)  System Configuration (ServiceRequest_CancelDisable, ServiceRequest_CallerName)
        // 2.1.3.0 (2021-6-23)  Output BASE64
        public override dynamic LoadConfig()
        {


            var lv = new LOV_Entities();
            var type = lv.LOV_ServiceType.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICETYPE_CONTACTENQUIRY").Select(c => c.ServiceType).FirstOrDefault();
            var subtype_adr = lv.LOV_ServiceSubType
                                       .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_ADDRESSCHANGE")
                                       .Select(c => c.ServiceSubType)
                                       .FirstOrDefault();
            var subtype_csrup = lv.LOV_ServiceSubType
                                       .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_CUSTOMERINFORMATIONUPDATE")
                                       .Select(c => c.ServiceSubType)
                                       .FirstOrDefault();


            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();


            // ---------------------------------------------------------------------------------------
            // Load MainGrid Config 
            
            // Permission
            var perm = SessionManager.LoadPermission(Permission.Contact);


            // Tab, Main Datagrid Columns, Search fields
            var tab = LoadTab();
            var dgc = LoadDgcInfo();

            
            // Search
            var exclude_lst = new List<string>();
            var rename_lst = new List<RenameDisplayNameModel>();
            Customize_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var search = LoadEntity_DataField(new Scr_Contact(), exclude_lst.ToArray(), rename_lst);


            var cxtMnu = LoadCxtMenu();

            // Service Request Type and SubType Default
            var sr = new  { type = type };


            // -------------------------------------------------------------------------------------
            // Sub Item (Children)

            // Contact Address
            var cnt_adr = new
            {
                dgc = ContactAddressController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Address),
                cxtMnu = ContactAddressController.LoadCxtMenu(),
                sr = new
                {
                    type = type,
                    subtype = subtype_adr
                }
            };

            // Contact Policies
            var cnt_pol = new
            {
                dgc = ContactPoliciesController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Policies)
            };

            // Contact Claims
            var cnt_clm = new
            {
                dgc = ContactClaimsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Claim)
            };

            // Contact Billling
            var cnt_bill = new
            {
                dgc = ContactBillingsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Billing)
            };

            // Contact Transaction
            var cnt_tx = new
            {
                dgc = ContactTransactionsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Transaction)
            };

            // Related Contacts
            var cnt_rlt = new
            {
                dgc = ContactRelatedController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_RelatedContact)
            };

            // Customer Service
            var cnt_csr = new
            {
                dgc = ContactServiceRequestsController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_ServiceRequest),
                cxtMnu = ContactServiceRequestsController.LoadCxtMenu()
            };

            // Activity
            var cnt_actv = new
            {
                dgc = ContactActivitiesController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Activity)
            };

            // Attachment
            var cnt_att = new
            {
                dgc = ContactAttachmentController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Contact_Attachement),
                cxtMnu = ContactAttachmentController.LoadCxtMenu()
            };

            // Segmentation Data
            var cnt_seg = new {
                perm = SessionManager.LoadPermission(Permission.Contact_Segmentation),
                sr = new
                {
                    type = type,
                    subtype = subtype_csrup
                }

            };



            dynamic children = new {
                partial_pol = cnt_pol,
                partial_adr = cnt_adr,
                partial_att = cnt_att,
                partial_seg = cnt_seg,
                partial_clm = cnt_clm,
                partial_bill = cnt_bill,
                partial_tx = cnt_tx,
                partial_csr = cnt_csr,
                partial_actv = cnt_actv,
                partial_rlt = cnt_rlt,

            };

            Customize_LoadConfig_Children(ref children);


            // 1.9.2.0 (2018-4-19)  System Configuration (ServiceRequest_CancelDisable, ServiceRequest_CallerName)
            var syscfg = new
            {
                servicerequest_canceldisable = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CancelDisable" && c.ControlValue == "1"),
                servicerequest_callername = lv.LOV_SystemConfiguration.Any(c => c.Argument == "ServiceRequest_CallerName" && c.ControlValue == "1"),
                // 2.0.8.0 (2019-7-11)
                att_multi_file = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentMultiFile" && c.ControlValue == "1"),
                // 2.1.1.0 (2020-9-22)
                att_not_dl = lv.LOV_SystemConfiguration.Any(c => c.Argument == "AttachmentNotAllowDL" && c.ControlValue == "1")
            };

            // ------------------------------------------------------------------------------
            // Output Result
            dynamic result = new
            {
                syscfg = syscfg,                // 1.9.2.0 (2018-4-19)
                cxtMnu = cxtMnu,
                rsx = LoadRsx(),
                sr = sr,
                perm = perm,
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

        partial void Customize_LoadConfig_Children(ref object children);

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst );

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Contact);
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

        // 2.2.2.0 (2022-4-19)
        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();
            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region "Update"

        //  ---------------------------------------------------------------------------
        //  Validation  Options
        //
        //  options =  {  key: 'dob_change', value: 'true' } =>   BirthDate Changed; 
        //
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Contact, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isValidateDOB = false;
            var tvi_lst = new List<treeviewItem>();

            // Validation Options
            bool bDOBChanged = false;
            if (data.rec2 != null) {
                bDOBChanged = data.rec2.Any(c => c.key == "dob_change" && c.value == "true");
            }

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, ref strErr);
            if (isOK) {
                // 2. Validate Contact from Stored Proc
                isOK = ValidateContact(data.rec1, ref strErr);
                if (isOK) {
                    // 3.  Dedup Contact from Stored Proc
                    isOK = DedupContact(data.rec1, ref strErr);
                    if (isOK && bDOBChanged) {
                        // 4. If DOB Change, Calculate new age value and check whenever 
                        //    related policy has to be rerated or new age is not valid. 
                        isValidateDOB = true;
                        isOK = DOB_Calculate(data.rec1, ref strErr, ref tvi_lst);
                    }
                }
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = (!isValidateDOB) ? Resource.msg_title_Invalid_Contact : Resource.msg_title_DOBChange;
                string msg = strErr.ToString();

                // --------------------------------------------------------------------
                if (!isValidateDOB) {
                    // only validate 1-3 
                    dynamic dlg1 = new
                    {
                        title = title,
                        icon = "error",
                        content = TextToHtml(msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg1);
                }
                else {
                    // only validate 4
                    if (tvi_lst.Count() > 0) {
                        // a) DOB Change cause policy rerate
                        dynamic dlg2 = new
                        {
                            title = title,
                            content = TextToHtml(msg),
                            treeview = tvi_lst,
                            nextEvent = true,
                            button1 = Resource.btn_OK,
                            button2 = Resource.btn_Cancel
                        };
                        result = TypeMerger.Merger.Merge(result, dlg2);
                    }
                    else {
                        // b) DOB Change cause Invalid Age value
                        dynamic dlg3 = new
                        {
                            title = title,
                            icon =  "warning",
                            nextEvent = true,
                            content = TextToHtml(msg),
                            button1 = Resource.btn_Yes,
                            button2 = Resource.btn_No
                        };
                        result = TypeMerger.Merger.Merge(result, dlg3);
                    }

                }
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Contact, Scr_Contact_ServiceRequests> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {

                        int? newSRId = null;

                        // 1) Save Service Request (if exists)
                        if (data.rec2 != null) {

                            db.Scr_Contact_ServiceRequests.Add(data.rec2);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.ServiceRequestId != 0) {
                                newSRId = data.rec2.ServiceRequestId;
                            }
                        }

                        // 2) Save Contact
                        // If newSRId has value , it should update this to @ServiceRequestId when save Contact.
                        // Of course, not all version has ServiceRequestId_ value in Scr_Contact.
                        PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null && newSRId.HasValue) {
                            pi.SetValue(data.rec1, newSRId, null);
                        }
                        // Updated By 
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }

                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)

                        db.Entry(data.rec1).State = EntityState.Modified;
                        db.SaveChanges();

                        // Commit all Transactions
                        tx.Commit();
                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }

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
                    title = Resource.msg_title_Update_Contact,
                    icon =  "error",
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
        
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Contact, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // ErrorMessage StringBuilder
            var strErr = new StringBuilder();

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, ref strErr, CRUD.Create);
            if (isOK) {
                // 2. Validate Contact from Stored Proc
                isOK = ValidateContact(data.rec1, ref strErr, CRUD.Create);
                if (isOK) {
                    // 3.  Dedup Contact from Stored Proc
                    isOK = DedupContact(data.rec1, ref strErr, CRUD.Create);
                    if (isOK) {
                        // 4. Validate Post Code
                        isOK = ValidatePostCode(data.rec1, ref strErr, CRUD.Create);
                        if (isOK) {
                            // 5. Validate Address
                            isOK = ValidateAddress(data.rec1, ref strErr, CRUD.Create);
                        }
                    }
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string title = Resource.msg_title_Invalid_Contact;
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

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(Scr_Contact rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            int new_contact_id = -1;
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {

                        SetNullStringEmpty(rec);      // 2.0.2.0 (2018-10-24)
                        db.Scr_Contact.Add(rec);
                        db.SaveChanges();

                        // Get New Contact Id
                        new_contact_id = rec.ContactId;

                        // Commit all Transactions
                        tx.Commit();
                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }

           
            var search = new
            {
                field = "ContactId",
                parameter = new_contact_id,
                display_field = SearchField.StringRemoveColon(Resource.lbl_ContactId),
                display_parameter = new_contact_id.ToString(),
                type = "DoubleOrInt32",
                page_num = 1

            };

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                search = (!isOK) ? null  : search,
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Insert_Contact,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_ContactInsertedSuccess,
                button1 = Resource.btn_OK
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #endregion

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(Scr_Contact rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {

                        db.Entry(rec).State = EntityState.Deleted;
                        db.SaveChanges();

                        // Commit all Transactions
                        tx.Commit();

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();

                    }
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
                    title = Resource.msg_title_Delete_Contact,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "Validation Rule"

        // 2.0.6.0 (2019-4-9)       Validate Email Address
        #region "Validate Email Address"
        public static bool ValidateEmailAddress(string email_addr) 
        {
            string validEmailPattern = @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|"
            + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)"
            + @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";

            var valid_email_regex = new Regex(validEmailPattern, RegexOptions.IgnoreCase);

            return valid_email_regex.IsMatch(email_addr);
        }
        #endregion


        #region "Validate Record"
        private bool ValidateRecord(Scr_Contact rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            // DOB cannot later than today. (1.4.1.346 2018-3-19)
            if (rec.BirthDate.HasValue) {
                if(rec.BirthDate.Value > DateTime.Today) {
                    strErr.AppendLine(Resource.msg_msg_BirthDateNotLaterToday);
                    ret = false;
                }
            }

            // Whole Name
            if (string.IsNullOrEmpty(rec.WholeName)) {
                strErr.AppendLine(Resource.msg_msg_NullWholeName);
                ret = false;
            }


            // 2.0.6.0 (2019-4-9)       Validate Email Address
            if (!string.IsNullOrEmpty(rec.EmailAddress)) {
                if (!ValidateEmailAddress(rec.EmailAddress)) {        // 2.0.6.0 (2019-4-9)
                    strErr.AppendLine(Resource.msg_msg_EMailInvalidFormat);
                    ret = false;
                }
            }

            // Address 1 (if Insert Mode)
            if (operation_mode == CRUD.Create) {
                try {
                    var db_r = new RL2_Entities();
                    string chk = db_r.Scr_SystemSetting.Where(c => c.Argument == "Address1_Validate").FirstOrDefault().ControlValue;
                    if (chk == "1" && string.IsNullOrEmpty(rec.Address1)) {
                        strErr.AppendLine(Resource.msg_msg_NullAddress1);
                        ret = false;
                    }
                }
                catch {
                }
            }

            Customize_ValidateRecord(ref strErr, ref ret, rec, operation_mode);          // 2.0.2.0 (2018-10-10)

            return ret;
        }

        partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret, Scr_Contact rec, CRUD operation_mode);          // 2.0.2.0 (2018-10-10)
        #endregion

        #region "Validate Contact"
        private bool ValidateContact(Scr_Contact rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var sv = new StoredProcedure_SV();
            var result = sv.ContactValidate(rec.ContactId,
                                         rec.WholeName,
                                         rec.IntegrationId,
                                         rec.AlternativeId,
                                         rec.BirthDate,
                                         rec.IntegrationIdType,
                                         rec.AlternativeIdType);

            if (!string.IsNullOrEmpty(result)) {
                strErr.AppendLine(result);
                ret = false;
            }

            return ret;
        }
        #endregion

        #region "Dedup Contact"
        private bool DedupContact(Scr_Contact rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;
            var sv = new StoredProcedure_SV();
            var result = sv.ContactDedup(rec.ContactId, rec.WholeName, rec.IntegrationId, rec.BirthDate);
            if (result.FirstOrDefault().Count > 0) {    
                string msg = string.Format(Resource.msg_msg_ExistingContact, rec.WholeName, rec.IntegrationId, rec.BirthDate.Value.ToString("d"));
                strErr.AppendLine(msg);
                ret = false;
            }
            return ret;
        }
        #endregion


        // 2.0.5.0 (2019-1-30) Fix issue for DOB Change
        #region "DOB Calculate"
        private bool DOB_Calculate(Scr_Contact rec, ref StringBuilder strErr, ref List<treeviewItem> tvi_lst)
        {

            bool ret = true;
            var sv = new StoredProcedure_SV();

            // Trick: field at ContactDOB_Calculate_InputParameters should be same name as Scr_Contact
            var par = new StoredProcedure_SV.ContactDOB_Calculate_InputParameters();
            foreach (PropertyInfo r in par.GetType().GetProperties()) {
                PropertyInfo pi1 = rec.GetType().GetProperty(r.Name);
                PropertyInfo pi2 = par.GetType().GetProperty(r.Name);
                try {
                    if (pi1 != null & pi2 != null) {
                        pi2.SetValue(par, pi1.GetValue(rec, null), null);
                    }
                }
                catch (Exception ex) {
                    Debug.WriteLine("DOB_Calc:" + ParseException(ex, GetMethodName()));
                }
            }


            var result = sv.ContactDOB_Calculate(par);


            var list = new List<r2_ContactDOB_CalculateResult>();
            foreach (r2_ContactDOB_CalculateResult r in result) {
                list.Add(r);
            }
            if (list.Count> 0) {

                //2.0.5.0 (2019-1-30)  Either InsuredGrossPremium_New or ProductRateId_New is error code
                var first = list.FirstOrDefault();
                int err = DOB_Calculate_ErrNum(first);

                //2.0.5.0 (2019-1-30)
                if (err < 0) {
                    // DOB Change Invalid Due to Age Issue
                    ret = false;
                    strErr.AppendLine(DOBChange_InvalidAge_Formation_WarningMsg(first, err));
                }
                else {
                    // DOB Change causing Policy Rerate
                    strErr.AppendLine(string.Format(Resource.msg_msg_DOBChange_PolicyChange, first.InsuredBirthDate_Old.Value, first.InsuredBirthDate_New.Value));
                    
                    foreach (r2_ContactDOB_CalculateResult r in list.Where(c => c.ProductRateId_Old != c.ProductRateId_New)) {  // 2.0.5.0 (2019-1-30)
                        var tvi = new treeviewItem();

                        ret = false;

                        // -------------------------------------------------------
                        // header 
                        // PolicyNumber, Product Code, Status, InsureType
                        tvi.header = string.Format(Resource.tvi_PolicyInfo, r.PolicyNumber, r.ProductCode, r.PolicyStatus, r.InsuredType);
                        // Adjustment Reminder (if exists)
                        if (!string.IsNullOrEmpty(r.AdjReminder) ) {
                            tvi.header = tvi.header + string.Format(Resource.str_AdjReminder, r.AdjReminder);
                        }

                        // ------------------------------------------------------
                        // items
                        var items = new List<treeviewItem>();

                        // Rerate Date
                        var stvi1 = new treeviewItem() { header = string.Format(Resource.tvi_RerateDate, r.RerateDate, r.IndexationYear)};
                        items.Add(stvi1);

                        // Original Premium
                        var stvi2 = new treeviewItem() { header = string.Format(Resource.tvi_OrginalPremium, r.InsuredGrossPremium_Old, r.InsuredNetPremium_Old, r.InsuredTaxAmount_Old, r.InsuredAge_Old)};
                        items.Add(stvi2);

                        // New Premium
                        var stvi3 = new treeviewItem() { header = string.Format(Resource.tvi_NewPremium, r.InsuredGrossPremium_New, r.InsuredNetPremium_New, r.InsuredTaxAmount_New, r.InsuredAge_New)};
                        items.Add(stvi3);

                        // -----------------------------------------------------
                        // Add Items
                        tvi.items = items;
                        tvi_lst.Add(tvi);
                    }
                }
            }


            return ret;
        }

        //2.0.5.0 (2019-1-30)  Either InsuredGrossPremium_New or ProductRateId_New is error code
        static public int DOB_Calculate_ErrNum(r2_ContactDOB_CalculateResult rec)
        {
            int err = 0;
            if (rec.InsuredGrossPremium_New.HasValue) {
                if (rec.InsuredGrossPremium_New.Value < 0) {
                    err = Convert.ToInt32(rec.InsuredGrossPremium_New.Value);     // 1.3.3.247
                }
            }
            if (rec.ProductRateId_New.HasValue) {
                if (rec.ProductRateId_New.Value < 0) {
                    err = Convert.ToInt32(rec.ProductRateId_New.Value);           // 2.0.4.0
                }
            }

            return err;
        }

        static public string DOBChange_Parse_InvalidAge_ErrMsg(int err)
        {
            string strErr = string.Empty;
            switch (err) {
                case -1:
                    strErr = Resource.msg_msg_DOBChange_Err1;
                    break;
                case -2:
                    strErr = Resource.msg_msg_DOBChange_Err2;
                    break;
                case -3:
                    strErr = Resource.msg_msg_DOBChange_Err3;
                    break;
                case -4:
                    strErr = Resource.msg_msg_DOBChange_Err4;
                    break;
                default:
                    strErr = string.Format(Resource.msg_msg_DOBChange_Err_ErrNo, err);
                    break;
            }
            return strErr;
        }


        private string DOBChange_InvalidAge_Formation_WarningMsg(r2_ContactDOB_CalculateResult r, int err)
        {
            return string.Format(Resource.msg_msg_DOBChangeWarning, 
                                   r.InsuredBirthDate_Old, 
                                   r.InsuredBirthDate_New, 
                                   r.InsuredAge_New, 
                                   r.PolicyNumber, 
                                   r.ProductCode, 
                                   DOBChange_Parse_InvalidAge_ErrMsg(err));
        }


        #endregion

        #region "ValidatePostCode"
        private bool ValidatePostCode(Scr_Contact rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {

            bool ret = true;

            var sv = new StoredProcedure_SV();

            ret = sv.ContactAddress_ValidatePostCode(rec.PostCode);
            if (!ret) {
                strErr.AppendLine(Resource.msg_msg_InvalidPostCode);
            }

            return ret;
        }
        #endregion

        // 2.0.11.0 (2020-1-9)
        #region "ValidateAddress"
        private bool ValidateAddress(Scr_Contact rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {

            bool ret = true;

            var sv = new StoredProcedure_SV();
            var par = new StoredProcedure_SV.ContactAddress_Validate_Parameter() {
                addr1 = rec.Address1,
                addr2 = rec.Address2,
                addr3 = rec.Address3,
                addr4 = rec.Address4,
                state = rec.State,
                postcode = rec.PostCode
            };
            Customize_ContactAddressValidateParameter(rec, par);        // 2.0.11.0 (2020-1-9)

            string result = sv.ContactAddress_Validate(par);

            if (!string.IsNullOrWhiteSpace(result)) {
                strErr.AppendLine(result);
                ret = false;
            }

            return ret;
        }

        partial void Customize_ContactAddressValidateParameter(Scr_Contact rec, StoredProcedure_SV.ContactAddress_Validate_Parameter par);

        #endregion

        #endregion

        // 1.9.6.0 (2018-7-12)
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // 2.2.2.0 (2022-6-16)      Add Suffix (if exists)
        #region "FormatWholeName"
        [ValidateFormToken]
        public ActionResult FormatWholeName(Scr_Contact rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                string whole_name = rec.WholeName;
                string last_name = (!string.IsNullOrEmpty(rec.LastName)) ? rec.LastName.Trim() : string.Empty;
                string middle_name = (!string.IsNullOrEmpty(rec.MiddleName)) ? rec.MiddleName.Trim() : string.Empty;
                string first_name = (!string.IsNullOrEmpty(rec.FirstName)) ? rec.FirstName.Trim() : string.Empty;
                string title = (!string.IsNullOrEmpty(rec.Title)) ? rec.Title.Trim() : string.Empty;
                string type = (!string.IsNullOrEmpty(rec.ContactNameTypeIndicator)) ? rec.ContactNameTypeIndicator.Trim() : string.Empty;
                
                // 2.2.2.0 (2022-6-16)
                string suffix = string.Empty;
                PropertyInfo pi = rec.GetType().GetProperty("Suffix");
                if (pi != null) {
                    var value = pi.GetValue(rec, null);
                    if (value is string) {
                        suffix = (!string.IsNullOrEmpty(value.ToString())) ? value.ToString().Trim() : string.Empty;
                    }
                }



                var lv = new LOV_Entities();
                string mode = lv.LOV_SystemConfiguration.Where(c => c.Argument == "Contact_LastNameFirstName").Select(c => c.ControlValue).FirstOrDefault();
                switch (mode) {
                    case "1":
                        if (rec.FirstNameLast.Value) {
                            whole_name = last_name + " " + middle_name + " " + first_name;
                        }
                        else {
                            whole_name = first_name + " " + middle_name + " " + last_name;
                        }
                        break;
                    case "2":
                        //var sv = new StoredProcedure_SV();
                        //whole_name = sv.Contact_FormatWholeName(rec.ContactId, last_name, middle_name, first_name, title, type);
                        var db = new RL2_Entities();
                        string sql = "select [dbo].[r2_Contact_FormatWholeName](@ContactId, @FirstName, @MiddleName, @LastName, @Title, @TypeIndicator, @Suffix)";
                        whole_name = db.Database.SqlQuery<string>(sql,
                                            new SqlParameter("@ContactId", rec.ContactId),
                                            new SqlParameter("@FirstName", first_name),
                                            new SqlParameter("@MiddleName", middle_name),
                                            new SqlParameter("@LastName", last_name),
                                            new SqlParameter("@Title", title),
                                            new SqlParameter("@TypeIndicator", type),
                                            new SqlParameter("@Suffix", suffix)
                                      ).Single();
                        break;
                }

              



                // Output Result 
                dynamic result = new {
                    whole_name = whole_name
                };

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion

        // 2.0.11.0 (2019-12-9)     New Contact Record and LOV for Search Contact
        #region "NewRecordSearch"
        [ValidateFormToken]
        public ActionResult NewRecordSearch()
        {

            try {
                var data = new {
                    data = NewContact()
                };

                dynamic lov = Load_LOV();
                dynamic result = TypeMerger.Merger.Merge(data, lov);

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }


        }
        #endregion

        // 2.0.11.0 (2019-12-10)
        #region "CalculateAge"
        [ValidateFormToken]
        public ActionResult CalculateAge(DateTime? birth_date)
        {

            try {

                if (!birth_date.HasValue) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                int? age = null;

                if (birth_date.HasValue) {
                    var sv = new StoredProcedure_SV();
                    age = sv.CalculateAge(birth_date.Value, DateTime.Today);
                }

                var result = new {
                    age = age
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

          

        }
        #endregion

        // 2.1.5.0 (2021-9-8)
        #region "GetContact"
        static public Scr_Contact GetContact(int contactId, RL2_Entities db)
        {
            var cnt = db.Scr_Contact.Where(c => c.ContactId == contactId).FirstOrDefault();
            var cnvt = new ConvertData();                                                     // 2.0.2.0 (2018-10-10)
            cnvt.Convert_Contact(cnt);
            DoEncryptTextField(cnt);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            return cnt;
        }
        #endregion
    }
}