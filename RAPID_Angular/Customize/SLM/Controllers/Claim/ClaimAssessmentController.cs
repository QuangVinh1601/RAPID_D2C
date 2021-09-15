using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ClaimAssessmentController
    {
        partial void Customize_ValidateRecord(Scr_ClaimAssessment rec, IEnumerable<Options> options, ref StringBuilder strErr, ref bool bWarning, ref bool ret)
        {
            // 1.4.1.333 (2017-5-5)  2 Decimals
            if (Math.Round(rec.Total_Fund.Value, 2) != Math.Round(rec.FinalAmountPayable.Value, 2)) {
                strErr.AppendLine(Resource.msg_msg_ClaimAssessment_TotalFund_NotCorrect);
                ret = false;
            }
        }
    }
}