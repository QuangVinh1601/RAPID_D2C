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
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_Reinsurance)]
    public class ProductReinsuranceController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? productId)
        {
            try {

                if (!productId.HasValue || productId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var reins = db.Scr_Product_Reinsurance.Where(c => c.ProductId == productId).FirstOrDefault();

                // Convert Data
                var result = ConvertData(reins);

                foreach (ProductReinsuranceModel r in result) {
                    if (!r.ReinsuranceAdminFee.HasValue)
                        r.ReinsuranceAdminFee = 0.0;
                    if (!r.ReinsuranceCommissionRate.HasValue)
                        r.ReinsuranceCommissionRate = 0.0;
                    if (!r.ReinsurancePercent.HasValue)
                        r.ReinsurancePercent = 0.0;
                }

                DoEncryptTextFieldList(result);     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection


                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           

        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Product_Reinsurance);
            if (perm != null) {
                
                // Edit
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuEdit,
                    action = "edit",
                    isAllow = perm.Edit.Value
                });
             
            }
            return cxtMenus;
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Id, binding="ReinsurerId", width="50", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Reinsurer, binding="Reinsurer", width="150", readOnly="true"},
              new dgcInfo { order=3, header=Resource.dgc_ReinsurancePercentage, binding="ReinsurancePercent", width="200", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=4, header=Resource.dgc_ReinsuranceCommissionRate, binding="ReinsuranceCommissionRate", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=5, header=Resource.dgc_ReinsuranceAdminFee, binding="ReinsuranceAdminFee", width="150", readOnly="true", datatype="Number", format="n2" },
              new dgcInfo { order=6, header=Resource.dgc_ProductCode, binding="ReinsuranceProductCode", width="150", readOnly="true" }

            };


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Product_Reinsurance;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion


        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ProductReinsuranceModel rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            bool isOK = ValidateRecord(rec, ref strErr);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Reinsurance,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        // data.rec2 = productId
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<IEnumerable<ProductReinsuranceModel>, int> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            string msg = string.Empty;
            bool isOK = true;

            // Save
            try {
                var db = new RL2_Entities();
                var rec = db.Scr_Product_Reinsurance.Where(c => c.ProductId == data.rec2).FirstOrDefault();

                UpdateData(data.rec1, rec );

                db.Entry(rec).State = EntityState.Modified;
                db.SaveChanges();


            } catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }




            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Update_Reinsurance,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }



        #endregion

        #region "ConvertData"
        private List<ProductReinsuranceModel> ConvertData(Scr_Product_Reinsurance rec)
        {
            var items = new List<ProductReinsuranceModel>();

            // #Set 1
            items.Add(new ProductReinsuranceModel
            {
                ReinsurerId = 1,
                ProductId = rec.ProductId,
                Reinsurer = rec.Reinsurer,
                ReinsuranceAdminFee = rec.ReinsuranceAdminFee,
                ReinsuranceCommissionRate = rec.ReinsuranceCommissionRate,
                ReinsurancePercent = rec.ReinsurancePercent,
                ReinsuranceProductCode = rec.ReinsuranceProductCode
            });

            // #Set 2
            items.Add(new ProductReinsuranceModel
            {
                ReinsurerId = 2,
                ProductId = rec.ProductId,
                Reinsurer = rec.Reinsurer2,
                ReinsuranceAdminFee = rec.ReinsuranceAdminFee2,
                ReinsuranceCommissionRate = rec.ReinsuranceCommissionRate2,
                ReinsurancePercent = rec.ReinsurancePercent2,
                ReinsuranceProductCode = rec.ReinsuranceProductCode2
            });


            // #Set 3
            items.Add(new ProductReinsuranceModel
            {
                ReinsurerId = 3,
                ProductId = rec.ProductId,
                Reinsurer = rec.Reinsurer3,
                ReinsuranceAdminFee = rec.ReinsuranceAdminFee3,
                ReinsuranceCommissionRate = rec.ReinsuranceCommissionRate3,
                ReinsurancePercent = rec.ReinsurancePercent3,
                ReinsuranceProductCode = rec.ReinsuranceProductCode3
            });


            // #Set 4
            items.Add(new ProductReinsuranceModel
            {
                ReinsurerId = 4,
                ProductId = rec.ProductId,
                Reinsurer = rec.Reinsurer4,
                ReinsuranceAdminFee = rec.ReinsuranceAdminFee4,
                ReinsuranceCommissionRate = rec.ReinsuranceCommissionRate4,
                ReinsurancePercent = rec.ReinsurancePercent4,
                ReinsuranceProductCode = rec.ReinsuranceProductCode4
            });


            // #Set 5
            items.Add(new ProductReinsuranceModel
            {
                ReinsurerId = 5,
                ProductId = rec.ProductId,
                Reinsurer = rec.Reinsurer5,
                ReinsuranceAdminFee = rec.ReinsuranceAdminFee5,
                ReinsuranceCommissionRate = rec.ReinsuranceCommissionRate5,
                ReinsurancePercent = rec.ReinsurancePercent5,
                ReinsuranceProductCode = rec.ReinsuranceProductCode5
            });


            return items;
        }


        private void UpdateData(IEnumerable<ProductReinsuranceModel> items, Scr_Product_Reinsurance rec)
        {
            // #Set 1
            var r1 = items.Where(c => c.ReinsurerId == 1).FirstOrDefault();
            if (r1 != null) {
                rec.Reinsurer = r1.Reinsurer;
                rec.ReinsuranceAdminFee = r1.ReinsuranceAdminFee;
                rec.ReinsuranceCommissionRate = r1.ReinsuranceCommissionRate;
                rec.ReinsurancePercent = r1.ReinsurancePercent;
                rec.ReinsuranceProductCode = r1.ReinsuranceProductCode;
            }

            // #Set 2
            var r2 = items.Where(c => c.ReinsurerId == 2).FirstOrDefault();
            if (r2 != null) {
                rec.Reinsurer2 = r2.Reinsurer;
                rec.ReinsuranceAdminFee2 = r2.ReinsuranceAdminFee;
                rec.ReinsuranceCommissionRate2 = r2.ReinsuranceCommissionRate;
                rec.ReinsurancePercent2 = r2.ReinsurancePercent;
                rec.ReinsuranceProductCode2 = r2.ReinsuranceProductCode;
            }

            // #Set 3
            var r3 = items.Where(c => c.ReinsurerId == 3).FirstOrDefault();
            if (r3 != null) {
                rec.Reinsurer3 = r3.Reinsurer;
                rec.ReinsuranceAdminFee3 = r3.ReinsuranceAdminFee;
                rec.ReinsuranceCommissionRate3 = r3.ReinsuranceCommissionRate;
                rec.ReinsurancePercent3 = r3.ReinsurancePercent;
                rec.ReinsuranceProductCode3 = r3.ReinsuranceProductCode;
            }

            // #Set 4
            var r4 = items.Where(c => c.ReinsurerId == 4).FirstOrDefault();
            if (r4 != null) {
                rec.Reinsurer4 = r4.Reinsurer;
                rec.ReinsuranceAdminFee4 = r4.ReinsuranceAdminFee;
                rec.ReinsuranceCommissionRate4 = r4.ReinsuranceCommissionRate;
                rec.ReinsurancePercent4 = r4.ReinsurancePercent;
                rec.ReinsuranceProductCode4 = r4.ReinsuranceProductCode;
            }


            // #Set 5
            var r5 = items.Where(c => c.ReinsurerId == 5).FirstOrDefault();
            if (r5 != null) {
                rec.Reinsurer5 = r5.Reinsurer;
                rec.ReinsuranceAdminFee5 = r5.ReinsuranceAdminFee;
                rec.ReinsuranceCommissionRate5 = r5.ReinsuranceCommissionRate;
                rec.ReinsurancePercent5 = r5.ReinsurancePercent;
                rec.ReinsuranceProductCode5 = r5.ReinsuranceProductCode;
            }


            // UpdatedBy
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            rec.UpdatedBy = rs._UserName;

           
        }

        #endregion

        #region "Validation Rule"
        private bool ValidateRecord(ProductReinsuranceModel rec, ref StringBuilder strErr)
        {
            bool ret = true;

            // Other Fields should not have values if Reinsurer is empty.
            if (string.IsNullOrEmpty(rec.Reinsurer) == true) {
                ret = Validate_ReIns(rec, ref strErr);
            }
            else {
                if (string.IsNullOrEmpty(rec.Reinsurer.Trim()) == true) {
                    ret = Validate_ReIns(rec, ref strErr);
                }
            }

            return ret;
        }

        private bool Validate_ReIns(ProductReinsuranceModel rec, ref StringBuilder strErr)
        {
            bool ret = true;
            // Reinsurer Percent
            if (double.IsNaN(rec.ReinsurancePercent.Value) == false) {
                if (rec.ReinsurancePercent != 0.0) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_NotAllowReinsurancePercent));
                    ret = false;
                }
            }

            // Reinsurance Commission Rate
            if (double.IsNaN(rec.ReinsuranceCommissionRate.Value) == false) {
                if (rec.ReinsuranceCommissionRate != 0.0) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_NotAllowReinsuranceCommissionRate));
                    ret = false;
                }
            }

            // Reinsurer Admin Fee
            if (double.IsNaN(rec.ReinsuranceAdminFee.Value) == false) {
                if (rec.ReinsuranceAdminFee != 0.0) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_NotAllowReinsuranceAdminFee));
                    ret = false;
                }
            }


            // Product Code
            if (string.IsNullOrEmpty(rec.ReinsuranceProductCode) == false) {
                strErr.AppendLine(string.Format(Resource.msg_msg_NotAllowReinsuranceProductCode));
                ret = false;
            }
            return ret;
        }

        #endregion

    }
}