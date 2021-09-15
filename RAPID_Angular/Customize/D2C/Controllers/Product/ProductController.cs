using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Helper;

namespace RAPID_Angular.Controllers
{
    public partial class ProductController
    {

        partial void Customize_LoadConfig_Children(ref object children)
        {
            // ------------------------------------------------------------------------------------
            // D2C
            var prd_rfnd = new
            {
                dgc = ProductRefundableScheduleController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel),
                cxtMnu = ProductRefundableScheduleController.LoadCxtMenu()
            };

            var prd_compo = new
            {
                dgc = ProductComponentController.LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Product_BenefitLevel)
            };


            var children_d2c = new
            {
                partial_rfnd = prd_rfnd,
                partial_compo = prd_compo
            };


            children = TypeMerger.Merger.Merge(children, children_d2c);
        }

        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            if (exclude_lst != null) {
                exclude_lst.Add("ChgPlanBackdateUnpaid");
                exclude_lst.Add("PremiumWaivedTabarruContribution");
                exclude_lst.Add("AgentCode");
                exclude_lst.Add("Surrender");
            }
        }

        partial void Customize_NewRecord(ref Scr_Product rec)
        {
            if (rec != null) {
                // 1.3.3.247 (2016-2-16)   CUSTOMIZE For All Project expect SLM
                // -----------------------------------------------------------
                // 1.3.3.230 (2013-10-10)
                rec.IndividualPolicyIndicator = false;
                rec.PremiumRateProductIndicator = false;

                // 1.3.3.234 (2014-1-29)
                rec.WaitingPeriod = 0;

                // 1.1.1.39
                rec.ANPValueOfNewBusiness = new decimal(0.0);
                rec.MasterPolicyNumber = string.Empty;
                rec.AgentCode = string.Empty;
                // --------------------------------------------------------------

                rec.PremiumRoundRule = 0;
                rec.MaxNumberOfChild = 0;

            }
        }
    }
}