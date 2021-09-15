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
    public partial class PolicyController
    {
        partial void Customize_LoadConfig_Children(ref object children)
        {

            var lv = new LOV_Entities();
            var type = lv.LOV_ServiceType.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICETYPE_POLICYENQUIRY").Select(c => c.ServiceType).FirstOrDefault();
            var subtype_acct_update = lv.LOV_ServiceSubType
                                   .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_ACCOUNTUPDATE")
                                   .Select(c => c.ServiceSubType)
                                   .FirstOrDefault();

            // SLM Customize
            var pol_tax = new
            {
                dgc = PolicyPrintInvoiceTaxInvoiceController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_PrintInvoice)

            };

            var pol_creditnote = new
            {
                dgc = PolicyPrintInvoiceCreditNoteController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Policy_PrintInvoice)

            };

            var pol_epayment = new
            {
                dgc = PolicyEPaymentController.LoadDgcInfo(),
                cxtMnu = PolicyEPaymentController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.Policy, "PolicyAltAccountDataGrid"),
                sr = new
                {
                    type = type,
                    subtype = subtype_acct_update
                }
            };


            var children_slm = new
            {

                partial_epay = pol_epayment,
                partial_tax = pol_tax,
                partial_creditnote = pol_creditnote,
            };


            children = TypeMerger.Merger.Merge(children, children_slm);
        }


        // SLM , D2C (Calculate TaxablePremium Amount)
        static partial void Customize_ReCalcNewPremiums(ref NewPremiums prems, List<r2_PolicyRerate_Indv_CalculateResult> lst_prem)
        {
            if (prems != null && lst_prem != null) {
                var sum = lst_prem.GroupBy(c => 1)
                           .Select(d => new
                           {
                               taxable_prem = d.Sum(e => Convert.ToDouble(e.TaxablePremiumAmount))               // SLM, D2C
                           })
                           .FirstOrDefault();

                if (sum != null) {
                    prems.TaxablePremiumAmount = sum.taxable_prem;     // SLM, D2C
                }
            }
        }


        #region "Customize"
        // 1.4.0.301 (2016-5-17) For SLM, Changing Payment Frequency is only for Inforce, Suspend, Reinstate
        partial void Customize_ValidateRecord(Scr_Policy rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            if (rec != null && options != null) {
                // Change Payment Frequency for Only Inforce, Suspend, Reinstate 
                string[] status_lk = {
                            "IDX_POLICYSTATUS_ACTIVE",
                            "IDX_POLICYSTATUS_REINSTATE",
                            "IDX_POLICYSTATUS_WAITFORPAYMENT"};
                var pf_prev = options.Where(c => c.key == "paymentfrequency_prev").Select(c => c.value).FirstOrDefault();
                if (!string.IsNullOrEmpty(pf_prev) && !string.IsNullOrEmpty(rec.PaymentFrequency)) {
                    if ((rec.PaymentFrequency != pf_prev) && !status_lk.Any(c => c == rec.Status_LookupKey)) {
                        strErr.AppendLine(Resource.msg_msg_ChangePaymentFreq_PolicyStatus_Err);
                        ret = false;
                    }
                }
            }

        }

        partial void Customize_LoadRsx(ref dynamic rsx)
        {
            dynamic rsx_c = new
            {
                popup_menuCNRSubmission = Resource.popup_menuCNRSubmission,
                pro_rata_calc_inprogress = Resource.msg_msg_ProrataPremiumCalc_ChgPF_InProgress
            };
            rsx = TypeMerger.Merger.Merge(rsx, rsx_c);
        }

        // 1.0.4.40 (2016-1-27)  Support SLM RoP Product 
        partial void Customize_Parse_PolicyDate(Scr_Policy pol, LOV_PolicyStatusMovement psm, string field, ref PolicyDate pd)
        {
            // Cancel Date is today if Cancel RoP Product policy (for example HST)
            if (psm.Prev_Status == "IDX_POLICYSTATUS_ACTIVE" && psm.Cur_Status == "IDX_POLICYSTATUS_CANCEL" && field == "CancelDate") {
                var sv = new StoredProcedure_SV();
                if (sv.Policy_IsRop_Query_SLM(pol.PolicyId)) {
                    pd.is_parse = true;
                    pd.date = DateTime.Today;
                }
            }
        }

        #endregion

        #region "ProRata Calculation"

        public partial class ProRataCalcModel
        {
            public Scr_Policy rec { get; set; }
            public DateTime? change_date { get; set; }
        }

        [ValidateFormToken]
        public ActionResult ProRataCalc(ProRataCalcModel data)
        {
            var lv = new LOV_Entities();
            var sv = new StoredProcedure_SV();

            int NewPaymentFreq = lv.LOV_CoverDuration.Where(c => c.LookupValue == data.rec.PaymentFrequency).Select(c => c.LookupId).FirstOrDefault();
            int NewBenefitLevel = 0;
            int NewCoverage = 0;

            if (!data.change_date.HasValue)
                data.change_date = data.rec.PaidToDate;

            string strResult = string.Empty;
            var ret = sv.PolicyRerateInv_CalcProRata(data.rec.PolicyId, NewPaymentFreq, NewBenefitLevel, NewCoverage, data.change_date.Value);
            if (ret != null) {
                if (ret.ResultCode.Value == 0) {
                    strResult = string.Format(Resource.msg_msg_ProrataPremiumCalc_ChgPF,
                                                    ret.PremiumDateTo.Value,
                                                    ret.ProRata_GrossPremium,
                                                    ret.ProRata_NetPremium,
                                                    ret.ProRata_TaxAmount,
                                                    ret.PremiumDateFrom.Value,
                                                    ret.PremiumDateTo.Value);
                }
                else if (ret.ResultCode.Value <= -1 && ret.ResultCode.Value >= -4) {
                    switch (ret.ResultCode.Value) {
                        case -1:
                            strResult = Resource.msg_msg_DOBChange_Err1;
                            break;
                        case -2:
                            strResult = Resource.msg_msg_DOBChange_Err2;
                            break;
                        case -3:
                            strResult = Resource.msg_msg_DOBChange_Err3;
                            break;
                        case -4:
                            strResult = Resource.msg_msg_DOBChange_Err4;
                            break;
                    }
                }
                else {
                    strResult = ret.ErrMsg;
                }

            }

            var result = new
            {
                result = TextToHtml(strResult)
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }



        #endregion

        #region "IsShowProRata"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult IsShowProRata(string pol_status_key, string pf_prev, string pf_curr)
        {

            bool isOK = false;

            // 1.4.0.301 (2016-3-29)
            // 1.4.0.301 (2016-4-25)  For Higher Payment Freq -> Lower Payment Freq Only
            int num_mth_prev = 0;
            int num_mth_curr = 0;
            try {
                var lv = new LOV_Entities();

                string pf_prev_lk = lv.LOV_CoverDuration.Where(c => c.LookupValue == pf_prev).Select(c => c.LookupKey).FirstOrDefault();
                string pf_curr_lk = lv.LOV_CoverDuration.Where(c => c.LookupValue == pf_curr).Select(c => c.LookupKey).FirstOrDefault();

                switch (pf_prev_lk) {
                    case "IDX_PAYMENTFREQUENCY_ANNUALLY":
                        num_mth_prev = 12;
                        break;
                    case "IDX_PAYMENTFREQUENCY_SEMIANNUALLY":
                        num_mth_prev = 6;
                        break;
                    case "IDX_PAYMENTFREQUENCY_QUARTERLY":
                        num_mth_prev = 3;
                        break;
                    case "IDX_PAYMENTFREQUENCY_MONTHLY":
                        num_mth_prev = 1;
                        break;
                }
                switch (pf_curr_lk) {
                    case "IDX_PAYMENTFREQUENCY_ANNUALLY":
                        num_mth_curr = 12;
                        break;
                    case "IDX_PAYMENTFREQUENCY_SEMIANNUALLY":
                        num_mth_curr = 6;
                        break;
                    case "IDX_PAYMENTFREQUENCY_QUARTERLY":
                        num_mth_curr = 3;
                        break;
                    case "IDX_PAYMENTFREQUENCY_MONTHLY":
                        num_mth_curr = 1;
                        break;
                }


            }
            catch (Exception ex) {
            }


            // 1.4.0.301 (2016-5-17) 
            // Change Payment Frequency for Only Inforce, Suspend, Reinstate 
            string[] status_lk = {
                            "IDX_POLICYSTATUS_ACTIVE",
                            "IDX_POLICYSTATUS_REINSTATE",
                            "IDX_POLICYSTATUS_WAITFORPAYMENT"};

            isOK = status_lk.Any(c => c == pol_status_key) & (num_mth_curr > num_mth_prev) & SessionManager.CheckPermission(Permission.Policy, CRUD.Update);


            // Output Result
            var result = new
            {
                isOK = isOK
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "CheckPurgeAccountType"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult CheckPurgeAccountType(string acc_type, string acc_type_prev = null, string acc_type_curr = null)
        {
            var lv = new LOV_Entities();
            bool isUpdateMode = !(string.IsNullOrWhiteSpace(acc_type_prev) & string.IsNullOrWhiteSpace(acc_type_curr));
            bool isOK = (isUpdateMode) ? !(
                                           lv.LOV_AccountType_Product.Any(c => c.LookupValue == acc_type && c.LookupKey.ToUpper().Contains("PURGE")) &
                                           lv.LOV_AccountType_Product.Any(c => c.LookupValue == acc_type_prev && c.LookupKey.ToUpper().Contains("PURGE"))
                                          )
                                       : !lv.LOV_AccountType_Product.Any(c => c.LookupValue == acc_type && c.LookupKey.ToUpper().Contains("PURGE"));

            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                string msg = (isUpdateMode) ? string.Format(Resource.msg_msg_AccountType_Change_from_Purge_to_Actual, acc_type_prev, acc_type_curr)
                                            : Resource.msg_msg_AccountNumber_Change_from_Purge_to_Actual;
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Policy,
                    icon = "info",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        public ActionResult edit_prorata_calc_slm()
        {
            return View();
        }
    }
}