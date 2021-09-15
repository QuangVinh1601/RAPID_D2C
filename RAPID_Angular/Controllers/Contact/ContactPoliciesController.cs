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
    // 2.0.5.0 (2019-3-11)   Change to Partial Public Class
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact)]
    public partial class ContactPoliciesController : RapidBaseController
    {
        // 2.0.7.0 (2019-5-27)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? contactId)
        {
            try {

                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                ContentResult result = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Contact_Policies> query = new ObjectQuery<Scr_Contact_Policies>("RL2_Entities.Scr_Contact_Policies", objContext);
                        IOrderedQueryable<Scr_Contact_Policies> ioq = query.Where(c => c.ContactId == contactId).OrderBy(c => c.PolicyNumber);
                        result = GetQuerySubData(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return result;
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
                new dgcInfo { order=1, header=Resource.dgc_RelationType, binding="RelationType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_AccountNumber, binding="AccountNum", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_PolicyHolderName, binding="PolicyHolder", width="250", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_ProductCode , binding="ProductCode", width="100", readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_EffectiveDate, binding="EffectiveDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_PolicyStatus, binding="Status", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_AccountType, binding="AccountType", width="150", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);


            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Product)) {
                var col = dgci.Where(c => c.binding == "ProductCode").FirstOrDefault();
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

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_Policies;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion



    }
}