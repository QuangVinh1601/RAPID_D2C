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
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Billing)]
    public partial class PolicyBillingController : RapidBaseController
    {
        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.0.8.0 (2019-8-16)  Set default Value = 0.0 if null value
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                ContentResult result = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_PolicyBilling> query = new ObjectQuery<Scr_PolicyBilling>("RL2_Entities.Scr_PolicyBilling", objContext);
                        IOrderedQueryable<Scr_PolicyBilling> ioq = query.Where(c => c.PolicyId == policyId).OrderByDescending(c => c.Created);

                        // 2.0.8.0 (2019-8-16)
                        // Set default Value = 0.0 if null value
                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BillAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C and SLM
                        d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));                      // For D2C and SLM 
                        result = GetQuerySubData(ioq, d_lst);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return result;
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=4, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=5, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_RebillFlag, binding="RebillFlag", width="150", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_Notes, binding="Notes", width="150", readOnly="true" },
              new dgcInfo { order=8, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true" },
              new dgcInfo { order=9, header=Resource.dgc_Amount, binding="Amount", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=10, header=Resource.dgc_TaxablePremiumAmount, binding="TaxablePremiumAmount", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=11, header=Resource.dgc_TaxAmount, binding="TaxAmount", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=12, header=Resource.dgc_BillMethod, binding="BillMethod", width="150", readOnly="true" },
              new dgcInfo { order=13, header=Resource.dgc_AdjustmentReason, binding="AdjustmentReason", width="250", readOnly="true" },
              new dgcInfo { order=14, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=15, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);
           

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Billing;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);

        #endregion

        // 2.1.2.0 (2021-3-23)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

                // error if pol not exists ???

                // New Record
                var rec = new Scr_PolicyBilling();

                SetRecordDefaultValue(ref rec);

                rec.PolicyId = policyId;

                rec.PaymentFrequency = pol.PaymentFrequency;
                rec.Amount = 0.0;
                rec.RebillFlag = true;
                rec.PremiumDateFrom = DateTime.Today;
                rec.PremiumDateTo = DateTime.Today;


                // Bill Method
                string billmethod_lk = lv.LOV_SystemConfiguration.Where(c => c.Argument == "OperatingBillMethod").Select(c => c.ControlValue).FirstOrDefault();
                if (billmethod_lk != null) {
                    string bill_method = lv.LOV_BillMethod.Where(c => c.LookupKey == billmethod_lk).Select(c => c.BillMethod).FirstOrDefault();
                    if (bill_method != null) {
                        rec.BillMethod = bill_method;
                    }
                }

                // Bill Adjustment Reason
                string billadjreason_lk = lv.LOV_SystemConfiguration.Where(c => c.Argument == "OperatingBillAdjReason").Select(c => c.ControlValue).FirstOrDefault();
                if (billadjreason_lk != null) {
                    string bill_adj_reason = lv.LOV_BillAdjustmentReason.Where(c => c.LookupKey == billadjreason_lk).Select(c => c.BillAdjustmentReason).FirstOrDefault();
                    if (bill_adj_reason != null) {
                        rec.AdjustmentReason = bill_adj_reason;
                    }
                }


                // Billing Type
                string billingtype_lk = lv.LOV_SystemConfiguration.Where(c => c.Argument == "OperatingBillingType").Select(c => c.ControlValue).FirstOrDefault();
                if (billingtype_lk != null) {
                    string billing_type = lv.LOV_BillingType.Where(c => c.LookupKey == billingtype_lk).Select(c => c.BillingType).FirstOrDefault();
                    if (billing_type != null) {
                        rec.BillingType = billing_type;
                    }
                }

                // ---------------------------------------------------------------------------------------------------
                // Extra Default value at Customization Part
                Customize_NewRecord(policyId.Value, ref rec);

                // Output Result
                dynamic result = new {
                    data = rec,
                    paid_debit = GetPaidDebitRefund(policyId.Value),
                    dgc = LoadDgcInfo_PaidDebitRefund(policyId)     // 2.1.2.0 (2021-3-23)
                };
                Customize_NewRecord_Result(policyId.Value, ref result);   // 2.0.8.0 (2019-8-30)

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }


        partial void Customize_NewRecord(int policyId, ref Scr_PolicyBilling rec);

        // 2.0.8.0 (2019-8-30)
        partial void Customize_NewRecord_Result(int policyId, ref object result);


        // Please note GetPaidDebitRefund must be customized per project
        public dynamic GetPaidDebitRefund(int policyId)
        {
            //var sv = new StoredProcedure_SV();
            //dynamic paid_debit = sv.PolicyBilling_PaidDebit_Query_SLM(policyId).OrderByDescending(c => c.PremiumDateFrom).ToList();

            dynamic paid_debit = null;
            Customize_GetPaidDebitRefund(policyId, ref paid_debit);

            return paid_debit;
        }

        partial void Customize_GetPaidDebitRefund(int policyId, ref object paid_debit);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_Billing);
            if (perm != null) {
                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Edit
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuEdit,
                    action = "edit",
                    isAllow = perm.Edit.Value
                });
                //// Seperator
                //cxtMenus.Add(new cxtMenu() { isSeperator = true });
                //// Delete
                //cxtMenus.Add(new cxtMenu()
                //{
                //    header = Resource.popup_menuDelete,
                //    action = "delete",
                //    isAllow = perm.Delete.Value
                //});
            }
            return cxtMenus;
        }
        #endregion

        // 2.1.2.0 (2021-3-23)      Add PolicyId
        #region"LoadDgcInfo_PaidDebitRefund"
        static public List<dgcInfo> LoadDgcInfo_PaidDebitRefund(int? policyId = null)
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="90", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=3, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="90", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=4, header=Resource.dgc_BillingType, binding="BillingType", width="100", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="125", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_Amount, binding="Amount", width="75", readOnly="true", datatype="Number", format="n2"},        
              new dgcInfo { order=7, header=Resource.dgc_PaidDebitRefund, binding="IsRefunded", width="100", readOnly="false" },                             // Editable
              //new dgcInfo { order=8, header=Resource.dgc_RoP_Pct, binding="RoP_Pct", width="75", readOnly="false", datatype="Number", format="n2"},         // Editable       // SLM CUSTOMIZATION
              new dgcInfo { order=8, header=Resource.dgc_RefundAmount, binding="ActualAmount", width="110", readOnly="true", datatype="Number", format="n2"},

            };

            // 2.1.2.0 (2021-3-23)
            Customize_LoadDgcInfo_PaidDebitRefund(ref dgci, policyId);

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 2.1.2.0 (2021-3-23)      Add PolicyId
        static partial void Customize_LoadDgcInfo_PaidDebitRefund(ref List<dgcInfo> dgci, int? policyId);
        #endregion

        // 1.9.2.0 (2018-5-10)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        // Void Billing Record
        #region "Void"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Void(SaveModel<Scr_PolicyBilling, PolicyBillingOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            Scr_Policy selected = null;

            try {
                var db = new RL2_Entities();
                var lv = new LOV_Entities();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                int? policy_id = data.rec1.PolicyId;

                data.rec1.RebillFlag = false;
                data.rec1.BillingType = lv.LOV_BillingType.Where(c => c.LookupKey == "IDX_INVOICETYPE_VOID").Select(c => c.BillingType).FirstOrDefault();
                data.rec1.UpdatedBy = rs._UserName;

                db.Entry(data.rec1).State = EntityState.Modified;
                db.SaveChanges();

                selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());       // 2.1.4.0 (2021-8-4)
            }

            // ---------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Contact
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Void_Billing,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ValidateAddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_PolicyBilling, PolicyBillingOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // Validate
            var strErr = new StringBuilder();

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, data.rec2.options, ref strErr);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Billing,
                    icon =  "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"

        // Return Guid 
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_PolicyBilling, PolicyBillingOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            Guid? guid = null;

            try {

                if (data.rec2.items.Count() == 0) {
                    guid = SingleAddNew(new SingleAddNewModel { cr = data.rec1, options= data.rec2.options });
                }
                else {
                    guid = MultiAddNew( new MultiAddNewModel { cr = data.rec1, options = data.rec2.options, items= data.rec2.items });
                }

            }
            catch {
                isOK = false;
                guid = null;
            }
     

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                guid = guid.ToString(),        // only here to keep guid
                jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13)

            };

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private Guid? SingleAddNew(SingleAddNewModel data)
        {
            var sv = new StoredProcedure_SV();

            // Prepare Data
            var par = PrepareData(new PrepareDataModel { cr= data.cr, options= data.options });

            // Return Guid
            return sv.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute(par);
        }

       
        // 2.2.1.0 (2022-2-11)      
        private Guid? MultiAddNew(MultiAddNewModel data)
        {
            Guid? guid = null;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._OperatingClient.ToLower() != "eii") {
                var db = new RL2_Entities();
                var sv = new StoredProcedure_SV();
                var pars = new List<StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters>();
                foreach (var r in data.items.OrderBy(x => x.PremiumDateFrom)) {
                    var dr = db.Scr_PolicyBilling.Where(c => c.BillingId == r.BillingId).FirstOrDefault();
                    pars.Add(PrepareData(new PrepareDataModel { cr = data.cr, options = data.options, dr = dr, pd = r }));
                }
                guid = sv.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi(pars, rs._UserId);
            }
            else {
                Customize_MultiAddNew(data, ref guid);
            }
            return guid;
        }

        partial void Customize_MultiAddNew(MultiAddNewModel data, ref Guid? guid);
        #endregion

        #endregion

        #region "PrepareData"

        private StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters PrepareData(PrepareDataModel data)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // Preparing parameters
            var par = new StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters();

            par.PolicyId = data.cr.PolicyId.Value;

            par.DR_BillingId = (data.dr == null) ? -1 : data.dr.BillingId;
            par.PremiumDateFrom = (data.dr == null) ? data.cr.PremiumDateFrom.Value : data.dr.PremiumDateFrom.Value;
            par.PremiumDateTo = (data.dr == null) ? data.cr.PremiumDateTo.Value : data.dr.PremiumDateTo.Value;
            par.Amount = (data.dr == null) ? data.cr.Amount.Value : data.dr.Amount.Value;
            par.PaymentFreq = (data.dr == null) ? data.cr.PaymentFrequency : data.dr.PaymentFrequency;

            par.RebillFlag = data.cr.RebillFlag.Value;
            par.BillMethod = data.cr.BillMethod;
            par.BillingType = data.cr.BillingType;
            par.AdjReason = data.cr.AdjustmentReason;
            par.Notes = data.cr.Notes;
            par.CreatedBy = data.cr.CreatedBy;
            par.UpdatedBy = data.cr.UpdatedBy;
            par.BranchCode = data.cr.BranchCode;
            par.BankCode = data.cr.BankCode;
            par.AccountNumber = data.cr.AccountNumber;
            par.AccountHolder = data.cr.AccountHolder;
            par.BankAddress = data.cr.BankAddress;
            par.PaymentMedia = data.cr.PaymentMedia;
            //par.AccountHolderId = data.cr.AccountHolderId;               // 1.3.3.247 (2016-2-15)  SLM only ??


            // Customization
            Customize_PrepareData(ref par, data);


            return par;

        }

        partial void Customize_PrepareData(ref StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par, PrepareDataModel data);

        #endregion

        #region "Validation Rule"

        #region "Validate Record"
        private bool ValidateRecord(Scr_PolicyBilling rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            if (string.IsNullOrEmpty(rec.BillingType)) {
                strErr.AppendLine(Resource.msg_msg_NullBillingType);
                ret = false;
            }

            if (rec.Amount <= 0.0) {
                strErr.AppendLine(Resource.msg_msg_BillAmountGreaterThanZero);
                ret = false;
            }

            // 1.0.4.33 (2015-2-10)
            if (string.IsNullOrEmpty(rec.BillMethod) == true) {
                strErr.AppendLine(Resource.msg_msg_NullBillMethod);
                ret = false;
            }

            // 1.0.4.23
            // Bill Date To > Bill Date From
            var chk0 = lv.LOV_SystemConfiguration.Where(c => c.Argument == "OperatingBillDateValidate").Select(c => c.ControlValue).FirstOrDefault();
            if (chk0 == "1") {
                if (rec.PremiumDateTo <= rec.PremiumDateFrom) {
                    strErr.AppendLine(Resource.msg_msg_BillDateTo_GreaterThen_BillDateFrom);
                    ret = false;
                }
            }


            // ----------------------------------------------------------------------------------------------------
            // Customization
            Customize_ValidateRecord(rec, options, ref strErr, ref ret, operation_mode);          

            return ret;
        }

        partial void Customize_ValidateRecord(Scr_PolicyBilling rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode = CRUD.Update);          // 1.4.1.311 (2016-8-19)
        #endregion

        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetPolicy"
        [ValidateFormToken]
        public ActionResult GetPolicy(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)
                return new ContentResult { Content = JsonSerialization(pol), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }
        #endregion

        // PolicyBillingOptions must be partial declared per project
        #region  "PolicyBillingOptions"
        public partial class PolicyBillingOptions
        {
            //public IEnumerable<r2_PolicyBilling_PaidDebit_SLM_QueryResult> items { get; set; }        // Paid Debit Refund
            public IEnumerable<Options> options { get; set; }                                        // Save/Validate Options
        }
        #endregion

        // PrepareDataModel must be partial declared per project
        #region "PrepareDataModel"
        public partial class PrepareDataModel
        {
            public Scr_PolicyBilling cr { get; set; }
            public IEnumerable<Options> options { get; set; }
            public Scr_PolicyBilling dr { get; set; } = null;
            //public r2_PolicyBilling_PaidDebit_SLM_QueryResult pd { get; set; } = null;
        }
        #endregion

        #region "SingleAddNewModel"
        public partial class SingleAddNewModel
        {
            public Scr_PolicyBilling cr { get; set; }
            public IEnumerable<Options> options { get; set; }
        }
        #endregion

        // MultiAddNewModel must be partial declared per project
        #region "MultiAddNewModel"
        public partial class MultiAddNewModel
        {
            public Scr_PolicyBilling cr { get; set; }
            public IEnumerable<Options> options { get; set; }
            //public IEnumerable<r2_PolicyBilling_PaidDebit_SLM_QueryResult> items { get; set; }

        }
        #endregion
    }
}