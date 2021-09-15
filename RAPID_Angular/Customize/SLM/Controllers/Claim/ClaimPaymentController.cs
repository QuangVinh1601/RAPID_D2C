using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;


// This is purely SLM Customization
namespace RAPID_Angular.Controllers
{
    public partial class ClaimPaymentController
    {

        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int claimId)
        {
            var sv = new StoredProcedure_SV();
            var par = new StoredProcedure_SV.ClaimPayment_OFS_AmountQuery_Parameters();
            par.claim_id = claimId;
            var clm_pymt = sv.ClaimPayment_OFS_AmountQuery(par).FirstOrDefault();

            var db = new RL2_Entities();
            var data = db.Scr_ClaimPayment_OFS.Where(c => c.ClaimId == claimId).OrderBy(c => c.id).ToList();


            // ----------------------------------------------------------------------------------------------------------
            // alt_account
            var pol_id = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();
            var lov_alt_accnt = PolicyBillingController.GetPolicyAltAccount(pol_id.Value);

            // Output Result
            var result = new
            {
                data = data,
                clm_pymt = clm_pymt,
                lov_alt_accnt = lov_alt_accnt
            };

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_PaymentVoucherCreator, binding="PV_CreatorName", width="200", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_PV_StartDate, binding="PV_StartDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=3, header=Resource.dgc_PV_Status, binding="PV_Status", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_OFS_PaymentMethod, binding="OFS_PaymentMethod", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_Amount, binding="Amount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=6, header=Resource.dgc_Tabarru_Fund, binding="Tabarru_Fund", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=7, header=Resource.dgc_PA_Fund, binding="PA_Fund", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=8, header=Resource.dgc_ShareHolder_Fund, binding="ShareHolder_Fund", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=9, header=Resource.dgc_CNR, binding="CNR", width="150", readOnly="true"},
                new dgcInfo { order=10, header=Resource.dgc_AccountHolder, binding="AccountHolder", width="200", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_AccountHolderId, binding="AccountHolderId", width="150", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_AccountNumber, binding="AccountNum", width="150", readOnly="true" },
                new dgcInfo { order=13, header=Resource.dgc_BankName, binding="BankName", width="200", readOnly="true" },
                new dgcInfo { order=14, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true" },
                new dgcInfo { order=15, header=Resource.dgc_PaymentVoucherApprover, binding="PaymentVoucherApprover", width="200", readOnly="true" },
                new dgcInfo { order=16, header=Resource.dgc_PV_EndDate, binding="PV_EndDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=17, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=18, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Revise Order and Width based on UserProfile
            string edit_form = "Claim: Assessement_Payment_OFS";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Claim_Assessment);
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

            }
            return cxtMenus;
        }
        #endregion

        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int claimId)
        {

            var sv = new StoredProcedure_SV();
            var par = new StoredProcedure_SV.ClaimPayment_OFS_AmountQuery_Parameters();
            par.claim_id = claimId;
            var ofs_amount = sv.ClaimPayment_OFS_AmountQuery(par).FirstOrDefault();

            var lv = new LOV_Entities();
            var db = new RL2_Entities();

            var pol_id = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId).FirstOrDefault();



            // ------------------------------------------------------------------------------------------------------
            // New Record
            var rec = new Scr_ClaimPayment_OFS();


            SetRecordDefaultValue(ref rec);

            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                rec.PV_CreatorId = rs._UserId;
                rec.PV_CreatorName = rs._UserName;
            }


            // ClaimId
            rec.ClaimId = claimId;

            // PolicyId
            rec.PolicyId = pol_id;


            if (ofs_amount != null) {
                rec.ClaimPaymentId = ofs_amount.ClaimPaymentId;
                bool is_death_benefit = (ofs_amount.IsDeathBenefit.HasValue) ? ofs_amount.IsDeathBenefit.Value : false;
                // 1.4.1.332 (2017-4-18)
                if (!is_death_benefit) {
                    rec.Amount = ofs_amount.RemainAmountPayable;              //Non-Death Benefit
                    rec.Tabarru_Fund = ofs_amount.RemainTaburru_Fund;
                    rec.PA_Fund = ofs_amount.RemainPA_Fund;
                    rec.ShareHolder_Fund = ofs_amount.RemainSharedholder_Fund;
                    rec.Total_Fund = ofs_amount.RemainAmountPayable.Value;
                }
                else {
                    rec.Amount = 0.0;                                       //Death Benefit
                    rec.Tabarru_Fund = 0.0;
                    rec.PA_Fund = 0.0;
                    rec.ShareHolder_Fund = 0.0;
                    rec.Total_Fund = 0.0;
                }
            }
            else {
                rec.Amount = 0.0;
            }


            // For OFS Default EPAY 
            string epay_value = lv.LOV_OFSPaymentMethod.Where(c => c.LookupKey == "IDX_OFSPAYMENTMETHOD_EPAY").Select(c => c.LookupValue).FirstOrDefault();
            if (epay_value != null) {

                rec.OFS_PaymentMethod = epay_value;
                rec.OFS_PaymentMethod_lk = "IDX_OFSPAYMENTMETHOD_EPAY";

                // Default ePayment Account
                int? epay_acc_id = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == pol_id && c.DefaultAccount.Value == true).Select(c => c.PolicyAltAccountId).FirstOrDefault();
                if (epay_acc_id.HasValue) {
                    if (epay_acc_id.Value > 0)
                        rec.PolicyAltAccountId = epay_acc_id;
                }
            }


            rec.PV_StartDate = DateTime.Today;
            rec.CNR = false;



            // ----------------------------------------------------------------------------------------------------------
            // NRIC
            var nric = db.Scr_Policy.Where(c => c.PolicyId == pol_id).Select(c => c.IntegrationId).FirstOrDefault();

            // ----------------------------------------------------------------------------------------------------------
            // alt_account
            //          var lov_alt_accnt = PolicyBillingController.GetPolicyAltAccount(pol_id.Value);


            var result = new
            {
                data = rec,
                nric = nric
                //                lov_alt_accnt = lov_alt_accnt
            };


            // Output Result
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_ClaimPayment_OFS, r2_ClaimPayment_OFS_AmountQueryResult> data)
        {
            var strErr = new StringBuilder();
            string title = Resource.msg_title_Invalid_ClaimPayment;
            bool isOK = true;

            // Validate PV Creation Right
            isOK = ValidateRecord_PV_Creation(data.rec1, ref strErr);

            // Validate Record
            if (isOK) {
                isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_ClaimPayment_OFS, r2_ClaimPayment_OFS_AmountQueryResult> data)
        {
            var strErr = new StringBuilder();
            string title = Resource.msg_title_Invalid_ClaimPayment;
            bool isOK = true;
            dynamic selected = null;

            // ------------------------------------------------------------------------------------------------------------
            // Save Record
            try {
                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                // Record
                var cr = data.rec1;
                var claim_id = cr.ClaimId;

                // Cheque , EPAY 
                string pm_lk = lv.LOV_OFSPaymentMethod.Where(c => c.LookupValue == cr.OFS_PaymentMethod).Select(c => c.LookupKey).FirstOrDefault();
                switch (pm_lk) {
                    case "IDX_OFSPAYMENTMETHOD_EPAY":
                        if (cr.PolicyAltAccountId.HasValue) {
                            var alt = db.Scr_PolicyAltAccount.Where(c => c.PolicyAltAccountId == cr.PolicyAltAccountId).FirstOrDefault();
                            if (alt != null) {
                                cr.BankName = alt.BankName;
                                cr.AccountNum = alt.AccountNum;
                                cr.AccountHolder = alt.AccountHolder;
                                cr.AccountHolderId = alt.AccountHolderId;
                            }
                        }
                        break;
                    case "IDX_OFSPAYMENTMETHOD_CHEQUE":
                        cr.PolicyAltAccountId = -1;
                        break;
                }


                db.Scr_ClaimPayment_OFS.Add(cr);
                db.SaveChanges();


                // Get Record that may have some fields updated afterwards
                selected = db.Scr_Claim.Where(c => c.ClaimId == claim_id).FirstOrDefault();

            }
            catch (Exception ex) {
                isOK = false;
                strErr.AppendLine(ex.Message);
            }



            // ------------------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "CNR"
        [ValidateFormToken]
        public ActionResult Validate_PV_Creation(Scr_ClaimPayment_OFS rec)
        {
            var strErr = new StringBuilder();
            string title = Resource.msg_title_Invalid_ClaimPayment;
            bool isOK = true;

            // Validate PV Creation Right
            isOK = ValidateRecord_PV_Creation(rec, ref strErr);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                dynamic dlg = new
                {
                    title = title,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        #region "CNRRecord"
        [ValidateFormToken]
        public ActionResult CNRRecord(Scr_ClaimPayment_OFS cnr)
        {

            var strErr = new StringBuilder();


            bool isOK = true;


            Scr_ClaimPayment_OFS rec = null;
            r2_ClaimPayment_OFS_AmountQueryResult clm_pymt = null;
            string nric = null;


            //// ---------------------------------------------------------------------------------------
            //// Validate PV Creation Right
            //isOK = ValidateRecord_PV_Creation(cnr, ref strErr);

            // -----------------------------------------------------------------------------------------
            // formation of record
            if (isOK) {

                var db = new RL2_Entities();
                var sv = new StoredProcedure_SV();

                // ------------------------------------------------------------------------------------------------------------
                // Get Remained Amount which excludes the current CNR Handle case
                var par = new StoredProcedure_SV.ClaimPayment_OFS_AmountQuery_Parameters();
                par.claim_id = cnr.ClaimId;
                par.exclude_payment_id = cnr.id;
                clm_pymt = sv.ClaimPayment_OFS_AmountQuery(par).FirstOrDefault();


                // ----------------------------------------------------------------------------------------------------------
                // NRIC
                nric = db.Scr_Policy.Where(c => c.PolicyId == cnr.PolicyId).Select(c => c.IntegrationId).FirstOrDefault();

                // -----------------------------------------------------------------------------------------------------------
                // New CNR Record
                rec = new Scr_ClaimPayment_OFS();
                SetRecordDefaultValue(ref rec);

                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    rec.PV_CreatorId = rs._UserId;
                    rec.PV_CreatorName = rs._UserName;
                }



                rec.ClaimId = cnr.ClaimId;
                rec.PolicyId = cnr.PolicyId;

                rec.PV_StartDate = DateTime.Today;
                rec.CNR = false;

                rec.Amount = cnr.Amount;
                rec.Tabarru_Fund = cnr.Tabarru_Fund;                                        // 1.4.1.332 (2017-4-18)
                rec.PA_Fund = cnr.PA_Fund;                                                  // 1.4.1.332 (2017-4-18)
                rec.ShareHolder_Fund = cnr.ShareHolder_Fund;                                // 1.4.1.332 (2017-4-18)
                rec.Total_Fund = cnr.Tabarru_Fund + cnr.PA_Fund + cnr.ShareHolder_Fund;     // 1.4.1.332 (2017-4-20)

                rec.OFS_PaymentMethod = cnr.OFS_PaymentMethod;
                rec.OFS_PaymentMethod_lk = cnr.OFS_PaymentMethod_lk;

                rec.PolicyAltAccountId = cnr.PolicyAltAccountId;

                rec.ClaimPaymentId = cnr.ClaimPaymentId;
                rec.AccountHolder = cnr.AccountHolder;
                rec.AccountHolderId = cnr.AccountHolderId;
                rec.AccountNum = cnr.AccountNum;
                rec.BankName = cnr.BankName;
                rec.AccountType = cnr.AccountType;
                rec.OFS_PaymentTypeDesc = cnr.OFS_PaymentTypeDesc;

                rec.OFS_ChequeContactId = cnr.OFS_ChequeContactId;       // 1.4.1.332 (2017-4-20)

                rec.cnr_id = cnr.id;                                     // Use to declare CNR Handle Case (Original case)

                // Found Cheque Number of Previous OFS Transaction
                if (cnr.OFS_PaymentMethod_lk == "IDX_OFSPAYMENTMETHOD_CHEQUE") {
                    var tx = db.Scr_PolicyTransaction.Where(c => c.BillingId == cnr.BillingId).FirstOrDefault();
                    rec.OFS_Remark = "CNR_" + tx.OFS_ChequeNumber;           // Store Cheque Number to free text field (OFS_Remark)
                }



            }


            // ---------------------------------------------------------------------------------------
            // Output Result
            dynamic result = new
            {
                isOK = isOK
            };

            if (isOK) {
                dynamic data = new
                {
                    data = rec,
                    nric = nric,
                    clm_pymt = clm_pymt
                };
                result = TypeMerger.Merger.Merge(result, data);
            }
            else {
                dynamic dlg = new
                {
                    title = Resource.msg_title_CNR,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Validate Rule"
        private bool ValidateRecord_PV_Creation(Scr_ClaimPayment_OFS rec, ref StringBuilder strErr)
        {
            bool ret = true;

            var rs = SessionManager.Get<RapidSession>("rapid_session");

            var sv = new StoredProcedure_SV();
            var par = new StoredProcedure_SV.ClaimPayment_OFS_PV_Creation_Validate_Parameters();
            par.ClaimId = rec.ClaimId;
            par.PolicyId = rec.PolicyId;
            par.UserId = rs._UserId;

            var result = sv.ClaimPayment_OFS_PV_Creation_Validate(par).FirstOrDefault();
            if (result != null) {
                if (!result.IsAllowed.Value) {
                    ret = false;
                    strErr.AppendLine(result.ReturnMsg);
                }
            }

            return ret;
        }

        private bool ValidateRecord(Scr_ClaimPayment_OFS rec, r2_ClaimPayment_OFS_AmountQueryResult clm_pymt, ref StringBuilder strErr)
        {
            bool ret = true;

            var lv = new LOV_Entities();


            // ------------------------------------------------------------------------------------------------------------------------
            // Payment Amount 
            if (rec.Amount <= 0.0) {
                strErr.AppendLine(Resource.msg_msg_ClaimPayment_Amount_GreaterThanZero);
                ret = false;
            }
            else if (rec.Amount > clm_pymt.RemainAmountPayable) {
                strErr.AppendLine(string.Format(Resource.msg_msg_ClaimPayment_Amount_CannotExceed_RemainPayableAmount, clm_pymt.RemainAmountPayable));
                ret = false;
            }

            // 1.4.1.332 (2017-4-18)
            // Total Fund Values
            if (rec.Total_Fund != rec.Amount.Value) {
                strErr.AppendLine(string.Format(Resource.msg_msg_TotalFund_NotEqual_ClaimAmount, rec.Total_Fund, rec.Amount.Value));
                ret = false;
            }


            // ------------------------------------------------------------------------------------------------------------------------
            // ePayment Method

            // Cheque , EPAY 
            string pm_lk = lv.LOV_OFSPaymentMethod.Where(c => c.LookupValue == rec.OFS_PaymentMethod).Select(c => c.LookupKey).FirstOrDefault();
            switch (pm_lk) {
                case "IDX_OFSPAYMENTMETHOD_EPAY":
                    // ePayment Account
                    if (!rec.PolicyAltAccountId.HasValue) {             // Replace by checking OFS_PolicyAltAccountId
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



            // ------------------------------------------------------------------------------------------------------------------------
            // ePayment Type Desc
            if (string.IsNullOrWhiteSpace(rec.OFS_PaymentTypeDesc)) {
                strErr.AppendLine(Resource.msg_msg_Null_ePaymentTypeDesc);
                ret = false;
            }

            return ret;
        }
        #endregion

        #region "NewRecord_ePayment"
        [ValidateFormToken]
        public ActionResult NewRecord_ePayment(int claimId)
        {
            var db = new RL2_Entities();

            int policyId = db.Scr_Claim.Where(c => c.ClaimId == claimId).Select(c => c.PolicyId_.Value).FirstOrDefault();

            var rec = new Scr_PolicyAltAccount();

            SetRecordDefaultValue(ref rec);

            rec.PolicyId = policyId;
            rec.PolicyAltAccountId = -1;                // As new record
            rec.DefaultAccount = true;



            // Modification Num
            var lst = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == policyId).OrderBy(c => c.PolicyAltAccountId).ToList();
            if (lst.Count() == 0)
                rec.Modification_Num = 0;
            else {
                rec.Modification_Num = lst.FirstOrDefault().Modification_Num;
            }


            return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };

        }
        #endregion

        #region "AddNew_ePayment"
        [ValidateFormToken]
        public ActionResult ValidateAddNew_ePayment(ValidateModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>> data)
        {

            var strErr = new System.Text.StringBuilder();
            string title = Resource.msg_title_Insert_ePaymentAccount;

            var db = new RL2_Entities();
            int? policy_id = data.rec1.PolicyId;

            var alt_acct = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == policy_id).ToList();

            bool isOK = PolicyEPaymentController.ValidateRecord(data.rec1, alt_acct, ref strErr, CRUD.Create);
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = PolicyEPaymentController.DoDetectChanged(data.rec1, ref strErr);
                if (!isOK) {
                    title = Resource.msg_title_PolicyDetectChanged;
                    isDetectedChanged = true;
                }
            }

            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg1 = new
                {
                    title = title,
                    icon = (isDetectedChanged) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);


                if (isDetectedChanged) {

                    // load Updated Policy and PolicyAltAccount and then web page.

                    var pol = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        main = pol,
                        child = PolicyEPaymentController.GetDataQuery(policy_id.Value).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }


            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }


        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew_ePayment(SaveModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>> data)
        {
            bool isOK = true;
            dynamic lov_alt_accnt = null;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                int policy_id = data.rec1.PolicyId.Value;

                // Get listing from before save
                var lst_alt_acct = db.Scr_PolicyAltAccount.Where(c => c.PolicyId == data.rec1.PolicyId).ToList();

                // --------------------------------------------------------------------------------------------
                // 1) Save PolicyAltAccount New Record

                data.rec1.DefaultAccount = true;
                data.rec1.C_TransEffDate = DateTime.Today;

                // CreatedBy, Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                data.rec1.UpdatedBy = rs._UserName;
                db.Scr_PolicyAltAccount.Add(data.rec1);
                db.SaveChanges();


                // --------------------------------------------------------------------------------------------
                // 2) Save PolicyAltAccount Existing if New Record is marked as Default Account



                if (data.rec1.DefaultAccount.Value && lst_alt_acct != null) {
                    foreach (Scr_PolicyAltAccount r in lst_alt_acct.Where(c => c.DefaultAccount.Value == true)) {

                        r.DefaultAccount = false;
                        r.C_TransEffDate = DateTime.Today;
                        r.UpdatedBy = rs._UserName;

                        // Save
                        db.Entry(r).State = EntityState.Modified;
                        db.SaveChanges();

                    }

                }

                // --------------------------------------------------------------------------------------------
                // 3) Get latest ePayment Account Listing
                lov_alt_accnt = PolicyBillingController.GetPolicyAltAccount(policy_id);

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex);
            }

            // ------------------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                lov_alt_accnt = lov_alt_accnt          // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Insert_ePaymentAccount,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion
    }
}