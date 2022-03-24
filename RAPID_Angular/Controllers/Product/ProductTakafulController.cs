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
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_Takaful)]
    public class ProductTakafulController : RapidBaseController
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
                ObjectQuery<Scr_Takaful> query = new ObjectQuery<Scr_Takaful>("RL2_Entities.Scr_Takaful", objContext);
                IOrderedQueryable<Scr_Takaful> ioq = query.Where(c => c.BenefitLevelId == benefitLevelId)
                                                          .OrderBy(c => c.Gender)
                                                          .ThenBy(c => c.AgeFrom)
                                                          .ThenBy(c => c.AgeTo)
                                                          .ThenBy(c => c.PolicyFrom)
                                                          .ThenBy(c => c.PolicyTo);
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
                new dgcInfo { order=1, header=Resource.dgc_Gender, binding="Gender", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_AgeFrom, binding="AgeFrom", width="200", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_AgeTo, binding="AgeTo", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_PolicyAgeFrom, binding="PolicyFrom", width="150", readOnly="true"},
                new dgcInfo { order=5, header=Resource.dgc_PolicyAgeTo, binding="PolicyTo", width="150", readOnly="true"},
                new dgcInfo { order=6, header=Resource.dgc_Tabarru_FixedAmount, binding="Tabarru_FixedAmount", width="150", readOnly="true"},
                new dgcInfo { order=7, header=Resource.dgc_Tabarru, binding="Tabarru", width="150", readOnly="true", datatype="Number", format="n2"},
                new dgcInfo { order=8, header=Resource.dgc_Wakalah_FixedAmount, binding="Wakalah_FixedAmount", width="150", readOnly="true"},
                new dgcInfo { order=9, header=Resource.dgc_Wakalah, binding="Wakalah", width="150", readOnly="true", datatype="Number", format="n2"},
                new dgcInfo { order=10, header=Resource.dgc_AdminFee, binding="AdminFee", width="150", readOnly="true", datatype="Number", format="n2"},
                new dgcInfo { order=11, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=12, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product_Takaful;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_Takaful);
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
                var rec = new Scr_Takaful();

                SetRecordDefaultValue(ref rec);

                rec.ProductId = db.Scr_Product_BenefitLevel.Where(c => c.BenefitLevelId == benefitLevelId).Select(c => c.ProductId).FirstOrDefault();

                rec.BenefitLevelId = benefitLevelId;

                rec.AgeFrom = 0;
                rec.AgeTo = 0;
                rec.PolicyFrom = 0;
                rec.PolicyTo = 0;
                rec.Tabarru = 0.0;
                rec.Tabarru_FixedAmount = false;
                rec.Wakalah = 0.0;
                rec.Wakalah_FixedAmount = false;
                rec.AdminFee = 0.0;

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
        public ActionResult AddNew(ValidateModel<Scr_Takaful, IEnumerable<Options>> data)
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

                    db.Scr_Takaful.Add(data.rec1);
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
                    title = Resource.msg_title_Insert_Takaful,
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
        public ActionResult ValidateAddNew(ValidateModel<Scr_Takaful, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Insert_Takaful,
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
        public ActionResult Update(ValidateModel<Scr_Takaful, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Update_Takaful,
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
        public ActionResult ValidateUpdate(ValidateModel<Scr_Takaful, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Update_Takaful,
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
        public ActionResult Delete(ValidateModel<Scr_Takaful, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Delete_Takaful,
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
        private bool ValidateRecord(Scr_Takaful rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();

            // Gender
            if (string.IsNullOrEmpty(rec.Gender)) {
                strErr.AppendLine(Resource.msg_msg_NullGender);
                ret = false;
            }

            // Null Age From
            if (!rec.AgeFrom.HasValue) {
                strErr.AppendLine(Resource.msg_msg_NullAgeFrom);
                ret = false;
            }

            // Null Age To
            if (!rec.AgeTo.HasValue) {
                strErr.AppendLine(Resource.msg_msg_NullAgeTo);
                ret = false;
            }

            // Null Policy From
            if (!rec.PolicyFrom.HasValue) {
                strErr.AppendLine(Resource.msg_msg_NullPolicyAgeFrom);
                ret = false;
            }
            // Null Policy To
            if (!rec.PolicyTo.HasValue) {
                strErr.AppendLine(Resource.msg_msg_NullPolicyAgeTo);
                ret = false;
            }

            // Age From should not be greater than Age To and Check whenever
            // age group overlapped
            if (rec.AgeFrom.HasValue && rec.AgeTo.HasValue && rec.PolicyFrom.HasValue && rec.PolicyTo.HasValue && !string.IsNullOrEmpty(rec.Gender)) {
                
                //Age From should not be greater than Age To
                if (Convert.ToInt32(rec.AgeFrom) >= Convert.ToInt32(rec.AgeTo)) {
                    strErr.AppendLine(Resource.msg_msg_AgeFromNotGreaterThanAgeTo);
                    ret = false;
                }

                //Policy From should not be greater than Policy To
                if (Convert.ToInt32(rec.PolicyFrom) >= Convert.ToInt32(rec.PolicyTo)) {
                    strErr.AppendLine(Resource.msg_msg_PolicyAgeFromNotGreaterThanPolicyAgeTo);
                    ret = false;
                }

                // Age Range 
                bool dup = (operation_mode == CRUD.Update) ?
                            db.Scr_Takaful.Any(c => (((rec.AgeFrom >= c.AgeFrom) && (rec.AgeFrom <= c.AgeTo)) || ((rec.AgeTo >= c.AgeFrom) && (rec.AgeTo <= c.AgeTo))) && (((rec.PolicyFrom >= c.PolicyFrom) && (rec.PolicyFrom <= c.PolicyTo)) || ((rec.PolicyTo >= c.PolicyFrom) && (rec.PolicyTo <= c.PolicyTo))) && (rec.Gender == c.Gender) && (c.BenefitLevelId == rec.BenefitLevelId) && (c.TakafulId != rec.TakafulId)) :
                            db.Scr_Takaful.Any(c => (((rec.AgeFrom >= c.AgeFrom) && (rec.AgeFrom <= c.AgeTo)) || ((rec.AgeTo >= c.AgeFrom) && (rec.AgeTo <= c.AgeTo))) && (((rec.PolicyFrom >= c.PolicyFrom) && (rec.PolicyFrom <= c.PolicyTo)) || ((rec.PolicyTo >= c.PolicyFrom) && (rec.PolicyTo <= c.PolicyTo))) && (rec.Gender == c.Gender) && (c.BenefitLevelId == rec.BenefitLevelId));
                if (dup) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedAgeRange_Takaful, rec.AgeFrom, rec.AgeTo, rec.PolicyFrom, rec.PolicyTo, rec.Gender));
                    ret = false;
                }


            }

            return ret;
        }
        #endregion
    }
}