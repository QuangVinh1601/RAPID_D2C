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


                var prem = dgci.Where(c => c.binding == "Premium").FirstOrDefault();

                int pos1 = (prem != null) ? prem.order.Value -1 : dgci.Count;
                dgci.Insert(pos1, new dgcInfo { order = pos1, header = Resource.dgc_OccupationClass, binding = "OccupationClass", width = "150", readOnly = "true" });
                pos1 = pos1 + 1;
                dgci.Insert(pos1, new dgcInfo { order = pos1, header = Resource.dgc_Gender, binding = "Gender", width = "100", readOnly = "true" });
                pos1 = pos1 + 1;
                dgci.Insert(pos1, new dgcInfo { order = pos1, header = Resource.dgc_SmokingStatus, binding = "SmokingStatus", width = "150", readOnly = "true" });


                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }

                var tax_amount = dgci.Where(c => c.binding == "TaxAmount").FirstOrDefault();
                int pos2 = (tax_amount != null) ? tax_amount.order.Value : dgci.Count;
                dgci.Insert(pos2, new dgcInfo { order = pos2, header = Resource.dgc_TaxablePremiumAmount, binding = "TaxablePremiumAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }

            }
        }
    }
}