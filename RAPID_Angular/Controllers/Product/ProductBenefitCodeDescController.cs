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
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_BenefitCodeDesc)]
    public partial class ProductBenefitCodeDescController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? benefitLevelId)
        {
            try {
                if (!benefitLevelId.HasValue || benefitLevelId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_BenefitCodeDesc> query = new ObjectQuery<Scr_Product_BenefitCodeDesc>("RL2_Entities.Scr_Product_BenefitCodeDesc", objContext);
                IOrderedQueryable<Scr_Product_BenefitCodeDesc> ioq = query.Where(c => c.BenefitLevelId == benefitLevelId).OrderBy(c => c.BenefitCode);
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
                new dgcInfo { order=1, header=Resource.dgc_RateType, binding="BenefitType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Indexation, binding="Indexation", width="100", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_BenefitCode, binding="BenefitCode", width="100", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Description, binding="BenefitDesc", width="250", readOnly="true"},
                new dgcInfo { order=5, header=Resource.dgc_ProductTaxCategory, binding="ProductTaxCategory", width="150", readOnly="true"},
                new dgcInfo { order=6, header=Resource.dgc_Amount, binding="BenefitAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=7, header=Resource.dgc_MaximumAmount, binding="BenefitMaximumAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=8, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=9, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product_BenefitCodeDesc;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_BenefitCodeDesc);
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
        public ActionResult NewRecord(int? benefitLevelId)
        {
            try {
                if (!benefitLevelId.HasValue || benefitLevelId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_Product_BenefitCodeDesc();

                SetRecordDefaultValue(ref rec);


                rec.BenefitLevelId = benefitLevelId;

                rec.BenefitAmount = 0.0;
                rec.BenefitMaximumAmount = 0.0;

                rec.Indexation = false;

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
        public ActionResult AddNew(ValidateModel<Scr_Product_BenefitCodeDesc, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;

            
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Create);
            if (isOK) {
                try {

                    var db = new RL2_Entities();

                    int? product_id = db.Scr_Product_BenefitLevel
                                        .Where(c => c.BenefitLevelId == data.rec1.BenefitLevelId)
                                        .Select(c => c.ProductId).FirstOrDefault();

                    db.Scr_Product_BenefitCodeDesc.Add(data.rec1);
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
                    title = Resource.msg_title_Insert_BenefitCodeDesc,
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
        public ActionResult ValidateAddNew(ValidateModel<Scr_Product_BenefitCodeDesc, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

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
                    title = Resource.msg_title_Insert_BenefitCodeDesc,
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

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(ValidateModel<Scr_Product_BenefitCodeDesc, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;
            
            bool isOK = ValidateRecord(data.rec1, data.rec2, ref strErr, CRUD.Update);
            if (isOK) {
                try {

                    var db = new RL2_Entities();

                    int? product_id = db.Scr_Product_BenefitLevel
                                        .Where(c => c.BenefitLevelId == data.rec1.BenefitLevelId)
                                        .Select(c => c.ProductId).FirstOrDefault();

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
                    title = Resource.msg_title_Update_BenefitCodeDesc,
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
        public ActionResult ValidateUpdate(ValidateModel<Scr_Product_BenefitCodeDesc, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();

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
                    title = Resource.msg_title_Update_BenefitCodeDesc,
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
        public ActionResult Delete(ValidateModel<Scr_Product_BenefitCodeDesc, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            dynamic selected = null;


            bool isOK = true;
            try {

                var db = new RL2_Entities();

                int? product_id = db.Scr_Product_BenefitLevel
                                       .Where(c => c.BenefitLevelId == data.rec1.BenefitLevelId)
                                       .Select(c => c.ProductId).FirstOrDefault();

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
                    title = Resource.msg_title_Delete_BenefitCodeDesc,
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
        private bool ValidateRecord(Scr_Product_BenefitCodeDesc rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();

            // Benefit Type
            if (string.IsNullOrEmpty(rec.BenefitType)) {
                strErr.AppendLine(Resource.msg_msg_NullBenefitType);
                ret = false;

            }

            // Benefit Code
            if (string.IsNullOrEmpty(rec.BenefitCode)) {
                strErr.AppendLine(Resource.msg_msg_NullBenefitCode);
                ret = false;
            }
            else {

                bool dup = (operation_mode == CRUD.Update) ?
                            db.Scr_Product_BenefitCodeDesc.Any(c => c.BenefitCode == rec.BenefitCode && c.BenefitType == rec.BenefitType && c.BenefitLevelId == rec.BenefitLevelId && c.BenefitCodeId != rec.BenefitCodeId) :
                            db.Scr_Product_BenefitCodeDesc.Any(c => c.BenefitCode == rec.BenefitCode && c.BenefitType == rec.BenefitType && c.BenefitLevelId == rec.BenefitLevelId);
                if (dup) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedBenefitCode, rec.BenefitCode, rec.BenefitType));
                    ret = false;
                }
            }

            // Benefit Desc
            if (string.IsNullOrEmpty(rec.BenefitDesc)) {
                strErr.AppendLine(Resource.msg_msg_NullBenefitDesc);
                ret = false;
            }

            // Benefit Amount
            if (rec.BenefitAmount > rec.BenefitMaximumAmount) {
                strErr.AppendLine(Resource.msg_msg_AmountGreaterThanMaxAmount);
                ret = false;
            }




            //// Benefit Level Code
            //if (string.IsNullOrEmpty(rec.Name)) {
            //    strErr.AppendLine(Resource.msg_msg_NullBenefitLevel);
            //    ret = false;
            //}
            //else {
            //    bool dup = (operation_mode == CRUD.Update) ?
            //                db.Scr_Product_BenefitLevel.Any(c => c.Name == rec.Name && c.ProductId == rec.ProductId && c.BenefitLevelId != rec.BenefitLevelId) :
            //                db.Scr_Product_BenefitLevel.Any(c => c.Name == rec.Name && c.ProductId == rec.ProductId);
            //    if (dup) {
            //        strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedBenefitLevel, rec.Name));
            //        ret = false;
            //    }
            //}

            //// Benefit Level Description
            //if (string.IsNullOrEmpty(rec.Description)) {
            //    strErr.AppendLine(Resource.msg_msg_NullBenefitLevelDesc);
            //    ret = false;
            //}

            //// Benefit Amount
            //if (rec.ItemSize > rec.MaxItemSize) {
            //    strErr.AppendLine(Resource.msg_msg_AmountGreaterThanMaxAmount);
            //    ret = false;
            //}

            return ret;
        }
        #endregion
    }
}