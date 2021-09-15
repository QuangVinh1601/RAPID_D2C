using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ProductController
    {
        partial void Customize_LoadConfig_Children(ref object children)
        {
            // ------------------------------------------------------------------------------------
            // SLM ??
            var prd_dacc = new
            {
                perm = SessionManager.LoadPermission(Permission.Product)
            };

            var children_slm = new
            {
                partial_dacc = prd_dacc
            };


            children = TypeMerger.Merger.Merge(children, children_slm);
        }

        partial void Customize_NewRecord(ref Scr_Product rec)
        {
            rec.ChgPlanBackdateUnpaid = false;          // 1.0.4.23 (2012-2-8)
            rec.NoClaimDiscount = false;                // 1.0.4.26 (2013-4-24)
            rec.NoClaimDiscountPercentage = 0.0;        // 1.0.4.26 (2013-4-24)
            rec.ProductTaxCategory = string.Empty;      // 1.0.4.32 (2014-12-4) 
            rec.WaitingPeriod = 0;
        }
    }
}