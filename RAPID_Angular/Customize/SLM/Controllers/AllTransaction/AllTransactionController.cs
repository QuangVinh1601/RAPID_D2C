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
        #region"LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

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
    }
}