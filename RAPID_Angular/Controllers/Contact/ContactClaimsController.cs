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
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact)]
    public partial class ContactClaimsController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? contactId)
        {
            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact_Claims> query = new ObjectQuery<Scr_Contact_Claims>("RL2_Entities.Scr_Contact_Claims", objContext);
                IOrderedQueryable<Scr_Contact_Claims> ioq = query.Where(c => c.ContactId == contactId).OrderBy(c => c.PolicyNumber).OrderBy(c => c.ClaimNumber);
                return GetQuerySubData(ioq);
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
                new dgcInfo { order=1, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_ClaimNumber, binding="ClaimNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_ClaimReceiveDate, binding="ClaimReceiveDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=4, header=Resource.dgc_ClaimNature, binding="ClaimNature", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ClaimBenefit, binding="ClaimBenefit", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_AssessmentStatus, binding="AssessmentStatus", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_AssessmentDeclineReason, binding="DeclineReason", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_AssessmentStartDate, binding="AssessmentDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=9, header=Resource.dgc_AssessorBy, binding="Assessor", width="200", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };


            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Claim)) {
                var col = dgci.Where(c => c.binding == "ClaimNumber").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }
            if (SessionManager.CheckPermission(Permission.Policy)) {
                var col = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 1.9.2.0 (2018-4-18)

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_Claim;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 1.9.2.0 (2018-4-18)
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

    }
}