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

            }
        }
        #endregion

        // 2.2.1.0 (2022-3-11)  EII
        #region "Customize_LoadEntity_DataField"
        partial void Customize_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            if (exclude_lst != null) {
                exclude_lst.Add("FirstName");
                exclude_lst.Add("MiddleName");
                exclude_lst.Add("LastName");
                exclude_lst.Add("FirstNameLast");
                exclude_lst.Add("DisclosureIndicator");
                exclude_lst.Add("ContactNameTypeIndicator");
                exclude_lst.Add("Nationality");
            }

            if (rename_lst != null) {
                rename_lst.Add(new RenameDisplayNameModel { field = "County", new_display_field = Resource.lbl_Address4 });
                rename_lst.Add(new RenameDisplayNameModel { field = "Address4", new_display_field = Resource.lbl_City });
                rename_lst.Add(new RenameDisplayNameModel { field = "ReferenceCode3", new_display_field = Resource.lbl_ReferenceCode3_Contact_Sunlife });

                // 2.2.1.0 (2022-3-11)  EII
                var rs = SessionManager.Get<RapidSession>("rapid_session");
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