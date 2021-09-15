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
        #region"LoadDgcInfo"
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {
                var billing_method = dgci.Where(c => c.binding == "BillMethod").FirstOrDefault();

                int pos = (billing_method != null) ? billing_method.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_CNR, binding = "CNR", width = "100", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_OFS_InvoiceNumber, binding = "OFS_InvoiceNumber", width = "300", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PettyCash, binding = "PettyCash", width = "100", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ePaymentMethod, binding = "OFS_PaymentMethod", width = "150", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentVoucherStatus, binding = "PaymentVoucherStatus", width = "150", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentVoucherCreator, binding = "PaymentVoucherCreator", width = "200", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentVoucherApprover, binding = "PaymentVoucherApprover", width = "200", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_SurrenderFeeTotal, binding = "SurrenderFeeTotal", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_SurrenderFee, binding = "SurrenderFee", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_SurrenderFeeTax, binding = "SurrenderFeeTax", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ClaimNumber, binding = "ClaimNumber", width = "150", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_Tabarru_Fund, binding = "Tabarru_Fund", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PA_Fund, binding = "PA_Fund", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ShareHolder_Fund, binding = "ShareHolder_Fund", width = "150", readOnly = "true", datatype = "Number", format = "n2" });



                // Fields that may use Hyperlink
                if (SessionManager.CheckPermission(Permission.Claim)) {
                    var col = dgci.Where(c => c.binding == "ClaimNumber").FirstOrDefault();
                    if (col != null) {
                        col.href = true;
                    }
                }

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }

        }
        #endregion

        #region "NewRecord"
        partial void Customize_NewRecord(int policyId, ref Scr_PolicyBilling rec)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // Other amount
            rec.TaxablePremiumAmount = 0.0;
            rec.TaxAmount = 0.0;

            // OFS
            rec.PettyCash = false;

            // Partial Premium
            string billing_type = rec.BillingType;
            if (lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_CREDIT-ADJUSTMENT" && c.BillingType == billing_type)) {
                rec.PartialPremium = false;

                // For OFS Default EPAY 
                string epay_value = lv.LOV_OFSPaymentMethod.Where(c => c.LookupKey == "IDX_OFSPAYMENTMETHOD_EPAY").Select(c => c.LookupValue).FirstOrDefault();
                if (epay_value != null) {

                    rec.OFS_PaymentMethod = epay_value;
                    rec.OFS_PaymentMethod_lk = "IDX_OFSPAYMENTMETHOD_EPAY";

                    // Default ePayment Account
                    int? epay_acc_id = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == policyId && c.DefaultAccount.Value == true).Select(c => c.PolicyAltAccountId).FirstOrDefault();
                    if (epay_acc_id.HasValue) {
                        if (epay_acc_id.Value > 0)
                            rec.OFS_PolicyAltAccountId = epay_acc_id;
                    }
                }
            }
            else {
                rec.PartialPremium = true;
            }

        }
        #endregion

        #region "GetAltAccount"
        [ValidateFormToken]
        public ActionResult GetAltAccount(int policyId)
        {
            return new ContentResult { Content = JsonSerialization(GetPolicyAltAccount(policyId)), ContentType = "application/json" };
        }

        static public IEnumerable<AltAccount_Result> GetPolicyAltAccount(int policyId)
        {
            var db = new RL2_Entities();
            return db.Scr_PolicyAltAccount
                            .Where(c => c.PolicyId == policyId)
                            .OrderBy(c => c.PolicyAltAccountId)
                            .AsEnumerable()
                            .Select(c => new AltAccount_Result
                            {
                                id = c.PolicyAltAccountId,
                                pol_id = c.PolicyId,
                                cnt_id = c.ContactId,
                                isdefault = c.DefaultAccount,
                                value = FormatAccountValue(c)

                            });
        }


        public partial class AltAccount_Result
        {
            public int? id { get; set; }
            public int? pol_id { get; set; }
            public int? cnt_id { get; set; }
            public bool? isdefault { get; set; }
            public string value { get; set; }
        }

        static public string FormatAccountValue(Scr_PolicyAltAccount c)
        {
            string value = string.Format(
                                            "{0} ({1}/{2}/{3}/{4})",
                                            string.IsNullOrWhiteSpace(c.AccountNum) ? string.Empty : c.AccountNum,
                                            string.IsNullOrWhiteSpace(c.AccountHolder) ? string.Empty : c.AccountHolder,
                                            string.IsNullOrWhiteSpace(c.AccountHolderId) ? string.Empty : c.AccountHolderId,
                                            string.IsNullOrWhiteSpace(c.BankName) ? string.Empty : c.BankName,
                                            string.IsNullOrWhiteSpace(c.AccountType) ? string.Empty : c.AccountType
                                        );

            if (c.DefaultAccount.Value == true) {
                value = value + " **";
            }

            return value;
        }

        #endregion

        #region "CNRRecord"
        [ValidateFormToken]
        public ActionResult CNRRecord(int billingId)
        {

            string msg = string.Empty;
            var db = new RL2_Entities();
            Scr_PolicyBilling rec = null;

            var cn = db.Scr_PolicyBilling.Where(c => c.BillingId == billingId).FirstOrDefault();

            // Validate PV Creation 
            var val = new ValidateModel<Scr_PolicyBilling, PolicyBillingOptions>() { rec1 = cn };
            bool isOK = _Validate_PVCreation(val, ref msg);

            // Formation of CNR Billing Record 
            if (isOK) {
                rec = new Scr_PolicyBilling();

                SetRecordDefaultValue(ref rec);

                rec.PolicyId = cn.PolicyId;
                rec.PaymentFrequency = cn.PaymentFrequency;
                rec.RebillFlag = true;

                rec.PremiumDateFrom = cn.PremiumDateFrom;
                rec.PremiumDateTo = cn.PremiumDateTo;

                rec.BillMethod = cn.BillMethod;
                rec.AdjustmentReason = cn.AdjustmentReason;

                rec.BillingType = cn.BillingType;

                rec.Amount = cn.Amount;
                rec.TaxAmount = cn.TaxAmount;
                rec.TaxablePremiumAmount = cn.TaxablePremiumAmount;
                rec.PartialPremium = cn.PartialPremium;
                rec.OFS_Remark = string.Empty;
                rec.AccountNumber = cn.AccountNumber;
                rec.AccountHolder = cn.AccountHolder;
                rec.AccountHolderId = cn.AccountHolderId;
                rec.PettyCash = cn.PettyCash;
                rec.OFS_PolicyAltAccountId = cn.OFS_PolicyAltAccountId;
                rec.OFS_ChequeContactId = cn.OFS_ChequeContactId;               // 1.4.1.332 (2017-4-20)
                rec.OFS_PaymentMethod = cn.OFS_PaymentMethod;
                rec.OFS_PaymentTypeDesc = cn.OFS_PaymentTypeDesc;
                rec.SurrenderFee = cn.SurrenderFee;
                rec.SurrenderFeeTax = cn.SurrenderFeeTax;
                rec.SurrenderFeeTotal = cn.SurrenderFeeTotal;

                rec.CNR = false;        // 1.4.1.325 (2017-3-8)


                // Found Cheque Number  of Previous OFS Transaction
                if (cn.OFS_PaymentMethod_lk == "IDX_OFSPAYMENTMETHOD_CHEQUE") {
                    var chq = db.Scr_PolicyTransaction.Where(c => c.BillingId == billingId).Select(c => c.OFS_ChequeNumber).FirstOrDefault();
                    if (chq != null) {
                        // 1.4.1.339 (2017-7-12) 
                        rec.OFS_Remark = "CNR_" + chq;           // Store Cheque Number to free text field (OFS_Remark)
                    }
                }

            }

            // Output Result
            dynamic result = new
            {
                isOK = isOK
            };

            if (isOK) {
                dynamic data = new { data = rec };
                result = TypeMerger.Merger.Merge(result, data);
            }
            else {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Billing,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Validate"
        partial void Customize_ValidateRecord(Scr_PolicyBilling rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {

            var lv = new LOV_Entities();
            if (!lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_DEBIT-ADJUSTMENT" && c.BillingType == rec.BillingType)) {
                // ePayment Method
                if (string.IsNullOrWhiteSpace(rec.OFS_PaymentMethod)) {
                    strErr.AppendLine(Resource.msg_msg_Null_ePaymentMethod);
                    ret = false;
                }
                else {
                    if (rec.PettyCash.Value) {
                        // Account Holder
                        if (string.IsNullOrWhiteSpace(rec.AccountHolder)) {
                            strErr.AppendLine(Resource.msg_msg_Null_StaffName);
                            ret = false;
                        }
                        // Account Holder Id
                        if (string.IsNullOrWhiteSpace(rec.AccountHolderId)) {
                            strErr.AppendLine(Resource.msg_msg_Null_StaffNRIC);
                            ret = false;
                        }
                    }
                    else {
                        // Cheque , EPAY 
                        string pm_lk = lv.LOV_OFSPaymentMethod.Where(c => c.LookupValue == rec.OFS_PaymentMethod).Select(c => c.LookupKey).FirstOrDefault();
                        switch (pm_lk) {
                            case "IDX_OFSPAYMENTMETHOD_EPAY":
                                // ePayment Account
                                if (!rec.OFS_PolicyAltAccountId.HasValue) {             // Replace by checking OFS_PolicyAltAccountId
                                    strErr.AppendLine(Resource.msg_msg_Null_ePaymentAccount);
                                    ret = false;
                                }
                                break;
                            case "IDX_OFSPAYMENTMETHOD_CHEQUE":
                                // Account Holder
                                if (string.IsNullOrWhiteSpace(rec.AccountHolder)) {
                                    strErr.AppendLine(Resource.msg_msg_Null_PayeeName);
                                    ret = false;
                                }
                                // Account Holder Id
                                if (string.IsNullOrWhiteSpace(rec.AccountHolderId)) {
                                    strErr.AppendLine(Resource.msg_msg_Null_PayeeNRIC);
                                    ret = false;
                                }
                                break;
                        }
                    }
                }

                // ePayment Type Desc
                if (string.IsNullOrWhiteSpace(rec.OFS_PaymentTypeDesc)) {
                    strErr.AppendLine(Resource.msg_msg_Null_ePaymentTypeDesc);
                    ret = false;
                }

                // 1.4.1.331 (2017-4-5)
                // Surrender Case
                if (lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_BENEFIT-SURRENDERPAYMENT" && c.BillingType == rec.BillingType) &&
                    rec.SurrenderFeeTotal > rec.Amount) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_TotalSurrenderFee_Exceed_SurrenderValue, rec.SurrenderFeeTotal, rec.Amount));
                    ret = false;
                }
            }

        }
        #endregion

        #region "Validate_PVCreation"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Validate_PVCreation(ValidateModel<Scr_PolicyBilling, PolicyBillingOptions> data)
        {

            // Validate PVCreation
            string msg = string.Empty;
            bool isOK = _Validate_PVCreation(data, ref msg);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Billing,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        private bool _Validate_PVCreation(ValidateModel<Scr_PolicyBilling, PolicyBillingOptions> data, ref string msg)
        {
            bool isOK = true;
            var lv = new LOV_Entities();
            var rec = data.rec1;
            if (!lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_DEBIT-ADJUSTMENT" && c.BillingType == rec.BillingType)) {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                var par = new StoredProcedure_SV.PolicyBilling_PV_Creation_Validate_Parameters();
                par.PolicyId = rec.PolicyId.Value;
                par.UserId = rs._UserId;
                par.BillingTypeId = lv.LOV_BillingType.Where(c => c.BillingType == rec.BillingType).Select(c => c.BillingTypeId).FirstOrDefault();
                par.PettyCash = (rec.PettyCash.HasValue) ? rec.PettyCash.Value : false;

                var pv = sv.PolicyBilling_PV_Creation_Validate(par).ToList();
                if (pv != null) {
                    if (pv.Count() > 0) {
                        var validate = pv.Select(c => new { c.IsAllowed, c.ReturnMsg }).FirstOrDefault();
                        isOK = validate.IsAllowed.Value;
                        msg = validate.ReturnMsg;
                    }
                }
            }

            return isOK;
        }

        #endregion

        #region "PrepareData"
        partial void Customize_PrepareData(ref StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par, PrepareDataModel data)
        {
            // SLM
            par.AccountHolderId = data.cr.AccountHolderId;               // 1.3.3.247 (2016-2-15)  SLM only ??

            // SLM & D2C
            par.PartialPremium = data.cr.PartialPremium.Value;
            par.TaxAmount = (data.dr == null) ? data.cr.TaxAmount.Value : (data.dr.TaxAmount.HasValue ? data.dr.TaxAmount.Value : 0.0);
            par.TaxablePremiumAmount = (data.dr == null) ? data.cr.TaxablePremiumAmount.Value : (data.dr.TaxablePremiumAmount.HasValue ? data.dr.TaxablePremiumAmount.Value : 0.0);

            // SLM
            // 1.0.4.40 (2016-1-14)  Support RoP
            if (data.pd != null) {
                par.Amount = (data.pd.RoP_Amount.HasValue) ? data.pd.RoP_Amount.Value : 0.0;
                par.TaxAmount = (data.pd.RoP_TaxAmount.HasValue) ? data.pd.RoP_TaxAmount.Value : 0.0;
                par.TaxablePremiumAmount = (data.pd.RoP_TaxablePremiumAmount.HasValue) ? data.pd.RoP_TaxablePremiumAmount.Value : 0.0;
            }

            // 1.4.1.320 (2016-12-20)   OFS Project
            PrepareData_OFS(ref par, data);
        }


        private void PrepareData_OFS(ref StoredProcedure_SV.PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par, PrepareDataModel data)
        {

            var lv = new LOV_Entities();

            if (!lv.LOV_BillingType.Any(c => c.LookupKey == "IDX_INVOICETYPE_DEBIT-ADJUSTMENT" && c.BillingType == data.cr.BillingType)) {

                var db = new RL2_Entities();
                string ofs_paymentmethod_lk = lv.LOV_OFSPaymentMethod.Where(c => c.LookupValue == data.cr.OFS_PaymentMethod).Select(c => c.LookupKey).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(ofs_paymentmethod_lk)) {
                    switch (ofs_paymentmethod_lk) {
                        case "IDX_OFSPAYMENTMETHOD_EPAY":
                            par.OFS_PolicyAltAccountId = (!data.cr.OFS_PolicyAltAccountId.HasValue || data.cr.PettyCash.Value) ? -1 : data.cr.OFS_PolicyAltAccountId.Value;
                            par.OFS_Cheque_ContactId = -1;
                            if (par.OFS_PolicyAltAccountId != -1) {
                                // For Siverlight version, these fields were already filled before but we have to fill up here before saving.
                                var alt = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == data.cr.PolicyId).FirstOrDefault();
                                if (alt != null) {
                                    par.AccountNumber = alt.AccountNum;
                                    par.AccountHolder = alt.AccountHolder;
                                    par.AccountHolderId = alt.AccountHolderId;

                                }
                            }
                            break;
                        case "IDX_OFSPAYMENTMETHOD_CHEQUE":
                            par.OFS_PolicyAltAccountId = -1;
                            par.OFS_Cheque_ContactId = (!data.cr.OFS_ChequeContactId.HasValue) ? -1 : data.cr.OFS_ChequeContactId.Value;      // 1.4.1.332 (2017-4-20)
                            break;
                    }
                }

                par.PettyCash = data.cr.PettyCash.Value;
                par.OFS_PaymentMethod = data.cr.OFS_PaymentMethod;
                par.OFS_PaymentTypeDesc = data.cr.OFS_PaymentTypeDesc;
                par.OFS_Remark = string.IsNullOrWhiteSpace(data.cr.OFS_Remark) ? string.Empty : data.cr.OFS_Remark;
                par.SurrenderFee = data.cr.SurrenderFee.Value;
                par.SurrenderFeeTax = data.cr.SurrenderFeeTax.Value;
                par.SurrenderFeeTotal = data.cr.SurrenderFeeTotal.Value;

                // 1.4.1.325 (2017-3-7)     Support CNR
                par.CNR_BillingId = -1;
                if (data.options != null) {
                    if (data.options.Any(c => c.key == "cnr_billingid")) {
                        par.CNR_BillingId = Convert.ToInt32(data.options.Where(c => c.key == "cnr_billingid").Select(c => c.value).FirstOrDefault());
                    }
                }

                // 1.4.1.329 (2017-3-20)    Cheque 
                par.OFS_Cheque_ContactId = data.cr.OFS_ChequeContactId.HasValue ? data.cr.OFS_ChequeContactId.Value : -1;
            }

        }

        #endregion

        #region "GetPaidDebitRefund"
        partial void Customize_GetPaidDebitRefund(int policyId, ref object paid_debit)
        {
            var sv = new StoredProcedure_SV();
            paid_debit = sv.PolicyBilling_PaidDebit_Query_SLM(policyId).OrderByDescending(c => c.PremiumDateFrom).ToList();
        }
        #endregion

        #region "PolicyBillingOptions"
        public partial class PolicyBillingOptions
        {
            public IEnumerable<r2_PolicyBilling_PaidDebit_SLM_QueryResult> items { get; set; }        // Paid Debit Refund for D2C and SLM

        }
        #endregion


        // MultiAddNewModel must be partial declared per project
        #region "MultiAddNewModel"
        public partial class MultiAddNewModel
        {
            public IEnumerable<r2_PolicyBilling_PaidDebit_SLM_QueryResult> items { get; set; }

        }
        #endregion

        // PrepareDataModel must be partial declared per project
        #region "PrepareDataModel"
        public partial class PrepareDataModel
        {
            public r2_PolicyBilling_PaidDebit_SLM_QueryResult pd { get; set; } = null;
        }
        #endregion
    }
}