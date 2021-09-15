using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System.Web.Http;
using System.Net;
using System.Dynamic;
using System.Text;
using System.Text.RegularExpressions;
using System.Data.Entity;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy)]
    public class PolicyEPaymentController : RapidBaseController
    {
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int policyId)
        {
            return GetQuerySubData(GetDataQuery(policyId));
        }

        static public IOrderedQueryable<Scr_PolicyAltAccount> GetDataQuery(int policyId)
        {
            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_PolicyAltAccount> query = new ObjectQuery<Scr_PolicyAltAccount>("RL2_Entities.Scr_PolicyAltAccount", objContext);
            IOrderedQueryable<Scr_PolicyAltAccount> ioq = query.Where(c => c.PolicyId == policyId).OrderBy(c => c.PolicyAltAccountId);
            return ioq;
        }

        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_DefaultAccount, binding="DefaultAccount", width="100", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_AccountHolder, binding="AccountHolder", width="250", readOnly="true"},
                new dgcInfo { order=5, header=Resource.dgc_AccountHolderId, binding="AccountHolderId", width="150", readOnly="true"},
                new dgcInfo { order=6, header=Resource.dgc_BankName, binding="BankName", width="250", readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true"},
                new dgcInfo { order=8, header=Resource.dgc_AccountNumber, binding="AccountNum", width="150", readOnly="true"},
                new dgcInfo { order=9, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=13, header=Resource.dgc_State, binding="State", width="150", readOnly="true" },
                new dgcInfo { order=14, header=Resource.dgc_Country, binding="Country", width="150", readOnly="true" },
                new dgcInfo { order=15, header=Resource.dgc_PostalCode, binding="PostCode", width="100", readOnly="true" },
                new dgcInfo { order=16, header=Resource.dgc_EmailAddress, binding="EmailAddress", width="200", readOnly="true" },
                new dgcInfo { order=17, header=Resource.dgc_HomeNum, binding="HomePhoneNo", width="150", readOnly="true" },
                new dgcInfo { order=18, header=Resource.dgc_OfficeNum, binding="WorkPhoneNo", width="150", readOnly="true" },
                new dgcInfo { order=19, header=Resource.dgc_MobileNum, binding="CellPhoneNo", width="150", readOnly="true" },
                new dgcInfo { order=20, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=21, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Revise Order and Width based on UserProfile
            string edit_form = "PolicyAltAccountDataGrid";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "AccountHolder").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy);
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
        public ActionResult NewRecord(int policyId)
        {
            var db = new RL2_Entities();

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

        #region "AddNew"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>, Scr_PolicyServiceRequest> data)
        {
            bool isOK = true;
            dynamic selected = null;           
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                int? newSRId = null;
                int policy_id = data.rec1.PolicyId.Value;

                // --------------------------------------------------------------------------------------------
                // 1) Save Service Request (if exists)
                if (data.rec3 != null) {

                    db.Scr_PolicyServiceRequest.Add(data.rec3);
                    db.SaveChanges();

                    if (data.rec3.ServiceRequestId != 0) {
                        newSRId = data.rec3.ServiceRequestId;
                    }
                }

                // --------------------------------------------------------------------------------------------
                // 2) Save PolicyAltAccount New Record

                // CreatedBy, Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                data.rec1.UpdatedBy = rs._UserName;
                db.Scr_PolicyAltAccount.Add(data.rec1);
                db.SaveChanges();


                // --------------------------------------------------------------------------------------------
                // 3) Save PolicyAltAccount Existing if New Record is marked as Default Account
                if (data.rec1.DefaultAccount.Value && data.rec2 != null) {
                    foreach (Scr_PolicyAltAccount r in data.rec2.Where(c => c.DefaultAccount.Value == true)) {

                        r.DefaultAccount = false;
                        r.C_TransEffDate = data.rec1.C_TransEffDate;
                        r.UpdatedBy = rs._UserName;

                        // Save
                        db.Entry(r).State = EntityState.Modified;
                        db.SaveChanges();

                    }

                }

                // --------------------------------------------------------------------------------------------
                // 4) Get latest Contact Record refresh to MainGrid
                selected = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();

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
                selected = selected         // Policy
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


        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>> data)
        {

            var strErr = new StringBuilder();
            string title = Resource.msg_title_Insert_ePaymentAccount;

            bool isOK = ValidateRecord(data.rec1, data.rec2,  ref strErr, CRUD.Create);
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = DoDetectChanged(data.rec1, ref strErr);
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
                    var db = new RL2_Entities();
                    int? policy_id = data.rec1.PolicyId;
                    var pol = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        main = pol,
                        child  = GetDataQuery(policy_id.Value).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }


            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Update"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>, Scr_PolicyServiceRequest> data)
        {
            bool isOK = true;
            dynamic selected = null;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                int? newSRId = null;
                int policy_id = data.rec1.PolicyId.Value;

                // --------------------------------------------------------------------------------------------
                // 1) Save Service Request (if exists)
                if (data.rec3 != null) {

                    db.Scr_PolicyServiceRequest.Add(data.rec3);
                    db.SaveChanges();

                    if (data.rec3.ServiceRequestId != 0) {
                        newSRId = data.rec3.ServiceRequestId;
                    }
                }

                // --------------------------------------------------------------------------------------------
                // 2) Save PolicyAltAccount Edited Record

                // CreatedBy, Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                data.rec1.UpdatedBy = rs._UserName;
                db.Entry(data.rec1).State = EntityState.Modified;
                db.SaveChanges();


                // --------------------------------------------------------------------------------------------
                // 3) Save PolicyAltAccount Existing if New Record is marked as Default Account
                if (data.rec1.DefaultAccount.Value && data.rec2 != null) {
                    foreach (Scr_PolicyAltAccount r in data.rec2.Where(c => c.DefaultAccount.Value == true && c.PolicyAltAccountId != data.rec1.PolicyAltAccountId)) {

                        r.DefaultAccount = false;
                        r.C_TransEffDate = data.rec1.C_TransEffDate;
                        r.UpdatedBy = rs._UserName;

                        // Save
                        db.Entry(r).State = EntityState.Modified;
                        db.SaveChanges();

                    }

                }

                // --------------------------------------------------------------------------------------------
                // 4) Get latest Contact Record refresh to MainGrid
                selected = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();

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
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_ePaymentAccount,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }



        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_PolicyAltAccount, IEnumerable<Scr_PolicyAltAccount>> data)
        {

            var strErr = new StringBuilder();
            string title = Resource.msg_title_Update_ePaymentAccount;

            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = DoDetectChanged(data.rec1, ref strErr);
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
                    var db = new RL2_Entities();
                    int? policy_id = data.rec1.PolicyId;
                    var pol = db.Scr_Policy.Where(c => c.PolicyId == policy_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        main = pol,
                        child = GetDataQuery(policy_id.Value).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }


            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        #region "Validation Rule"
        static public bool ValidateRecord(Scr_PolicyAltAccount rec, IEnumerable<Scr_PolicyAltAccount> lst,  ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            // --------------------------------------------------------------------------------------------------------------------------------------------
            // Validate Account Information
            Validate_ePaymentAccount(rec, ref strErr, ref ret);         // 1.4.1.322 (2017-1-18)


            // --------------------------------------------------------------------------------------------------------------------------------------------
            // Default Account
            switch (operation_mode) {
                case CRUD.Create:
                    bool exist_default_addnew = (lst == null) ? false : lst.Any(c => c.DefaultAccount == true);
                    if (!exist_default_addnew && !(rec.DefaultAccount == true) ) {
                        strErr.AppendLine(Resource.msg_msg_NotAllowWithoutDefaultAccount);
                        ret = false;
                    }
                    break;
                case CRUD.Update:
                    bool exist_default_update = (lst == null) ? false : lst.Any(c => c.DefaultAccount == true && c.PolicyAltAccountId != rec.PolicyAltAccountId);
                    if (!exist_default_update && !(rec.DefaultAccount == true)) {
                        strErr.AppendLine(Resource.msg_msg_NotAllowWithoutDefaultAccount);
                        ret = false;
                    }
                    break;
            }

            return ret;
        }

        // 1.4.1.322 (2017-1-18)  Set Validate_ePaymentAccount static function
        // 1.4.1.324 (2017-2-17)  Valdate NRIC
        #region "Validate_ePaymentAccount
        public static void Validate_ePaymentAccount(Scr_PolicyAltAccount rec, ref StringBuilder strErr, ref bool ret)
        {

            // -------------------------------------------------------------------------------------------------------------------------------------
            // Account Holder

            if (string.IsNullOrWhiteSpace(rec.AccountHolder)) {
                strErr.AppendLine(Resource.msg_msg_NullAccountHolder);
                ret = false;
            }


            // --------------------------------------------------------------------------------------------------------------------------------------------
            // 1.4.1.324 (2017-2-17)
            // Validate NRIC
            if (string.IsNullOrWhiteSpace(rec.AccountHolderId)) {
                strErr.AppendLine(Resource.msg_msg_NullAccountHolderId);
                ret = false;            // WC 2018-2-22 Bug Fixed
            }


            // -------------------------------------------------------------------------------------------------------------------------------------
            // Bank Name

            if (string.IsNullOrWhiteSpace(rec.BankName)) {
                strErr.AppendLine(Resource.msg_msg_NullBankName);
                ret = false;
            }


            // -------------------------------------------------------------------------------------------------------------------------------------
            // Account Type
            if (string.IsNullOrWhiteSpace(rec.AccountType)) {
                strErr.AppendLine(Resource.msg_msg_NullAccountType);
                ret = false;
            }

            // -------------------------------------------------------------------------------------------------------------------------------------
            // Account Number
            if (string.IsNullOrWhiteSpace(rec.AccountNum)) {
                strErr.AppendLine(Resource.msg_msg_NullAccountNum);
                ret = false;
            }
            else {
                // Account Number Digit Only
                if (!Regex.IsMatch(rec.AccountNum, "^[0-9]+$")) {
                    strErr.AppendLine(Resource.msg_msg_AcceptOnlyDigitAccountNum);
                    ret = false;
                }

                // Account Number Length 
                try {
                    var lv = new LOV_Entities();

                    int acc_num_ln = rec.AccountNum.Trim().Length;
                    int? bank_name_id = lv.LOV_OFSBankName.Where(c => c.LookupValue == rec.BankName).FirstOrDefault().LookupId;
                    int? acc_type_id = lv.LOV_OFSAccountType.Where(c => c.LookupValue == rec.AccountType).FirstOrDefault().LookupId;

                    if (bank_name_id.HasValue && acc_type_id.HasValue) {

                        var lst_len = lv.LOV_OFS_BankInformation.Where(c => c.BankNameId == bank_name_id && c.AccountTypeId == acc_type_id).Select(c => c.Length);
                        if (lst_len.Count() > 0) {
                            if (!lst_len.Any(c => c == acc_num_ln)) {
                                string str_lengths = Display_Lengths(lst_len.ToList());
                                strErr.AppendLine(string.Format(Resource.msg_msg_OFS_BankName_AccType_LengthValidate, rec.AccountType, rec.BankName, str_lengths));
                                ret = false;
                            }
                        }


                        // 1.4.1.329 (2017-3-20)    
                        // For Credit Number and AMEX Credit Number Validate Last Digits
                        if (ret) {
                            string cardtype_lk = lv.LOV_OFS_BankInformation.Where(c => c.BankNameId == bank_name_id && c.AccountTypeId == acc_type_id).FirstOrDefault().CardType_lk;
                            if (cardtype_lk == "IDX_CARDTYPE_CREDITCARD" || cardtype_lk == "IDX_CARDTYPE_AMEX") {
                                if (!CardNumber_Validate(rec.AccountNum)) {
                                    strErr.AppendLine(string.Format(Resource.msg_msg_Invaild_CreditCardNumber, rec.AccountNum));
                                    ret = false;
                                }
                            }
                        }


                    }
                }
                catch (Exception ex) {

                }
            }
        }

        public static string Display_Lengths(List<int?> lst)
        {
            string ret = string.Empty;
            if (lst.Count() == 1) {
                // Single Length Value 
                // For example { 12 }, display as "12"
                ret = lst.FirstOrDefault().ToString();
            }
            else if (lst.Count() > 1) {
                // Multi Length Value
                // For example { 12, 14, 15, 16 }, display as "12, 14-16"

                int min_len = lst.Min().Value;
                int max_len = lst.Max().Value;

                int min_range = min_len;
                int max_range = min_len;
                int len_range = min_len;
                foreach (int r in lst.OrderBy(c => c)) {
                    if (r == max_len) {
                        // Last number
                        if (min_range == len_range) {
                            ret = ret + min_range.ToString() + ", ";
                        }
                        else {
                            if (max_len != len_range) {
                                ret = ret + min_range.ToString() + ", " + max_len.ToString() + ", ";
                            }
                            else {
                                ret = ret + min_range.ToString() + "-" + max_len.ToString() + ", ";
                            }
                        }
                    }
                    else if (r != min_len) {
                        // Skip first number (min_len)
                        if (r > len_range) {
                            if (min_range == max_range) {
                                ret = ret + min_range.ToString() + ", ";
                            }
                            else {
                                ret = ret + min_range.ToString() + "-" + max_range.ToString() + ", ";
                            }

                            // Next Range Number
                            min_range = r;
                        }
                    }

                    max_range = r;
                    len_range = r + 1;
                }

                // Trucate str_lengths
                if (ret.Length > 2) {
                    ret = ret.Substring(0, ret.Length - 2);
                }
            }

            return ret;
        }



        // 1.4.1.329 (2017-3-20)
        #region "Credit Card Number Validation"

        // Validate Last Digit for Credit Card (Visa, Master, AMEX) that can use Luhn Algorithm
        // Reference: https://web.eecs.umich.edu/~bartlett/credit_card_number.html
        public static bool CardNumber_Validate(string digits)
        {
            return digits.All(char.IsDigit) && digits.Reverse()
                .Select(c => c - 48)
                .Select((thisNum, i) => i % 2 == 0
                    ? thisNum
                    : ((thisNum *= 2) > 9 ? thisNum - 9 : thisNum)
                ).Sum() % 10 == 0;
        }
        #endregion

        #endregion


        public static bool DoDetectChanged(Scr_PolicyAltAccount rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool isOK = true;

            var sv = new StoredProcedure_SV();
            var result = sv.PolicyAltAccount_DetectChanged(rec.PolicyAltAccountId, rec.PolicyId.Value, rec.Modification_Num.Value).ToList();
            if (result.Count > 0) {
                string updated_by = result.FirstOrDefault().UpdatedBy;
                DateTime? updated = result.FirstOrDefault().Updated; 
              
                var db = new RL2_Entities();
                var pol = db.Scr_Policy.Where(c => c.PolicyId == rec.PolicyId).FirstOrDefault();
                string err = string.Format(Resource.msg_msg_PolicyAltAccount_DetectChanged, 
                                            pol.PolicyNumber,
                                            updated_by,
                                            updated);

                strErr.AppendLine(err);
                isOK = false;
            }

            return isOK;
        }

        #endregion

    }
}