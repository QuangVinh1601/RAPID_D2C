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
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Transaction)]
    public partial class PolicyTransactionController : RapidBaseController
    {
        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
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
                        ObjectQuery<Scr_PolicyTransaction> query = new ObjectQuery<Scr_PolicyTransaction>("RL2_Entities.Scr_PolicyTransaction", objContext);
                        IOrderedQueryable<Scr_PolicyTransaction> ioq = query.Where(c => c.PolicyId == policyId)
                                                                            .OrderByDescending(c => c.BillPeriod)
                                                                            .ThenByDescending(c => c.TransactionCycle)
                                                                            .ThenByDescending(c => c.PremiumDateFrom)
                                                                            .ThenBy(c => c.BillingType);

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
                new dgcInfo { order=3, header=Resource.dgc_BillPeriod, binding="BillPeriod", width="150", readOnly="true", datatype="Date", format="MM/yyyy"},
                new dgcInfo { order=4, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true"},
             

                new dgcInfo { order=6, header=Resource.dgc_TransactionCycle, binding="TransactionCycle", width=null, readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=9, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Amount, binding="BillAmount", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?

                new dgcInfo { order=11, header=Resource.dgc_PaymentStatus, binding="PaymentStatus", width="150", readOnly="true"},
                new dgcInfo { order=12, header=Resource.dgc_PremiumDeductedDate, binding="PremiumDeductedDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=13, header=Resource.dgc_ReconciliationDate, binding="ReconciliationDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=14, header=Resource.dgc_BankRejectReason, binding="BankRejectReason", width="200", readOnly="true"},
                new dgcInfo { order=15, header=Resource.dgc_BankTransactionAmount, binding="BankTransactionAmount", width="175", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?

                new dgcInfo { order=16, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true"},
                new dgcInfo { order=17, header=Resource.dgc_AccountNumber, binding="AccountNumber", width="150", readOnly="true"},
                new dgcInfo { order=18, header=Resource.dgc_CardExpiryDate, binding="CardExpiryDate", width="150", readOnly="true"},
                new dgcInfo { order=19, header=Resource.dgc_Sponsor, binding="Sponsor", width="150", readOnly="true"},
                new dgcInfo { order=20, header=Resource.dgc_BillMethod, binding="BillMethod", width="150", readOnly="true"},

                new dgcInfo { order=21, header=Resource.dgc_TransactionFee, binding="TransactionFee", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=22, header=Resource.dgc_TransactionRate, binding="TransactionRate", width="150", readOnly="true",  datatype="Number", format="n2"},
                new dgcInfo { order=23, header=Resource.dgc_CommissionFee, binding="CommissionAmount", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=24, header=Resource.dgc_CommissionRate, binding="CommissionRate", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=25, header=Resource.dgc_PolicyAge, binding="PolicyAge", width="150", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            //// Default Order
            //List<dgcInfo> dgci = new List<dgcInfo> {
            //  new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
            //    new dgcInfo { order=2, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
            //    new dgcInfo { order=3, header=Resource.dgc_BillPeriod, binding="BillPeriod", width="150", readOnly="true" },
            //    new dgcInfo { order=4, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true" },
            //    new dgcInfo { order=5, header=Resource.dgc_TransactionCycle, binding="TransactionCycle", width="150", readOnly="true" },
            //    new dgcInfo { order=6, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="150", readOnly="true" , datatype="Date",format=ValueFormat.ShortDate},
            //    new dgcInfo { order=7, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="150", readOnly="true" , datatype="Date",format=ValueFormat.ShortDate},
            //    new dgcInfo { order=8, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
            //    new dgcInfo { order=9, header=Resource.dgc_Amount, binding="Amount", width="150", readOnly="true" },
            //    new dgcInfo { order=10, header=Resource.dgc_TaxablePremiumAmount, binding="TaxablePremiumAmount", width="150", readOnly="true" },
            //    new dgcInfo { order=11, header=Resource.dgc_TaxAmount, binding="TaxAmount", width="150", readOnly="true" },
            //    new dgcInfo { order=12, header=Resource.dgc_PaymentStatus, binding="PaymentStatus", width="150", readOnly="true" },
            //    new dgcInfo { order=13, header=Resource.dgc_PremiumDeductedDate, binding="PremiumDeductedDate", width="150", readOnly="true" , datatype="Date",format=ValueFormat.ShortDate },
            //    new dgcInfo { order=14, header=Resource.dgc_ReconciliationDate, binding="ReconciliationDate", width="150", readOnly="true" , datatype="Date",format=ValueFormat.ShortDate},
            //    new dgcInfo { order=15, header=Resource.dgc_BankRejectReason, binding="BankRejectReason", width="200", readOnly="true" },
            //    new dgcInfo { order=16, header=Resource.dgc_BankTransactionAmount, binding="BankTransactionAmount", width="150", readOnly="true" },
            //    new dgcInfo { order=17, header=Resource.dgc_ProcessingMethod, binding="ProcessingMethod", width="150", readOnly="true" },
            //    new dgcInfo { order=18, header=Resource.dgc_AccountNumber, binding="AccountNumber", width="150", readOnly="true" },
            //    new dgcInfo { order=19, header=Resource.dgc_CardExpiryDate, binding="CardExpiryDate", width="150", readOnly="true", datatype="Date",format=ValueFormat.ShortDate },
            //    new dgcInfo { order=20, header=Resource.dgc_Sponsor, binding="Sponsor", width="150", readOnly="true" },
            //    new dgcInfo { order=21, header=Resource.dgc_BillMethod, binding="BillMethod", width="150", readOnly="true" },
            //    new dgcInfo { order=22, header=Resource.dgc_TransactionFee, binding="TransactionFee", width="150", readOnly="true" },
            //    new dgcInfo { order=23, header=Resource.dgc_TransactionRate, binding="TransactionRate", width="150", readOnly="true" },
            //    new dgcInfo { order=24, header=Resource.dgc_CommissionFee, binding="CommissionFee", width="150", readOnly="true" },
            //    new dgcInfo { order=25, header=Resource.dgc_CommissionRate, binding="CommissionRate", width="150", readOnly="true" },
            //    new dgcInfo { order=26, header=Resource.dgc_PolicyAge, binding="PolicyAge", width="150", readOnly="true" }
            //};


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Transaction;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }


        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

    }
}