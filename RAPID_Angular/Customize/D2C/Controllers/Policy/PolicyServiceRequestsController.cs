using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyServiceRequestsController
    {
        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {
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