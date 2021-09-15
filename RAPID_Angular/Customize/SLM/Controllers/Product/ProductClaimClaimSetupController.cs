using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ProductClaimClaimSetupController
    {

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {

            // 1.4.1.323 (2017-1-25)   OFS
            if (dgci != null) {

                var benefit_type = dgci.Where(c => c.binding == "BenefitType").FirstOrDefault();

                int pos = (benefit_type != null) ? benefit_type.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_PaymentVoucherType, binding = "PV_Type", width = "200", readOnly = "true" });

                pos = pos + 1;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_OFS_DACC_Seg3, binding = "OFS_DACC_Seg3", width = "150", readOnly = "true" });


                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }

            }
        }
    }
}