using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;

namespace RAPID_Angular.Controllers
{
    public partial class ProductBenefitLevelController
    {
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var benefit_level = dgci.Where(c => c.binding == "Name").FirstOrDefault();

                int p1 = (benefit_level != null) ? benefit_level.order.Value  : dgci.Count;
                dgci.Insert(p1, new dgcInfo { order = 2, header = Resource.dgc_BenefitLevelType, binding = "BenefitLevelType", width = "100", readOnly = "true" });



                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }
    }
}