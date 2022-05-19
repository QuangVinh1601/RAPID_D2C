using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

                // 2.2.1.0 (2022-3-11)  EII
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._OperatingClient.ToLower() == "eii") {
                    var state = dgci.Where(c => c.binding == "State").FirstOrDefault();
                    if (state != null) {
                        state.header = Resource.dgc_Province;
                    }
                }

                // Address4 is binding to 'County' field
                var addr4 = dgci.Where(c => c.binding == "Address4").FirstOrDefault();
                if (addr4 != null) {
                    addr4.binding = "County";
                }


                // City is binding to 'Address4' field
                int pos = (addr4 != null) ? addr4.order.Value : dgci.Count;
                dgci.Insert(pos, new dgcInfo { order = pos, header = Resource.dgc_City, binding = "Address4", width = "200", readOnly = "true" });


                // 2.2.2.0 (2022-5-17)      EII
                // Remove Address3 and Address4
                if (rs._OperatingClient == "EII") {
                    var addr_3 = dgci.Where(c => c.binding == "Address3").FirstOrDefault();
                    if (addr_3 != null) {
                        dgci.Remove(addr_3);
                    }

                    var addr_4 = dgci.Where(c => c.binding == "County").FirstOrDefault();
                    if (addr_4 != null) {
                        dgci.Remove(addr_4);
                    }

                    int order = 1;
                    foreach (var r in dgci.OrderBy(c => c.order)) {
                        r.order = order;
                        order++;
                    }

                }
            }
        }
        #endregion


        // 2.2.1.0 (2022-3-14)
        public class AutoCompleteContactAddressModel 
        {
            public string filter { get; set; } = "";
            public Scr_Contact_Addresses objmodel { get; set; }

        }


        // City
        #region "LoadAutoCompleteAddress4"
        [ValidateFormToken]
        public ActionResult LoadAutoCompleteAddress4(AutoCompleteContactAddressModel data)
        {
            // 2.2.2.0 (2022-1-27)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                List<AutoCompleteRecord> result = null;

                // 2.2.1.0 (2022-3-11)  EII
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._OperatingClient.ToLower() == "eii") {
                    var db = new RL2_Entities();
                    var tp = new AutoCompleteCityParam {
                        City = data.filter
                    };
                    if (data.objmodel != null) {
                        DoDecryptTextField(data.objmodel);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        tp.Province = data.objmodel.State;
                    }
                    result = EfSqlQuery<AutoCompleteCityParam, AutoCompleteCityResult>(db, "r2_AutoComplete_City_EII", tp)
                                    .Select(c => new AutoCompleteRecord { s = c.city })
                                    .ToList();
                }
                else {
                    var lv = new LOV_Entities();
                    result = lv.LOV_City
                               .Where(c => c.LookupValue.Contains(data.filter))
                               .Select(c => c.LookupValue)
                               .Distinct()
                               .Select(c => new AutoCompleteRecord { s = c })
                               .Take(50)
                               .ToList();
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        public class AutoCompleteCityParam 
        {
            public string Province { get; set; } = "";
            public string City { get; set; }
        }

        public class AutoCompleteCityResult 
        { 
            public string city { get; set; }
        }
        #endregion

        // Post Code
        #region "LoadAutoCompletePostCode"
        [ValidateFormToken]
        public ActionResult LoadAutoCompletePostCode(AutoCompleteContactAddressModel data)
        {
            // 2.2.2.0 (2022-1-27)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                List<AutoCompleteRecord> result = null;

                // 2.2.1.0 (2022-3-11)  EII
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._OperatingClient.ToLower() == "eii") {
                    var db = new RL2_Entities();
                    var tp = new AutoCompletePostalCodeParam {
                        PostalCode = data.filter
                    };
                    if (data.objmodel != null) {
                        DoDecryptTextField(data.objmodel);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        tp.Province = data.objmodel.State;
                        tp.City = data.objmodel.Address4;
                    }
                    result = EfSqlQuery<AutoCompletePostalCodeParam, AutoCompletePostalCodeResult>(db, "r2_AutoComplete_PostCode_EII", tp)
                                    .Select(c => new AutoCompleteRecord { s = c.postal_code })
                                    .ToList();
                }
                else {
                    var lv = new LOV_Entities();
                    result = lv.LOV_ZipCode
                                   .Where(c => c.LookupValue.Contains(data.filter))
                                   .Select(c => c.LookupValue)
                                   .Distinct()
                                   .Select(c => new AutoCompleteRecord { s = c })
                                   .Take(50)
                                   .ToList();
                }

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        public class AutoCompletePostalCodeParam
        {
            public string Province { get; set; } = "";
            public string City { get; set; } = "";
            public string PostalCode { get; set; }
        }

        public class AutoCompletePostalCodeResult
        {
            public string postal_code { get; set; }
        }

        #endregion

        // Validate EII Postal Code
        #region "Validate_PostalCode_EII"

        [ValidateFormToken]
        public ActionResult Validate_PostalCode_EII(ValidatePostalCode_Params tp)
        {
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            try {
                var db = new RL2_Entities();
                var tr = EfSqlQuery<ValidatePostalCode_Params, ValidatePostalCode_Result>(db, "r2_ContactAddress_PostalCode_Validate_EII", tp).FirstOrDefault();
                var result = new {
                    result = tr.Result
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }


        public partial class ValidatePostalCode_Params 
        { 
            public string Province { get; set; }
            public string City { get; set; }
            public string PostalCode { get; set; }
        }

        public partial class ValidatePostalCode_Result 
        { 
            public string Result { get; set; }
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