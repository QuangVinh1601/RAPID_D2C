using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using System.Configuration;
using RAPID_Angular.Helper;


namespace RAPID_Angular.Controllers
{
    public partial class HomeController
    {
        // 2.0.2.0 (2018-10-29)
        partial void Customize_GetRapidUrl(RapidSession rs, ref string url)
        {
            string default_form = rs._DefaultForms;
            if (default_form == "Change Request") {
                var lv = new LOV_Entities();


                bool enabled = (ConfigurationManager.AppSettings["in_development"] == "true") ?
                               true :
                               lv.LOV_SystemConfiguration.Any(c => c.Argument == "ChangeRequest_Enable" && c.ControlValue == "1");
                if (enabled) {
                    url = "~/changerequest";
                }
            }

        }

        // 2.1.4.0 (2021-7-25)
        partial void Customize_CheckPermission_FormName(ref string ctrl, ref string form_name)
        {
            switch (ctrl) {
                case "changerequest":
                    form_name = Permission.ChangeRequest;
                    break;
            }
        }

    }
}