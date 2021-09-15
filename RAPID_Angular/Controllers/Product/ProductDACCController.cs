using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Reflection;
using System.Data.Entity;
using RAPID_Angular.Models;
using System.Collections.Generic;
using System;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Product)]
    public class ProductDACCController : RapidBaseController
    {
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int productId)
        {
            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_Product_DACC> query = new ObjectQuery<Scr_Product_DACC>("RL2_Entities.Scr_Product_DACC", objContext);
            IQueryable<Scr_Product_DACC> ioq = query.Where(c => c.ProductId == productId);

            // This is because some of them may not have record in the database and hence Create New one with default for response.
            List<DefaultValues> xd_lst = new List<DefaultValues>();
            xd_lst.Add(new DefaultValues("ProductId", typeof(int?), productId));

            var result = GetQuerySubData_SingleOrNew(ioq, xd_lst);

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Update"

        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Product_DACC, IEnumerable<Options>> data)
        {
            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;
            try {
                var db = new RL2_Entities();

                var product_id = data.rec1.ProductId;

                // 1) Save Record

       
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    data.rec1.UpdatedBy = rs._UserName;
                }


                // AddNew or Save Modified ?
                if (data.rec1.id > 0) {
                    db.Entry(data.rec1).State = EntityState.Modified;
                }
                else {
                    db.Scr_Product_DACC.Add(data.rec1);
                }
                db.SaveChanges();


             

                // 2) Get latest Product Record refresh to MainGrid
                selected = db.Scr_Product.Where(c => c.ProductId == product_id).FirstOrDefault();


            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex);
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
                    title = Resource.msg_title_Update_Product,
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