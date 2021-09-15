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

namespace RAPID_Angular.Controllers
{
    // ContactAML use same Permission Right as Contact
    [Permission(form_name = Permission.Contact)]
    public class ContactAMLController : RapidBaseController
    {

        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int contactId)
        {
            // Query
            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_ContactAML> query = new ObjectQuery<Scr_ContactAML>("RL2_Entities.Scr_ContactAML", objContext);
            IQueryable<Scr_ContactAML> ioq = query.Where(c => c.ContactId == contactId);

            // Default Values if new add
            List<DefaultValues> xd_lst = new List<DefaultValues>();
            xd_lst.Add(new DefaultValues("ContactId", typeof(int?), contactId));

            var result = GetQuerySubData_SingleOrNew(ioq, xd_lst);
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Update"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_ContactAML, Scr_Contact_ServiceRequests> data)
        {
            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;
            try
            {
                var db = new RL2_Entities();
                int? newSRId = null;
                int contact_id = data.rec1.ContactId.Value;

                // 1) Save Service Request (if exists)
                if (data.rec2 != null)
                {

                    db.Scr_Contact_ServiceRequests.Add(data.rec2);
                    db.SaveChanges();

                    // In some version of RaPID, after inserting Service Request, it will return new Service Request
                    // But  SLM version will not return.
                    if (data.rec2.ServiceRequestId != 0)
                    {
                        newSRId = data.rec2.ServiceRequestId;
                    }
                }

                // 2) Save Contact Attachment
                // If newSRId has value , it should update this to @ServiceRequestId when save ContactSegmenation.
                // Of course, not all version has ServiceRequestId_ value in Scr_Contact.
                PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                if (pi != null && newSRId.HasValue)
                {
                    pi.SetValue(data.rec1, newSRId, null);
                }
                // Updated By 
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null)
                {
                    data.rec1.UpdatedBy = rs._UserName;
                }


                // AddNew or Save Modified ?
                if (data.rec1.Id > 0)
                {
                    db.Entry(data.rec1).State = EntityState.Modified;
                }
                else
                {
                    db.Scr_ContactAML.Add(data.rec1);
                }
                db.SaveChanges();



                // 4) Get latest Contact Record refresh to MainGrid
                selected = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();


            }
            catch (Exception ex)
            {
                isOK = false;
                msg = ParseException(ex);
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };

            if (!isOK)
            {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Contact,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

    }


}