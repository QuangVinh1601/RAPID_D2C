using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using RAPID_Angular.Resources;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;

namespace RAPID_Angular.Helper
{
    public partial class LoadLOV
    {
        // 2.1.3.0 (2021-5-13)     lov_occupationalcategory output result use LOV_GenericResult2
        #region "Contact"
        public dynamic LOV_Contact()
        {
            var lv = new LOV_Entities();


            // Salutation (Title)
            var lov_salutation = lv.LOV_Salutation.OrderBy(c => c.SortOrder)
                        .Select(c => new { id = c.LookupId, value = c.LookupValue, order = c.SortOrder })
                        .ToList();

            // Race
            var lov_race = lv.LOV_Race.OrderBy(c => c.SortOrder)
                          .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                          .ToList();

            // Gender 
            var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            // Martial Status
            var lov_martialstatus = lv.LOV_MaritalStatus.OrderBy(c => c.SortOrder)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();
            // Pref Comm Ch
            var lov_prefcommchannel = lv.LOV_PrefCommChannel.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            // ----------------------------------------------------------------------------------------------------------------------
            // Sub Items
            // Annual Income
            var lov_annualincome = lv.LOV_AnnualIncome.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            // 2.1.3.0 (2021-5-13)
            // Occupational Category   Support ReferenceCode1 = DISABLE
            var lov_occupationalcategory = lv.LOV_OccupationalCategory.OrderBy(c => c.LookupValue)
                                             .Select(c => new LOV_GenericResult2 { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                             .ToList();
            try {
                string sql = "SELECT a.LookupId FROM [dbo].[LookupList] a inner join[dbo].[LookupListType] b on a.LookupListTypeID = b.LookupListTypeID where b.LookupListTypeName = 'Occupational Category' and a.ReferenceCode1 = 'DISABLE'";
                var dis_lov = lv.Database.SqlQuery<int?>(sql).ToList();
                if (dis_lov != null) {
                    foreach (var r in lov_occupationalcategory.Where(c => dis_lov.Contains(c.id))) {
                        r.enable = false;
                    }
                }
            } catch(Exception ex) {

            }
       


            // Employment Status
            var lov_employmentstatus = lv.LOV_EmploymentStatus.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();

            // EducationalLevel
            var lov_educationallevel = lv.LOV_EducationalLevel.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();

            // Service Type
            var lov_servicetype = lv.LOV_ServiceType.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.ServiceTypeId, type = c.ServiceType, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();
            // Service Sub Type
            var lov_servicesubtype = lv.LOV_ServiceSubType.OrderBy(c => c.ServiceSubType)
                                       .Select(c => new { id = c.ServiceSubTypeId, type = c.ServiceType, subtype = c.ServiceSubType, key= c.LookupKey, order= c.SortOrder})
                                       .ToList();

            // Service Status
            var lov_servicestatus = lv.LOV_ServiceStatus
                                      .Select(c => new { id = c.ServiceStatusId, value = c.ServiceStatus, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();
            // Service Priority
            var lov_servicepriority = lv.LOV_ServicePriority
                                        .Select(c => new { id = c.ServicePriorityId, value = c.ServicePriority, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            // Contact Channel
            var lov_contactchannel= lv.LOV_ContactChannel
                                      .Select(c => new { id = c.ContactChannelId, value = c.ContactChannel, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();

            // Complaint Resolution
            var lov_complaintresolution = lv.LOV_ComplaintResolution
                                            .Select(c => new { id = c.ComplaintResolution, value = c.ComplaintResolution, key = c.LookupKey, order = c.SortOrder })
                                            .ToList();

            // Complaint Type
            var lov_complainttype = lv.LOV_ComplaintType
                                      .OrderBy(c => c.ComplaintType)
                                      .Select(c => new { id = c.ComplaintTypeId, value = c.ComplaintType, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();


            // Address Type
            var lov_addresstype = lv.LOV_AddressType
                                   .OrderBy(c => c.LookupValue)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();


            // State
            var lov_state = lv.LOV_State
                              .OrderBy(c => c.LookupValue)
                              .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                              .ToList();

            // Country
            var lov_country = lv.LOV_Country
                                   .OrderBy(c => c.LookupValue)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();

            // Need to enhancement support different auth mode
            // User Name 
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            int authmode = Convert.ToInt32(rs._AuthMode);
            var lov_username = lv.LOV_UserName
                                 .Where(c => c.AuthMode_ == authmode)
                                 .OrderBy(c => c.FullName)
                                 .Select(c => new { id = c.ID, value = c.FullName })
                                 .ToList();

            dynamic lovs = new
            {
                lov_race = lov_race,
                lov_salutation = lov_salutation,
                lov_gender = lov_gender,
                lov_martialstatus = lov_martialstatus,
                lov_prefcommchannel = lov_prefcommchannel,
                lov_annualincome = lov_annualincome,
                lov_occupationalcategory = lov_occupationalcategory,
                lov_employmentstatus = lov_employmentstatus,
                lov_educationallevel = lov_educationallevel,

                lov_addresstype = lov_addresstype,
                lov_state = lov_state,
                lov_country = lov_country,

                lov_servicetype = lov_servicetype,
                lov_servicesubtype = lov_servicesubtype,
                lov_servicestatus = lov_servicestatus,
                lov_servicepriority = lov_servicepriority,
                lov_contactchannel = lov_contactchannel,
                lov_complaintresolution = lov_complaintresolution,
                lov_complainttype = lov_complainttype,
                lov_username = lov_username


            };



            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_Contact(ref lovs);


            return lovs;
        }

        partial void Customize_LOV_Contact(ref object lovs);

        //public partial class OccupDisable
        //{
        //    public int? LookupId { get; set; }
        //}

        #endregion

        #region "Policy"

        public partial class policy_status
        {
            public int prev_status_id { get; set; }
            public string prev_status_key { get; set; }
            public string prev_status_value { get; set; }
            public int cur_status_id { get; set; }
            public string cur_status_key { get; set; }
            public string cur_status_value { get; set; }
            public bool? disabled { get; set; } = false;                // 1.9.2.0 (2018-5-3)
        }

        public partial class PBC
        {
            public string prod_code { get; set; }
            public string benefit_level { get; set; }
            public string coverage { get; set; }
        }


        // 1.9.6.0 (2018-7-16)      Add lov_policy_status_manualuw
        // 2.0.2.0 (2018-10-12)     lov_cancelreason order by LookupList or SortOrder
        // 2.1.3.0 (2021-4-23)      Add pbs (prodcode + benefitlevel)
        public dynamic LOV_Policy(List<Scr_Policy> items)
        {
            if (items != null) {
                var lv = new LOV_Entities();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                IEnumerable<string> prod_codes = items.Select(c => c.ProductCode).Distinct();   // 2.0.2.0 (2018-8-29)

                // 2.1.3.0 (2021-4-23)
                IEnumerable<string> pbs = items.Select(c => c.ProductCode + c.BenefitLevel).Distinct();   // 2.0.2.0 (2018-8-29)


                // Gender 
                var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

                // 2.0.2.0 (2018-10-12)     lov_cancelreason order by LookupList or SortOrder 
                // Cancel Reason
                IEnumerable<LOV_GenericResult> lov_cancelreason = null;
                if ( lv.LOV_SystemConfiguration.Any(c => c.Argument == "PolicyCancelReason_Orderby" && c.ControlValue == "1")) {
                    lov_cancelreason = lv.LOV_CancelReason
                                         .OrderBy(c => c.SortOrder)
                                         .Select(c => new LOV_GenericResult
                                         {
                                             id = c.LookupId,
                                             value = c.LookupValue,
                                             key = c.LookupKey,
                                             order = c.SortOrder
                                         })
                                         .ToList();
                } else {
                    lov_cancelreason = lv.LOV_CancelReason
                                        .OrderBy(c => c.LookupValue)
                                        .Select(c => new LOV_GenericResult
                                        {
                                            id = c.LookupId,
                                            value = c.LookupValue,
                                            key = c.LookupKey,
                                            order = c.SortOrder
                                        })
                                        .ToList();
                }



                // Correspondence Type
                var lov_correspondencetype = lv.LOV_CorrespondenceType
                                 .OrderBy(c => c.LookupValue)
                                 .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                 .ToList();

                // Policy Status
                IEnumerable<policy_status> item1 = lv.LOV_PolicyStatus
                                                .Select(c => new policy_status
                                                {
                                                    prev_status_id = c.LookupId,
                                                    prev_status_key = c.LookupKey,
                                                    prev_status_value = c.LookupValue,
                                                    cur_status_id = c.LookupId,
                                                    cur_status_key = c.LookupKey,
                                                    cur_status_value = c.LookupValue
                                                });
                IEnumerable<policy_status> item2 = from t1 in lv.LOV_PolicyStatusMovement
                                                   join t2 in lv.LOV_PolicyStatus
                                                   on t1.Prev_Status equals t2.LookupKey
                                                   join t3 in lv.LOV_PolicyStatus
                                                   on t1.Cur_Status equals t3.LookupKey
                                                   select new policy_status
                                                   {
                                                       prev_status_id = t2.LookupId,
                                                       prev_status_key = t2.LookupKey,
                                                       prev_status_value = t2.LookupValue,
                                                       cur_status_id = t3.LookupId,
                                                       cur_status_key = t3.LookupKey,
                                                       cur_status_value = t3.LookupValue
                                                   };

                item2 = item2.GroupBy(c => new { c.prev_status_key, c.cur_status_key }).Select(c => c.FirstOrDefault());    // 1.9.8.0 (2018-8-3)  Get distrint items


                var lov_policy_status = new List<policy_status>();
                lov_policy_status.AddRange(item1);
                lov_policy_status.AddRange(item2);

                // 1.9.2.0 (2018-5-3)  Disable to Change to Reinstate for all projects expect SLM.
                if (rs._OperatingClient != "CIMB") {
                    lov_policy_status.Where(c => c.cur_status_key == "IDX_POLICYSTATUS_REINSTATE" && c.prev_status_key != "IDX_POLICYSTATUS_REINSTATE")
                              .ToList().ForEach(c => c.disabled = true);
                }
             

                // Campaign Code (filter by ProductCode)
                var lov_campaigncode = lv.LOV_Campaign
                                         .Where(c => prod_codes.Contains(c.ProductCode))
                                         .Select(c => new LOV_ProdRelatedResult
                                         {
                                             id = c.CampaignId,
                                             prod_code = c.ProductCode,
                                             value = c.CampaignCode
                                         })
                                         .OrderBy(c => c.value)
                                         .ToList();

                // Benefit Level (filter by ProductCode)
                var lov_benefitLevel = lv.LOV_BenefitLevel
                                         .Where(c => prod_codes.Contains(c.ProductCode))
                                         .Select(c => new LOV_ProdRelatedResult
                                         {
                                             id = c.BenefitLevelId,
                                             prod_code = c.ProductCode,
                                             value = c.BenefitLevel
                                         })
                                         .OrderBy(c => c.value)
                                         .ToList();

                // Account Type (filter by ProductCode)
                var lov_accounttype = lv.LOV_AccountType
                                        .Where(c => prod_codes.Contains(c.ProductCode))
                                        .Select(c => new
                                        {
                                            id = c.PaymentMethodId,
                                            value = c.AccountType,
                                            key = c.LookupKey,
                                            prod_code = c.ProductCode,
                                            key_cardtype = c.LookupKey_CardType,
                                            key_setupmethod = c.LookupKey_SetupMethod
                                        })
                                        .OrderBy(c => c.value)
                                        .ToList();

                // Account Type Mask
                var lov_accounttype_mask = lv.LOV_AccountNum_Mask
                                             .AsEnumerable()
                                             .Select(c => new {
                                                id = c.ANMaskId,
                                                key = c.AccountType_LookupKey,
                                                mask = ConvertMask(c.Mask),
                                                len = c.Length
                                            }).ToList();


                // Payment Frequency (filter by ProductCode)
                var lov_paymentfreq = lv.LOV_PaymentFrequency
                                        .Where(c => prod_codes.Contains(c.ProductCode))
                                        .OrderBy(c => c.LookupValue)
                                        .Select(c => new
                                        {
                                            id = c.CoverageId,                  //???
                                            key = c.LookupKey,
                                            value = c.LookupValue,
                                            prod_code = c.ProductCode,
                                            benefit_level = c.BenefitLevel,
                                            coverage = c.Coverage
                                        });


                // Indexation Status
                var lov_indexationstatus = lv.LOV_IndexationStatus.OrderBy(c => c.LookupValue).Select(c => new {
                    id = c.LookupId,
                    key = c.LookupKey,
                    value = c.LookupValue
                }).ToList();

                // Bank Code
                var lov_bankcode = lv.LOV_BankCode.OrderBy(c => c.LookupValue).Select(c => new {
                    id = c.LookupId,
                    key = c.LookupKey,
                    value = c.LookupValue
                }).ToList();


                // ----------------------------------------------------------------------------------------------------------
                // Beneficiary
                var lov_beneficiarytype = lv.LOV_BeneficiaryType.OrderBy(c => c.BeneficiaryType).Select(c => new {
                    id = c.BeneficiaryTypeId,
                    key = c.LookupKey,
                    value = c.BeneficiaryType
                }).ToList();



                var lov_beneficiaryrelationship = lv.LOV_BeneficiaryRelationship.OrderBy(c => c.BeneficiaryRelationship).Select(c => new {
                    id = c.BeneficiaryRelationshipId,
                    key = c.LookupKey,
                    value = c.BeneficiaryRelationship
                }).ToList();

                // -----------------------------------------------------------------------------------------------------------
                // Billing
                var lov_adjustmentreason = lv.LOV_BillAdjustmentReason.OrderBy(c => c.SortOrder)
                                             .Select(c => new { id = c.BillAdjustmentReasonId, value = c.BillAdjustmentReason, key = c.LookupKey, order = c.SortOrder })
                                             .ToList();
                var lov_billmethod = lv.LOV_BillMethod.OrderBy(c => c.SortOrder)
                                       .Select(c => new { id = c.BillMethodId, value = c.BillMethod, key = c.LookupKey, order = c.SortOrder })
                                       .ToList();

                // -----------------------------------------------------------------------------------------------------------
                // DD Process
                var lov_ddsetupmethod = lv.LOV_DDSetupMethod.Where(c => c.LookupKey != "IDX_DDSETUPMETHOD_NULL")    // Excluding null DD setup method
                                                            .OrderBy(c => c.SortOrder)
                                                            .Select(c => c.LookupKey)                               // Output only LookupKey
                                                            .ToList();                  

                var lov_signaturestatus = lv.LOV_SignatureStatus.OrderBy(c => c.SortOrder)
                                            .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder})
                                            .ToList();

                var lov_ddrejectedreason = lv.LOV_DDRejectedReason
                                             .GroupBy(c => c.LookupValue)
                                             .Select(g => new
                                             {
                                                 value = g.Key,
                                                 id = g.Min(d => d.LookupId),
                                                 key = g.Max(d => d.LookupKey)
                                             })
                                             .OrderBy(e => e.value)
                                             .ToList();




                // -----------------------------------------------------------------------------------------------------------
                // Service Request

                // Service Type
                var lov_servicetype = lv.LOV_ServiceType.OrderBy(c => c.SortOrder)
                                             .Select(c => new { id = c.ServiceTypeId, type = c.ServiceType, key = c.LookupKey, order = c.SortOrder })
                                             .ToList();
                // Service Sub Type
                var lov_servicesubtype = lv.LOV_ServiceSubType.OrderBy(c => c.ServiceSubType)
                                           .Select(c => new { id = c.ServiceSubTypeId, type = c.ServiceType, subtype = c.ServiceSubType, key = c.LookupKey, order = c.SortOrder })
                                           .ToList();

                // Service Status
                var lov_servicestatus = lv.LOV_ServiceStatus
                                          .Select(c => new { id = c.ServiceStatusId, value = c.ServiceStatus, key = c.LookupKey, order = c.SortOrder })
                                          .ToList();
                // Service Priority
                var lov_servicepriority = lv.LOV_ServicePriority
                                            .Select(c => new { id = c.ServicePriorityId, value = c.ServicePriority, key = c.LookupKey, order = c.SortOrder })
                                            .ToList();

                // Contact Channel
                var lov_contactchannel = lv.LOV_ContactChannel
                                          .Select(c => new { id = c.ContactChannelId, value = c.ContactChannel, key = c.LookupKey, order = c.SortOrder })
                                          .ToList();

                // Complaint Resolution
                var lov_complaintresolution = lv.LOV_ComplaintResolution
                                                .Select(c => new { id = c.ComplaintResolution, value = c.ComplaintResolution, key = c.LookupKey, order = c.SortOrder })
                                                .ToList();

                // Complaint Type
                var lov_complainttype = lv.LOV_ComplaintType
                                          .OrderBy(c => c.ComplaintType)
                                          .Select(c => new { id = c.ComplaintTypeId, value = c.ComplaintType, key = c.LookupKey, order = c.SortOrder })
                                          .ToList();


                // Need to enhancement support different auth mode
                // User Name 
                int authmode = Convert.ToInt32(rs._AuthMode);
                var lov_username = lv.LOV_UserName
                                     .Where(c => c.AuthMode_ == authmode)
                                     .OrderBy(c => c.FullName)
                                     .Select(c => new { id = c.ID, value = c.FullName })
                                     .ToList();


                // 1.9.6.0 (2018-7-16)
                var lov_policy_status_manualuw = lv.LOV_PolicyStatusManualUW
                                                   .Select(c => c.Status_LookupKey)
                                                   .ToList();


                dynamic lovs = new
                {
                    //lov_search_pol = lov_search_pol,

                    lov_gender = lov_gender,

                    lov_policy_status = lov_policy_status,
                    lov_campaigncode = lov_campaigncode,
                    lov_benefitLevel = lov_benefitLevel,
                    lov_cancelreason = lov_cancelreason,
                    lov_correspondencetype = lov_correspondencetype,
                    lov_paymentfreq = lov_paymentfreq,
                    lov_accounttype = lov_accounttype,
                    lov_accounttype_mask = lov_accounttype_mask,
                    lov_indexationstatus = lov_indexationstatus,
                    lov_bankcode = lov_bankcode,

                    lov_beneficiarytype = lov_beneficiarytype,
                    lov_beneficiaryrelationship = lov_beneficiaryrelationship,


                    lov_adjustmentreason = lov_adjustmentreason,
                    lov_billmethod = lov_billmethod,

                    lov_ddsetupmethod = lov_ddsetupmethod,
                    lov_signaturestatus = lov_signaturestatus,
                    lov_ddrejectedreason = lov_ddrejectedreason,

                    lov_servicetype = lov_servicetype,
                    lov_servicesubtype = lov_servicesubtype,
                    lov_servicestatus = lov_servicestatus,
                    lov_servicepriority = lov_servicepriority,
                    lov_contactchannel = lov_contactchannel,
                    lov_complaintresolution = lov_complaintresolution,
                    lov_complainttype = lov_complainttype,
                    lov_username = lov_username,

                    // 1.9.6.0 (2018-7-16)
                    lov_policy_status_manualuw = lov_policy_status_manualuw

                };


                // ---------------------------------------------------------------------------------------------------------------------------
                // Customize
                Customize_LOV_Policy(ref lovs, prod_codes, pbs); // 2.1.3.0 (2021-4-23)

                return lovs;

            }

            return null;
   
        }

        // 2.0.2.0 (2018-8-29)  Add  parameter
        // 2.1.3.0 (2021-4-23)  Add  pbs (Product Code + Benefit Level
        partial void Customize_LOV_Policy(ref object lovs, IEnumerable<string> prod_codes, IEnumerable<string> pbs);

        // in order to support ui.mask, here is to convert existing masking format
        // e.g. 9999\-9999\-9999\-9999 -> 9999-9999-9999-9999
        private string ConvertMask(string mask)
        {
            return mask.Replace("\\-", "-");
        }
        #endregion

        // 1.9.2.0 (2018-4-26)      Add lov_state
        // 1.9.3.0 (2018-5-16)      Add lov_claimreason, lov_claimadviseonrenew
        #region "Claim"
        public dynamic LOV_Claim(List<Scr_Claim> items)
        {
            var lv = new LOV_Entities();

            // ---------------------------------------------------------
            var lov_claim_form_mapping = lv.LOV_ClaimMappingForms.Select(c => new {
                id = c.ClaimFormsId,
                claimbenefit_key = c.ClaimBenefit_Key,
                claimnature_key = c.ClaimNature_Key,
                form = "partial_details_" + c.FormName.ToLower()
            });


            // ----------------------------------------------------------------------------------------------------------
            // Assessment Status
            var lov_assessmentstatus = lv.LOV_ClaimAssessmentStatus.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();
            // Decline Reason
            var lov_declinereason = lv.LOV_ClaimDeclineReason.OrderBy(c => c.SortOrder)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();


            // -----------------------------------------------------------------------------------------------------------
            // Gender 
            var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            // -----------------------------------------------------------------------------------------------------------
            // Service Request

            // Service Type
            var lov_servicetype = lv.LOV_ServiceType.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.ServiceTypeId, type = c.ServiceType, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();
            // Service Sub Type
            var lov_servicesubtype = lv.LOV_ServiceSubType.OrderBy(c => c.ServiceSubType)
                                       .Select(c => new { id = c.ServiceSubTypeId, type = c.ServiceType, subtype = c.ServiceSubType, key = c.LookupKey, order = c.SortOrder })
                                       .ToList();

            // Service Status
            var lov_servicestatus = lv.LOV_ServiceStatus
                                      .Select(c => new { id = c.ServiceStatusId, value = c.ServiceStatus, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();
            // Service Priority
            var lov_servicepriority = lv.LOV_ServicePriority
                                        .Select(c => new { id = c.ServicePriorityId, value = c.ServicePriority, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            // Contact Channel
            var lov_contactchannel = lv.LOV_ContactChannel
                                      .Select(c => new { id = c.ContactChannelId, value = c.ContactChannel, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();

            // Complaint Resolution
            var lov_complaintresolution = lv.LOV_ComplaintResolution
                                            .Select(c => new { id = c.ComplaintResolution, value = c.ComplaintResolution, key = c.LookupKey, order = c.SortOrder })
                                            .ToList();

            // Complaint Type
            var lov_complainttype = lv.LOV_ComplaintType
                                      .OrderBy(c => c.ComplaintType)
                                      .Select(c => new { id = c.ComplaintTypeId, value = c.ComplaintType, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();


            // 1.9.2.0 (2018-4-28)
            // State
            var lov_state = lv.LOV_State
                              .OrderBy(c => c.LookupValue)
                              .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                              .ToList();

            // 1.9.3.0 (2018-5-16)
            var lov_claimreason = lv.LOV_ClaimReason
                                      .OrderBy(c => c.LookupValue)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();

            var lov_claimadviseonrenew = lv.LOV_ClaimAdviseOnRenew
                                      .OrderBy(c => c.LookupValue)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();


            // Need to enhancement support different auth mode
            // User Name 
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            int authmode = Convert.ToInt32(rs._AuthMode);
            var lov_username = lv.LOV_UserName
                                 .Where(c => c.AuthMode_ == authmode)
                                 .OrderBy(c => c.FullName)
                                 .Select(c => new { id = c.ID, value = c.FullName })
                                 .ToList();


            // 2.0.5.0 (2019-3-11)
            // Search
            var exclude_lst = new List<string>();
            exclude_lst.Add("_pv_status_lk");                   
            var rename_lst = new List<RenameDisplayNameModel>();
            Customize_LOV_Claim_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
            var lov_search_pol = SearchField.LoadEntity_DataField(new Scr_Policy(), exclude_lst.ToArray(), rename_lst);        

            dynamic lovs = new {
                lov_search_pol = lov_search_pol,
                lov_claim_form_mapping = lov_claim_form_mapping,

                lov_gender = lov_gender,

                lov_assessmentstatus = lov_assessmentstatus,
                lov_declinereason = lov_declinereason,

                lov_servicetype = lov_servicetype,
                lov_servicesubtype = lov_servicesubtype,
                lov_servicestatus = lov_servicestatus,
                lov_servicepriority = lov_servicepriority,
                lov_contactchannel = lov_contactchannel,
                lov_complaintresolution = lov_complaintresolution,
                lov_complainttype = lov_complainttype,
                lov_username = lov_username,

                lov_state = lov_state,
                lov_claimreason = lov_claimreason,
                lov_claimadviseonrenew = lov_claimadviseonrenew

            };


            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_Claim(ref lovs);

            return lovs;
        }

        partial void Customize_LOV_Claim_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst);

        partial void Customize_LOV_Claim(ref object lovs);
        #endregion

        #region "Product"
        public dynamic LOV_Product(List<Scr_Product> items)
        {
            var lv = new LOV_Entities();

            var lov_sponsor = lv.LOV_Sponsor.OrderBy(c => c.LookupValue)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            var lov_producttype = lv.LOV_ProductType.OrderBy(c => c.LookupValue )
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();


            var lov_productratetype = lv.LOV_ProductRateType.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            var lov_rateplanoption = lv.LOV_RatePlanOption.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_premiumtaxspec = lv.LOV_PremiumTaxSpec.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_reratetype = lv.LOV_RerateType.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_maturityon = lv.LOV_MaturityOn.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_coverstartbasis = lv.LOV_CoverStartBasis.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_policyoption = lv.LOV_PolicyOption.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_indexationoption = lv.LOV_IndexationOption.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_currencycode = lv.LOV_CurrencyCode.OrderBy(c => c.LookupValue)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_campaignstatus = lv.LOV_CampaignStatus.OrderBy(c => c.LookupValue)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();


            var lov_reinsurer = lv.LOV_Reinsurance.OrderBy(c => c.LookupValue)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();


            var lov_accounttype = lv.LOV_AccountType_Product.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_cardtype = lv.LOV_CardType.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_ddsetupmethod = lv.LOV_DDSetupMethod.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();


            var lov_processingmethod = lv.LOV_ProcessingMethod.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_chargetype = lv.LOV_ChargeType.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_paidon = lv.LOV_PaidOn.OrderBy(c => c.LookupValue)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();


            var lov_insuredtype = lv.LOV_InsuredType
                                    .Where(c => c.LookupKey != "IDX_INSUREDTYPE_POLICYHOLDER")
                                    .OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.InsuredTypeId, value = c.InsuredType, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();


            var lov_coverduration = lv.LOV_CoverDuration.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_covercode = lv.LOV_CoverCode.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();


            dynamic lovs = new
            {
                lov_sponsor = lov_sponsor,
                lov_producttype = lov_producttype,
                lov_productratetype = lov_productratetype,
                lov_rateplanoption = lov_rateplanoption,
                lov_premiumtaxspec = lov_premiumtaxspec,
                lov_reratetype = lov_reratetype,
                lov_maturityon = lov_maturityon,
                lov_coverstartbasis = lov_coverstartbasis,
                lov_policyoption = lov_policyoption,
                lov_indexationoption = lov_indexationoption,
                lov_currencycode = lov_currencycode,

                lov_campaignstatus = lov_campaignstatus,

                lov_accounttype = lov_accounttype,
                lov_cardtype = lov_cardtype,
                lov_ddsetupmethod = lov_ddsetupmethod,
                lov_processingmethod = lov_processingmethod,

                lov_chargetype = lov_chargetype,
                lov_paidon = lov_paidon,


                lov_insuredtype = lov_insuredtype,
                lov_gender = lov_gender,

                lov_coverduration = lov_coverduration,
                lov_covercode = lov_covercode,

                lov_reinsurer = lov_reinsurer
            };

            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_Product(ref lovs);

            return lovs;
        }

        partial void Customize_LOV_Product(ref object lovs);
        #endregion

        // 1.9.6.0 (2018-7-10)      Add QueryActiveDirectory
        #region "Users"
        public dynamic LOV_User(List<Scr_Users> items)
        {
            var lv = new LOV_Entities();

            var lov_function = lv.LOV_FunctionalCategory.OrderBy(c => c.SortOrder)
                                 .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                 .ToList();

            var lov_department = lv.LOV_DepartmentalCategory.OrderBy(c => c.SortOrder)
                                 .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                 .ToList();

            var db = new RL2_Entities();
            var lov_permissiontemplate = db.Scr_Users.Where(c => c.Template_.Value).OrderBy(c => c.FullName)
                                           .Select(c => new GenericResult { id = c.UserID_, value = c.FullName })
                                           .ToList();

            dynamic lovs = new
            {
                lov_function = lov_function,
                lov_department = lov_department,
                lov_permissiontemplate = lov_permissiontemplate,
            };


            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {
                var lov_authmode = new List<GenericResult>
                {
                    new GenericResult {id = 1, value = Resource.str_AuthMode_SQLProvider },
                    new GenericResult {id = 2, value = Resource.str_AuthMode_ADProvider }
                };
                dynamic lovs_role_based = new
                {
                    lov_authmode = lov_authmode
                };
                lovs = TypeMerger.Merger.Merge(lovs, lovs_role_based);
            }

            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_User(ref lovs);

            return lovs;
        }

        // 2.2.3.0 (2023-01-05)
        partial void Customize_LOV_User(ref object lovs);
        #endregion

        #region "Template"
        public dynamic LOV_Template(List<Scr_Users> items)
        {
           

            var db = new RL2_Entities();
            var lov_permissiontemplate = db.Scr_Users.Where(c => c.Template_.Value).OrderBy(c => c.FullName)
                                           .Select(c => new GenericResult { id = c.UserID_, value = c.FullName })
                                           .ToList();

            dynamic lovs = new
            {
               
                lov_permissiontemplate = lov_permissiontemplate


            };

            return lovs;
        }
        #endregion

        // 2.2.4.0 (2023-01-05)
        #region "Role"
        public dynamic LOV_Role(List<Scr_Role> items)
        {

            dynamic lovs = new {

            };

            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_Role(ref lovs);


            return lovs;
        }

        partial void Customize_LOV_Role(ref object lovs);
        #endregion

        // 2.1.3.0 (2021-5-13)     lov_occupationalcategory output result use LOV_GenericResult2
        #region "SalesUploadFiles"
        public dynamic LOV_SalesUploadFiles(List<Scr_SalesUpload_StagingTable> items)
        {


            var lv = new LOV_Entities();

            // --------------------------------------------------------------------------------------------------------------------------
            // Contact Details

            // Race
            var lov_race = lv.LOV_Race.OrderBy(c => c.SortOrder)
                          .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                          .ToList();

            // Salutation (Title)
            var lov_salutation = lv.LOV_Salutation.OrderBy(c => c.SortOrder)
                        .Select(c => new { id = c.LookupId, value = c.LookupValue, order = c.SortOrder })
                        .ToList();

            // Gender 
            var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            // Marital Status
            var lov_maritalstatus = lv.LOV_MaritalStatus.OrderBy(c => c.SortOrder)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();
            // Pref Comm Ch
            var lov_prefcommchannel = lv.LOV_PrefCommChannel.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();


            // Address Type
            var lov_addresstype = lv.LOV_AddressType
                                   .OrderBy(c => c.LookupValue)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();


            // State
            var lov_state = lv.LOV_State
                              .OrderBy(c => c.LookupValue)
                              .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                              .ToList();

            // Country
            var lov_country = lv.LOV_Country
                                   .OrderBy(c => c.LookupValue)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();

     

            // Product Code (All)
            var lov_prodcode_all = lv.LOV_Product
                                     .Where(c => !string.IsNullOrEmpty(c.ProductCode))
                                     .OrderBy(c => c.ProductCode)
                                     .Select(c => new
                                     {
                                         id = c.ProductId,
                                         value = c.ProductCode
                                     });

            // --------------------------------------------------------------------------------------------------------------------------
            // Segementation Data

            // Annual Income
            var lov_annualincome = lv.LOV_AnnualIncome.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            // 2.1.3.0 (2021-5-13)
            // Occupational Category   Support ReferenceCode1 = DISABLE
            var lov_occupationalcategory = lv.LOV_OccupationalCategory.OrderBy(c => c.LookupValue)
                                             .Select(c => new LOV_GenericResult2 { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                             .ToList();
            try {
                string sql = "SELECT a.LookupId FROM[dbo].[LookupList] a inner join[dbo].[LookupListType] b on a.LookupListTypeID = b.LookupListTypeID where b.LookupListTypeName = 'Occupational Category' and a.ReferenceCode1 = 'DISABLE'";
                var dis_lov = lv.Database.SqlQuery<int?>(sql).ToList();
                if (dis_lov != null) {
                    foreach (var r in lov_occupationalcategory.Where(c => dis_lov.Contains(c.id))) {
                        r.enable = false;
                    }
                }
            }
            catch (Exception ex) {

            }

            // Employment Status
            var lov_employmentstatus = lv.LOV_EmploymentStatus.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();

            // EducationalLevel
            var lov_educationallevel = lv.LOV_EducationalLevel.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();


            // --------------------------------------------------------------------------------------------------------------------------
            // Beneficiary

            var lov_beneficiaryrelationship = lv.LOV_BeneficiaryRelationship.OrderBy(c => c.BeneficiaryRelationship)
                                                .Select(c => new
                                                {
                                                        id = c.BeneficiaryRelationshipId,
                                                        key = c.LookupKey,
                                                        value = c.BeneficiaryRelationship
                                                }).ToList();


            dynamic lovs = new
            {
                lov_race = lov_race,
                lov_salutation = lov_salutation,
                lov_gender = lov_gender,
                lov_maritalstatus = lov_maritalstatus,
                lov_prefcommchannel = lov_prefcommchannel,

                lov_addresstype = lov_addresstype,
                lov_state = lov_state,
                lov_country = lov_country,



                lov_annualincome = lov_annualincome,
                lov_occupationalcategory = lov_occupationalcategory,
                lov_employmentstatus = lov_employmentstatus,
                lov_educationallevel = lov_educationallevel,

                lov_beneficiaryrelationship = lov_beneficiaryrelationship,

                lov_prodcode_all = lov_prodcode_all
            };

            // --------------------------------------------------------------------------------------------------------------------------
            // Product and PaymentDetails

            var prod_codes = items.Select(c => c.ProductCode).Distinct();
            dynamic lovs_pp = LOV_SalesUploadFiles_Product_Payment(prod_codes);

            lovs = TypeMerger.Merger.Merge(lovs, lovs_pp);


            // ---------------------------------------------------------------------------------------------------------------------------
            // Customize
            Customize_LOV_SalesUploadFiles(ref lovs);       // 1.9.2.0 (2018-4-23)

            return lovs;
        }

        // 1.9.2.0 (2018-4-23)
        partial void Customize_LOV_SalesUploadFiles(ref object lovs);

        public dynamic LOV_SalesUploadFiles_Product_Payment(IEnumerable<string> prod_codes)
        {
            var lv = new LOV_Entities();

            // Product Code  (filter by ProductCode)
            var lov_prodcode = lv.LOV_Product
                                 .Where(c => !string.IsNullOrEmpty(c.ProductCode) && prod_codes.Contains(c.ProductCode))
                                 .OrderBy(c => c.ProductCode)
                                 .Select(c => new
                                 {
                                     id = c.ProductId,
                                     value = c.ProductCode
                                 });


            // Campaign Code (filter by ProductCode)
            var lov_campaigncode = lv.LOV_Campaign
                                     .Where(c => prod_codes.Contains(c.ProductCode))
                                     .Select(c => new
                                     {
                                         id = c.CampaignId,
                                         prod_code = c.ProductCode,
                                         value = c.CampaignCode
                                     })
                                     .OrderBy(c => c.value)
                                     .ToList();

            // Benefit Level (filter by ProductCode)
            var lov_benefitLevel = lv.LOV_BenefitLevel
                                     .Where(c => prod_codes.Contains(c.ProductCode))
                                     .Select(c => new
                                     {
                                         id = c.BenefitLevelId,
                                         prod_code = c.ProductCode,
                                         value = c.BenefitLevel
                                     })
                                     .OrderBy(c => c.value)
                                     .ToList();

            // Account Type (filter by ProductCode)
            var lov_accounttype = lv.LOV_AccountType
                                    .Where(c => prod_codes.Contains(c.ProductCode))
                                    .Select(c => new
                                    {
                                        id = c.PaymentMethodId,
                                        value = c.AccountType,
                                        key = c.LookupKey,
                                        prod_code = c.ProductCode,
                                        key_cardtype = c.LookupKey_CardType,
                                        key_setupmethod = c.LookupKey_SetupMethod
                                    })
                                    .OrderBy(c => c.value)
                                    .ToList();

            // Payment Frequency (filter by ProductCode)
            var lov_paymentfreq = lv.LOV_PaymentFrequency
                                    .Where(c => prod_codes.Contains(c.ProductCode))
                                    .OrderBy(c => c.LookupValue)
                                    .Select(c => new
                                    {
                                        id = c.CoverageId,                  //???
                                        key = c.LookupKey,
                                        value = c.LookupValue,
                                        prod_code = c.ProductCode,
                                        benefit_level = c.BenefitLevel,
                                        coverage = c.Coverage
                                    });

            // Coverage (filter by ProductCode)
            var lov_coverage = lv.LOV_Coverage
                                 .Where(c => prod_codes.Contains(c.ProductCode))
                                 .OrderBy(c => c.SortOrder)
                                 .Select(c => new
                                 {
                                     id = c.CoverageId,                  //???
                                     key = c.LookupKey,
                                     value = c.Coverage,
                                     prod_code = c.ProductCode,
                                     benefit_level = c.BenefitLevel,
                                     payment_freq = c.PaymentFrequency,
                                     coverage = c.Coverage
                                 });


            // Account Type Mask
            var lov_accounttype_mask = lv.LOV_AccountNum_Mask
                                         .AsEnumerable()
                                         .Select(c => new {
                                             id = c.ANMaskId,
                                             key = c.AccountType_LookupKey,
                                             mask = ConvertMask(c.Mask),
                                             len = c.Length
                                         }).ToList();

            dynamic lovs = new
            {
                lov_prodcode = lov_prodcode,
                lov_campaigncode = lov_campaigncode,
                lov_benefitLevel = lov_benefitLevel,
                lov_accounttype = lov_accounttype,
                lov_accounttype_mask = lov_accounttype_mask,
                lov_paymentfreq = lov_paymentfreq,
                lov_coverage = lov_coverage
            };

            return lovs;
        }

        #endregion

        #region "AllTransaction"
        public dynamic LOV_AllTransaction()
        {
            var lv = new LOV_Entities();

            var lov_paymentstatus = lv.LOV_PaymentStatus.OrderBy(c => c.SortOrder)
                                        .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                        .ToList();

            var lov_bankrejectreason = lv.LOV_BankRejectReason.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder, processing_method = c.ProcessingMethod })
                                         .ToList();

            var lov_billingtype = lv.LOV_BillingType.OrderBy(c => c.SortOrder)
                                      .Select(c => new { id = c.BillingTypeId, value = c.BillingType, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();

            var lov_processingmethod = lv.LOV_ProcessingMethod.OrderBy(c => c.SortOrder)
                                       .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                       .ToList();

            dynamic lovs = new
            {
                lov_paymentstatus = lov_paymentstatus,
                lov_bankrejectreason = lov_bankrejectreason,
                lov_billingtype = lov_billingtype,
                lov_processingmethod = lov_processingmethod
            };
            return lovs;
        }
        #endregion

        #region "Utilities"
        private dynamic Combine(params dynamic[] items)
        {
            var result = new ExpandoObject();
            var d = result as IDictionary<string, object>; //work with the Expando as a Dictionary
            foreach (dynamic item in items) {
                if (item != null) {
                    var dictionary = (IDictionary<string, object>)item;
                    foreach (var pair in dictionary) {
                        d[pair.Key] = pair.Value;
                    }
                }
            }
            return result;
        }
        #endregion

    }
}