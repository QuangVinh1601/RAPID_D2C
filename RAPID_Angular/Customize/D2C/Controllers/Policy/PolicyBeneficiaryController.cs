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
    public partial class PolicyBeneficiaryController
    {
        // 2.0.6.0 (2019-3-21)  BSOMPO: Validate only Total % = 100 % for Beneficiary Type only
        partial void ValidatePercentage(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            if(lst != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient.ToLower() == "bsompo") {
                        // BSOMPO: Validate only Total % = 100 % for Beneficiary Type only
                        var lov = new LOV_Entities();
                        string benef = lov.LOV_BeneficiaryType.Where(c => c.LookupKey == "IDX_BENEFICIARYTYPE_BENEFICIARY").Select(c => c.BeneficiaryType).FirstOrDefault();
                        var qry = lst.Where(c => !c.TerminationDate.HasValue && c.BeneficiaryType == benef).AsEnumerable();
                        double total = qry.Sum(c => (c.Percentage.HasValue) ? c.Percentage.Value : 0.0);
                        int count = qry.Count();
                        if (total != 100.0 && count > 0) {
                            ret = false;
                            strErr.AppendLine(Resource.msg_msg_BeneficiaryNotEqualTo100_BenefType_BSOMPO);
                        }
                    }
                    else {
                        // Validate Total % regardless of Benf Type
                        var total = lst.Where(c => !c.TerminationDate.HasValue).AsEnumerable().Sum(c => (c.Percentage.HasValue) ? c.Percentage.Value : 0.0);
                        if (total != 100.0) {
                            ret = false;
                            strErr.AppendLine(Resource.msg_msg_BeneficiaryNotEqualTo100_AllTypes);
                        }
                    }
                }
            }
        }
    }
}