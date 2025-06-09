using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using static RAPID_Angular.Controllers.PolicyController;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyInsuredController
    {
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                // Relation to Policyholder
                var insured_name = dgci.Where(c => c.binding == "InsuredName").FirstOrDefault();

                int pos0 = (insured_name != null) ? insured_name.order.Value  : dgci.Count;
                dgci.Insert(pos0, new dgcInfo { order = pos0, header = Resource.dgc_RelationToPolicyholder, binding = "RelationToPolicyholder", width = "150", readOnly = "true" });


                // Taxable Prem Amount
                var net_prem = dgci.Where(c => c.binding == "NetPremium").FirstOrDefault();

                int pos1 = (net_prem != null) ? net_prem.order.Value : dgci.Count;
                dgci.Insert(pos1, new dgcInfo { order = pos1, header = Resource.dgc_TaxablePremiumAmount, binding = "TaxablePremiumAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }

        
        // 2.1.3.0 (2021-4-21)     Support Group Mode 
        //                         Change Input Parameter from IEnumerable<Scr_PolicyInsured> lst_insr, PolicyRerate_IB pol_ib, ref StringBuilder strErr, CRUD crud = CRUD.Update
        //                                                to   IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr
        // 2.3.2.0 (2025-6-7)      BSOMPO NO NEED 
        partial void Customize_Validate(ref bool isOK, IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr)
        {
            //if (isOK) {
            //    var rs = SessionManager.Get<RapidSession>("rapid_session");
            //    if (rs._OperatingClient.ToLower() == "bsompo") {
            //        if (rs != null) {
            //            // Only Change Plan to check with Validation Rule
            //            if (!pol_ib.BenefitLevel.Equals(pol_ib.BenefitLevel_Prev)) {

            //                var db = new RL2_Entities();

            //                // 1. Check Claim Sum Insured Less than 10% at current anniversary year
            //                var tp1 = new CheckClaimExcess_Parameter {
            //                    PolicyId = pol_ib.PolicyId
            //                };
            //                var clex = EfSqlQuery<CheckClaimExcess_Parameter, CheckClaimExcess_Result>(db, "r2_Policy_CheckClaimExcess", tp1).FirstOrDefault();
            //                if (clex.IsExcess.Value) {
            //                    isOK = false;
            //                    strErr.AppendLine(clex.Result);
            //                }

            //                // 2. Check whenever Benefit Level can be changed
            //                if (isOK) {
            //                    var tp2 = new CheckBL_Parameter {
            //                        PolicyId = pol_ib.PolicyId,
            //                        BenefitLevel_New = pol_ib.BenefitLevel
            //                    };
            //                    var result2 = EfSqlQuery<CheckBL_Parameter, CheckBL_Result>(db, "r2_Policy_ChangePlan_Check_BL_BSOMPO", tp2).FirstOrDefault();
            //                    if (!result2.is_ok.Value) {
            //                        isOK = false;
            //                        strErr.AppendLine(result2.err_msg);
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    //var db = new RL2_Entities();
            //    //if (db.Scr_SystemSetting.Any(c => c.Argument == "ChangePlanOption" && c.ControlValue == "1")) {

            //    //}
            //}
           
        }

    }
}