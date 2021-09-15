using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public partial class PolicyRerateResult
    {

        public IEnumerable<PolicyRerateIndvCalculateResult> lst_insured { get; set; }               // IEnumerable<r2_PolicyRerate_Indv_CalculateResult>
        public NewPremiums prems { get; set; }
    }

    public partial class NewPremiums
    {
        public double? NetPremium { get; set; }
        public double? TaxAmount { get; set; }
        public double? GrossPremium { get; set; }
        public double? TaxablePremiumAmount { get; set; }
    }


    // 2.0.5.0 (2019-1-31)     Support Commit/Rollback
    // Declare Input Parameter and output Result Class for Calling r2_PolicyRerate_Indv_Calculate
    public partial class PolicyRerateIndvCalculateParameter
    {
        public int? PolicyId { get; set; }
        public int? ProductId { get; set; }
        public int? Coverage { get; set; }
        public int? PaymentFreq { get; set; }
        public int? BenefitLevel { get; set; }
    }

    // Replace r2_PolicyRerate_Indv_CalculateResult
    // Some fields (for example, NetPremium, TaxAmount, TaxablePremiumAmount), should be added in same partial class at Customization Code
    public partial class PolicyRerateIndvCalculateResult
    {
        public int? PolicyContactsId { get; set; }
        public int? ContactId { get; set; }
        public int? PolicyId { get; set; }
        public int? RelationType { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int? ProductRatesId { get; set; }

    }

}