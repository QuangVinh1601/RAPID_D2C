using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]
    public class PolicyHomeContentAddrController : RapidBaseController
    {
        #region "HomeContactAddress Class"
        public partial class HomeContactAddress
        {
            public int id { get; set; }
            public Nullable<int> ContactId { get; set; }
            public string AddressType { get; set; }
            public string Address1 { get; set; }
            public string Address2 { get; set; }
            public string Address3 { get; set; }
            public string Address4 { get; set; }
            public string PostCode { get; set; }
            public string Country { get; set; }
            public string State { get; set; }
            public string County { get; set; }

            public string value
            {
                get
                {
                    return "(" + 
                           (!string.IsNullOrEmpty(AddressType) ? AddressType : string.Empty ) + 
                           "): " +
                            (!string.IsNullOrEmpty(Address1) ? Address1 : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(Address2) ? Address2 : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(Address3) ? Address3 : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(County) ? County : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(Address4) ? Address4 : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(PostCode) ? PostCode : string.Empty) + "|" +
                            (!string.IsNullOrEmpty(State) ? State : string.Empty);
                }
            }
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {

            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                HomeContactAddress hca = null;
                var sv = new StoredProcedure_SV();
                var db = new RL2_Entities();

                // Current Home Content Address
                var qry = sv.PolicyHomeContentAddressQuery(policyId.Value).FirstOrDefault();
                if (qry != null) {
                    hca = db.Scr_Contact_Addresses
                               .Where(c => c.ContactAddressId == qry.HomeContentAddressId)
                               .Select(c => new HomeContactAddress {
                                   id = c.ContactAddressId,
                                   ContactId = c.ContactId,
                                   AddressType = c.AddressType,
                                   Address1 = c.Address1,
                                   Address2 = c.Address2,
                                   Address3 = c.Address3,
                                   Address4 = c.Address4,
                                   PostCode = c.PostCode,
                                   Country = c.Country,
                                   State = c.State,
                                   County = c.County
                               })
                               .FirstOrDefault();
                }

                // List of Home Content Address from PolicyHolder
                List<HomeContactAddress> lst_hca = null;
                var ph_id = db.Scr_Policy.Where(c => c.PolicyId == policyId).Select(c => c.PolicyHolderId).FirstOrDefault();
                if (ph_id.HasValue) {
                    lst_hca = db.Scr_Contact_Addresses
                                .Where(c => c.ContactId == ph_id)
                                .OrderByDescending(c => c.PrimaryAddress.Value).ThenBy(c => c.AddressType)
                                .Select(c => new HomeContactAddress {
                                    id = c.ContactAddressId,
                                    ContactId = c.ContactId,
                                    AddressType = c.AddressType,
                                    Address1 = c.Address1,
                                    Address2 = c.Address2,
                                    Address3 = c.Address3,
                                    Address4 = c.Address4,
                                    PostCode = c.PostCode,
                                    Country = c.Country,
                                    State = c.State,
                                    County = c.County
                                })
                                .ToList();
                }

                var result = new {
                    hca = hca,
                    lst_hca = lst_hca
                };

                //DoDecryptTextField(hca);            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                //DoDecryptTextFieldList(lst_hca);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

          
        }
        #endregion

        #region "Update"

        //  policyid: data.rec1, HomeContentAddressId: data.rec2
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<int, int> data)
        {
            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;
            try {

                var sv = new StoredProcedure_SV();
                var db = new RL2_Entities();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    //  1) Save New Home Content Address
                    msg = sv.PolicyHomeContentAddressUpdate(data.rec1, data.rec2, rs._UserId.Value);
                    if (!string.IsNullOrEmpty(msg)) {
                        isOK = false;
                    }
                    // 2) Get latest Policy Record refresh to MainGrid
                    selected = db.Scr_Policy.Where(c => c.PolicyId == data.rec1).FirstOrDefault();

                }

            }
            catch (Exception ex) {
                isOK = false;
                msg = ParseException(ex, GetMethodName());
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
                    title = Resource.msg_title_Update_Policy,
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