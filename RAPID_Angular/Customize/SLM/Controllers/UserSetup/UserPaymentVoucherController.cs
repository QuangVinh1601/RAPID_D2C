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

namespace RAPID_Angular.Controllers
{ 
    [Permission(form_name = Permission.UserSetup)]
    public class UserPaymentVoucherController : RapidBaseController
    {
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int UserID_)
        {
            var db = new RL2_Entities();

            Scr_User_PaymentVoucher_CA ca = db.Scr_User_PaymentVoucher_CA.Where(c => c.UserId == UserID_).FirstOrDefault();
            if (ca == null) {
                ca = new Scr_User_PaymentVoucher_CA
                {
                    UserId = UserID_,
                    Creation_CONV = false,
                    Approval_CONV = false,
                    Creation_TAK = false,
                    Approval_TAK = false,
                    CRUD = "c"
                };
                SetRecordDefaultValue(ref ca);
            }

            var pv = db.Scr_User_PaymentVoucher.Where(c => c.UserId == UserID_).ToList();
            foreach(var p in pv) {
                p.PrevTypeId = p.TypeId;
            }

            var result = new UserPaymentVoucher
            {
                ca = ca,
                conv = pv.Where(c => !c.Takaful).OrderBy(c => c.TypeId).ToList(),
                tak = pv.Where(c => c.Takaful).OrderBy(c => c.TypeId).ToList()
            };

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo(bool isTakaful)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            string readOnly = (SessionManager.CheckPermission(Permission.UserSetup) && rs._Administrator) ? "false" : "true";


            var lv = new LOV_Entities();

            // SLM
            var mappingData = lv.LOV_PaymentVoucherType.OrderBy(c => c.SortOrder)
                                           .Select(c => new  MappingData { id = c.TypeId, value = c.TypeName })
                                           .ToList();



            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
               new dgcInfo { order=1, header=Resource.dgc_VoucherType, binding="TypeId", width="250", readOnly=readOnly, mappingData=mappingData},
               new dgcInfo { order=2, header=Resource.dgc_Amount, binding="Amount", width="150", readOnly=readOnly, datatype="Number", format="n2" },
            };


