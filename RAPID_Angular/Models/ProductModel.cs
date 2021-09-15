using System;
using System.Collections.Generic;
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


    public partial class ProductReinsuranceModel
    {
        public int ReinsurerId { get; set; }
        public int ProductId { get; set; }
        public double? ReinsuranceAdminFee { get; set; }
        public double? ReinsuranceCommissionRate { get; set; }
        public double? ReinsurancePercent { get; set; }
        public string ReinsuranceProductCode { get; set; }
        public string Reinsurer { get; set; }

    }


}