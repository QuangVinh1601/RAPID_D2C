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
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Benefit)]
    public partial class PolicyBenefitController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Policy_BenefitCode> query = new ObjectQuery<Scr_Policy_BenefitCode>("RL2_Entities.Scr_Policy_BenefitCode", objContext);
                //  IOrderedQueryable<Scr_Policy_BenefitCode> ioq = query.Where(c => c.PolicyId == policyId).OrderBy(c => c.BenefitType).ThenBy(c => c.BenefitCode);

                // 2.0.5.0 (2019-3-11)  District Benefit Code Record
                IOrderedQueryable<Scr_Policy_BenefitCode> ioq = query.Where(c => c.PolicyId == policyId).GroupBy(c => c.BenefitCodeId).Select(c => c.FirstOrDefault()).OrderBy(c => c.BenefitType).ThenBy(c => c.BenefitCode);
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
                new dgcInfo { order=1, header=Resource.dgc_InsuredType, binding="BenefitType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_BenefitCode, binding="BenefitCode", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Description, binding="BenefitDesc", width="350", readOnly="true" },
                //new dgcInfo { order=4, header=Resource.dgc_ProductTaxCategory, binding="ProductTaxCategory", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_MainBenefitAmount, binding="BenefitAmount", width="150", readOnly="true" , datatype="Number", format="n2"}

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Benefit;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion



    }
}