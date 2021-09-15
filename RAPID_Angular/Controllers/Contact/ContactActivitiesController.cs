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
    public partial class ContactActivitiesController : RapidBaseController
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
                ObjectQuery<Scr_Contact_Activities> query = new ObjectQuery<Scr_Contact_Activities>("RL2_Entities.Scr_Contact_Activities", objContext);
                IOrderedQueryable<Scr_Contact_Activities> ioq = query.Where(c => c.ContactId == contactId).OrderByDescending(c => c.Created);
                return GetQuerySubData(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        // 2.0.5.0 (2019-2-13)   Bug Fix  (Missing ExchangeDate)
        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_PolicyNumber, binding="PolicyNumber", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_ActivityType, binding="ActivityType", width="150", readOnly="true"},
                new dgcInfo { order=4, header=Resource.dgc_FieldName, binding="FieldName", width="150", readOnly="true"},
                new dgcInfo { order=5, header=Resource.dgc_OldValue, binding="OldValue", width="150", readOnly="true"},
                new dgcInfo { order=6, header=Resource.dgc_NewValue, binding="NewValue", width="150", readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_ExchangeDate, binding="ExchangeDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_CampaignName, binding="CampaignName", width="250", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_TMCode, binding="TMCode", width="300", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_CurrentPremium, binding="CurrentPremium", width="150", readOnly="true", datatype="Number", format="n2"},        // How about for null values ?
                new dgcInfo { order=12, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=13, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_Activity;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion


        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            var dgc = LoadDgcInfo();
            var result = new
            {
                dgc_CntActv = dgc
            };
            return result;
        }
        #endregion
    }
}