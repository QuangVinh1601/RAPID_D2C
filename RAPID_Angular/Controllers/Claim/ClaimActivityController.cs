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
using System.Reflection;
using System.Data.Entity;
using System.Net;

namespace RAPID_Angular.Controllers
{

    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim_Activity)]
    public class ClaimActivityController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? claimId)
        {
            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                // Query
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_ClaimActivity> query = new ObjectQuery<Scr_ClaimActivity>("RL2_Entities.Scr_ClaimActivity", objContext);
                IOrderedQueryable<Scr_ClaimActivity> ioq = query.Where(c => c.ClaimId == claimId).OrderByDescending(c => c.Created);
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
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_ActivityType, binding="ActivityType", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_FieldName, binding="FieldName", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_OldValue, binding="OldValue", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_NewValue, binding="NewValue", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_ExchangeDate, binding="ExchangeDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=7, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },

                new dgcInfo { order=8, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=9, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Claim_Activity;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

      
    }


}