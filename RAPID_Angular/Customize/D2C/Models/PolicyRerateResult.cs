using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{

    // Add  InitialModalPremium for D2C version 
    public partial class NewPremiums
    {
        public double? InitialModalPremium { get; set; }
    }


    // 2.0.5.0 (2019-1-31)  Support Commit/Rollback
    // For D2C and SLM, add  NetPremium, TaxAmount, TaxablePremiumAmount
    //
    //
    // Replace r2_PolicyRerate_Indv_CalculateResult
    public partial class PolicyRerateIndvCalculateResult
    {
        public decimal? NetPremium { get; set; }                // Note: For SLM, this is double?
        public decimal? TaxAmount { get; set; }                 // Note: For SLM, this is double?
        public double? TaxablePremiumAmount { get; set; }
    }

 }