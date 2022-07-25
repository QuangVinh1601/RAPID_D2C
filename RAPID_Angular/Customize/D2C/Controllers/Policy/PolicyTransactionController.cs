using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyTransactionController
    {
        // 2.2.1 (2022-1-14)   EII
        #region"LoadDgcInfo"
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                // 1.0.4.32 (2014-12-8)
                // TaxablePremiumAmount, TaxAmount
                var billing_amount = dgci.Where(c => c.binding == "BillAmount").FirstOrDefault();


                int pos = (billing_amount != null) ? billing_amount.order.Value - 1 : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_TaxablePremiumAmount, binding = "TaxablePremiumAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_TaxAmount, binding = "TaxAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._OperatingClient.ToLower() == "eii") {

                    //var processing_method = dgci.Where(c => c.binding == "ProcessingMethod").FirstOrDefault();
                    //pos = (processing_method != null) ? processing_method.order.Value + 1 : dgci.Count;

                    pos = dgci.Count;

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentChargeId, binding = "PaymentId", width = "275", readOnly = "true" });


                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentDestination, binding = "PaymentDestination", width = "275", readOnly = "true" });

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentChannel, binding = "PaymentChannel", width = "200", readOnly = "true" });

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentMethod, binding = "PaymentMethod", width = "200", readOnly = "true" });

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ReferenceID, binding = "RapidReferenceId", width = "200", readOnly = "true" });

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_InvoiceId, binding = "PaymentInvoiceId", width = "200", readOnly = "true" });

                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_InvoiceExpiryDate, binding = "PaymentExpiryDate", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });
                }
                else {
                    // 1.3.3.240 (2015-8-19)
                    pos = dgci.Count;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ORNumber, binding = "ORNumber", width = "200", readOnly = "true" });

                    // 1.9.5.0 (2018-6-26)  Payment Express 
                    pos = dgci.Count;
                    dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ApprovalCode, binding = "ApprovalCode", width = "200", readOnly = "true" });

                }



                i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }
        #endregion

        // 2.2.1 (2022-1-14)   EII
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
                        var tp = new PolicyTransaction_EII_Param { 
                            PolicyId = policyId
                        };

                        //var lst = EfSqlQuery<PolicyTransaction_EII_Param, PolicyTransaction_EII_Result>(db, "r2_PolicyTransaction_Query_EII", tp)
                        //             .OrderByDescending(c => c.BillPeriod)
                        //             .ThenByDescending(c => c.TransactionCycle)
                        //             .ThenByDescending(c => c.PremiumDateFrom)
                        //             .ThenBy(c => c.BillingType)
                        //             .ToList();


                        var lst = EfSqlQuery<PolicyTransaction_EII_Param, PolicyTransaction_EII_Result>(db, "r2_PolicyTransaction_Query_EII", tp)
                                .OrderByDescending(c => c.Created)
                                .ToList();

                        // Set default Value = 0.0 if null value
                        List<DefaultValues> d_lst = new List<DefaultValues>();
                        d_lst.Add(new DefaultValues("BillAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C and SLM
                        d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));                      // For D2C and SLM 
                        d_lst.Add(new DefaultValues("BankTransactionAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TransactionFee", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("TransactionRate", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("CommissionAmount", typeof(double), 0.00, true));
                        d_lst.Add(new DefaultValues("CommissionRate", typeof(double), 0.00, true));

                        foreach (var r in lst) {
                            if (d_lst != null)                           // 2.1.5.0 (2021-8-30)
                                DoSetRecordDefaultValue(r, d_lst);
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

        public partial class PolicyTransaction_EII_Param 
        { 
            public int? PolicyId { get; set; }
        }


        public partial class PolicyTransaction_EII_Result
        {
            public int TransactionId { get; set; }
            public Nullable<int> BillingId { get; set; }
            public Nullable<int> PolicyId { get; set; }
            public Nullable<System.DateTime> BillPeriod { get; set; }
            public Nullable<int> TransactionCycle { get; set; }
            public string PaymentFrequency { get; set; }
            public Nullable<System.DateTime> PremiumDateFrom { get; set; }
            public Nullable<System.DateTime> PremiumDateTo { get; set; }
            public string BillingType { get; set; }
            public Nullable<double> BillAmount { get; set; }
            public Nullable<double> TaxAmount { get; set; }
            public Nullable<double> TaxablePremiumAmount { get; set; }
            public string PaymentStatus { get; set; }
            public Nullable<System.DateTime> PremiumDeductedDate { get; set; }
            public Nullable<System.DateTime> ReconciliationDate { get; set; }
            public string BankRejectReason { get; set; }
            public Nullable<double> BankTransactionAmount { get; set; }
            public string BillMethod { get; set; }
            public string ProcessingMethod { get; set; }
            public string AccountNumber { get; set; }
            public string CardExpiryDate { get; set; }
            public string Sponsor { get; set; }
            public Nullable<bool> CommissionRateFixed { get; set; }
            public Nullable<bool> TransactionRateFixed { get; set; }
            public Nullable<double> TransactionRate { get; set; }
            public Nullable<double> TransactionFee { get; set; }
            public Nullable<double> CommissionRate { get; set; }
            public Nullable<double> CommissionAmount { get; set; }
            public Nullable<int> PolicyAge { get; set; }
            public Nullable<System.DateTime> Created { get; set; }
            public string CreatedBy { get; set; }
            public Nullable<System.DateTime> Updated { get; set; }
            public string UpdatedBy { get; set; }

            // XENDIT
            public DateTime? PaymentExpiryDate { get; set; }
            public string PaymentMethod { get; set; }
            public string PaymentChannel { get; set; }
            public string PaymentInvoiceId { get; set; }
            public string PaymentDestination { get; set; }
            public string RapidReferenceId { get; set; }
            public string PaymentId { get; set; }


        }

        #endregion



    }
}