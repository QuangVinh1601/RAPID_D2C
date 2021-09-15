using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{

    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy)]
    public partial class PolicyLoanInfoController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId) 
        {

            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                var tp = new LoanInfoParameter {
                    PolicyId = policyId
                };
                var loan = EfSqlQuery<LoanInfoParameter, LoanInfoResult>(db, "r2_Policy_Loan_Info_Query", tp).FirstOrDefault();


                var result = new {
                    loan = loan
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        public partial class LoanInfoParameter
        {
            public int? PolicyId { get; set; }
        }


        public partial class LoanInfoResult
        {
            public int? PolicyId { get; set; }
            public string TransactionAuthorizationCode { get; set; }
            public int? InstallmentPeriodInMonth { get; set; }
            public double? Premium { get; set; }
            public double? LoanAmount { get; set; }
            public int? CoveragePeriodInMonth { get; set; }
            public double? InterestRate { get; set; }
            public string TypeOfLoan { get; set; }
            public double? LoanMonthlyInstallment { get; set; }
            public DateTime? LoanMaturityDate { get; set; }
            public DateTime? LoanApprovalDate { get; set; }
            public DateTime? LoanDisbursementDate { get; set; }
            public string BatchReferenceNumber { get; set; }
        }

        #endregion
    }
}