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
using System.Data.Entity;
using System.Reflection;
using System.Net;

namespace RAPID_Angular.Controllers
{
    // 2.1.1.0 (2020-12-22)    Change to partial class 
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact_Segmentation)]
    public partial class ContactSegmentationDataController : RapidBaseController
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
                ObjectQuery<Scr_Contact_SegmentationData> query = new ObjectQuery<Scr_Contact_SegmentationData>("RL2_Entities.Scr_Contact_SegmentationData", objContext);
                IQueryable<Scr_Contact_SegmentationData> ioq = query.Where(c => c.ContactId == contactId);

                // This is because some of them may not have record in the database and hence Create New one with default for response.
                var xd_lst = new List<DefaultValues>();
                xd_lst.Add(new DefaultValues("ContactId", typeof(int?), contactId));
                var result = GetQuerySubData_SingleOrNew(ioq, xd_lst);


                // Set default values whenvever this is new one or existing one.
                var d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("NumberChildren", typeof(int?), 0, true));                  // Set default Value = 0 if null value
                d_lst.Add(new DefaultValues("CustomerValue", typeof(int?), 0, true));                   // Set default Value = 0 if null value
                foreach (Scr_Contact_SegmentationData r in result) {
                    DoSetRecordDefaultValue(r, d_lst);
                    DoEncryptTextField(r);                                                              // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }
        #endregion


        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        #region "Update"

        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Contact_SegmentationData, Scr_Contact_ServiceRequests> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            Scr_Contact selected = null;        // 2.0.2.0 (2018-10-10)

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {
                        int? newSRId = null;
                        int contact_id = data.rec1.ContactId.Value;

                        // 1) Save Service Request (if exists)
                        if (data.rec2 != null) {

                            db.Scr_Contact_ServiceRequests.Add(data.rec2);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.ServiceRequestId != 0) {
                                newSRId = data.rec2.ServiceRequestId;
                            }
                        }

                        // 2) Save Contact Segmentation
                        // If newSRId has value , it should update this to @ServiceRequestId when save ContactSegmenation.
                        // Of course, not all version has ServiceRequestId_ value in Scr_Contact.
                        PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null && newSRId.HasValue) {
                            pi.SetValue(data.rec1, newSRId, null);
                        }
                        // Updated By 
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }

                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                        db.Entry(data.rec1).State = EntityState.Modified;
                        db.SaveChanges();

                        // 3) Get latest Contact Record refresh to MainGrid
                        selected = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                        var cnvt = new ConvertData();                                                     // 2.0.2.0 (2018-10-10)
                        cnvt.Convert_Contact(selected);

                        // Commit all Transactions
                        tx.Commit();


                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();

                    }

                }
            }



            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Contact,
                    icon =  "error",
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