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
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_BenefitLevel)]
    public partial class ProductRefundableScheduleController : RapidBaseController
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
                ObjectQuery<Scr_Product_RefundableSchedule> query = new ObjectQuery<Scr_Product_RefundableSchedule>("RL2_Entities.Scr_Product_RefundableSchedule", objContext);
                IOrderedQueryable<Scr_Product_RefundableSchedule> ioq = query.Where(c => c.ProductId == productId).OrderBy(c => c.PaidUpFrom).ThenBy(c => c.PaidUpTo);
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
              new dgcInfo { order=1, header=Resource.dgc_PaidUpFrom, binding="PaidUpFrom", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=2, header=Resource.dgc_PaidUpTo, binding="PaidUpTo", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=3, header=Resource.dgc_ROPPercentage, binding="ROPPercent", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=4, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=5, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Product_RefundableSchedule";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_BenefitLevel);
            if (perm != null) {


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

                // New Record
                var rec = new Scr_Product_RefundableSchedule();

                SetRecordDefaultValue(ref rec);

                rec.ProductId = productId;

                rec.PaidUpFrom = 0;
                rec.PaidUpTo = 0;
                rec.ROPPercent = 0.0;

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

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(ValidateModel<Scr_Product_RefundableSchedule, IEnumerable<Options>> data)
        {

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;


            int? product_id = data.rec1.ProductId;
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);
            if (isOK) {
                try {

                    var db = new RL2_Entities();
                    db.Scr_Product_RefundableSchedule.Add(data.rec1);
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
                    title = Resource.msg_title_Insert_RefundableSchedule,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }



        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Product_RefundableSchedule, IEnumerable<Options>> data)
        {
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
                    title = Resource.msg_title_Insert_RefundableSchedule,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Update"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(ValidateModel<Scr_Product_RefundableSchedule, IEnumerable<Options>> data)
        {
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
                    if (rs != null)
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
                    title = Resource.msg_title_Update_RefundableSchedule,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }



        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Product_RefundableSchedule, IEnumerable<Options>> data)
        {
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
                    title = Resource.msg_title_Update_RefundableSchedule,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(ValidateModel<Scr_Product_RefundableSchedule, IEnumerable<Options>> data)
        {
            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;


            int? product_id = data.rec1.ProductId;
            bool isOK = true;
            try {

                var db = new RL2_Entities();

                // UpdatedBy
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null)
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
                    title = Resource.msg_title_Delete_RefundableSchedule,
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
        private bool ValidateRecord(Scr_Product_RefundableSchedule rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();

            // No Validate Rule :)

            return ret;
        }
        #endregion
    }
}