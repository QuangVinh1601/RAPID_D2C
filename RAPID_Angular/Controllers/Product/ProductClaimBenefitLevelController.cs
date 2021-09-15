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
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_BenefitLevel)]
    public class ProductClaimBenefitLevelController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? productId)
        {
            try {
                if (!productId.HasValue || productId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_BenefitLevel> query = new ObjectQuery<Scr_Product_BenefitLevel>("RL2_Entities.Scr_Product_BenefitLevel", objContext);
                IOrderedQueryable<Scr_Product_BenefitLevel> ioq = query.Where(c => c.ProductId == productId).OrderBy(c => c.Name);
                return GetQuerySubData(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_BenefitLevel, binding="Name", width="150", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_MainBenefitAmount, binding="ItemSize", width="150", readOnly="true", datatype="Number", format="n2"  },


              new dgcInfo { order=4, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=5, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Product_ClaimSetup_BL";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

    }
}