            // Revise Order and Width based on UserProfile
            string edit_form = "UserSetup: PaymentVoucherDataGrid: " + (isTakaful ? "TAK" : "CONV");
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.UserSetup);
            if (perm != null) {
                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });

                //// Edit
                //cxtMenus.Add(new cxtMenu()
                //{
                //    header = Resource.popup_menuEdit,
                //    action = "edit",
                //    isAllow = perm.Edit.Value
                //});
                //// Seperator
                //cxtMenus.Add(new cxtMenu() { isSeperator = true });
                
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

        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int userId, bool takaful)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // New Record
            var rec = new Scr_User_PaymentVoucher();

            SetRecordDefaultValue(ref rec);


            rec.UserId = userId;
            rec.Takaful = takaful;
            rec.Amount = 1.0;
            rec.CRUD = "c";

            var type = lv.LOV_PaymentVoucherType.FirstOrDefault();
            if (type != null) {
                rec.TypeId = type.TypeId;
                rec.TypeName = type.TypeName;
            }

          

            // Output Result
            return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };

        }
        #endregion

        #region "Update"

        [ValidateFormToken]
        public ActionResult ValidateUpdate(ValidateModel<UserPaymentVoucher, IEnumerable<Options>> data)
        {
            bool isOK = true;
            var strErr = new StringBuilder();

            // 1) Validate Record
            isOK = ValidateRecord(data.rec1.conv, ref strErr) & ValidateRecord(data.rec1.tak, ref strErr);


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PaymentVoucherPermission,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        
        [ValidateFormToken]
        public ActionResult Update(SaveModel<UserPaymentVoucher, IEnumerable<Scr_User_PaymentVoucher>> data)
        {
            bool isOK = true;
            string msg = string.Empty;

            try {

                var db = new RL2_Entities();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                if (data.rec1 != null) {

                    // ------------------------------------------------------------------------
                    // Save CA
                    if (data.rec1.ca != null) {
                        data.rec1.ca.UpdatedBy = rs._UserName;

                        if (data.rec1.ca.CRUD == "u") {
                            db.Entry(data.rec1.ca).State = EntityState.Modified;
                        }
                        else {
                            db.Scr_User_PaymentVoucher_CA.Add(data.rec1.ca);
                        }
                        db.SaveChanges();
                    }

                    // --------------------------------------------------------------------------
                    // Save PV

                    // 1) Delete
                    if (data.rec2 != null) {
                        if(data.rec2.Count() > 0) {
                            foreach(var d in data.rec2) {
                                db.Entry(d).State = EntityState.Deleted;
                            }
                            db.SaveChanges();
                        }
                    }

                    // 2) Insert/Update
                    UpdatePaymentVoucher(db, rs, data.rec1.conv);
                    UpdatePaymentVoucher(db, rs, data.rec1.tak);


                }


            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex);
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PaymentVoucherPermission,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        private void UpdatePaymentVoucher(RL2_Entities db, RapidSession rs, IEnumerable<Scr_User_PaymentVoucher> lst)
        {
            if(db != null && rs != null && lst != null) {
                if (lst.Count() > 0) {
                    foreach (var r in lst) {
                        r.UpdatedBy = rs._UserName;

                        if (r.CRUD == "u") {
                            if (r.PrevTypeId == r.TypeId) {
                                db.Entry(r).State = EntityState.Modified;
                            } else {
                                // As TypeId is changed, Delete original TypeId and insert "new" record

                                // Create "New" Record firstly.
                                var new_rec = new Scr_User_PaymentVoucher
                                {
                                    UserId = r.UserId,
                                    TypeId = r.TypeId,
                                    Takaful = r.Takaful,
                                    Amount = r.Amount,
                                    CreatedBy = r.UpdatedBy
                                };

                                // Delete original one
                                r.TypeId = r.PrevTypeId;
                                db.Entry(r).State = EntityState.Deleted;

                                // Insert new one
                                db.Scr_User_PaymentVoucher.Add(new_rec);
                            }

                        } else if (r.CRUD == "c") {
                            db.Scr_User_PaymentVoucher.Add(r);
                        }
                    }
                    db.SaveChanges();
                }
            }
        }


        #endregion


        #region "Validate Rule"

        #region "Validate Record"
        private bool ValidateRecord(IEnumerable<Scr_User_PaymentVoucher> lst, ref StringBuilder strErr)
        {
            bool ret = true;

            if(lst != null) {
                if (lst.Count() > 0) {

                    var lv = new LOV_Entities();

                    bool isTakaful = lst.FirstOrDefault().Takaful;
                    string strCompany = (isTakaful) ? Resource.str_Takaful : Resource.str_Convertional;

                    // ------------------------------------------------------------------------------------
                    // Duplicate Payment Voucher Type
                    var dup_typeid = lst.GroupBy(c => c.TypeId).Where(grp => grp.Count() > 1).Select(grp => grp.Key);
                    foreach (int r in dup_typeid) {
                        string type = lv.LOV_PaymentVoucherType.Where(c => c.TypeId == r).Select(c => c.TypeName).FirstOrDefault();
                        strErr.AppendLine(string.Format(Resource.msg_msg_Duplicate_PVTypeName, type, strCompany));
                        ret = false;
                    }

                    // -------------------------------------------------------------------------------------
                    // Amount at least 1
                    var amt_less1 = lst.Where(c => c.Amount < 1.0);
                    if (amt_less1.Count() > 0) {
                        foreach (Scr_User_PaymentVoucher r in amt_less1) {
                            string type = lv.LOV_PaymentVoucherType.Where(c => c.TypeId == r.TypeId).Select(c => c.TypeName).FirstOrDefault();
                            strErr.AppendLine(string.Format(Resource.msg_msg_PV_Amount_AtLeast1, type, strCompany));
                        }
                        ret = false;
                    }

                }
            }
            

            //  Customize_ValidateRecord(ref strErr, ref ret);          // 1.4.1.311 (2016-8-19)
            return ret;
        }

        //  partial void Customize_ValidateRecord(ref StringBuilder strErr, ref bool ret);          // 1.4.1.311 (2016-8-19)
        #endregion


        #endregion

    }
}