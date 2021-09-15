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

// This is for SLM and D2C
namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy)]
    public partial class PolicyPrintInvoiceTaxInvoiceController : RapidBaseController
    {
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int policyId)
        {
            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_PolicyPrintInvoice_TaxInvoice> query = new ObjectQuery<Scr_PolicyPrintInvoice_TaxInvoice>("RL2_Entities.Scr_PolicyPrintInvoice_TaxInvoice", objContext);
            IOrderedQueryable<Scr_PolicyPrintInvoice_TaxInvoice> ioq = query.Where(c => c.PolicyId == policyId).OrderByDescending(c => c.PremiumDateFrom).ThenBy(c => c.BillingType);

            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("Selected", typeof(bool), false, true));                      // Set default Value = false if null value
            d_lst.Add(new DefaultValues("PrintedOnce", typeof(bool), false, true));                   // Set default Value = false if null value
            d_lst.Add(new DefaultValues("Selected_Prev", typeof(bool), false, true, "Selected"));     // Copy Value from Selected

            return GetQuerySubData(ioq, d_lst);
        }


        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", format=ValueFormat.LongDate},
                new dgcInfo { order=2, header=Resource.dgc_PrintInvoice, binding="Selected", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_InvoiceNumber, binding="TaxORNumber", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_PrintedOnce, binding="PrintedOnce", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_BillingType, binding="BillingType", width="175", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_BillDateFrom, binding="PremiumDateFrom", width="150", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_BillDateTo, binding="PremiumDateTo", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_Amount, binding="Amount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=9, header=Resource.dgc_TaxablePremiumAmount, binding="TaxablePremiumAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=10, header=Resource.dgc_TaxAmount, binding="TaxAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=11, header=Resource.dgc_ReconciliationDate, binding="ReconciliationDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate}


            };


            // Allow to tick Checkbox
            if (SessionManager.CheckPermission(Permission.WFC_Correspondences, CRUD.Update)) {
                var col = dgci.Where(c => c.binding == "Selected").FirstOrDefault();
                if (col != null) {
                    col.readOnly = "false";
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_PrintInvoice;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion
       

        #region "Update"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<IEnumerable<Scr_PolicyPrintInvoice_TaxInvoice>, IEnumerable<Options>> data)
        {
            bool isOK = true;
            dynamic selected = null;
            string msg = string.Empty;

            try {
                
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                int? policyId = data.rec1.Select(c => c.PolicyId).FirstOrDefault();

                var db = new RL2_Entities();
                foreach (Scr_PolicyPrintInvoice_TaxInvoice r in data.rec1.Where(c => c.Selected_Prev != c.Selected)) {
                    r.UpdatedBy = rs._UserName;
                    db.Entry(r).State = EntityState.Modified;
                    db.SaveChanges();
                }
                selected = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
                
            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex);
            }


            // ------------------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_Policy,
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