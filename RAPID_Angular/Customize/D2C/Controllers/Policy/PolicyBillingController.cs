using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyBillingController
    {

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
            }
            else {
                rec.PartialPremium = true;
            }

        }
        #endregion

        #region "GetPaidDebitRefund"
        partial void Customize_GetPaidDebitRefund(int policyId, ref object paid_debit)
        {


            var db = new RL2_Entities();

            var data = db.Scr_PolicyBilling_PaidDebit
                        .Where(c => c.PolicyId == policyId && !c.RefundBillingId.HasValue && !c.RefundAmount.HasValue)
                        .OrderByDescending(c => c.PremiumDateFrom)
                        .ToList();
            DoEncryptTextFieldList(data);
            paid_debit = data;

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
    }
}