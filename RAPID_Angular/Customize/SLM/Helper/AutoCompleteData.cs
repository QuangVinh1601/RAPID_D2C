using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;

namespace RAPID_Angular.Helper
{
    public partial class AutoCompleteData
    {
        static partial void Customize_Load(string field, string filter, LOV_Entities lv, ref IEnumerable<AutoCompleteRecord> result)
        {
            if (!string.IsNullOrWhiteSpace(field)) {
                switch (field.ToLower()) {


                    // SLM Customization 
                    case "paymentvoucherstatus":
                        result = lv.LOV_PaymentVoucherStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                    case "ofs_paymentmethod":
                        result = lv.LOV_OFSPaymentMethod.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                    case "billingtype":
                        result = lv.LOV_BillingType.Where(c => c.BillingType.Contains(filter)).Select(c => c.BillingType).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                    case "paymentvouchertype":
                        result = lv.LOV_PaymentVoucherType.Where(c => c.TypeName.Contains(filter)).Select(c => c.TypeName).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                    case "paymentvouchercreator":
                        var db1 = new RL2_Entities();
                        var creator = db1.Scr_User_PaymentVoucher_CA.Where(c => c.Creation_CONV.Value || c.Creation_TAK.Value).Select(c => c.UserId).ToList();
                        result = lv.LOV_UserName.Where(c => c.FullName.Contains(filter) && creator.Contains(c.ID)).Select(c => c.FullName).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                    case "paymentvoucherapprover":
                        var db2 = new RL2_Entities();
                        var approver = db2.Scr_User_PaymentVoucher_CA.Where(c => c.Approval_CONV.Value || c.Approval_TAK.Value).Select(c => c.UserId).ToList();
                        result = lv.LOV_UserName.Where(c => c.FullName.Contains(filter) && approver.Contains(c.ID)).Select(c => c.FullName).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;
                }
            }
        }
    }
}