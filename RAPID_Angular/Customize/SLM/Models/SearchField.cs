using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{ 

    #region "SearchField"
    public partial class SearchField
    {
        partial void Customize_LoadEntity_DataField<T>(T entity, ref List<SearchField> lst)
        {
            if (lst != null) {
                SearchField sf = null;
                switch (ConvertEntityName(entity.ToString())) {
                    case "ResponderLite2.RL2WebService.Scr_SalesUpload_StagingTable":
                        sf = lst.Where(c => c.field == "ReferenceCode1").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode1_Contact_Sunlife);
                        sf = lst.Where(c => c.field == "ReferenceCode3").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode3_Contact_Sunlife);
                        sf = lst.Where(c => c.field == "Policy_RefCode3").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode3_Policy_Sunlife);
                        break;
                    case "ResponderLite2.RL2WebService.Scr_Contact":
                        sf = lst.Where(c => c.field == "ReferenceCode1").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode1_Contact_Sunlife);
                        sf = lst.Where(c => c.field == "ReferenceCode3").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode3_Contact_Sunlife);
                        break;
                    case "ResponderLite2.RL2WebService.Scr_Policy":
                        sf = lst.Where(c => c.field == "ReferenceCode3").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_ReferenceCode3_Policy_Sunlife);
                        break;
                    case "ResponderLite2.RL2WebService.Scr_Users":                                              // 1.4.1.318 (2016-11-23)
                        sf = lst.Where(c => c.field == "Function").FirstOrDefault();
                        if (sf != null)
                            sf.name = StringRemoveColon(Resource.lbl_Company);
                        break;
                    default:
                        break;
                }

            }
        }
    }
    #endregion

}