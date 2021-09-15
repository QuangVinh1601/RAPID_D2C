using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{



    public partial class AutoCompleteData
    {
        public partial class AutoCompleteRecord
        {
            public string s { get; set; }
        }
       

        // 1.9.1.0 (2018-4-12)    Add RoleName
        // 2.1.3.0 (2021-7-1)     Add controller
        // 2.1.4.0 (2021-8-19)    campaigncode exclude PromotionScheduleController
        static public IEnumerable<AutoCompleteRecord> Load(string field, string filter = "", string ctrl = null)
        {
            if (string.IsNullOrWhiteSpace(field)) {
                return null;
            }

            // 2.1.3.0 (2021-7-1)
            if (string.IsNullOrEmpty(ctrl)) {
                ctrl = "unknown";
            }

            IEnumerable<AutoCompleteRecord> result = null;

            // Maybe limited to take 50
            var lv = new LOV_Entities();
            
            switch (field.ToLower()) {


                case "fullname":
                case "updatedby":
                case "createdby":
                case "assessorby":
                    result =  lv.LOV_UserName.Where(c => c.FullName.Contains(filter)).Select(c => c.FullName).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;
                case "title":
                    result =  lv.LOV_Salutation.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "maritalstatus":
                    result =  lv.LOV_MaritalStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "gender":
                case "sex":
                    result =  lv.LOV_Gender.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "preferredcommmed":
                case "preferredcommunicationschannel":
                    result =  lv.LOV_PrefCommChannel.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "race":
                    result =  lv.LOV_Race.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "productcode":
                    result =  lv.LOV_Product.Where(c => c.ProductCode.Contains(filter)).Select(c => c.ProductCode).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "coverage":
                case "covercode":
                    result =  lv.LOV_CoverCode.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "accounttype":
                    result =  lv.LOV_AccountType_Product.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "campaigncode":
                    // 2.1.4.0 (2021-8-19)    campaigncode exclude PromotionScheduleController
                    if (ctrl != "promotionschedule") {
                        result = lv.LOV_Campaign.Where(c => c.CampaignCode.Contains(filter)).Select(c => c.CampaignCode).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    }
                    break;
                case "paymentfrequency":
                    result =  lv.LOV_PaymentFrequency.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "correspondencetype":
                    result =  lv.LOV_CorrespondenceType.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "benefitlevel":
                    result =  lv.LOV_BenefitLevel.Where(c => c.BenefitLevel.Contains(filter)).Select(c => c.BenefitLevel).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;
                case "cancelreason":
                    result =  lv.LOV_CancelReason.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "status":  //?? Poicy Status
                    if(ctrl.ToLower() == "policy")
                        result =  lv.LOV_PolicyStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "occupationalcategory":
                    result =  lv.LOV_OccupationalCategory.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;
                case "annualincome":
                    result =  lv.LOV_AnnualIncome.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "employmentstatus":
                    result =  lv.LOV_EmploymentStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "educationallevel":
                    result =  lv.LOV_EducationalLevel.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;

                // Claim
                case "assessmentstatus":
                    result =  lv.LOV_ClaimAssessmentStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "assessmentdeclinereason":
                    result =  lv.LOV_ClaimDeclineReason.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "claimnature":
                    result =  lv.LOV_ClaimNature.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "claimbenefit":
                    result =  lv.LOV_ClaimBenefit.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;

                // Product
                case "sponsor":
                    result =  lv.LOV_Sponsor.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "producttype":
                    result =  lv.LOV_ProductType.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "productratetype":
                    result =  lv.LOV_ProductRateType.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "reratetype":
                    result =  lv.LOV_RerateType.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "maturityon":
                    result =  lv.LOV_MaturityOn.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "coverstartbasis":
                    result =  lv.LOV_CoverStartBasis.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "currencycode":
                    result =  lv.LOV_CurrencyCode.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;

                // All Transaction
                case "processingmethod":
                    result =  lv.LOV_ProcessingMethod.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;
                case "paymentstatus":
                    result =  lv.LOV_PaymentStatus.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;

                // User
                case "function":
                    result =  lv.LOV_FunctionalCategory.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                 case "department":
                    result = lv.LOV_DepartmentalCategory.Where(c => c.LookupValue.Contains(filter)).Select(c => c.LookupValue).Distinct().Select(c => new AutoCompleteRecord { s = c });
                    break;
                case "username":
                    // 2.0.9.0 (2019-9-20)
                    var db0 = new RL2_Entities();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    if (rs._AltProvider) {
                        result = db0.Scr_Users
                                .Where(c => c.UserName.Contains(filter) && !c.Template_.Value)
                                .Select(c => c.UserName).Distinct()
                                .Select(c => new AutoCompleteRecord { s = c })
                                .OrderBy(c => c.s)
                                .Take(50);
                    } else {
                        result = db0.Scr_Users
                                .Where(c => c.UserName.Contains(filter) && !c.Template_.Value && (c.AuthMode_.Value == (int)rs._AuthMode))
                                .Select(c => c.UserName).Distinct()
                                .Select(c => new AutoCompleteRecord { s = c })
                                .OrderBy(c => c.s)
                                .Take(50);
                    }
                    break;
                case "rolename":
                    var db = new RL2_Entities();
                    result = db.Scr_Role.Where(c => c.RoleName.Contains(filter)).Select(c => c.RoleName).Distinct().Select(c => new AutoCompleteRecord { s = c }).Take(50);
                    break;

            }

           
            if (result == null) {
                Customize_Load(field, filter, ctrl, lv, ref result);
            }

            return result;

        }

        // 2.1.3.0 (2021-7-1)
        static partial void Customize_Load(string field, string filter, string ctrl, LOV_Entities lv, ref IEnumerable<AutoCompleteRecord> result);
    }
}