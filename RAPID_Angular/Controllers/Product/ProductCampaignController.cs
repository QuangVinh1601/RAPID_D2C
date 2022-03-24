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
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_Campaign)]
    public class ProductCampaignController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? productId)
        {

            try {
                if (!productId.HasValue || productId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_Campaign> query = new ObjectQuery<Scr_Product_Campaign>("RL2_Entities.Scr_Product_Campaign", objContext);
                IOrderedQueryable<Scr_Product_Campaign> ioq = query.Where(c => c.ProductId == productId).OrderBy(c => c.StartDate);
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
              new dgcInfo { order=1, header=Resource.dgc_CampaignCode, binding="CampaignCode", width="250", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_CampaignName, binding="CampaignName", width="250", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_StartDate, binding="StartDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=4, header=Resource.dgc_EndDate, binding="EndDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=5, header=Resource.dgc_Status, binding="Status", width="150", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_DataSourceCode, binding="DataSourceCode", width="150", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=8, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product_Campaign;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_Campaign);
            if (perm != null) {

                // Copy Campaign and Campaign Question 
                var db = new RL2_Entities();
                if (db.Scr_SystemSetting.Any(c => c.Argument == "Product_CampaignQuestion" && c.ControlValue == "1")) {
                    // Copy
                    cxtMenus.Add(new cxtMenu()
                    {
                        header = Resource.popup_menuCopy,
                        action = "copy",
                        isAllow = perm.Add.Value
                    });
                    // Seperator
                    cxtMenus.Add(new cxtMenu() { isSeperator = true });

                }


                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Edit
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuEdit,
                    action = "edit",
                    isAllow = perm.Edit.Value
                });
                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuDelete,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });
            }
            return cxtMenus;
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? productId)
        {
            try {
                if (!productId.HasValue || productId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                // New Record
                var rec = new Scr_Product_Campaign();

                SetRecordDefaultValue(ref rec);

                rec.ProductId = productId;

                // Status 
                rec.Status = lv.LOV_CampaignStatus.Where(c => c.LookupKey == "IDX_CAMPAIGNSTATUS_ACTIVE").Select(c => c.LookupValue).FirstOrDefault();

                // StartDate 
                rec.StartDate = DateTime.Today;

                // End Date
                rec.EndDate = null;


                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
          

        }
        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(ValidateModel<Scr_Product_Campaign, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;


            int? product_id = data.rec1.ProductId;
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    db.Scr_Product_Campaign.Add(data.rec1);
                    db.SaveChanges();


                    selected = ProductController.GetProduct(product_id, db);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                }
                catch (Exception ex) {
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                    isOK = false;
                }
            }
           

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Insert_CampaignCode,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Product_Campaign, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            int? product_id = data.rec1.ProductId;
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Insert_CampaignCode,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Copy"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Copy(SaveModel<CopyCampaignModel, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;
            dynamic new_campaign = null;
            try {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                int new_id = sv.CopyCampaign(data.rec1.campaign_id, rs._UserId.Value);

                var db = new RL2_Entities();

                selected = db.Scr_Product
                             .Where(c => c.ProductId == data.rec1.product_id)
                             .FirstOrDefault();

                new_campaign = db.Scr_Product_Campaign
                                 .Where(c => c.CampaignId == new_id && c.ProductId == data.rec1.product_id)
                                 .FirstOrDefault();


            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                data = new
                {
                    selected = selected,
                    new_campaign = new_campaign
                },
                icon = (!isOK) ? "error" : "info",
                title = Resource.msg_title_Copy_CampaignCode,
                content = (!isOK) ? TextToHtml(msg) : Resource.msg_msg_CopyCampaignSucceed,
                button1 = Resource.btn_OK
            };

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion


        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(ValidateModel<Scr_Product_Campaign, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;


            int? product_id = data.rec1.ProductId;
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);
            if (isOK) {
                try {

                    var db = new RL2_Entities();

                    // UpdatedBy
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    data.rec1.UpdatedBy = rs._UserName;


                    db.Entry(data.rec1).State = EntityState.Modified;
                    db.SaveChanges();

                    selected = ProductController.GetProduct(product_id, db);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                }
                catch (Exception ex) {
                    strErr.AppendLine(ParseException(ex, GetMethodName()));
                    isOK = false;
                }
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Insert_CampaignCode,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Product_Campaign, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

            int? product_id = data.rec1.ProductId;
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_CampaignCode,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(ValidateModel<Scr_Product_Campaign, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;

            int? product_id = data.rec1.ProductId;
            bool isOK = true;
            try {

                var db = new RL2_Entities();

                // UpdatedBy
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                data.rec1.UpdatedBy = rs._UserName;

                db.Entry(data.rec1).State = EntityState.Deleted;
                db.SaveChanges();

                selected = ProductController.GetProduct(product_id, db);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            }
            catch (Exception ex) {
                strErr.AppendLine(ParseException(ex, GetMethodName()));
                isOK = false;
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Delete_CampaignCode,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #region "Validation Rule"
        private bool ValidateRecord(Scr_Product_Campaign rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();


            // Null Campaign Code OR Repeated Campaign Code
            if (string.IsNullOrEmpty(rec.CampaignCode)) {
                strErr.AppendLine(Resource.msg_msg_NullCampaignCode);
                ret = false;
            }
            else {
                bool dup_curr_prod = (operation_mode == CRUD.Update) ?
                                       db.Scr_Product_Campaign.Any(c => c.CampaignCode == rec.CampaignCode && c.ProductId == rec.ProductId && c.CampaignId != rec.CampaignId) :
                                       db.Scr_Product_Campaign.Any(c => c.CampaignCode == rec.CampaignCode && c.ProductId == rec.ProductId);
                if (dup_curr_prod) {
                    // Check Duplicate Campaign Code against only current product
                    strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedCampaignCode, rec.CampaignCode));
                    ret = false;
                }
                else {
                    // Check duplicate campaign Code against all products (if need)
                    string chk = db.Scr_SystemSetting.Where(c => c.Argument == "Product_CampaignDedup_AllProds").Select(c => c.ControlValue).FirstOrDefault();
                    if (chk == "1") {
                        bool dup_all_prod = (operation_mode == CRUD.Update) ?
                                     db.Scr_Product_Campaign.Any(c => c.CampaignCode == rec.CampaignCode && c.CampaignId != rec.CampaignId) :
                                     db.Scr_Product_Campaign.Any(c => c.CampaignCode == rec.CampaignCode);
                        if (dup_all_prod) {
                            strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedCampaignCodeOtherProducts, rec.CampaignCode));
                            ret = false;
                        }
                    }
                }
            }


            // Null Campaign Name
            if (string.IsNullOrEmpty(rec.CampaignName)) {
                strErr.AppendLine(Resource.msg_msg_NullCampaignName);
                ret = false;
            }

            // Start Date > EndDate
            if (rec.EndDate.HasValue) {
                if (rec.StartDate > rec.EndDate) {
                    strErr.AppendLine(Resource.msg_msg_StartDateNotGreaterThanEndDate);
                    ret = false;
                }
            }


            return ret;
        }
        #endregion

    }
}