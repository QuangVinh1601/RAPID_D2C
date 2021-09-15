using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class ContactController
    {
        partial void Customize_LoadConfig_Children(ref object children)
        {

            var lv = new LOV_Entities();
            var type = lv.LOV_ServiceType.Where(c => c.LookupKey == "IDX_CUSTOMERSERVICETYPE_CONTACTENQUIRY").Select(c => c.ServiceType).FirstOrDefault();
            var subtype_csrup = lv.LOV_ServiceSubType
                                     .Where(c => c.LookupKey == "IDX_CUSTOMERSERVICESUBTYPE_CUSTOMERINFORMATIONUPDATE")
                                     .Select(c => c.ServiceSubType)
                                     .FirstOrDefault();

            // ------------------------------------------------------------------------
            // SLM Customize
            var cnt_aml = new
            {
                perm = SessionManager.LoadPermission(Permission.Contact),
                sr = new
                {
                    type = type,
                    subtype = subtype_csrup
                }
            };
            var children_slm = new
            {
                partial_aml = cnt_aml
            };


            children = TypeMerger.Merger.Merge(children, children_slm);

        }
    }
}