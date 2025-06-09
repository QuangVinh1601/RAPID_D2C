using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Web.Mvc;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Net;

// 2.3.2. (2025-6-7)    BSOMPO  NOT USE THIS.
namespace RAPID_Angular.Controllers
{
    public partial class PolicyBenefitController
    {
        //// 2.1.3.0 (2021-5-4)      BSOMPO
        //#region "Customize_LoadDgcInfo"
        //static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        //{
        //    if (dgci != null) {

        //        var rs = SessionManager.Get<RapidSession>("rapid_session");
        //        if (rs != null) {
        //            var benef_desc = dgci.Where(c => c.binding == "BenefitDesc").FirstOrDefault();

        //            int pos0 = (benef_desc != null) ? benef_desc.order.Value : dgci.Count;
        //            dgci.Insert(pos0, new dgcInfo { order = 0, header = Resource.dgc_ProductTaxCategory, binding = "ProductTaxCategory", width = "150", readOnly = "true" });

        //            if (rs._OperatingClient.ToLower() == "bsompo") {
        //                dgci.Insert(dgci.Count, new dgcInfo { order = 0, header = Resource.dgc_RemainderBenefitAmount, binding = "RemainderBenefitAmount", width = "150", readOnly = "true", datatype = "Number", format = "n2" });
        //            }
        //        }
              
        //        int i = 0;
        //        foreach (dgcInfo r in dgci) {
        //            r.order = i;
        //            i = i + 1;
        //        }
        //    }
        //}
        //#endregion

        //// 2.1.3.0 (2021-5-4)      BSOMPO
        //// 2.1.5.0 (2021-8-25)     Fix Pen Test: APPLICATION ERROR
        //#region "GetData_BSOMPO"
        //[ValidateFormToken]
        //public ActionResult GetData_BSOMPO(int? policyId)
        //{
        //    try {

        //        if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

        //        var db = new RL2_Entities();
        //        var tp = new PolicyBenefitCode_Par {
        //            PolicyId = policyId
        //        };
        //        var lst = EfSqlQuery<PolicyBenefitCode_Par, PolicyBenefitCode_Res>(db, "r2_PolicyBenefitCode_Query", tp).OrderBy(c => c.BenefitType).ThenBy(c => c.BenefitCode).ToList();

        //        string ncr_amt = null;
        //        string sql = "select a.SumAssuredAmount, a.ExtraSumAssured, a.RenewalBonusYear, b.RenewalBonusMaxYear,  b.RenewalBonusPercent ";
        //        sql = sql + "from Policy a inner join Product b on a.ProductId = b.ProductId where b.RenewalBonus = 1 and a.PolicyId = " + policyId.ToString();

        //        var ncr = db.Database.SqlQuery<PolicyRenewalBonusResult>(sql).FirstOrDefault();
        //        if (ncr != null) {
        //            if (ncr.SumAssuredAmount.HasValue && ncr.ExtraSumAssured.HasValue) {
        //                decimal? exp_extra_sa = Convert.ToDecimal(ncr.SumAssuredAmount) * Convert.ToDecimal(ncr.RenewalBonusYear) * ncr.RenewalBonusPercent / Convert.ToDecimal(100.0);
        //                if (!exp_extra_sa.Equals(ncr.ExtraSumAssured)) {
        //                    ncr_amt = string.Format(Resource.str_BenefitAmount_RenewalBonus_ChgPlan,
        //                                ncr.SumAssuredAmount.Value + Convert.ToDouble(ncr.ExtraSumAssured.Value),
        //                                ncr.SumAssuredAmount.Value,
        //                                ncr.ExtraSumAssured.Value,
        //                                ncr.RenewalBonusYear.Value);
        //                }
        //                else {
        //                    ncr_amt = string.Format(Resource.str_BenefitAmount_RenewalBonus,
        //                                ncr.SumAssuredAmount.Value + Convert.ToDouble(ncr.ExtraSumAssured.Value),
        //                                ncr.SumAssuredAmount.Value,
        //                                ncr.ExtraSumAssured.Value,
        //                                ncr.RenewalBonusYear.Value);
        //                }
        //            }
        //        }


        //        DateTime? anv_date_from = lst.Select(c => c.AnniversaryDate).FirstOrDefault();

        //        var result = new {
        //            lst = lst,
        //            anv_date = string.Format("{0:d} - {1:d}", anv_date_from.Value, anv_date_from.Value.AddYears(1)),
        //            ncr_amt = ncr_amt
        //        };
        //        return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        //    }
        //    catch (Exception ex) {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        //    }
           

        //}

        //public partial class PolicyRenewalBonusResult
        //{
        //    public double? SumAssuredAmount { get; set; }
        //    public decimal? ExtraSumAssured { get; set; }
        //    public int? RenewalBonusYear { get; set; }
        //    public int? RenewalBonusMaxYear { get; set; }
        //    public decimal? RenewalBonusPercent { get; set; }

        //}


        //public partial class PolicyBenefitCode_Par
        //{
        //    public int? PolicyId { get; set; }
        //}

        //public partial class PolicyBenefitCode_Res
        //{
        //    public Nullable<double> RemainderBenefitAmount { get; set; }
        //    public Nullable<double> BenefitAmount { get; set; }
        //    public string BenefitCode { get; set; }
        //    public int BenefitCodeId { get; set; }
        //    public string BenefitDesc { get; set; }
        //    public string BenefitType { get; set; }
        //    public Nullable<int> BenefitTypeId { get; set; }
        //    public int PolicyId { get; set; }
        //    public string ProductTaxCategory { get; set; }
        //    public DateTime? AnniversaryDate { get; set; }
        //}

        //#endregion
    }
}