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
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_DDProcess)]
    public partial class PolicyDirectDebitProcessController : RapidBaseController
    {
        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                List<Scr_DDProcess_StagingTable> lst = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> pcQuery = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        Scr_Policy selectedPolicy = pcQuery.Where(p => p.PolicyId == policyId).FirstOrDefault();

                        ObjectQuery<Scr_DDProcess_StagingTable> query = new ObjectQuery<Scr_DDProcess_StagingTable>("RL2_Entities.Scr_DDProcess_StagingTable", objContext);
                        IOrderedQueryable<Scr_DDProcess_StagingTable> ioq = query.Where(c => c.PolicyNumber == selectedPolicy.PolicyNumber).OrderBy(c => c.Updated);

                        // Trick: Insert "PolicyId" into Record 
                        lst = GetQueryData(ioq);                   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        lst.ForEach(c => c.PolicyId = policyId);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion


        // 2.0.3.0 (2018-11-21)  Add Customization
        // 2.0.4.0 (2019-1-10)   Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                bool isOK = true;

                var pol = PolicyController.GetPolicy(policyId, false);         // 2.0.4.0 (2019-1-10)

                // Firstly check whenever allows to insert new record.
                var sv = new StoredProcedure_SV();
                var chk = sv.DDProcessCheckAllow(policyId.Value);
                if (chk != null) {
                    var chk_result = chk.ToList();
                    if (chk_result.Count > 0) {
                        isOK = Convert.ToBoolean(chk_result.FirstOrDefault().IsAllowed);
                    }
                }

                dynamic result = new {
                    isOK = isOK
                };

                if (isOK) {

                    var rec = new Scr_DDProcess_StagingTable();
                    SetRecordDefaultValue(ref rec);
                    if (pol != null) {
                        rec.PolicyId = pol.PolicyId;
                        rec.PolicyNumber = pol.PolicyNumber;
                        rec.AccountHolder = pol.AccountHolder;
                        rec.AccountHolderId = pol.AccountHolderId;
                        rec.BankCode = pol.BankCode;
                        rec.BranchCode = pol.BranchCode;
                        rec.IntegrationId = pol.IntegrationId;
                        rec.PolicyHolderName = pol.PolicyHolderName;
                        rec.ProductCode = pol.ProductCode;



                        // Copy Account Type and Account Number if current using Account Type for DD Processing
                        var lv = new LOV_Entities();
                        bool isCopiedAccNum = false;          // 2.0.3.0 (2018-11-21)
                        string setup_mthd = lv.LOV_AccountType.Where(c => c.ProductCode == pol.ProductCode &&
                                                                          c.LookupKey == pol.AccountType_LookupKey)
                                                              .Select(c => c.LookupKey_SetupMethod)
                                                              .FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(setup_mthd))
                            if (lv.LOV_DDSetupMethod.Any(c => c.LookupKey.Contains(setup_mthd))) {
                                rec.AccountType = pol.AccountType;
                                rec.AccountNumber = pol.AccountNum;
                                isCopiedAccNum = true;        // 2.0.3.0 (2018-11-21)
                            }


                        // Signature Status
                        string setupmethod_lk = lv.LOV_AccountType.Where(c => c.ProductCode == rec.ProductCode && c.AccountType == rec.AccountType)
                                                                  .Select(c => c.LookupKey_SetupMethod)
                                                                  .FirstOrDefault();
                        string signaturestatus_lk = "IDX_SIGNATURESTATUS_WAITINGFORSIGNATURE";
                        switch (setupmethod_lk) {
                            case "IDX_DDSETUPMETHOD_SIGNATUREREGISTRATION":
                                signaturestatus_lk = "IDX_SIGNATURESTATUS_WAITINGFORSIGNATURE";
                                break;
                            case "IDX_DDSETUPMETHOD_BATCH":
                                signaturestatus_lk = "IDX_SIGNATURESTATUS_WAITINGFORSENDTOBANK";
                                break;
                        }
                        rec.SignatureStatus_LookupKey = signaturestatus_lk;
                        rec.SignatureStatus = lv.LOV_SignatureStatus.Where(c => c.LookupKey == signaturestatus_lk).Select(c => c.LookupValue).FirstOrDefault();

                        // Processing Method
                        var db = new RL2_Entities();
                        rec.ProcessingMethod_Key = db.Scr_Product_PaymentMethod
                                                     .Where(c => c.AccountType == rec.AccountType && c.ProductId == pol.ProductId_)
                                                     .Select(c => c.ProcessMethod_Key)
                                                     .FirstOrDefault();

                        // 2.0.3.0 (2018-11-21)
                        Customize_NewRecord(ref rec, pol, isCopiedAccNum, db, lv);


                    }

                    DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                    // Combine result
                    dynamic data = new {
                        data = rec
                    };
                    result = TypeMerger.Merger.Merge(result, data);
                }
                else {
                    dynamic dlg = new {
                        title = Resource.msg_title_DDProcess_AddNew,
                        icon = "info",
                        content = TextToHtml(string.Format(Resource.msg_msg_NoProceedDDProcess, pol.PolicyNumber)),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);

                }

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }

      


        // 2.0.3.0 (2018-11-21)
        partial void Customize_NewRecord(ref Scr_DDProcess_StagingTable rec, Scr_Policy pol, bool isCopiedAccNum, RL2_Entities db, LOV_Entities lv);
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                    new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                    new dgcInfo { order=2, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
                    new dgcInfo { order=3, header=Resource.dgc_AccountHolder, binding="AccountHolder", width="250", readOnly="true" },
                    new dgcInfo { order=4, header=Resource.dgc_AccountHolderId, binding="AccountHolderId", width="150", readOnly="true"},
                    new dgcInfo { order=5, header=Resource.dgc_AccountNumber, binding="AccountNumber", width="150", readOnly="true" },
                    new dgcInfo { order=6, header=Resource.dgc_SignatureReceivedDate, binding="SignatureReceivedDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                    new dgcInfo { order=7, header=Resource.dgc_SignatureStatus, binding="SignatureStatus", width="175", readOnly="true" },
                    new dgcInfo { order=8, header=Resource.dgc_RejectReasonCode, binding="RejectReasonCode", width="150", readOnly="true" },
                    new dgcInfo { order=9, header=Resource.dgc_ApplicationReceivedDate, binding="ApplicationReceivedDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                    new dgcInfo { order=10, header=Resource.dgc_ApplicationReceivedUpdated, binding="ApplicationReceivedUpdated", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                    new dgcInfo { order=11, header=Resource.dgc_IssueToBankDate, binding="IssueToBankDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                    new dgcInfo { order=12, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true" },
                    new dgcInfo { order=13, header=Resource.dgc_BankCode, binding="BankCode", width="200", readOnly="true" },
                    new dgcInfo { order=14, header=Resource.dgc_BranchCode, binding="BranchCode", width="150", readOnly="true" },
                    new dgcInfo { order=15, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                    new dgcInfo { order=16, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 2.0.8.0 (2019-8-1)

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_DDProcess;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 2.0.8.0 (2019-8-1)
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_DDProcess);       // 1.9.3.0 (2018-5-14) Bugfix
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

        // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_DDProcess_StagingTable, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Combine Validate and Save Data in one function
            bool isOK = true;
            bool isSave = false;
            bool isYesNo  = false;         // 2.0.8.0 (2018-8-5)
            var strErr = new StringBuilder();

            dynamic selected = null;

            // Reminder
            var strRmdr = new StringBuilder();
            string strTitle = string.Empty;
            var options_out = new List<Options>();

            // 1. Validate Record
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);

            // 2. Vaidate Account Number
            if (isOK) {
                isOK = ValidateAccountNumber(data.rec1, data.rec2, ref strErr, CRUD.Create);
            }

            // 3. Check any reminder for the case
            bool isReminder = false;
            if (isOK) {
                isReminder = true;
                CheckReminder(data.rec1, data.rec2, ref strTitle, ref strRmdr, ref options_out, ref isOK, ref isYesNo, CRUD.Create);  // 2.0.8.0 (2019-8-5)
            }

            // 4. Save Data if no error
            if (isOK) {

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {

                        isSave = true;          // Save Stage

                        try {
                            int? policy_id = data.rec1.PolicyId;

                            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                            // a) Void Previous DDA Records
                            UpdateVoid(db, data.rec1.PolicyNumber, rs._UserId);     // 2.0.5.0 (2019-1-30)

                            // b) Insert Record

                            SetNullStringEmpty(data.rec1);                          // 2.0.2.0 (2018-10-24)
                            db.Scr_DDProcess_StagingTable.Add(data.rec1);
                            db.SaveChanges();

                            // Commit all Transactions
                            tx.Commit();


                            // c) Get Latest Policy Information
                            selected = PolicyController.GetPolicy(policy_id);       // 2.0.4.0 (2019-1-10)

                           

                        }
                        catch (Exception ex) {
                            strErr.AppendLine(ParseException(ex, GetMethodName()));
                            isOK = false;
                            isReminder = false;

                            // Rollback all transactions
                            tx.Rollback();
                        }

                    }
                }

            }



            // ------------------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                isSave = isSave
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = (isReminder) ? strTitle : Resource.msg_title_Invalid_PolicyDDA,
                    icon = (isReminder) ? "info" : "error",
                    content = (isReminder) ? TextToHtml(strRmdr.ToString()) : TextToHtml(strErr.ToString()),
                  //  button1 = Resource.btn_OK,
                    options = options_out.ToList()
                };
                result = TypeMerger.Merger.Merge(result, dlg);
                if (!isYesNo) {
                    dynamic dlg1 = new {
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg1);
                } else {
                    dynamic dlg2 = new {
                        button1 = Resource.btn_Yes,
                        clickAction1 = "policyddprocess:checkreminder:yes",
                        button2 = Resource.btn_No,
                        clickAction2 = "policyddprocess:checkreminder:no"
                    };
                    result = TypeMerger.Merger.Merge(result, dlg2);

                }

            }

            if (isSave) {
                dynamic pol = new { selected = selected};
                result = TypeMerger.Merger.Merge(result, pol);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        // 2.0.4.0 (2019-1-10)      Support Account Number Encrypt
        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_DDProcess_StagingTable, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Combine Validate and Save Data in one function
            bool isOK = true;
            bool isSave = false;
            bool isYesNo = false;       // 2.0.8.0 (2019-8-5)
            var strErr = new StringBuilder();

            dynamic selected = null;

            // Reminder
            var strRmdr = new StringBuilder();
            string strTitle = string.Empty;
            var options_out = new List<Options>();

            // 1. Validate Record
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);

            // 2. Vaidate Account Number
            if (isOK) {
                isOK = ValidateAccountNumber(data.rec1, data.rec2, ref strErr, CRUD.Update);
            }

            // 3. Check any reminder for the case
            bool isReminder = false;
            if (isOK) {
                isReminder = true;
                CheckReminder(data.rec1, data.rec2, ref strTitle, ref strRmdr, ref options_out, ref isOK, ref isYesNo, CRUD.Update);  /// 2.0.8.0 (2019-8-5)
            }

            // 4. Save Data if no error
            if (isOK) {

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        isSave = true;          // Save Stage

                        try {

                            int? policy_id = data.rec1.PolicyId;

                            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                            // a) Void Previous DDA Records
                            UpdateVoid(db, data.rec1.PolicyNumber, rs._UserId);     // 2.0.5.0 (2019-1-30)


                            // b) Save Record

                            data.rec1.UpdatedBy = rs._UserName;
                            SetNullStringEmpty(data.rec1);                          // 2.0.2.0 (2018-10-24)
                            db.Entry(data.rec1).State = EntityState.Modified;
                            db.SaveChanges();


                            // Commit all Transactions
                            tx.Commit();

                            // c) Get Latest Policy Information
                            selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)

                          
                        }
                        catch (Exception ex) {
                            strErr.AppendLine(ParseException(ex, GetMethodName()));
                            isOK = false;
                            isReminder = false;

                            // Rollback all transactions
                            tx.Rollback();
                        }
                    }
                }

            }



            // ------------------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                isSave = isSave
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = (isReminder) ? strTitle : Resource.msg_title_Invalid_PolicyDDA,
                    icon = (isReminder) ? "info" : "error",
                    content = (isReminder) ? TextToHtml(strRmdr.ToString()) : TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK,
                    options = options_out.ToList()
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            if (isSave) {
                dynamic pol = new { selected = selected };
                result = TypeMerger.Merger.Merge(result, pol);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion


        #region "Validation Rule"

        #region "ValidateRecord"
        private bool ValidateRecord(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var lv = new LOV_Entities();

            // -------------------------------------------------------------------
            // BankCode
            if (!string.IsNullOrWhiteSpace(rec.BankCode)) {
                var chk = lv.LOV_SystemConfiguration.Where(c => c.Argument == "BankCodeValidate").Select(c => c.ControlValue).FirstOrDefault();
                if (chk == "1") {
                    if (!lv.LOV_BankCode.Any(c => c.LookupValue.ToLower() == rec.BankCode.ToLower())) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_InvalidBankCode, rec.BankCode));
                        ret = false;
                    }
                }
            }

            // Customize
            Customize_ValidateRecord(rec, options, ref strErr, ref ret, operation_mode);

            return ret;
        }
        partial void Customize_ValidateRecord(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode = CRUD.Update);
        #endregion

        #region "ValidateAccountNumber"
        private bool ValidateAccountNumber(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();
            var lv = new LOV_Entities();
            var sv = new StoredProcedure_SV();

            int? prod_id = db.Scr_Policy.Where(c => c.PolicyId == rec.PolicyId).Select(c => c.ProductId_).FirstOrDefault();
            int? acctype_id = lv.LOV_AccountType_Product.Where(c => c.LookupValue == rec.AccountType).Select(c => c.LookupId).FirstOrDefault();

            var result = sv.Validate_DDProc_AccountNumber(rec.PolicyId.Value, rec.AccountNumber, prod_id.Value, acctype_id.Value, rec.BankCode, rec.BranchCode).ToList();
            if (result != null) {
                if (result.Count > 0) {
                    string err = result.FirstOrDefault().ReturnMsg;
                    if (!string.IsNullOrWhiteSpace(err)) {
                        //var new_acctype_id = result.FirstOrDefault().NewAccountId.Value;      // Detect Account Type should be changed, Support Later
                        strErr.AppendLine(err);
                        ret = false;
                    }
                  
                }
            }

            return ret;
        }
        #endregion

        #region "CheckReminder"
        // Declare as partial method, this is because this part is very different project from project.
        // After validation without error, this part is to check any reminder.
        // 2.0.8.0 (2019-8-4)
        partial void CheckReminder(Scr_DDProcess_StagingTable rec, IEnumerable<Options> options_in,
                                   ref string strTitle, ref StringBuilder strReminder,
                                   ref List<Options> options_out, ref bool ret,
                                   ref bool isYesNO,
                                   CRUD operation_mode = CRUD.Update);
        #endregion

        #endregion

        // 2.0.5.0 (2019-1-30)   Support Commit/Rollback
        #region "UpdateVoid"

        public partial class UpdateVoidParameter
        {
            public string PolicyNo { get; set; }
            public int? pUserId { get; set; }
            public bool? bUpdatePolicy { get; set; } = true;
        }

        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        private void UpdateVoid(RL2_Entities db, string policy_num, int? user_id)
        {
            var tp = new UpdateVoidParameter
            {
                PolicyNo = policy_num,
                pUserId = user_id
            };
            // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
            const string sql = "[r2_DDProcess_Update_Void] @PolicyNo = @PolicyNo_P, @pUserId = @pUserId_P, @bUpdatePolicy = @bUpdatePolicy_P";
            db.Database.ExecuteSqlCommand(sql, ConvertSQLParams(tp).ToArray());
            //EfSqlCommand(db, "r2_DDProcess_Update_Void", tp);
        }

        #endregion


    }
}


