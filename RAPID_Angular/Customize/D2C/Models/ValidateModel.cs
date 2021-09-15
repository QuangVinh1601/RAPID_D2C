using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    // 1.9.5.0 (2018-6-12)      Support Payment Express
    public partial class PolicyModel
    {
        public string task { get; set; } = null;            // For example, PxPayToken
        public string task_result { get; set; } = null;     // For example, yes or no
        public int? session_id { get; set; } = null;

        // These 2 parameters are added from Payment Express side
        public string result { get; set; } = null;          // For example, 0000840000185376f1519ff80a5ccd54
        public string userid { get; set; } = null;          // For example, SamplePXPayUser
    }

    public partial class PaymentExpressModel
    {
        public int? id { get; set; } = null;
        public string url { get; set; } = null;
        public int? session_id { get; set; } = null;
    }

}