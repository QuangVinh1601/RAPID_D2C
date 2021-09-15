using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using RAPID_Angular.Resources;

namespace RAPID_Angular.Models
{
    // Progress Status for Long Time Task in UI
     public partial class TaskProgressStatus
    {
        public string processStatus { get; set; }
        public string startTime { get; set; }
        public string progressDescription { get; set; }
        public double? percentage { get; set; }
        public bool isCompleted { get; set; }

        public int? billingStatus { get; set; } = 0;                     // For Exec Billing ONLY

        public dynamic export { get; set; } = null;                      // Export File Information here

        public bool? isOK { get; set; } = true;
        public string title { get; set; }
        public string icon { get; set; }
        public string content { get; set; }
        public string button1 { get; set; }
        public string clickAction1 { get; set; }

        public string updateEvent { get; set; }               // 2.0.1.0 (2018-8-11)

        public TaskProgressStatus(string ps = null, string st = null, string pd = null, double? pt = null)
        {
            processStatus = (!string.IsNullOrEmpty(ps)) ? ps : Resource.lbl_NA;
            startTime = (!string.IsNullOrEmpty(st)) ? st : Resource.lbl_NA;
            progressDescription = (!string.IsNullOrEmpty(pd)) ? pd : string.Empty;
            percentage = (pt.HasValue) ? pt : 0.00;
            isCompleted = false;

        }

    }
}