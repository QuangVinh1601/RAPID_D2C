using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{

    #region "InsuredData"
    public partial class InsuredData
    {
        public int? id { get; set; }
        public string value { get; set; }
        public int? contact_id { get; set; }
        public int? insuredtype_id { get; set; }
    }
    #endregion

    #region "ClaimantData"
    public partial class ClaimantData
    {
        public int? id { get; set; }
        public string value { get; set; }
        public int? contact_id { get; set; }
        public bool? other { get; set; } = false;
    }
    #endregion

    // 2.0.12.0 (2020-1-8)      Add has_subtype
    // 2.1.3.0  (2021-10-29)    Add incident_date and claimbenefit
    // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "ClaimNatureBenefit"
    public partial class ClaimNatureBenefit
    {
        public int? id { get; set; }
        [StringLength(10000)]
        public string value { get; set; }
        public int? policy_id { get; set; }
        public int? benefitlevel_id { get; set; }
        public int? insuredtype_id { get; set; }
        public int? claimnature_id { get; set; }
        public int? claimbenefit_id { get; set; }
        [StringLength(10000)]
        public string claim_desc { get; set; }
        public bool? allow_furthercase { get; set; }
        public bool? has_subtype { get; set; }
        public DateTime? incident_date { get; set; }
        [StringLength(3000)]
        public string claimbenefit { get; set; }
    }
    #endregion

    #region "ClaimBenefitCode"
    public partial class ClaimBenefitCode
    {
        public int? ClaimBenefitCodeId { get; set; }
        public int? BenefitCodeId { get; set; }
        public int? BenefitType { get; set; }
        public int? ClaimBenefitId { get; set; }
        public int? ClaimNatureId { get; set; }
        public string BenefitCode { get; set; }
        public string BenefitDesc { get; set; }
        public double? BenefitAmount { get; set; }
        public bool Applied { get; set; } = false;

    }
    #endregion

    #region "RelatedCaseGroup"
    public partial class RelatedCaseGroup
    {
        public string group { get; set; }
        public int? claim_id { get; set; }
        public bool selected { get; set; } = false;
    }
    #endregion

    // 2.0.12.0 (2020-1-8)
    #region "ClaimSubType"
    public partial class ClaimSubTypeParameter
    {
        public int? BenefitCodeId { get; set; }
    }


    public partial class ClaimSubTypeResult
    {
        public int? SubTypeId { get; set; }
        public int? BenefitCodeId { get; set; }
        public int? ClaimBenefitId { get; set; }
        public string ClaimBenefit { get; set; }
        public int? ClaimNatureId { get; set; }
        public string ClaimNature { get; set; }
        public string Description { get; set; }
    }

  

    #endregion

}