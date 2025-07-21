using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;

namespace RAPID_Angular.Controllers
{
    public partial class ContactController
    {
        #region"LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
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

                // 2.2.2.0 (2022-5-17)      EII
                // Remove Address3 and Address4
                var rs = SessionManager.Get<RapidSession>("rapid_session");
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
                    foreach(var r in dgci.OrderBy(c => c.order)) {
                        r.order = order;
                        order++;
                    }

                }


            }
        }
        #endregion

        // 2.2.1.0 (2022-3-11)  EII
        // 2.3.2.0 (2023-7-3)   BSOMPO
        #region "Customize_LoadEntity_DataField"
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            if (exclude_lst != null) {
                exclude_lst.Add("FirstName");
                exclude_lst.Add("MiddleName");
                exclude_lst.Add("LastName");
                exclude_lst.Add("FirstNameLast");
                exclude_lst.Add("DisclosureIndicator");
                exclude_lst.Add("ContactNameTypeIndicator");
                exclude_lst.Add("Nationality");

                // Remove Address3 and Address4
                if(rs._OperatingClient == "EII") {
                    exclude_lst.Add("Address3");
                    exclude_lst.Add("County");
                }

                // Remove TIN for Non_BSOMPO
                if (rs._OperatingClient != "BSOMPO")
                {
                    exclude_lst.Add("TIN");
                }


            }

            if (rename_lst != null) {
    
                // 2.2.2.0 (2022-5-17)
                if(rs._OperatingClient != "EII")
                    rename_lst.Add(new RenameDisplayNameModel { field = "County", new_display_field = Resource.lbl_Address4 });
                
                rename_lst.Add(new RenameDisplayNameModel { field = "Address4", new_display_field = Resource.lbl_City });
                rename_lst.Add(new RenameDisplayNameModel { field = "ReferenceCode3", new_display_field = Resource.lbl_ReferenceCode3_Contact_Sunlife });

                // 2.2.1.0 (2022-3-11)  EII
                if (rs._OperatingClient.ToLower() == "eii") {
                    rename_lst.Add(new RenameDisplayNameModel { field = "State", new_display_field = Resource.lbl_Province });
                }

            }
        }
        #endregion

        // 2.0.11.0 (2020-1-9)
        partial void Customize_ContactAddressValidateParameter(Scr_Contact rec, StoredProcedure_SV.ContactAddress_Validate_Parameter par)
        {
            if (rec != null && par != null) {
                par.addr4 = rec.County;         // County => Address4
            }
        }
    }
}