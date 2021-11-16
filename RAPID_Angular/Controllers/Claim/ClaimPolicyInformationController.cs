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
using System.Reflection;
using System.Data.Entity;
using System.Net;

namespace RAPID_Angular.Controllers
{

    // 2.2.0.0 (2021-11-11)  Change public partial class
    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_Assessment)]
    public partial class ClaimPolicyInformationController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? claimId)
        {

            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                var db = new RL2_Entities();
                Scr_ClaimPolicy pol = db.Scr_ClaimPolicy.Where(c => c.ClaimId == claimId).FirstOrDefault();
                List<Scr_ClaimBenefitCode> benefit_code = db.Scr_ClaimBenefitCode.Where(c => c.ClaimId == claimId).ToList();
                DoEncryptTextField(pol);                    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var result = new {
                    pol = pol,
                    benefit_code = benefit_code
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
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
             new dgcInfo { order=1, header=Resource.dgc_BenefitCode, binding="BenefitCode", width="150", readOnly="true" },
             new dgcInfo { order=2, header=Resource.dgc_Description, binding="BenefitDesc", width="300", readOnly="true" },
             new dgcInfo { order=3, header=Resource.dgc_MainBenefitAmount, binding="BenefitAmount", width="150", readOnly="true" , datatype="Number", format="n2"}

            };

            // Revise Order and Width based on UserProfile
            string edit_form = "Claims_Code";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

       

    }


}