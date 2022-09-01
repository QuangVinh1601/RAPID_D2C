using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Web.Mvc;
using System.Net;
using static RAPID_Angular.Helper.AutoCompleteData;


namespace RAPID_Angular.Controllers
{
    public partial class SalesFileUploadController
    {
        #region "Customize_LoadEntity_DataField"
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {

            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (exclude_lst != null) {
                    exclude_lst.Add("XReferencePolicyNumber");
                    exclude_lst.Add("OfficeCode");
                    exclude_lst.Add("eFulfillmentIndicator");

                    exclude_lst.Add("DecQ09Answer");
                    exclude_lst.Add("DecQ10Answer");

                    exclude_lst.Add("ResponderId");
                    exclude_lst.Add("SOBCode");
                    exclude_lst.Add("SOBBranchCode");
                    exclude_lst.Add("SOBBranchName");
                    exclude_lst.Add("CIFNumber");
                    exclude_lst.Add("ClientNumber");

                    exclude_lst.Add("BusinessMarketCode");


                    if (rs._OperatingClient != "D2C" || rs._OperatingClient != "EII") {
                        exclude_lst.Add("AddressType2");
                        exclude_lst.Add("Address1Type2");
                        exclude_lst.Add("Address2Type2");
                        exclude_lst.Add("Address3Type2");
                        exclude_lst.Add("Address4Type2");
                        exclude_lst.Add("PostcodeType2");
                        exclude_lst.Add("AddressStateType2");
                        exclude_lst.Add("AddressCountryType2");
                        exclude_lst.Add("FirstPremiumAmount");
                        exclude_lst.Add("DiscountedPremium");
                        exclude_lst.Add("DiscountValidFor");
                        exclude_lst.Add("Init_Payment_Settled");
                        exclude_lst.Add("Init_Payment_Settled_Date");
                        exclude_lst.Add("Init_ApprovalCode");
                    }


                    // 2.2.2.0 (2022-05-17)  EII
                    // 2.2.2.0 (2022-08-19)  EII
                    if (rs._OperatingClient == "EII") {
                        exclude_lst.Add("Address3");
                        exclude_lst.Add("DecQ09Comments");      // Address4 (Home Content)
                        exclude_lst.Add("DecQ10Comments");      // Address4
                      
                    } else {

                        exclude_lst.Add("PromotionCode");
                        exclude_lst.Add("PaymentSource");
                        exclude_lst.Add("SalesSource");
                    }

                    

                }


                if (rename_lst != null) {
                    rename_lst.Add(new RenameDisplayNameModel { field = "DMCPhoneNumber", new_display_field = Resource.lbl_DMCPhoneType_ });

                    // 2.2.2.0 (2022-5-17)
                    if (rs._OperatingClient != "EII")
                       rename_lst.Add(new RenameDisplayNameModel { field = "DecQ10Comments", new_display_field = Resource.lbl_Address4 });
                    
                    
                    rename_lst.Add(new RenameDisplayNameModel { field = "Address4", new_display_field = Resource.lbl_City });

                    rename_lst.Add(new RenameDisplayNameModel { field = "ReferenceCode3", new_display_field = Resource.lbl_ReferenceCode3_Contact_Sunlife });
                    rename_lst.Add(new RenameDisplayNameModel { field = "Policy_RefCode3", new_display_field = Resource.lbl_ReferenceCode3_Policy_Sunlife });


                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ01Answer", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Answer) + " #1" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ02Answer", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Answer) + " #2" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ03Answer", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Answer) + " #3" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ04Answer", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Answer) + " #4" });

                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ01Comments", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Comments) + " #1" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ02Comments", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Comments) + " #2" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ03Comments", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Comments) + " #3" });
                    rename_lst.Add(new RenameDisplayNameModel { field = "DecQ04Comments", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Comments) + " #4" });


                    // 2.2.1.0 (2021-01-11)  EII
                    if (rs._OperatingClient == "D2C" || rs._OperatingClient == "EII") {
                        rename_lst.Add(new RenameDisplayNameModel { field = "AddressType2", new_display_field = Resource.lbl_PropertyType });
                        rename_lst.Add(new RenameDisplayNameModel { field = "Address1Type2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Address1) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "Address2Type2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Address2) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "Address3Type2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Address3) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "Address4Type2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_City) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "PostcodeType2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_PostCode) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "AddressStateType2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_State) + " (" + Resource.txt_HomeContent + ")" });
                        rename_lst.Add(new RenameDisplayNameModel { field = "AddressCountryType2", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Country) + " (" + Resource.txt_HomeContent + ")" });


                    }
                    // 2.2.2.0 (2022-5-17)
                    if (rs._OperatingClient == "D2C")
                        rename_lst.Add(new RenameDisplayNameModel { field = "DecQ09Comments", new_display_field = SearchField.StringRemoveColon(Resource.lbl_Address4) + " (" + Resource.txt_HomeContent + ")" });



                    if (rs._OperatingClient == "STMB") {
                        rename_lst.Add(new RenameDisplayNameModel { field = "DecQ09Comments", new_display_field = Resource.lbl_AccountHolderRelationToPH });
                    }
                }
            }
            
        }
        #endregion


        // 2.2.2.0 (2022-5-17) EII
        #region "Customize_LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            // Remove Address3 and Address4
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if(rs != null && dgci != null) {
                if (rs._OperatingClient == "EII") {

                    var addr_3 = dgci.Where(c => c.binding == "Address3").FirstOrDefault();
                    if (addr_3 != null) {
                        dgci.Remove(addr_3);
                    }

                    var addr_4 = dgci.Where(c => c.binding == "Address4").FirstOrDefault();
                    if (addr_4 != null) {
                        dgci.Remove(addr_4);
                    }

                    string[] bindings = { "FileName", "SequenceNo", "RecordType", "ErrorReason", "Name" };
                    int order = 1;
                    foreach (var r in dgci.Where(c => !bindings.Contains(c.binding)).OrderBy(c => c.order)) {
                        r.order = order;
                        order = order + 1;
                    }

                }
            }
        }
        #endregion


        // 2.2.1.0 (2022-3-14)
        public class AutoCompleteSFUModel
        {
            public string filter { get; set; } = "";
            public Scr_SalesUpload_StagingTable objmodel { get; set; }

        }


        // City
        #region "LoadAutoCompleteAddress4"
        [ValidateFormToken]
        public ActionResult LoadAutoCompleteAddress4(AutoCompleteSFUModel data)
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
        public ActionResult LoadAutoCompletePostCode(AutoCompleteSFUModel data)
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
    }
}