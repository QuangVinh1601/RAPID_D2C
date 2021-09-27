using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Claim, form_name2 = Permission.Claim)]
    public partial class ClaimHomeContentAddrController : RapidBaseController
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
                ObjectQuery<Scr_ClaimHomeContent> query = new ObjectQuery<Scr_ClaimHomeContent>("RL2_Entities.Scr_ClaimHomeContent", objContext);
                IQueryable<Scr_ClaimHomeContent> ioq = query.Where(c => c.ClaimId == claimId);

                var result = GetQuerySubData_SingleOrNew(ioq);
                DoEncryptTextFieldList(result);     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }
        #endregion
    }
}