using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public partial class MenuItem
    {

        // 2.0.2.0 (2018-9-5)
        partial void Customize_Load_Main(string contentPath, string group, ref List<MenuItem> lst)
        {
            if (lst != null) {

                // Load Full Menu if not in Password Reset Mode
                if (!IsResetPasswordMode()) {   // 1.9.4.0 (2018-5-30)

                    // Insert below seperator of Policy, Contact, Claim Group
                    var index = lst.FindIndex(c => c.type == "s" && c.href == "#1");

                    if (index == -1) {
                        index = 0;
                    }

                    // -------------------------------------------------------------------------------------------------------------------
                    // Change Request   2.0.2.0 (2018-10-29)
                    if (CheckPermission(Permission.ChangeRequest)) {
                        var lv = new LOV_Entities();
                        bool enabled = (ConfigurationManager.AppSettings["in_development"] == "true") ?
                                       true :
                                       lv.LOV_SystemConfiguration.Any(c => c.Argument == "ChangeRequest_Enable" && c.ControlValue == "1");
                        if (enabled)
                               AddMenuItem(ref lst, null, group, PathToMenuName("changerequest"), contentPath + "changerequest", null, index);
                    }
                }

            }
        }

        // 2.0.2.0 (2018-9-5)
        static partial void Customize_PathToMenuName(string path, ref string ret)
        {
            switch (path.ToLower()) {
                case "changerequest":
                    ret = Resource.menu_ChangeRequest;
                    break;
            }
        }
        
    }
    
}