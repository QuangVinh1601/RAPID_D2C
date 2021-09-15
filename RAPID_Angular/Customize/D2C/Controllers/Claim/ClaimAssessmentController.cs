using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using static RAPID_Angular.Controllers.ClaimController;
using RAPID_Angular.Helper;

namespace RAPID_Angular.Controllers
{
    public partial class ClaimAssessmentController
    {
        // 2.1.0.0 (2020-9-21)
        // 2.1.2.0 (2021-3-18)  BSOMPO
        partial void Customize_ValidateRecord(Scr_ClaimAssessment rec, IEnumerable<Options> options, ValidateResult vr, ref bool ret)
        {
            if (vr != null) {
                // 1.2.3.98 (2012-10-2)
                // Checking "Approved Amount" not greater "Paid Amount"
                if (rec.ApprovedAmountPayable > rec.ExpectedAmountPayable) {
                    vr.strErr.AppendLine(Resource.msg_msg_ClaimAssessment_ApprovedAmount_GreaterThan_ExpectedAmountPayable);
                    ret = false;
                }

                var lv = new LOV_Entities();
                if (lv.LOV_ClaimAssessmentStatus.Any(c => c.LookupValue == rec.AssessmentStatus &&
                                                          (c.LookupKey == "IDX_CLAIMASSESSMENTSTATUS_APPROVED" ||
                                                           c.LookupKey == "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"))) {
                    // 1.2.3.98 (2012-10-2) 
                    // Checking Final Paid Amount
                    if (rec.FinalAmountPayable <= 0.0) {
                        vr.strErr.AppendLine(Resource.msg_msg_ClaimAssessment_FinalPayableAmount_GreaterThanZero);
                        ret = false;
                    }
                }

                // 2.1.2.0 (2021-3-18) BSOMPO
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient.ToLower() == "bsompo") {
                        if (lv.LOV_ClaimAssessmentStatus.Any(c => c.LookupValue == rec.AssessmentStatus &&
                                                              c.LookupKey == "IDX_CLAIMASSESSMENTSTATUS_APPROVED")) {
                            var db = new RL2_Entities();
                            var clm_bc = db.Scr_ClaimBenefitCode.Where(c => c.ClaimId == rec.ClaimId).FirstOrDefault();
                            if (clm_bc != null) {
                                string[] lst_bc = {
                                "AD", "TPD", "TPDST",  // PSV1:  AD, TPD, TPDST
                                "PD", "DIN"            // PSD2:  PD, DIN
                            };
                                if (lst_bc.Contains(clm_bc.BenefitCode)) {
                                    var tp = new ReminderAmountParam {
                                        ClaimId = rec.ClaimId
                                    };
                                    var reminder_amount = EfSqlQuery<ReminderAmountParam, ReminderAmountResult>(db, "r2_Claim_Get_ReminderAmount", tp)
                                                            .FirstOrDefault().ReminderAmount;
                                    if (rec.FinalAmountPayable > reminder_amount) {
                                        vr.strErr.AppendLine(string.Format(Resource.msg_msg_TotalClaimsAmountCannotExcessReminderAmount,
                                                            rec.FinalAmountPayable, reminder_amount));
                                        ret = false;
                                    }
                                }
                            }
                        }
                    }
                }
                
            }

        }
    }
}