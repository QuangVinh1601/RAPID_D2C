using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Web.Mvc;
using PaymentExpress.PxPay;
using System.Text;
using System.Diagnostics;
using System.Data.Entity;
using System.Security.Cryptography;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.ComponentModel.DataAnnotations;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyController
    {
        // 2.0.5.0 (2019-1-30)  Not show Master Policy Number for some projects
        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        #region"LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    var policy_number = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();

                    string[] exclude_lst = { "atum" };
                    if (!exclude_lst.Contains(rs._OperatingClient.ToLower())) {
                        // Master Policy Number
                        int pos = (policy_number != null) ? policy_number.order.Value - 1 : dgci.Count;
                        dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_ClientMasterPolicyNumber, binding = "ClientMasterPolicyNumber", width = "150", readOnly = "true" });
                    }

                    // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
                    if (rs._OperatingClient.ToLower() == "bsompo" && policy_number != null) {
                        policy_number.header = Resource.dgc_CoverNoteNumber;
                    }
                }
            }
        }
        #endregion

        #region "Customize_LoadConfig_Children"
        partial void Customize_LoadConfig_Children(ref object children)
        {

            var lv = new LOV_Entities();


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


            var pol_homecontentaddr = new
            {
                perm = SessionManager.LoadPermission(Permission.Policy)
            };

            var pol_sms = new {
                perm = SessionManager.LoadPermission(Permission.Policy)
            };


            //// 2.1.3.0 (2021-4-22)
            //var pol_insured_pending = new {
            //    dgc = LoadDgcInfo_InsuredPending(),
            //    perm = SessionManager.LoadPermission(Permission.Policy, "Policy_Insured_Pending")
            //};

            var children_cstm = new
            {
                partial_tax = pol_tax,
                partial_creditnote = pol_creditnote,
                partial_homecontentaddr = pol_homecontentaddr,
                partial_sms = pol_sms,
                //partial_insured_pending = pol_insured_pending           // 2.1.3.0 (2021-4-22)
            };


            children = TypeMerger.Merger.Merge(children, children_cstm);
        }
        #endregion

        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        #region "Customize_LoadEntity_DataField"
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {

            Customize_Policy_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
        }

        // 2.0.5.0 (2019-3-11)  Change to Static Public function and shared this with LoadLOV
        // 2.2.2.0 (2022-8-11)  EII
        static public void  Customize_Policy_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (exclude_lst != null) {

                    // 2.2.2.0 (2022-8-11) EII
                    if (rs._OperatingClient != "EII") {
                        exclude_lst.Add("PaymentSource");
                        exclude_lst.Add("PromotionCode");
                    }
                    
                    
                    if (rs._OperatingClient != "STMB") {
                        exclude_lst.Add("AccountHolderRelationToPH");
                    }
                    if (rs._OperatingClient != "D2C" || rs._OperatingClient == "EII") {
                        exclude_lst.Add("DiscountedPremium");
                        exclude_lst.Add("DiscountValidFor");
                    }

                    exclude_lst.Add("BusinessMarketCode");
                    exclude_lst.Add("DisclosureIndicator");
                    exclude_lst.Add("UWApplicationNumber");
                    exclude_lst.Add("SOBBranchCode");
                    exclude_lst.Add("SOBBranchName");
                    exclude_lst.Add("NCBPeriodStartDate");
                    exclude_lst.Add("LastNCBEvaluationDate");

                    exclude_lst.Add("AccountNumPrev");
                }

                if (rename_lst != null) {
                    rename_lst.Add(new RenameDisplayNameModel { field = "ReferenceCode3", new_display_field = Resource.lbl_ReferenceCode3_Policy_Sunlife });

                    // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
                    if (rs._OperatingClient.ToLower() == "bsompo")
                        rename_lst.Add(new RenameDisplayNameModel { field = "PolicyNumber", new_display_field = Resource.lbl_CoverNoteNumber });
                }
            }
            
        }

        #endregion

        #region "Customize_Convert_VAN"
        partial void Customize_Convert_VAN(Scr_Policy rec, IEnumerable<Options> options, ref StoredProcedure_SV.Validate_AccNumber_InputParameters van)
        {
            van.AccountNum_Prev = rec.AccountNumPrev;   // SLM don't have this field
        }
        #endregion

        // 2.0.5.0 (2019-1-30)  Support Commit/Rollback
        // Reinstatement Handle (for D2C series only?)
        #region "Customize_Update"
        partial void Customize_Update(RL2_Entities db, SaveModel<Scr_Policy, Scr_PolicyServiceRequest, IEnumerable<PolicyRerateIndvCalculateResult>, ReinstatementModel> data)
        {
            if (data.rec4 != null) {

                var tp = new ReinstatementUpdateParameter
                {
                    PolicyId = data.rec4.policy_id,
                    PremiumWaived = data.rec4.premium_waived,
                    ReinsSchBillDate = data.rec4.reinstatement_date,
                    ReinsPreCalcAmount = data.rec4.total_outstanding_amt
                };
                ReinstatementUpdate(db, tp);

            }
        }

        public partial class ReinstatementUpdateParameter
        {
            public int? PolicyId { get; set; }
            public bool? PremiumWaived { get; set; }
            public DateTime? ReinsSchBillDate { get; set; }
            public double? ReinsPreCalcAmount { get; set; }
        }

        private void ReinstatementUpdate(RL2_Entities db, ReinstatementUpdateParameter tp)
        {
            EfSqlCommand(db, "r2_Policy_Reinstatement_Update", tp);
        }

        #endregion

        // SLM , D2C (Calculate TaxablePremium Amount)
        #region "Customize_ReCalcNewPremiums"
        static partial void Customize_ReCalcNewPremiums(ref NewPremiums prems, List<PolicyRerateIndvCalculateResult> lst_prem)
        {
            if (prems != null && lst_prem != null) {

                // For SLM and D2C
                var sum = lst_prem.GroupBy(c => 1)
                           .Select(d => new
                           {
                               gross_prem = d.Sum(e => Convert.ToDouble(e.NetPremium + e.TaxAmount)),
                               taxable_prem = d.Sum(e => Convert.ToDouble(e.TaxablePremiumAmount))
                           })
                           .FirstOrDefault();

                if (sum != null) {
                    prems.TaxablePremiumAmount = sum.taxable_prem;      // SLM, D2C
                    prems.InitialModalPremium = sum.gross_prem;           // D2C only
                }


            }
        }
        #endregion

        // 1.9.5.0 (2018-6-7)  Payment Express Generate Request
        // 2.0.7.0 (2019-5-10) Support Account Number Encrypt
        #region "PxPayGenerateRequest"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult PxPayGenerateRequest(int policy_id) {

            bool isOK = true;
            string url = null;
            var msg = new StringBuilder();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            dynamic result = null;
            if (rs != null) {
                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        string PxPayUserId = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_UserId").Select(c => c.ControlValue).FirstOrDefault();
                        string PxPayKey = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_Key").Select(c => c.ControlValue).FirstOrDefault();
                        string WebServiceUrl = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_URL").Select(c => c.ControlValue).FirstOrDefault();
                        string SysEnv = db.Scr_SystemSetting.Where(c => c.Argument == "SystemEnvironment").Select(c => c.ControlValue).FirstOrDefault();

                        var ws = new PxPay(PxPayUserId, PxPayKey, WebServiceUrl);
                        var input = new RequestInput();
                        var TxnId = GetTxnId(db);

                        SysEnv = "_" + ((!string.IsNullOrEmpty(SysEnv)) ? SysEnv.ToLower() : string.Empty) + "_";


                        input.TxnType = "Auth";
                        input.AmountInput = "1.00";
                        input.CurrencyInput = "MYR";
                        input.MerchantReference = TxnId + SysEnv + policy_id.ToString();       // 1.9.7.0 (2018-7-19)
                        input.TxnId = TxnId;
                        input.EnableAddBillCard = "1";      // Create new Token


                        string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
                        input.UrlSuccess = string.Format("{0}{1}?id={2}&session_id={3}&task=PxPayToken&task_result=yes", baseUrl, Url.Content("~/paymentexpress/processresponse"), policy_id, rs._SessionId);
                        input.UrlFail = string.Format("{0}{1}?id={2}&session_id={3}&task=PxPayToken&task_result=no", baseUrl, Url.Content("~/paymentexpress/processresponse"), policy_id, rs._SessionId);

                        RequestOutput output = null;
                        try {
                            string xml = ws.GenerateRequestXml(input);
                            output = ws.GenerateRequest(xml);

                            // Insert Log into Database
                            var tp = new InsertPaymentExpressLogParameter {
                                SessionId = rs._SessionId,
                                PolicyId = policy_id,
                                UserId = rs._UserId,
                                ProcessType = "GenerateRequest",
                                ProcessResult = null,
                                ReferenceCode = input.TxnId,
                                RequestData = xml,
                                ResponseData = output.xml
                            };
                            InsertPaymentExpressLog(db, tp);



                            if (output.valid == "1" && !string.IsNullOrEmpty(output.Url)) {
                                url = output.Url;
                            }
                            else {
                                isOK = false;
                                msg.AppendLine(string.Format(Resource.msg_msg_PxPay_Create_Token_ErrMsg, output.Reco, output.ResponseText));
                                Debug.WriteLine(string.Format(Resource.msg_msg_PxPay_Create_Token_ErrMsg, output.Reco, output.ResponseText));
                            }

                            // Commit all Transactions
                            tx.Commit();
                        }
                        catch (Exception ex) {

                            // Rollback all transactions
                            tx.Rollback();

                            isOK = false;
                            msg.AppendLine(ParseException(ex, GetMethodName()));
                        }

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }


                //url = url.Replace("sec.","uat.");

                //   // TEST
                //   isOK = true;
                ////   url = "https://sec.paymentexpress.com/pxmi3/EF4054F622D6C4C1B9B7A22339000A525C099E995C497B88986F5A53F05FF724924C17D6D143BBBE8";
                //url = string.Format("{0}{1}?id={2}&session_id={3}&task=PxPayToken&task_result=no", baseUrl, Url.Content("/paymentexpress/processresponse"), policy_id, rs._SessionId);

                result = new {
                    isOK = isOK,
                    session_id = rs._SessionId,
                    url = url
                };

                if (!isOK) {

                    // 2.1.4.0 (2021-6-7) Validation Error Log
                    LogFile_WriteValidationError(Permission.Policy, GetMethodName(), policy_id, msg.ToString());
                    

                    dynamic dlg = new {
                        title = Resource.msg_title_CreateToken,
                        icon = "error",
                        content = TextToHtml(msg.ToString()),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
            }
            



            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        private string GetTxnId(RL2_Entities db)
        {
            string txnId = "rapid_" + GetUniqueKey(10);     // 2.2.2.0 (2022-3-23)
            // If txnId is already exists, generate new ones.
            if (db != null) {
                while (db.Scr_PaymentExpressLog.Any(c => c.ProcessType == "GenerateRequest" && c.ReferenceCode == txnId)) {
                    txnId = "rapid_" + GetUniqueKey(10);    // 2.2.2.0 (2022-3-23)
                }
            }
            return txnId;
        }



        #endregion

        // 1.9.5.0 (2018-6-12) Payment Express Process Response
        // 1.9.7.0 (2018-7-17) Only Update AccountType, AccountNum (TokenId) and CardExpiryDate
        // 2.0.7.0 (2019-5-10) Support Account Number Encrypt
        // 2.0.7.0 (2019-5-20) Support Different PX Account Type
        #region "Customize_Initialize"
        partial void Customize_Initialize(PolicyModel model, ref dynamic reminder)
        {
            // Handle for Payment Express Token Creation
            if (!string.IsNullOrEmpty(model.task) &&
               !string.IsNullOrEmpty(model.task_result) &&
               model.id.HasValue &&
               model.session_id.HasValue) {

                if (model.task.ToLower() == "pxpaytoken" &&
                    !string.IsNullOrEmpty(model.result) &&
                    !string.IsNullOrEmpty(model.userid)) {



                    // Prevent from applying repeatly.
                    using (var db = new RL2_Entities()) {
                        using (var tx = db.Database.BeginTransaction()) {

                            try {

                                var lv = new LOV_Entities();
                                var rs = SessionManager.Get<RapidSession>("rapid_session");

                                // Open Symmetric Key
                                OpenSymKeyPAN(db);

                                // Query Request
                                if (!db.Scr_PaymentExpressLog.Any(c => c.SessionId == model.session_id &&
                                                               c.PolicyId == model.id &&
                                                               c.ProcessType.ToLower() == "processresponse" &&
                                                               c.ReferenceCode == model.result)) {
                                    bool isApproved = false;

                                    var pol = db.Scr_Policy.Where(c => c.PolicyId == model.id).FirstOrDefault();

                                    // Issue Web Service to get result details
                                    string PxPayUserId = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_UserId").Select(c => c.ControlValue).FirstOrDefault();
                                    string PxPayKey = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_Key").Select(c => c.ControlValue).FirstOrDefault();
                                    string WebServiceUrl = db.Scr_SystemSetting.Where(c => c.Argument == "PxPay_URL").Select(c => c.ControlValue).FirstOrDefault();

                                    var ws = new PxPay(PxPayUserId, PxPayKey, WebServiceUrl);
                                    string xml = ws.ProcessResponseXml(model.result);
                                    ResponseOutput output = ws.ProcessResponse(xml);

                                    // If DspBillingId is not null and Success = "1"
                                    if (!string.IsNullOrEmpty(output.Success)) {
                                        if (output.Success == "1") {
                                            isApproved = (!string.IsNullOrEmpty(output.DpsBillingId)) ? true : false;
                                        }
                                    }

                                   

                                    // Update TokenId to Policy if create successfully
                                    if (isApproved) {

                                        // ----------------------------------------------------------------------------------------------------------------
                                        // 1.9.7.0 (2018-7-17) Only Update AccountType, AccountNum (TokenId) and CardExpiryDate
                                        // 2.0.7.0 (2019-5-20) Support Different PX Account Type

                                        //// Account Holder
                                        //pol.AccountHolder = output.CardHolderName;

                                        //// Account Holder Id
                                        //pol.AccountHolderId = "";     // Set Null 

                                        // Account Type (must be PxPay_TokenId*)
                                        string card_type = null;
                                        if (output.CardNumber.Length > 6) {
                                            string card_prefix = output.CardNumber.Substring(0, 6);
                                            card_type = BINLookupQuery(db, card_prefix);
                                        }
                                        string account_type_lk = "IDX_ACCOUNTTYPE_PAYMENTEXPRESS_DC";
                                        if (!string.IsNullOrEmpty(card_type)) {
                                            account_type_lk = (card_type.ToLower() == "credit") ? "IDX_ACCOUNTTYPE_PAYMENTEXPRESS_CC" : "IDX_ACCOUNTTYPE_PAYMENTEXPRESS_DC";
                                        }
                                        pol.AccountType = lv.LOV_AccountType_Product.Where(c => c.LookupKey == account_type_lk).Select(c => c.LookupValue).FirstOrDefault();

                                        // TokenId
                                        pol.AccountNum = output.DpsBillingId;

                                        // Card Expiry Date
                                        try {
                                            int month = Int32.Parse(output.DateExpiry.Substring(0, 2));
                                            int year = 2000 + Int32.Parse(output.DateExpiry.Substring(2, 2));
                                            pol.CardExpDate = new DateTime(year, month, 1);
                                        }
                                        catch (Exception ex) {
                                            Debug.WriteLine("PolicyController::Customize_Initialize : " + ParseException(ex, GetMethodName()));
                                        }

                                        //// Bank Code
                                        //pol.BankCode = "";            // Set Null

                                        //// Branch Code
                                        //pol.BranchCode = "";          // Set Null

                                        // Effective Date (copy from DateSettlement) ??
                                        pol.TransEffDate_ = DateTime.Today;

                                        // Updated By
                                        pol.UpdatedBy = rs._UserName;

                                        // Save Policy
                                        db.Entry(pol).State = EntityState.Modified;
                                        db.SaveChanges();


                                        // ----------------------------------------------------------------------------------------------------------------
                                        // AccountNumMasked
                                        // 2.0.7.0 (2019-5-20) Support Different PX Account Type
                                        PolicyAccountNumberUpdate(db, pol.PolicyId, output.CardNumber, card_type, rs._UserId);

                                    }


                                    // Insert Log into Database
                                    // 2.0.7.0 (2019-5-10)
                                    var tp = new InsertPaymentExpressLogParameter {
                                        SessionId = rs._SessionId,
                                        PolicyId = model.id,
                                        UserId = rs._UserId,
                                        ProcessType = "ProcessResponse",
                                        ProcessResult = (isApproved) ? "Success" : "Fail",
                                        ReferenceCode = model.result,
                                        RequestData = xml,
                                        ResponseData = output.xml
                                    };
                                    InsertPaymentExpressLog(db, tp);

                                  
                                    // ---------------------------------------------------------------------
                                    //  Reminder for Payment Express Token Id is created successfully or not
                                    string content = (isApproved) ?
                                                  string.Format(Resource.msg_msg_PxPay_Create_Token_Success, output.DpsBillingId, pol.PolicyNumber) :
                                                  string.Format(Resource.msg_msg_PxPay_Create_Token_Fail, pol.PolicyNumber);
                                    var dlg = new {
                                        title = Resource.msg_title_CreateToken,
                                        icon = (isApproved) ? "info" : "warning",
                                        content = TextToHtml(content),
                                        button1 = Resource.btn_OK
                                    };
                                    reminder = JsonSerialization(dlg);
                                }

                                // Commit all Transactions
                                tx.Commit();

                                // Close Symmetric Key
                                CloseSymKeyPAN(db);



                            }
                            catch (Exception ex) {

                                // Rollback all transactions
                                tx.Rollback();


                                // Close Symmetric Key
                                CloseSymKeyPAN(db);


                                var dlg = new {
                                    title = Resource.msg_title_CreateToken,
                                    icon = "error",
                                    content = TextToHtml(ParseException(ex, GetMethodName())),
                                    button1 = Resource.btn_OK
                                };
                                reminder = JsonSerialization(dlg);
                            }

                        }

                    }

                }

            }

        }


        #endregion

        // 2.0.7.0 (2019-5-10) Support Account Number Encrypt
        #region "InsertPaymentExpressLog"
        private void InsertPaymentExpressLog(RL2_Entities db, InsertPaymentExpressLogParameter tp) {
            EfSqlCommand(db, "r2_PaymentExpressLog_Insert", tp);
        }


        public partial class InsertPaymentExpressLogParameter
        {
            public int? SessionId { get; set; }
            public int? PolicyId { get; set; }
            public int? UserId { get; set; }
            public string ProcessType { get; set; }
            public string ProcessResult { get; set; }
            public string ReferenceCode { get; set; }
            public string RequestData { get; set; }
            public string ResponseData { get; set; }
        }
        #endregion

        // 2.0.7.0 (2019-5-10) Support Account Number Encrypt
        // 2.0.7.0 (2019-5-20) Support Different PX Account Type
        #region "PolicyAccountNumberUpdate"

        private void PolicyAccountNumberUpdate(RL2_Entities db, int? policy_id, string account_num_masked, string account_num_masked_card_type, int? updated_by_id) {
            string stored_proc = "r2_Policy_AccountNumMasked_Update";

            var tp = new PolicyAccountNumMaskUpdateParameter {
                PolicyId = policy_id,
                AccountNumMasked = account_num_masked,
                AccountNumMaskedCardType = account_num_masked_card_type,
                UpdatedById = updated_by_id
            };

            EfSqlCommand(db, stored_proc, tp);

        }

        public partial class PolicyAccountNumMaskUpdateParameter
        {
            public int? PolicyId { get; set; }
            public string AccountNumMasked { get; set; }
            public string AccountNumMaskedCardType { get; set; }
            public int? UpdatedById { get; set; }
        }
        #endregion

        // 2.0.7.0 (2019-5-20) Support Different PX Account Type
        #region "BINLookupQuery"
        private string BINLookupQuery(RL2_Entities db, string card_prefix) 
        {
            
            var card_prefix_param = new SqlParameter("CardPrefix", card_prefix);
            var card_type_param = new SqlParameter("Type", SqlDbType.NVarChar, 20) 
            {
                Direction = ParameterDirection.Output
            };
            db.Database.ExecuteSqlCommand("r2_BINLookup_Query @CardPrefix, @Type output", card_prefix_param, card_type_param);

            string card_type = null;
            try {
                card_type = (string)card_type_param.Value;
            } catch(Exception ex) {

            }
            
            return card_type;
        }
         
        #endregion

        // 1.9.8.0 (2018-7-30)  Send ePolicy in Policy Attachment
        // 2.0.2.0 (2018-10-29) Add Development Mode
        // 2.2.1.0 (2022-2-18)  SMS and eCorrespondence
        #region "Customize_LoadConfig_SysCfg"
        partial void Customize_LoadConfig_SysCfg(ref object syscfg)
        {
            var lv = new LOV_Entities();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            bool epolicy_send = (ConfigurationManager.AppSettings["in_development"] == "true") ?
                                true :
                                lv.LOV_SystemConfiguration.Any(c => c.Argument == "PolicyAttachment_ePolicySend" && c.ControlValue == "1");

            bool regen_ecorr = true;
            bool send_sms = (rs._OperatingClient.ToLower() == "bsompo") ? true : false;


            dynamic syscfg_d2c = new
            {
                epolicy_send = epolicy_send,
                regen_ecorr = regen_ecorr,                       // 2.2.1.0 (2022-2-18)
                send_sms = send_sms                              // 2.2.1.0 (2022-2-18)
            };

            syscfg = TypeMerger.Merger.Merge(syscfg, syscfg_d2c);
        }
        #endregion

        // 1.9.8.0 (2018-7-30)  Send ePolicy in Policy Attachment
        // 2.0.6.0 (2019-2-26)  Support eCorrespondence
        // 2.0.9.0 (2019-11-14) BSOMPO: Send SMS
        // 2.1.1.0 (2020-11-3)
        // 2.2.1.0 (2022-2-18)  Generate Correspondece
        // 2.3.2.0 (2026-6-26)  E-INVOICE
        #region "Customize_LoadRsx"
        partial void Customize_LoadRsx(ref dynamic rsx)
        {
            dynamic d2c = new
            {
                str_InsertingBillingRecord_InProgress = Resource.str_InsertingBillingRecord_InProgress,     // 2.0.11.0 (2019-12-16)
                str_ePolicyDocument = Resource.str_ePolicyDocument,
                str_eCorrespondence = Resource.str_eCorrespondence,
                popup_menu_ePolicySend = Resource.popup_menu_ePolicySend,
                popup_menu_eCorrespondenceSend = Resource.popup_menu_eCorrespondenceSend,
                msg_msg_Send_ePolicy_Details = TextToHtml(Resource.msg_msg_Send_ePolicy_Details),
                msg_msg_Send_eCorrespondence_Details = TextToHtml(Resource.msg_msg_Send_eCorrespondence_Details),
                str_SendSMS_InProgress = Resource.str_SendSMS_InProgress,
                str_Regen_eCorr_InProgress = Resource.str_Regen_eCorr_InProgress,
                str_NominationForm = Resource.str_NominationForm,

                str_eInvoice = Resource.str_eInvoice,
                popup_menu_eInvoiceSend = Resource.popup_menu_eInvoiceSend,
                msg_msg_Send_eInvoiceDocument_Details = TextToHtml(Resource.msg_msg_Send_eInvoiceDocument_Details),
            };
            rsx = TypeMerger.Merger.Merge(rsx, d2c);
        }
        #endregion

        // 2.0.5.0 (2019-1-30)  Support Commit/Rollback that uses EfSqlCommand
        // SLM, D2C, Etiqa
        #region "UpdateIndvPolicyRerate"
        public partial class UpdateIndvPolicyRerateParameter
        {
            public double? TaxablePremiumAmount { get; set; }
        }

        static partial void Customize_CalcNewIndvPremiums(PolicyRerateIndvCalculateResult r, NewPremiums prems)
        {
            prems.TaxablePremiumAmount = Convert.ToDouble(r.TaxablePremiumAmount); 
        }

        static partial void Customize_UpdateIndvPolicyRerate(ref string stored_proc, PolicyRerateIndvCalculateResult r, NewPremiums prems, UpdateIndvPolicyRerateParameter tp)
        {
            stored_proc = "r2_PolicyRerate_Indv_Update_SLM";
            tp.TaxablePremiumAmount = prems.TaxablePremiumAmount;
        }

        #endregion

        // 2.1.2.0 (2021-4-1)  BSOMPO Enhancement
        // 2.3.2.0 (2025-6-7)  Not Use
        #region "Customize_ValidateBenefitLevel"
        static partial void Customize_ValidateBenefitLevel(Scr_Policy rec, ValidateBenefitLevelResult ret)
        {
            //if (rec != null && ret != null) {
            //    if (ret.is_ok) {
            //        var rs = SessionManager.Get<RapidSession>("rapid_session");
            //        if (rs != null) {
            //            if (rs._OperatingClient.ToLower() == "bsompo") {

            //                // 1. Check Claim Sum Insured Less than 10% at current anniversary year
            //                var db = new RL2_Entities();
            //                var tp1 = new CheckClaimExcess_Parameter {
            //                    PolicyId = rec.PolicyId
            //                };
            //                var clex = EfSqlQuery<CheckClaimExcess_Parameter, CheckClaimExcess_Result>(db, "r2_Policy_CheckClaimExcess", tp1).FirstOrDefault();
            //                if (clex.IsExcess.Value) {
            //                    ret.is_ok = false;
            //                    ret.is_back = true;
            //                    ret.err_msg = clex.Result;
            //                }

            //                // 2. Check whenever Benefit Level can be changed
            //                if (ret.is_ok) {
            //                    var tp2 = new CheckBL_Parameter {
            //                        PolicyId = rec.PolicyId,
            //                        BenefitLevel_New = rec.BenefitLevel
            //                    };
            //                    var result2 = EfSqlQuery<CheckBL_Parameter, CheckBL_Result>(db, "r2_Policy_ChangePlan_Check_BL_BSOMPO", tp2).FirstOrDefault();
            //                    if (!result2.is_ok.Value) {
            //                        ret.is_ok = false;
            //                        ret.is_back = true;
            //                        ret.err_msg = result2.err_msg;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
        }

        public partial class CheckBL_Parameter
        {
            public int? PolicyId { get; set; }
            public string BenefitLevel_New { get; set; }
        }

        public partial class CheckBL_Result
        {
            public bool? is_ok { get; set; }
            public string err_msg { get; set; }
        }


        public partial class CheckClaimExcess_Parameter
        {
            public int? PolicyId { get; set; }
            public bool? ExecBill { get; set; } = false;
        }

        public partial class CheckClaimExcess_Result
        {
            public bool? IsExcess { get; set; }
            public string Result { get; set; }
        }


        #endregion

        // 2.1.3.0 (2021-5-6)  BSOMPO Enhancement
        // 2.3.2.0 (2025-6-7)  No USE
        #region "Customize_ChangePlanDetails"
        partial void Customize_ChangePlanDetails(RL2_Entities db, Scr_Policy pol, PendingBenefitLevelResult pblr, ref string sum_assured)
        {
            //var rs = SessionManager.Get<RapidSession>("rapid_session");
            //if (rs != null) {
            //    if (rs._OperatingClient.ToLower() == "bsompo") {
            //        if (pol != null && pblr != null && db != null) {
            //            if (pol.ProductCode == "PSD2") {

            //                var tp = new CP_ItemSize_P {
            //                    PolicyId = pol.PolicyId
            //                };

            //                var tr = EfSqlQuery<CP_ItemSize_P, CP_ItemSize_R>(db, "r2_Policy_ChangePlan_ItemSize", tp).FirstOrDefault();
            //                if (tr != null) {
            //                    if (tr.ItemSize_Old.HasValue && tr.ItemSize_New.HasValue) {
            //                        sum_assured = (tr.ItemSize_Old.Value != tr.ItemSize_New.Value) ?
            //                                string.Format(Resource.str_Change_Plan_Details4_NCB, tr.ItemSize_Old, tr.ItemSize_New) :
            //                                string.Format(Resource.str_Change_Plan_Details4_NCB_Single, tr.ItemSize_New);
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
   

        }

        public class CP_ItemSize_P
        {
            public int? PolicyId { get; set; }
        }

        public class CP_ItemSize_R
        {
            public double? ItemSize_Old { get; set; }
            public double? ItemSize_New { get; set; }
        }
        #endregion

        // 2.2.2.0 (2022-7-5)  EII Enhancement
        #region "GetRecurringPlan"
        [ValidateFormToken]
        public ActionResult GetRecurringPlan(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var tp = new PolicyRecurringPlanParam { 
                    PolicyId = policyId
                };
                var plan = EfSqlQuery<PolicyRecurringPlanParam, PolicyRecurringPlanResult>(db, "r2_Policy_RecurringPlan_Query", tp).FirstOrDefault();
                string desc = string.Empty;
                if (plan != null) {
                    if (!string.IsNullOrEmpty(plan.RecurringReference) && plan.AnchorDate.HasValue) {
                        desc = string.Format(Resource.str_Xendit_RecurringPlan_Desc, plan.RecurringReference, plan.RecurringPlanId);        // 2.2.2.0 (2022-7-19)
                    }
                }

                var result = new {
                    desc = desc
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        public partial class PolicyRecurringPlanParam 
        {
            public int? PolicyId { get; set; }
        }

        public partial class PolicyRecurringPlanResult 
        {
            public int? PolicyId { get; set; }

            [StringLength(2550)]
            public string RecurringReference { get; set; }
           
            public DateTime? AnchorDate { get; set; }

            [StringLength(2550)]
            public string RecurringPlanId { get; set; }
        }
        #endregion


    }
}