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
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_TransactionCharges)]
    public class ProductTransactionChargesController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? paymentMethodId)
        {
            try {
                if (!paymentMethodId.HasValue || paymentMethodId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_TransactionCharges> query = new ObjectQuery<Scr_Product_TransactionCharges>("RL2_Entities.Scr_Product_TransactionCharges", objContext);
                IOrderedQueryable<Scr_Product_TransactionCharges> ioq = query.Where(c => c.PaymentMethodId == paymentMethodId).OrderBy(c => c.ChargeType);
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
              new dgcInfo { order=1, header=Resource.dgc_ChargeType, binding="ChargeType", width="150", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_PolicyAgeFrom, binding="AgeFrom", width="200", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_PolicyAgeTo, binding="AgeTo", width="150", readOnly="true" },
              new dgcInfo { order=4, header=Resource.dgc_FixedAmount, binding="FixedAmount", width="150", readOnly="true" },
              new dgcInfo { order=5, header=Resource.dgc_AmountPercentage, binding="Amount", width="150", readOnly="true", datatype="Number", format="n3" },
              new dgcInfo { order=6, header=Resource.dgc_PaidOn, binding="PaidOn", width="150", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=8, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product_TransactionCharges;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_TransactionCharges);
            if (perm != null) {

                //// Copy
                //cxtMenus.Add(new cxtMenu()
                //{
                //    header = Resource.popup_menuCopy,
                //    action = "copy",
                //    isAllow = perm.Add.Value
                //});

                //// Seperator
                //cxtMenus.Add(new cxtMenu() { isSeperator = true });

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
        public ActionResult NewRecord(int? paymentMethodId)
        {
            try {
                if (!paymentMethodId.HasValue || paymentMethodId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                
                var db = new RL2_Entities();

                // New Record
                var rec = new Scr_Product_TransactionCharges();

                SetRecordDefaultValue(ref rec);

                rec.PaymentMethodId = paymentMethodId;

                // 1.0.4.24
                // Initialize all numerical field as zero in order to prevent from error.
                rec.AgeFrom = 0;
                rec.AgeTo = 0;
                rec.Amount = 0.0;
                rec.FixedAmount = false;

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
        public ActionResult AddNew(ValidateModel<Scr_Product_TransactionCharges, IEnumerable<Options>> data)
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


                    int? product_id = db.Scr_Product_PaymentMethod
                                        .Where(c => c.PaymentMethodId == data.rec1.PaymentMethodId)
                                        .Select(c => c.ProductId).FirstOrDefault();


                    db.Scr_Product_TransactionCharges.Add(data.rec1);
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
                    title = Resource.msg_title_Insert_TransactionCharge,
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
        public ActionResult ValidateAddNew(ValidateModel<Scr_Product_TransactionCharges, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Insert_TransactionCharge,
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
        public ActionResult Update(ValidateModel<Scr_Product_TransactionCharges, IEnumerable<Options>> data)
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

                    int? product_id = db.Scr_Product_PaymentMethod
                                        .Where(c => c.PaymentMethodId == data.rec1.PaymentMethodId)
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
                    title = Resource.msg_title_Update_TransactionCharge,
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
        public ActionResult ValidateUpdate(ValidateModel<Scr_Product_TransactionCharges, IEnumerable<Options>> data)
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
                    title = Resource.msg_title_Update_TransactionCharge,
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
        public ActionResult Delete(ValidateModel<Scr_Product_TransactionCharges, IEnumerable<Options>> data)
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

                int? product_id = db.Scr_Product_PaymentMethod
                                   .Where(c => c.PaymentMethodId == data.rec1.PaymentMethodId)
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
                    title = Resource.msg_title_Delete_PaymentMethod,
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
        private bool ValidateRecord(Scr_Product_TransactionCharges rec, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var db = new RL2_Entities();

            // Transaction Charge Type
            if (string.IsNullOrEmpty(rec.ChargeType)) {
                strErr.AppendLine(Resource.msg_msg_NullChargeType);
                ret = false;
            }
            else {
                // If Commission Type, AgeFrom & AgeTo cannot be empty.
                if (isCommissionType(rec.ChargeType)) {

                    // Null Age From
                    if (rec.AgeFrom == null) {
                        strErr.AppendLine(Resource.msg_msg_NullAgeFrom);
                        ret = false;
                    }

                    // Null Age To
                    if (rec.AgeTo == null) {
                        strErr.AppendLine(Resource.msg_msg_NullAgeTo);
                        ret = false;
                    }

                    // Age From should not be greater than Age To and Check whenever
                    // age group overlapped
                    if (rec.AgeFrom != null & rec.AgeTo != null) {

                        //Age From should not be greater than Age To
                        if (Convert.ToInt32(rec.AgeFrom) >= Convert.ToInt32(rec.AgeTo)) {
                            strErr.AppendLine(Resource.msg_msg_AgeFromNotGreaterThanAgeTo);
                            ret = false;
                        }

                        // 1.3.3.247 (2016-3-10)   Fix bug validate Age Range within same Charge Type
                        // Age Range that verify for same Charge Type 
                        var lst = (operation_mode == CRUD.Update) ?
                                    db.Scr_Product_TransactionCharges.Where(c => c.PaymentMethodId == rec.PaymentMethodId && c.ChargeType == rec.ChargeType && c.TransactionChargeId != rec.TransactionChargeId) :
                                    db.Scr_Product_TransactionCharges.Where(c => c.PaymentMethodId == rec.PaymentMethodId && c.ChargeType == rec.ChargeType );

                        foreach (Scr_Product_TransactionCharges c in lst) {
                            if (!(((rec.AgeFrom < c.AgeFrom) && (rec.AgeFrom < c.AgeTo) && (rec.AgeTo < c.AgeFrom) && (rec.AgeTo < c.AgeTo)) ||
                                  ((rec.AgeFrom > c.AgeFrom) && (rec.AgeFrom > c.AgeTo) && (rec.AgeTo > c.AgeFrom) && (rec.AgeTo > c.AgeTo)))) {
                          
                                // Age Range overlap
                                strErr.AppendLine(string.Format(Resource.msg_msg_RepeatedTransactionChange_Commission, rec.AgeFrom, rec.AgeTo));
                                ret = false;
                                break;
                            }
                        }

                    }

                }
            }

            // Paid On
            if (string.IsNullOrEmpty(rec.PaidOn)) {
                strErr.AppendLine(Resource.msg_msg_NullPaidOn);
                ret = false;
            }


            return ret;
        }

        // If LookupKey doesn't contain "TRANSACTIONFEE", it should be classified as Commission Type
        private bool isCommissionType(string charge_type)
        {
            bool ret = true;
            var lv = new LOV_Entities();
            var lk = lv.LOV_ChargeType.Where(c => c.LookupValue == charge_type).Select(c => c.LookupKey).FirstOrDefault();
            if (lk != null) {
                ret = !lk.Contains("TRANSACTIONFEE");
            }
            return ret;
        }

        #endregion
    }
}