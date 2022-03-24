using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{

    public partial class CopyProductModel
    {
        public string scr_prod_code { get; set; }
        public string dsc_prod_code { get; set; }
    }

    public partial class CopyBenefitLevelModel
    {
        public int product_id { get; set; }
        public int benefit_level_id { get; set; }
    }

    public partial class CopyCampaignModel
    {
        public int product_id { get; set; }
        public int campaign_id { get; set; }
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class ProductReinsuranceModel
    {
        public int ReinsurerId { get; set; }
        public int ProductId { get; set; }
        public double? ReinsuranceAdminFee { get; set; }
        public double? ReinsuranceCommissionRate { get; set; }
        public double? ReinsurancePercent { get; set; }
        [StringLength(300)]
        public string ReinsuranceProductCode { get; set; }
        [StringLength(700)]
        public string Reinsurer { get; set; }

    }


}