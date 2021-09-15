using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyClaimController
    {
        // 2.0.12.0 (2020-1-9)  Support Claim SubType
        #region "Customize_ValidateRecord"
        partial void Customize_ValidateRecord(StoredProcedure_SV.Claim_Insert_InputParameters rec, IEnumerable<ClaimBenefitCode> lst_benefitcode, IEnumerable<RelatedCaseGroup> lst_grp, ref StringBuilder strErr, ref bool ret)
        {
            var lv = new LOV_Entities();
            if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "ClaimNumber_ManualInput" && c.ControlValue == "1")) {
                if (string.IsNullOrEmpty(rec.InputClaimNumber)) {
                    strErr.AppendLine(Resource.msg_msg_NullClaimNumber);
                    ret = false;
                }
            }

            // 2.0.12.0 (2012-1-9)
            if (rec.ClaimBenefitId.HasValue && rec.ClaimNatureId.HasValue && rec.PolicyId.HasValue) {
                var pol = PolicyController.GetPolicy(rec.PolicyId);
                int? benefitlevel_id = lv.LOV_BenefitLevel
                                         .Where(c => c.ProductCode == pol.ProductCode && c.BenefitLevel == pol.BenefitLevel)
                                         .Select(c => c.BenefitLevelId)
                                         .FirstOrDefault();
                var db = new RL2_Entities();
                if (db.Scr_ClaimBenefitCodeInsert
                      .Any(c => c.PolicyId == rec.PolicyId && c.BenefitLevelId == benefitlevel_id &&
                                c.ClaimBenefitId == rec.ClaimBenefitId && c.ClaimNatureId == rec.ClaimNatureId &&
                                c.HasSubType.Value) && !rec.ClaimSubType.HasValue) {
                    strErr.AppendLine(Resource.msg_msg_NullClaimSubType);
                    ret = false;
                }

            }


        }
        #endregion

        // 2.1.3.0 (2021-5-5)    BSOMPO Customization
        #region "Customize_GetBenefitCode"
        partial void Customize_GetBenefitCode(RL2_Entities db, ClaimNatureBenefit rec, ref List<ClaimBenefitCode> benefitcode)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (rs._OperatingClient.ToLower() == "bsompo") {

                    var tp = new BenefitCodeParameter {
                        PolicyId = rec.policy_id,
                        BenefitLevelId = rec.benefitlevel_id,
                        InsuredTypeId = rec.insuredtype_id,
                        ClaimBenefitId = rec.claimbenefit_id,
                        ClaimNatureId = rec.claimnature_id
                    };
                    benefitcode = EfSqlQuery<BenefitCodeParameter, ClaimBenefitCode>(db, "r2_Claim_Get_BenefitCode", tp).ToList();

                }
            }
            
        }

        public partial class BenefitCodeParameter
        {
            public int? PolicyId { get; set; }
            public int? BenefitLevelId { get; set; }
            public int? InsuredTypeId { get; set; }
            public int? ClaimBenefitId { get; set; }
            public int? ClaimNatureId { get; set; }
        }
        #endregion
    }
}