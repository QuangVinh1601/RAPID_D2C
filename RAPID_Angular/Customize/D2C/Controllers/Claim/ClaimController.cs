using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System.Web.Mvc;
using System.Text;
using System.Data.Entity;
using System.Diagnostics;
using System.Net;

namespace RAPID_Angular.Controllers
{
    public partial class ClaimController
    {
        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            if (exclude_lst != null) {
                exclude_lst.Add("BranchCode");
                exclude_lst.Add("BranchName");
            }

            // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
            if (rename_lst != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient.ToLower() == "bsompo")
                        rename_lst.Add(new RenameDisplayNameModel { field = "PolicyNumber", new_display_field = Resource.lbl_CoverNoteNumber });
                }
            }

        }

        // Claim Payment is totally varied per project
        partial void Customize_LoadConfig_Children(ref object children)
        {
            var clm_payment = new
            {
                perm = SessionManager.LoadPermission(Permission.Claim_Assessment, Permission.Claim_Assessment + "_Payment_Single")
            };


            var children_d2c = new
            {
                partial_pay = clm_payment,
            };

            children = TypeMerger.Merger.Merge(children, children_d2c);
        }

        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    var policy_number = dgci.Where(c => c.binding == "PolicyNumber").FirstOrDefault();

                    if (rs._OperatingClient.ToLower() == "bsompo" && policy_number != null) {
                        policy_number.header = Resource.dgc_CoverNoteNumber;
                    }
                }
            }
        }

        // 2.0.12.0 (2020-1-16)
        // 2.1.3.0  (2021-4-12)     Enhancement for BSOMPO
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        #region "GetIndemnity"
        [ValidateFormToken]
        public ActionResult GetIndemnity(int? claimId)
        {

            try {
                if (!claimId.HasValue || claimId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();

                var tp1 = new IndemnityParam {
                    ClaimId = claimId
                };
                var result = new List<IndemnityGroupResult>();
                var indms = EfSqlQuery<IndemnityParam, IndemnityResult>(db, "r2_Claim_Get_Indemnity", tp1).ToList();
                if (indms != null) {
                    var query_indm = from indm in indms
                                     group indm by new { indm.ItemDesc, indm.Item };
                    foreach (var indm_grp in query_indm.OrderBy(g => g.Key.Item)) {
                        var r = new IndemnityGroupResult {
                            Group = indm_grp.Key.ItemDesc,
                            Order = indm_grp.Key.Item
                        };
                        var items = new List<IndemnityResult>();
                        foreach (var indm in indm_grp.OrderBy(c => c.SubItem)) {
                            items.Add(indm);
                        }
                        r.Items = items;
                        result.Add(r);
                    }
                }

                var tp2 = new ReminderAmountParam {
                    ClaimId = claimId
                };
                var reminder_amount = EfSqlQuery<ReminderAmountParam, ReminderAmountResult>(db, "r2_Claim_Get_ReminderAmount", tp2)
                                        .FirstOrDefault().ReminderAmount;

                // ------------------------------------------------------------------------------------------------
                // 2.1.3.0 (2021-4-12)
                //DateTime? pol_anniversary_date = null;
                string str_pol_annv = string.Empty;
                //var rs = SessionManager.Get<RapidSession>("rapid_session");
                //if (rs != null) {
                //    if (rs._OperatingClient.ToLower() == "bsompo") {
                //        string sql = string.Format("SELECT [PolicyAnniversaryDate] FROM [Claim] where ClaimId = {0}", claimId);
                //        try {
                //            pol_anniversary_date = db.Database.SqlQuery<DateTime?>(sql).FirstOrDefault();
                //            if (pol_anniversary_date.HasValue) {
                //                str_pol_annv = string.Format("{0:d} - {1:d}", pol_anniversary_date.Value, pol_anniversary_date.Value.AddYears(1));
                //            }
                //        }
                //        catch (Exception ex) {

                //        }
                //    }
                //}


                // -----------------------------------------------------------------------------------------------
                // Output Result
                var data = new {
                    result = result,
                    reminder_amount = reminder_amount,
                    pol_anniversary_date = str_pol_annv
                };


                return new ContentResult { Content = JsonSerialization(data), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        public partial class IndemnityParam
        {
            public int? ClaimId { get; set; }
        }

        public partial class IndemnityResult
        {
            public int? TypeId { get; set; }
            public int? SubTypeId { get; set; }
            public int? Item { get; set; }
            public int? SubItem { get; set; }
            public string ItemDesc { get; set; }
            public string SubItemDesc { get; set; }
            public double? Amount { get; set; }
            public bool? IsPercentage { get; set; }
            public bool? IsSelected { get; set; } 
            public bool? IsSelected_Prev { get; set; }

        }

        public partial class IndemnityGroupResult
        {
            public string Group { get; set; }
            public int? Order { get; set; }
            public IEnumerable<IndemnityResult> Items { get; set; }
        }

        public partial class ReminderAmountParam
        {
            public int? ClaimId { get; set; }
        }

        public partial class ReminderAmountResult
        {
            public double? ReminderAmount { get; set; }
        }

        #endregion

        // 2.0.12.0 (2020-2-25)
        #region "GetIndemnity_TreeView"
        //[ValidateFormToken]
        //public ActionResult ConvertIndemnity(IEnumerable<IndemnityGroupResult> result)
        //{
        //    // -----------------------------------------------------------------------------------------------
        //    // Output Result
        //    var data = new {
        //        treeview = (result != null) ? Convert_Indemnity_TreeView(result.ToList()) : new List<treeviewItem>()
        //    };

        //    return new ContentResult { Content = JsonSerialization(data), ContentType = "application/json" };
        //}

        //private List<treeviewItem> Convert_Indemnity_TreeView(List<IndemnityGroupResult> lst)
        //{
        //    var treeview = new List<treeviewItem>();
        //    if (lst != null) {
        //        foreach (var hd in lst.Where(c => c.Items.Any(d => d.IsSelected.Value)).OrderBy(c => c.Order)) {

        //            var items = new List<treeviewItem>();
        //            var twi = new treeviewItem {
        //                header = string.Format(Resource.tvi_ClaimIndemnity_Item, hd.Order, hd.Group),
        //                items = items
        //            };

        //            foreach (var itm in hd.Items.Where(c => c.IsSelected.Value).OrderBy(c => c.SubItem)) {
        //                var sub_twi = new treeviewItem {
        //                    header = (itm.IsPercentage.Value) ?
        //                            string.Format(Resource.tvi_ClaimIndemnity_SubItem_Percentage, itm.SubItemDesc, itm.Amount) :
        //                            string.Format(Resource.tvi_ClaimIndemnity_SubItem, itm.SubItemDesc, itm.Amount)
        //                };
        //                items.Add(sub_twi);
        //            }

        //            treeview.Add(twi);
        //        }
        //    }
        //    return treeview;
        //}

        #endregion

        // 2.0.12.0 (2020-2-4)
        #region "ValidateIndemnity"
        [ValidateFormToken]
        public ActionResult ValidateIndemnity(ValidateModel<Scr_ClaimDetails, IEnumerable<IndemnityGroupResult>> data)
        {
            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            var strErr = new StringBuilder();

            if (data.rec2 != null) {
                // Select More than one item per section
                if (isOK) {
                    var sel_more = data.rec2.Where(c => c.Items.Where(d => d.IsSelected.Value).Count() > 1);
                    if (sel_more.Count() > 0) {
                        isOK = false;
                        strErr.AppendLine(Resource.msg_msg_MoreThanOne_Indemnity_Selected);
                        foreach (var r in sel_more) {
                            strErr.AppendLine(string.Format("- {0}", r.Group));
                        }
                    }
                }
                
                // Select None
                if (isOK) {
                    int count = 0;
                    foreach(var r in data.rec2) {
                        count = count + r.Items.Count(c => c.IsSelected.Value);
                    }
                    if (count == 0) {
                        isOK = false;
                        strErr.AppendLine(Resource.msg_msg_None_Indemnity_Selected);
                    }
                }

            }

            // ---------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new {
                isOK = isOK
            };

            if (!isOK) {
                // --------------------------------------------------------------------
                dynamic dlg = new {
                    title = Resource.msg_title_Invalid_Claim,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.0.12.0 (2020-2-4)
        // 2.1.3.0  (2021-4-13)
        #region "Update_D2C"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate_D2C(ValidateModel<Scr_ClaimDetails, IEnumerable<Options>> data)
        {

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isExtra = false;
            dynamic extra_result = null;
            var strErr = new StringBuilder();

            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);

            // 2. Validate for Indemnity only
            if (isOK) {

                string form = string.Empty;
                if (data.rec2 != null) {
                    form = data.rec2.Where(c => c.key == "form").Select(c => c.value).FirstOrDefault();
                }

                var db = new RL2_Entities();
                var tp = new ReminderAmountParam {
                    ClaimId = data.rec1.ClaimId
                };
                var reminder_amount = EfSqlQuery<ReminderAmountParam, ReminderAmountResult>(db, "r2_Claim_Get_ReminderAmount", tp)
                                        .FirstOrDefault().ReminderAmount;
                if (data.rec1.TotalClaimsAmount > reminder_amount) {
                    

                    // For TPD
                    if (form == "partial_details_loss_forms") {
                        if (data.rec1.AmountPayable.HasValue) {
                            if (data.rec1.AmountPayable.Value > 0) {
                                double pct = reminder_amount.Value / data.rec1.AmountPayable.Value * 100.0;
                                strErr.AppendLine(string.Format(Resource.msg_msg_TotalClaimsAmountCannotExcessReminderAmount_TPD,
                                            data.rec1.TotalClaimsAmount,
                                            reminder_amount,
                                            pct,
                                            reminder_amount));
                                isExtra = true;
                                extra_result = new {
                                    clickAction1 = "claim:set_claim_amount_pecentage",
                                    clickOption1 = pct
                                };
                            }
                        } else {
                            strErr.AppendLine(string.Format(Resource.msg_msg_TotalClaimsAmountCannotExcessReminderAmount,
                                           data.rec1.TotalClaimsAmount, reminder_amount));
                        }
                    } else {
                        strErr.AppendLine(string.Format(Resource.msg_msg_TotalClaimsAmountCannotExcessReminderAmount,
                                            data.rec1.TotalClaimsAmount, reminder_amount));
                    }


                    isOK = false;
                }

            }



            // ---------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new {
                isOK = isOK
            };

            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new {
                    title = Resource.msg_title_Invalid_Claim,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

                if (isExtra) {
                    result = TypeMerger.Merger.Merge(result, extra_result);
                }
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update_D2C(SaveModel<Scr_ClaimDetails, IEnumerable<Options>, IEnumerable<IndemnityGroupResult>> data)
        {
            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isDetectChanged = false;
            Scr_ClaimDetails selectedDetails = null;
            Scr_Claim selected = null;
            string msg = string.Empty;
            try {
                var db = new RL2_Entities();
                var sv = new StoredProcedure_SV();

                // 1. Detect Change
                var clm = sv.ClaimDetails_DetectChanged(data.rec1.ClaimId, data.rec1.ModificationNum_.Value).FirstOrDefault();
                if (clm != null) {

                    // Get Claim Records and error message
                    isOK = false;
                    isDetectChanged = true;
                    selected = db.Scr_Claim.Where(c => c.ClaimId == data.rec1.ClaimId).FirstOrDefault();
                    selectedDetails = db.Scr_ClaimDetails.Where(c => c.ClaimId == data.rec1.ClaimId).FirstOrDefault();
                    msg = string.Format(Resource.msg_msg_Claims_DetectChanged,
                                        selected.ClaimNumber,
                                        selectedDetails.UpdateBy,
                                        selectedDetails.Updated)
                              + Resource.msg_msg_Claims_DetectChanged_Details;

                }


                // -----------------------------------------------------------------------------------
                // 2. Save Record
                if (!isDetectChanged) {
                    
                    var rs = SessionManager.Get<RapidSession>("rapid_session");

                    // Claim Indemnity Update
                    if (data.rec3 != null) {
                        foreach (var hd in data.rec3.Where(c => c.Items.Any(d => d.IsSelected != d.IsSelected_Prev))) {
                            foreach(var itm in hd.Items.Where(c => c.IsSelected != c.IsSelected_Prev)) {
                                var tp = new ClaimIndemnityUpdateParam {
                                    ClaimId = data.rec1.ClaimId,
                                    ItemNo = itm.Item,
                                    SubItemNo = itm.SubItem,
                                    IsSelected = itm.IsSelected,
                                    UpdatedById = rs._UserId 
                                };
                                EfSqlCommand(db, "r2_Claim_Indemnity_Update", tp);
                            }
                        }
                    }

                    // Claim Update
                    data.rec1.UpdateBy = rs._UserName;              // Updated By 
                    SetNullStringEmpty(data.rec1);                  // 2.0.2.0 (2018-10-24)
                    db.Entry(data.rec1).State = EntityState.Modified;
                    db.SaveChanges();

                }

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
            }

            // Output Result 
            dynamic result = new {
                isOK = isOK,
                isDetectChanged = isDetectChanged
            };
            if (isDetectChanged) {
                dynamic claim = new {
                    selected = selected,
                    selectedDetails = selectedDetails
                };
                result = TypeMerger.Merger.Merge(result, claim);
            }
            if (!isOK) {
                dynamic dlg = new {
                    title = (!isDetectChanged) ? Resource.msg_title_Update_Claim : Resource.msg_title_Claims_DetectChanged,
                    icon = (!isDetectChanged) ? "error" : "warning",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        public partial class ClaimIndemnityUpdateParam {
            public int? ClaimId { get; set; }
            public int? ItemNo { get; set; }
            public int? SubItemNo { get; set; }
            public bool? IsSelected { get; set; }
            public int? UpdatedById { get; set; }
        }

        #endregion

       
        // 2.1.3.0 (2021-4-9)
        #region "Customize_LoadRsx"
        partial void Customize_LoadRsx(ref dynamic rsx)
        {
            dynamic d2c = new {
                str_ClaimIndemnity_Adj_Amount_Percentage_Note = Resource.str_ClaimIndemnity_Adj_Amount_Percentage_Note
            };
            rsx = TypeMerger.Merger.Merge(rsx, d2c);
        }
        #endregion
    }
}