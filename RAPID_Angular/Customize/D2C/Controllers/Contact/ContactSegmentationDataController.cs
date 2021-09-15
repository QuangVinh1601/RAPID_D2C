using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class ContactSegmentationDataController
    {

        // 2.1.1.0 (2020-12-22)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetOccupationClass"
        [ValidateFormToken]
        public ActionResult GetOccupationClass(string occ_cat)
        {
            try {
                var db = new RL2_Entities();

                string occ_cls = string.Empty;

                if (!string.IsNullOrWhiteSpace(occ_cat)) {
                    string sql = "select a.ReferenceCode3 ";
                    sql = sql + "from LookupList a ";
                    sql = sql + "inner join LookupListType b ";
                    sql = sql + "on a.LookupListTypeID = b.LookupListTypeID ";
                    sql = sql + "where b.LookupListTypeName = 'Occupational Category' ";
                    sql = sql + "and a.LookupVisible = 1 ";
                    sql = sql + "and a.LookupValue = '" + occ_cat + "'";

                    occ_cls = db.Database.SqlQuery<string>(sql).FirstOrDefault();
                }

                var result = new {
                    occ_cls = occ_cls
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

            
        }
        #endregion
    }
}