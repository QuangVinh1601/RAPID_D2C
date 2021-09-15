using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;

namespace RAPID_Angular.Controllers
{
    public partial class ContactClaimsController
    {
        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var decline_reason = dgci.Where(c => c.binding == "DeclineReason").FirstOrDefault();
                if (decline_reason != null) {
                    decline_reason.header = Resource.dgc_ClaimNote;
                }

                // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    var policy_number = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();

                    if (rs._OperatingClient.ToLower() == "bsompo" && policy_number != null) {
                        policy_number.header = Resource.dgc_CoverNoteNumber;
                    }
                }
            }
        }
    }
}