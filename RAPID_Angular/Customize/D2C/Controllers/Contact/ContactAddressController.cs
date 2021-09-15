using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static RAPID_Angular.Helper.AutoCompleteData;

namespace RAPID_Angular.Controllers
{
    public partial class ContactAddressController
    {
        #region"LoadDgcInfo"
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                // Address4 is binding to 'County' field
                var addr4 = dgci.Where(c => c.binding == "Address4").FirstOrDefault();
                if (addr4 != null) {
                    addr4.binding = "County";
                }


                // City is binding to 'Address4' field
                int pos = (addr4 != null) ? addr4.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_City, binding = "Address4", width = "200", readOnly = "true" });

            }
        }
        #endregion

        // City
        #region "LoadAutoCompleteAddress4"
        [ValidateFormToken]
        public ActionResult LoadAutoCompleteAddress4(string filter = "")
        {

            var lv = new LOV_Entities();
            var result = lv.LOV_City
                           .Where(c => c.LookupValue.Contains(filter))
                           .Select(c => c.LookupValue)
                           .Distinct()
                           .Select(c => new AutoCompleteRecord { s = c })
                           .Take(50);

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        // 2.0.11.0 (2020-1-9)
        partial void Customize_ContactAddressValidateParameter(Scr_Contact_Addresses rec, StoredProcedure_SV.ContactAddress_Validate_Parameter par)
        {
            if(rec != null && par != null) {
                par.addr4 = rec.County;         // County => Address4
            }
        }
    }
}