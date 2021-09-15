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
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]
    public class PolicyTakafulController : RapidBaseController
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
                ObjectQuery<Scr_PolicyTakafulAllocation> query = new ObjectQuery<Scr_PolicyTakafulAllocation>("RL2_Entities.Scr_PolicyTakafulAllocation", objContext);
                IOrderedQueryable<Scr_PolicyTakafulAllocation> ioq = query.Where(c => c.PolicyId == policyId)
                                                                           .OrderBy(c => c.RelationType)
                                                                           .ThenByDescending(c => c.CoverDateFrom)
                                                                           .ThenBy(c => c.BillingType);

                // Set default Value = 0.0 if null value
                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("GrossPremiumAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("NetPremiumAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("TabarruChargeAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("WakalahChargeAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("ParticipantAmount", typeof(double), 0.00, true));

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
                new dgcInfo { order=1, header=Resource.dgc_InsuredType, binding="RelationType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Name, binding="InsuredName", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Gender, binding="Gender", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_InsuredAge, binding="InsuredAgeAtLastAnniversary", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_LastPolicyAnniversaryDate, binding="LastPolicyAnniversaryDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=7, header=Resource.dgc_PremiumInstallmentNumber, binding="PremiumInstallmentNumber", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_CoverDateFrom, binding="CoverDateFrom", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=9, header=Resource.dgc_CoverDateTo, binding="CoverDateTo", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=10, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_PaidOn, binding="PaidOn", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=13, header=Resource.dgc_GrossPremium, binding="GrossPremiumAmount", width="150", readOnly="true", datatype="Number", format="n2"},
                new dgcInfo { order=14, header=Resource.dgc_TaxAmount, binding="TaxAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=15, header=Resource.dgc_NetPremium, binding="NetPremiumAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=16, header=Resource.dgc_TabarruAmount, binding="TabarruChargeAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=17, header=Resource.dgc_WakalahAmount, binding="WakalahChargeAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=18, header=Resource.dgc_ParticipantAmount, binding="ParticipantAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=19, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=20, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
                new dgcInfo { order=21, header=Resource.dgc_Updated, binding="Updated", width="200", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=22, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Billing + "_TakafulAllocation"; ;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion

    }
}