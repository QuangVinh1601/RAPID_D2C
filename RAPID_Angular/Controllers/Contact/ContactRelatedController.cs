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
    //[Permission(form_name = Permission.Contact_Billing)]
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact)]
    public class ContactRelatedController : RapidBaseController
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
                ObjectQuery<Scr_Contact_RelatedContacts> query = new ObjectQuery<Scr_Contact_RelatedContacts>("RL2_Entities.Scr_Contact_RelatedContacts", objContext);
                IOrderedQueryable<Scr_Contact_RelatedContacts> ioq = query.Where(c => c.ContactId == contactId).OrderBy(c => c.RelationshipType);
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
                new dgcInfo { order=1, header=Resource.dgc_RelationType, binding="RelationshipType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Name, binding="WholeName", width="300", readOnly="true"},
                new dgcInfo { order=3, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_PostalCode, binding="PostCode", width=null, readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_BirthDate, binding="BirthDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=10, header=Resource.dgc_HomeNum, binding="HomePhoneNo", width=null, readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_Status, binding="Status", width="150", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=13, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_RelatedContact;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion


    }
}