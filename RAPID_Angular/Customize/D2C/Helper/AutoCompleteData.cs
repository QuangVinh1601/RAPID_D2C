using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;

namespace RAPID_Angular.Helper
{
    public partial class AutoCompleteData
    {
        // 2.1.3.0 (2021-7-2)  Add ctrl
        static partial void Customize_Load(string field, string filter, string ctrl, LOV_Entities lv, ref IEnumerable<AutoCompleteRecord> result)
        {
            if (!string.IsNullOrWhiteSpace(field)) {
                switch (field.ToLower()) {

                    // D2C Customization 
                    case "submissionstatus":
                        result = lv.LOV_ChangeRequestStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                        break;

                }
            }
        }
    }
}