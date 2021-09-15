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
    public partial class ProductClaimClaimSetupController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? benefitLevelId)
        {
            try {

                if (!benefitLevelId.HasValue || benefitLevelId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_ClaimSetup> query = new ObjectQuery<Scr_Product_ClaimSetup>("RL2_Entities.Scr_Product_ClaimSetup", objContext);
                IOrderedQueryable<Scr_Product_ClaimSetup> ioq = query.Where(c => c.BenefitLevelId == benefitLevelId)
                                                                     .OrderBy(c => c.BenefitType).ThenBy(c => c.ClaimBenefit).ThenBy(c => c.ClaimNature);

                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("ClaimAmountFactor", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("MaxClaim", typeof(int), 0, true));
                d_lst.Add(new DefaultValues("MaxClaim_Double", typeof(int), 0, true));
                d_lst.Add(new DefaultValues("MaxClaimPerPeriod", typeof(int), 0, true));
                d_lst.Add(new DefaultValues("MaxClaimPerPeriod_Double", typeof(int), 0, true));

                return GetQuerySubData(ioq, d_lst);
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
              new dgcInfo { order=1, header=Resource.dgc_RateType, binding="BenefitType", width="150", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_ClaimNature, binding="ClaimNature", width="150", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_ClaimBenefit, binding="ClaimBenefit", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_ClaimDesc, binding="Description", width="400", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_Amount, binding="BenefitAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
              new dgcInfo { order=6, header=Resource.dgc_ClaimAmountFactor, binding="ClaimAmountFactor", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=7, header=Resource.dgc_AllowFurtherClaim, binding="AllowFurtherClaim", width="150", readOnly="true" },
              new dgcInfo { order=8, header=Resource.dgc_MaxClaimTimes, binding="MaxClaimTimes", width="150", readOnly="true" },
              new dgcInfo { order=9, header=Resource.dgc_ClaimDoubleHospitalization, binding="DoubleHospitalization", width="150", readOnly="true" },
              new dgcInfo { order=10, header=Resource.dgc_ClaimHCPPeriod, binding="ClaimPeriod_Text", width="150", readOnly="true" },
              new dgcInfo { order=11, header=Resource.dgc_ClaimMaxClaim, binding="MaxClaim", width="150", readOnly="true" },
              new dgcInfo { order=12, header=Resource.dgc_ClaimMaxClaimPerPeriod, binding="MaxClaimPerPeriod", width="150", readOnly="true" },
              new dgcInfo { order=13, header=Resource.dgc_ClaimMaxClaim_Double, binding="MaxClaim_Double", width="150", readOnly="true" },
              new dgcInfo { order=14, header=Resource.dgc_ClaimMaxClaimPerPeriod_Double, binding="MaxClaimPerPeriod_Double", width="150", readOnly="true" },
              new dgcInfo { order=15, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=16, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = "Product_ClaimSetup_Details";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }


        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

    }
}