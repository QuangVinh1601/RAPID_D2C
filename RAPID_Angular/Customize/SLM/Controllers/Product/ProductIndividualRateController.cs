using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ProductIndividualRateController
    {

        partial void Customize_NewRecord(int coverageOptionId, ref Scr_Product_IndividualRate rec)
        {
            if (rec != null) {
                rec.TaxablePremiumAmount = 0.0;
                rec.TaxAmount = 0.0;
            }
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {

            if (dgci != null) {

                var tax_amount = dgci.Where(c => c.binding == "TaxAmount").FirstOrDefault();

                int pos = (tax_amount != null) ? tax_amount.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = 7, header = Resource.dgc_TaxablePremiumAmount, binding = "TaxablePremiumAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }

            }
        }
    }
}