using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ClaimController
    {

        partial void Customize_LoadRsx(ref dynamic rsx)
        {
            dynamic rsx_c = new
            {
                popup_menuCNRSubmission = Resource.popup_menuCNRSubmission
            };
            rsx = TypeMerger.Merger.Merge(rsx, rsx_c);
        }

        // Claim Payment is totally varied per project
        partial void Customize_LoadConfig_Children(ref object children)
        {
            var clm_payment = new
            {
                perm = SessionManager.LoadPermission(Permission.Claim_Assessment, "Claim: Assessement_Payment_OFS"),
                dgc = ClaimPaymentController.LoadDgcInfo(),
                cxtMnu = ClaimPaymentController.LoadCxtMenu()
            };


            var children_slm = new
            {
                partial_pay = clm_payment,
            };

            children = TypeMerger.Merger.Merge(children, children_slm);
        }

    }
}