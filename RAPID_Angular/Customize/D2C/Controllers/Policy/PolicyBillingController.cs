using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyBillingController
    {

        // 2.2.1.0 (2022-2-9)       EII
        // 2.2.3.0 (2022-11-1)      EII Add AccountHolder Name
        #region "NewRecord"
        partial void Customize_NewRecord(int policyId, ref Scr_PolicyBilling rec)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // Other amount
            rec.TaxablePremiumAmount = 0.0;
            rec.TaxAmount = 0.0;


            // Partial Premium
            string billing_type = rec.BillingType;
            if (lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_CREDIT-ADJUSTMENT" && c.BillingType == billing_type)) {
                rec.PartialPremium = false;
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._OperatingClient.ToLower() == "eii") {
                    rec.OriginalAmount = 0.0;
                    rec.EndorsementFee = 15000.0;       // Endorsement Fee

                    // 2.2.3.0 (2022-11-1)
                    var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
                    if (pol != null) {
                        rec.AccountHolder = pol.AccountHolder;
                    }

                }
            }
            else {
                rec.PartialPremium = true;
            }

        }
        #endregion

        // 2.2.1.0 (2022-2-15)  EII
        #region "Customize_LoadDgcInfo_PaidDebitRefund"
        static partial void Customize_LoadDgcInfo_PaidDebitRefund(ref List<dgcInfo> dgci, int? policyId)
        {
            if (dgci != null) {


                var amount = dgci.Where(c => c.binding == "Amount").FirstOrDefault();

                int pos = (amount != null) ? amount.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PolicyCost, binding = "PolicyCost", width = "85", readOnly = "true", datatype = "Number", format = "n2" });

            }
        }
        #endregion

        // 2.2.1.0 (2022-2-15)  EII
        // 2.2.2.0 (2022-8-2)   EII Fix Bug
        #region "GetPaidDebitRefund"
        partial void Customize_GetPaidDebitRefund(int policyId, ref object paid_debit)
        {


            var db = new RL2_Entities();

            // 2.2.2.0 (2022-8-2)
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._OperatingClient.ToLower() == "eii") {
                var tp = new PolicyBillingPaidDebit_Param {
                    PolicyId = policyId
                };

                var data1 = EfSqlQuery<PolicyBillingPaidDebit_Param, PolicyBillingPaidDebit_Result>(db, "r2_PolicyBilling_PaidDebit_EII_Query", tp)
                            .OrderByDescending(c => c.PremiumDateFrom)
                            .ToList();
                DoEncryptTextFieldList(data1);
                paid_debit = data1;
            }
            else {
                var data2 = db.Scr_PolicyBilling_PaidDebit
                            .Where(c => c.PolicyId == policyId && !c.RefundBillingId.HasValue && !c.RefundAmount.HasValue)
                            .OrderByDescending(c => c.PremiumDateFrom)
                            .ToList();
                DoEncryptTextFieldList(data2);
                paid_debit = data2;
            }


        }

        public class PolicyBillingPaidDebit_Param 
        { 
            public int? PolicyId { get; set; }
        }

        public class PolicyBillingPaidDebit_Result 
        {
            public string AdjustmentReason { get; set; }
            public Nullable<double> Amount { get; set; }
            public int BillingId { get; set; }
            public string BillingType { get; set; }
            public string BillMethod { get; set; }
            public Nullable<System.DateTime> Created { get; set; }
            public string CreatedBy { get; set; }
            public string Notes { get; set; }
            public string PaymentFrequency { get; set; }
            public Nullable<int> PolicyId { get; set; }
            public Nullable<System.DateTime> PremiumDateFrom { get; set; }
            public Nullable<System.DateTime> PremiumDateTo { get; set; }
            public Nullable<bool> RebillFlag { get; set; }
            public Nullable<double> RefundAmount { get; set; }
            public Nullable<int> RefundBillingId { get; set; }
            public Nullable<System.DateTime> Updated { get; set; }
            public Nullable<double> TaxAmount { get; set; }
            public Nullable<double> TaxablePremiumAmount { get; set; }


            public bool? IsRefunded { get; set; } = false;
            public double? ActualAmount { get; set; } = 0.0;


            public double? OriginalAmount { get; set; }
            public double? EndorsementFee { get; set; }
            public double? PolicyCost { get; set; }
            public bool? InitialBillFlag { get; set; }
        }
        #endregion

        #region "PrepareData"
        partial void Customize_PrepareData(ref StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par, PrepareDataModel data)
        {
            
            par.PartialPremium = data.cr.PartialPremium.Value;

            par.TaxAmount = (data.dr == null) ? data.cr.TaxAmount.Value : (data.dr.TaxAmount.HasValue ? data.dr.TaxAmount.Value : 0.0);
            par.TaxablePremiumAmount = (data.dr == null) ? data.cr.TaxablePremiumAmount.Value : (data.dr.TaxablePremiumAmount.HasValue ? data.dr.TaxablePremiumAmount.Value : 0.0);

            if (data.pd != null) {
                par.Amount = (data.pd.Amount.HasValue) ? data.pd.Amount.Value : 0.0;
                par.TaxAmount = (data.pd.TaxAmount.HasValue) ? data.pd.TaxAmount.Value : 0.0;
                par.TaxablePremiumAmount = (data.pd.TaxablePremiumAmount.HasValue) ? data.pd.TaxablePremiumAmount.Value : 0.0;
            }


        }


        #endregion

        #region "PolicyBillingOptions"
        public partial class PolicyBillingOptions
        {
            public IEnumerable<Scr_PolicyBilling_PaidDebit> items { get; set; }
        }
        #endregion

        // MultiAddNewModel must be partial declared per project
        #region "MultiAddNewModel"
        public partial class MultiAddNewModel
        {
            public IEnumerable<Scr_PolicyBilling_PaidDebit> items { get; set; }
        }
        #endregion

        // PrepareDataModel must be partial declared per project
        #region "PrepareDataModel"
        public partial class PrepareDataModel
        {
            public Scr_PolicyBilling_PaidDebit pd { get; set; } = null;
        }
        #endregion

        // 2.2.1.0 (2022-2-11)  EII
        #region "Customize_MultiAddNew"
        partial void Customize_MultiAddNew(MultiAddNewModel data, ref Guid? guid)
        {
            if(data != null) {
                int count = data.items.Count();
                if (count > 0) {
                    double prem = data.items.FirstOrDefault().Amount.Value;     //   Assuming Premium NO Change.
                    string pay_freq = data.items.FirstOrDefault().PaymentFrequency == "Monthly" ? "month" : "year";
                    if(count > 1) {
                        pay_freq = pay_freq + "s";
                    }

                    data.cr.BankAddress = string.Format("IDR {0:n0} x {1} {2}", prem, count, pay_freq);   // 2.2.1.0 (2022-2-28)  Change to use BankAddress

                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    var sv = new StoredProcedure_SV();
                    guid = sv.PolicyBilling_Insert_EII_Execute(data, rs._UserId);

                }
            }

        }
        #endregion

        // 2.2.1.0 (2022-2-16)  EII
        #region "Customize_ValidateRecord"
        partial void Customize_ValidateRecord(Scr_PolicyBilling rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._OperatingClient.ToLower() == "eii") {
                var lv = new LOV_Entities();
                if (lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_CREDIT-ADJUSTMENT" && c.BillingType == rec.BillingType)) {

                    // Bank Code
                    if (string.IsNullOrEmpty(rec.BankCode)) {
                        strErr.AppendLine(Resource.msg_msg_NullBankCode);
                        ret = false;
                    }

                    // Account Name
                    if (string.IsNullOrEmpty(rec.AccountHolder)) {
                        strErr.AppendLine(Resource.msg_msg_NullUserName);
                        ret = false;
                    }

                    // Account Number
                    if (string.IsNullOrEmpty(rec.AccountNumber)) {
                        strErr.AppendLine(Resource.msg_msg_NullAccountNum);
                        ret = false;
                    } else {
                        // TBD
                    }

                }
            }
        }
        #endregion

        // 2.2.1.0 (2022-3-21)   EII
        #region "GetData_EII"
        [ValidateFormToken]
        public ActionResult GetData_EII(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                ContentResult result = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var tp = new PolicyBilling_EII_Param {
                            PolicyId = policyId
                        };

                        var lst = EfSqlQuery<PolicyBilling_EII_Param, PolicyBilling_EII_Result>(db, "r2_PolicyBilling_EII_Query", tp)
                                     .OrderByDescending(c => c.Created)
                                     .ToList();


                        // Set default Value = 0.0 if null value
                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BillAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C and SLM
                        d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));                      // For D2C and SLM 

                        foreach (var r in lst) {
                            
                            if (d_lst != null)                           // 2.1.5.0 (2021-8-30)
                                DoSetRecordDefaultValue(r, d_lst);

                            if (!string.IsNullOrEmpty(r.BankCode) && !string.IsNullOrEmpty(r.BranchCode)) {
                                r.BankCodeValue = string.Format("{0} ({1})", r.BankCode, r.BranchCode);
                            }

                                DoEncryptTextField(r);                      // 2.1.5.0 (2021-8-30)
                        }

                        result = new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };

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

        public partial class PolicyBilling_EII_Param
        {
            public int? PolicyId { get; set; }
        }

        public partial class PolicyBilling_EII_Result
        {
            public int BillingId { get; set; }
            public Nullable<System.DateTime> PremiumDateFrom { get; set; }
            public Nullable<System.DateTime> PremiumDateTo { get; set; }
            public Nullable<bool> RebillFlag { get; set; }
            public string Notes { get; set; }
            public string PaymentFrequency { get; set; }
            public Nullable<double> Amount { get; set; }
            public string BillMethod { get; set; }
            public string AdjustmentReason { get; set; }
            public Nullable<System.DateTime> Created { get; set; }
            public string CreatedBy { get; set; }
            public Nullable<System.DateTime> Updated { get; set; }
            public string UpdatedBy { get; set; }
            public string BillingType { get; set; }
            public Nullable<int> PolicyId { get; set; }
            public int C_AddLog { get; set; }
            public Nullable<double> TaxAmount { get; set; }
            public string AccountNumber { get; set; }
            public string BankCode { get; set; }
            public string BranchCode { get; set; }
            public string AccountHolder { get; set; }
            public string BankAddress { get; set; }
            public string PaymentMedia { get; set; }
            public Nullable<double> TaxablePremiumAmount { get; set; }
            public Nullable<bool> PartialPremium { get; set; }

            public double? OriginalAmount { get; set; }
            public double? EndorsementFee { get; set; }
            public string BankCodeValue { get; set; }

            // 2.2.2.0 (2022-7-13)
            public DateTime? SentDate { get; set; }

            // 2.2.2.0 (2022-6-22)
            public DateTime? PaymentExpiryDate { get; set; }
            public string PaymentInvoiceId { get; set; }
            public string RapidReferenceId { get; set; }
            public string RecurringPlanId { get; set; }
            public string ScheduleId { get; set; }
            public string CycleId { get; set; }
            public int? CycleNumber { get; set; }

        }

        #endregion

        // 2.2.2.0 (2022-7-5)    EII
        // 2.3.2.0 (2025-6-6)    BSOMPO
        #region"LoadDgcInfo"
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._OperatingClient.ToLower() == "eii") {
                if (dgci != null) {

                    var col = dgci.Where(c => c.binding == "AdjustmentReason").FirstOrDefault();
                    int pos = (col != null) ? col.order.Value : dgci.Count;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_InvoiceSubmitDate, binding = "SentDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_InvoiceExpiryDate, binding = "PaymentExpiryDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });


                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_RecurringInvoiceId, binding = "PaymentInvoiceId", width = "200", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ReferenceID, binding = "RapidReferenceId", width = "200", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_RecurringPlanId, binding = "RecurringPlanId", width = "300", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_CycleId, binding = "CycleId", width = "300", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_CycleNumber, binding = "CycleNumber", width = "100", readOnly = "true" });

                    int i = 0;
                    foreach (dgcInfo r in dgci) {
                        r.order = i;
                        i++;
                    }
                }
            }
            else if (rs._OperatingClient.ToLower() == "bsompo")
            {
                if (dgci != null)
                {

                    var col = dgci.Where(c => c.binding == "AdjustmentReason").FirstOrDefault();
                    int pos = (col != null) ? col.order.Value : dgci.Count;

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_BillReferenceNumber, binding = "BillReferenceNumber", width = "175", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_TransactionDate, binding = "TransactionDate", width = "150", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_eInvoiceNumber, binding = "eInvoiceNumber", width = "150", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_eInvoiceStatus, binding = "eInvoiceStatus", width = "100", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_eInvoiceStatusDate, binding = "eInvoiceStatusDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_InvalidMessage, binding = "InvalidMessage", width = "200", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_DocumentUUID, binding = "DocumentUUID", width = "250", readOnly = "true" });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ValidatedDate, binding = "ValdatedDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_CancelDate, binding = "CancelDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                    pos++;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_CancelReason, binding = "CancelReason", width = "200", readOnly = "true" });

                    int i = 0;
                    foreach (dgcInfo r in dgci)
                    {
                        r.order = i;
                        i++;
                    }
                }
            }
        }
        #endregion


        // --------------------------------------------------------------------------------------
        // 2.3.2.0 (2025-6-6)  BSOMPO
        #region "GetData_BSOMPO"
        [ValidateFormToken]
        public ActionResult GetData_BSOMPO(int? policyId)
        {
            try
            {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                ContentResult result = null;

                using (var db = new RL2_Entities())
                {
                    using (var tx = db.Database.BeginTransaction())
                    {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        var tp = new PolicyBilling_BSOMPO_Param
                        {
                            PolicyId = policyId
                        };

                        var lst = EfSqlQuery<PolicyBilling_BSOMPO_Param, PolicyBilling_BSOMPO_Result>(db, "r2_PolicyBilling_BSOMPO_Query", tp)
                                     .OrderByDescending(c => c.Created)
                                     .ToList();


                        // Set default Value = 0.0 if null value
                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BillAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C and SLM
                        d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));                      // For D2C and SLM 

                        foreach (var r in lst)
                        {

                            if (d_lst != null)                           // 2.1.5.0 (2021-8-30)
                                DoSetRecordDefaultValue(r, d_lst);

                            //if (!string.IsNullOrEmpty(r.BankCode) && !string.IsNullOrEmpty(r.BranchCode))
                            //{
                            //    r.BankCodeValue = string.Format("{0} ({1})", r.BankCode, r.BranchCode);
                            //}

                            DoEncryptTextField(r);                      // 2.1.5.0 (2021-8-30)
                        }

                        result = new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        public partial class PolicyBilling_BSOMPO_Param
        {
            public int? PolicyId { get; set; }
        }

        public partial class PolicyBilling_BSOMPO_Result
        {
            public int BillingId { get; set; }
            public Nullable<System.DateTime> PremiumDateFrom { get; set; }
            public Nullable<System.DateTime> PremiumDateTo { get; set; }
            public Nullable<bool> RebillFlag { get; set; }
            [StringLength(2500)]
            public string Notes { get; set; }
            [StringLength(3000)]
            public string PaymentFrequency { get; set; }
            public Nullable<double> Amount { get; set; }
            [StringLength(3000)]
            public string BillMethod { get; set; }
            [StringLength(3000)]
            public string AdjustmentReason { get; set; }
            public Nullable<System.DateTime> Created { get; set; }
            [StringLength(500)]
            public string CreatedBy { get; set; }
            public Nullable<System.DateTime> Updated { get; set; }
            [StringLength(500)]
            public string UpdatedBy { get; set; }
            [StringLength(3000)]
            public string BillingType { get; set; }
            public Nullable<int> PolicyId { get; set; }
            public int C_AddLog { get; set; }
            public Nullable<double> TaxAmount { get; set; }
            [StringLength(300)]
            public string AccountNumber { get; set; }
            [StringLength(500)]
            public string BankCode { get; set; }
            [StringLength(500)]
            public string BranchCode { get; set; }
            [StringLength(2550)]
            public string AccountHolder { get; set; }
            [StringLength(5000)]
            public string BankAddress { get; set; }
            [StringLength(3000)]
            public string PaymentMedia { get; set; }
            public Nullable<double> TaxablePremiumAmount { get; set; }
            public Nullable<bool> PartialPremium { get; set; }

            // -------------------------------------------------------------------
            // 2025-6-6  EINVOICE
            [StringLength(1500)]
            public string BillReferenceNumber { get; set; }
            [StringLength(200)]
            public string TransactionDate { get; set; }
            [StringLength(500)]
            public string eInvoiceNumber { get; set; }
            [StringLength(1000)]
            public string eInvoiceStatus { get; set; }
            public DateTime? eInvoiceStatusDate { get; set; }
            [StringLength(40000)]
            public string InvalidMessage { get; set; }
            [StringLength(500)]
            public string DocumentUUID { get; set; }
            public DateTime? ValdatedDate { get; set; }
            public DateTime? CancelDate { get; set; }
            [StringLength(40000)]
            public string CancelReason { get; set; }


        }

        #endregion

    }
}