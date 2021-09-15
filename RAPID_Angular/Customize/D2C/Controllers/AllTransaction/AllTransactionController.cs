using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class AllTransactionController
    {
        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        // 2.0.6.0 (2019-3-20)   ATUM:   Premium Deducted Date => Fund Transfer Date
        #region"LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
                var policy_number = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();
                if (rs._OperatingClient.ToLower() == "bsompo" && policy_number != null) {
                    policy_number.header = Resource.dgc_CoverNoteNumber;
                }

                // 2.0.6.0 (2019-3-20)   ATUM:   Premium Deducted Date => Fund Transfer Date
                var prem_dedc_dt = dgci.Where(c => c.binding == "PremiumDeductedDate").FirstOrDefault();
                if (rs._OperatingClient.ToLower() == "atum" && prem_dedc_dt != null) {
                    prem_dedc_dt.header = Resource.dgc_FundTransferDate;
                }



                // 1.0.4.32 (2014-12-8)
                // TaxablePremiumAmount, TaxAmount
                var billing_amount = dgci.Where(c => c.binding == "BillAmount").FirstOrDefault();

                int pos = (billing_amount != null) ? billing_amount.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_TaxablePremiumAmount, binding = "TaxablePremiumAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_TaxAmount, binding = "TaxAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }
        #endregion

        #region "Customize_LoadEntity_DataField"
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            
            if (rename_lst != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
                if (rs._OperatingClient.ToLower() == "bsompo")
                    rename_lst.Add(new RenameDisplayNameModel { field = "PolicyNumber", new_display_field = Resource.lbl_CoverNoteNumber });

                // 2.0.6.0 (2019-3-20)   ATUM:   Premium Deducted Date => Fund Transfer Date
                if (rs._OperatingClient.ToLower() == "atum")
                    rename_lst.Add(new RenameDisplayNameModel { field = "PremiumDeductedDate", new_display_field = Resource.lbl_FundTransferDate });

                // 2.0.6.0 (2019-3-21)  non-ATUM: Remove  CashInCompanyAccountDate
                if (rs._OperatingClient.ToLower() != "atum") {
                    exclude_lst.Add("CashInCompanyAccountDate");
                }


            }

        }
        #endregion
    }
}