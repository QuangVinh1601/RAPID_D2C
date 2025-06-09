using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Controllers;

namespace RAPID_Angular.Helper
{

    public partial class LoadLOV
    {

        #region "Contact"
        partial void Customize_LOV_Contact(ref object lovs)
        {

            var lv = new LOV_Entities();

            var lov_dmcphonetype = lv.LOV_DMCPhoneType.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            var lov_personalidtype = lv.LOV_PersonalIDType.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            var lov_heightunit = lv.LOV_HeightUnit.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_weightunit = lv.LOV_WeightUnit.OrderBy(c => c.SortOrder)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();


            var lov_religionstatus = lv.LOV_ReligionStatus.OrderBy(c => c.SortOrder)
                               .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                               .ToList();

            var lov_smokingstatus = lv.LOV_SmokingStatus.OrderBy(c => c.SortOrder)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();

            var lov_occupationclass = lv.LOV_OccupationClass.OrderBy(c => c.LookupValue)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

          



            var lovs_d2c = new
            {
                lov_dmcphonetype = lov_dmcphonetype,
                lov_personalidtype = lov_personalidtype,
                lov_heightunit = lov_heightunit,
                lov_weightunit = lov_weightunit,
                lov_occupationclass = lov_occupationclass,
                lov_smokingstatus = lov_smokingstatus,
                lov_religionstatus = lov_religionstatus
            };

            lovs = TypeMerger.Merger.Merge(lovs, lovs_d2c);


        }
        #endregion

        // 2.2.2.0 (2022-8-19)      EII
        #region "SalesUploadFiles"
        partial void Customize_LOV_SalesUploadFiles(ref object lovs)
        {
            var lv = new LOV_Entities();

            var lov_dmcphonetype = lv.LOV_DMCPhoneType.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            var lov_personalidtype = lv.LOV_PersonalIDType.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();

            var lov_heightunit = lv.LOV_HeightUnit.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_weightunit = lv.LOV_WeightUnit.OrderBy(c => c.SortOrder)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();


            var lov_religionstatus = lv.LOV_ReligionStatus.OrderBy(c => c.SortOrder)
                               .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                               .ToList();

            var lov_smokingstatus = lv.LOV_SmokingStatus.OrderBy(c => c.SortOrder)
                                   .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                   .ToList();

            var lov_occupationclass = lv.LOV_OccupationClass.OrderBy(c => c.LookupValue)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            var lov_accountholder_relationship = lv.LOV_AccountHolderRelationship.OrderBy(c => c.LookupValue)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();


            var lovs_d2c = new
            {
                lov_dmcphonetype = lov_dmcphonetype,
                lov_personalidtype = lov_personalidtype,
                lov_heightunit = lov_heightunit,
                lov_weightunit = lov_weightunit,
                lov_occupationclass = lov_occupationclass,
                lov_smokingstatus = lov_smokingstatus,
                lov_religionstatus = lov_religionstatus,
                lov_accountholder_relationship = lov_accountholder_relationship
            };

            lovs = TypeMerger.Merger.Merge(lovs, lovs_d2c);

            // 2.2.2.0 (2022-8-19)  EII
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._OperatingClient.ToLower() == "eii") {
                // EII
                try {

                    // Payment Source
                    List<LOVResult> lov_paymentsource = null;
                    string sql_cmd = "select * from r2_LOV_PaymentSource order by SortOrder";
                    lov_paymentsource = lv.Database.SqlQuery<LOV_Result>(sql_cmd)
                                     .Select(c => new LOVResult {
                                         id = c.LookupId,
                                         value = c.LookupValue,
                                         key = c.LookupKey,
                                         order = c.SortOrder
                                     }).ToList();

                    var lovs_eii = new {
                        lov_paymentsource = lov_paymentsource
                    };
                    lovs = TypeMerger.Merger.Merge(lovs, lovs_eii);

                }
                catch (Exception ex) {

                }

            }

        }
        #endregion

        // 2.0.9.0 (2019-11-14)     BSOMPO: Send SMS
        // 2.1.3.0 (2021-4-23)      BSOMPO: Change Plan Rule
        // 2.2.1.0 (2022-2-8)       EII:  Xendit
        // 2.2.1.0 (2022-2-18)      Correspondence Type (Regenerate)
        // 2.2.2.0 (2022-8-11)      EII
        #region "Policy"
        partial void Customize_LOV_Policy(ref object lovs, IEnumerable<string> prod_codes, IEnumerable<string> pbs)
        {
            string sql_cmd;
            var lv = new LOV_Entities();

            var lov_accountholder_relationship = lv.LOV_AccountHolderRelationship.OrderBy(c => c.LookupValue)
                              .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                              .ToList();

            string[] billingtype_lk = {
                                        "IDX_INVOICETYPE_CREDIT-ADJUSTMENT",
                                        "IDX_INVOICETYPE_DEBIT-ADJUSTMENT",
                                        "IDX_INVOICETYPE_SUSPENSE-DEPOSIT"          // 1.3.3.236 (2014-5-30) for D2C
                                      };
            var lov_billingtype = lv.LOV_BillingType
                                    .Where(c => billingtype_lk.Any(d => d == c.LookupKey))
                                    .OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.BillingTypeId, value = c.BillingType, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();



            // Billing Type (All Type)
            var lov_billingtype_all = lv.LOV_BillingType.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.BillingTypeId, value = c.BillingType, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            // 2.0.2.0 (2018-8-29)
            // Get Prod Code listing if Prod Code not READ ONLY in Policy Screen
            var lov_productcode = new List<LOV_ProdRelatedResult>();
            if (prod_codes != null && lv.LOV_SystemConfiguration.Any(c => c.Argument == "Policy_ProdCode_ReadOnly" && c.ControlValue == "0")) {
                var db = new RL2_Entities();
                foreach (string r in prod_codes) {
                    string prod_code_org = db.Scr_Product.Where(c => c.ProductCode == r).Select(c => c.OriginalProductCode).FirstOrDefault();
                    if (!string.IsNullOrEmpty(prod_code_org)) {
                        lov_productcode.AddRange(
                                       db.Scr_Product
                                         .Where(c => c.OriginalProductCode == prod_code_org)
                                         .Select(c => new LOV_ProdRelatedResult
                                        {
                                            id = c.ProductId,
                                            prod_code = r,
                                            value = c.ProductCode
                                        })
                                     );
                    }
                }
            }

            // ------------------------------------------------------------------------------------------------------------------------------
            // 2.2.1.0 (2022-2-18)      Correspondence Type (Regenerate)
            var lov_corr_type_regen = new List<LOVResult>();
            //lov_corr_type_regen.AddRange(
            //        lv.LOV_CorrespondenceType
            //          .Where(c => c.LookupKey == "IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK")
            //          .Select(c => new LOVResult { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
            //          .ToList()
            //    );

            //string[] excl_corrs = { "IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK" , "IDX_POLICYCORRESPONDENCE_NULL" };
            //lov_corr_type_regen.AddRange(
            //        lv.LOV_CorrespondenceType
            //          .Where(c => !excl_corrs.Contains(c.LookupKey))
            //          .Select(c => new LOVResult { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
            //          .ToList()
            //    );

            string[] epolicy_lst = {
                    "IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK" ,
                    //"IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK_FAILED_UPLOAD",
                    //"IDX_POLICYCORRESPONDENCE_FULFILLMENTPACK_ENGLISH"
                };
            lov_corr_type_regen.AddRange(
                    lv.LOV_CorrespondenceType
                      .Where(c => epolicy_lst.Contains(c.LookupKey))
                      .Select(c => new LOVResult { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                      .ToList()
                );

            int i = 1;
            foreach (var r in lov_corr_type_regen) {
                r.order = i;
                i = i + 1;
            }

            // ------------------------------------------------------------------------------------------------------------------------------
            // 2.2.1.0 (2022-2-18)   SMS
            List<LOVResult> lov_smstype = null;
            try {
                sql_cmd = "select * from r2_LOV_SMSType order by SortOrder";
                lov_smstype = lv.Database.SqlQuery<LOV_Result>(sql_cmd)
                                         .Select(c => new LOVResult {
                                             id = c.LookupId,
                                             value = c.LookupValue,
                                             key = c.LookupKey,
                                             order = c.SortOrder
                                         }).ToList();
            } catch(Exception ex) {

            }
           

            var lovs_d2c = new
            {
                lov_billingtype_all = lov_billingtype_all,
                lov_billingtype = lov_billingtype,

                lov_accountholder_relationship = lov_accountholder_relationship,
                lov_productcode = lov_productcode,                                       // 2.0.2.0 (2018-8-29)

                lov_smstype = lov_smstype,                                               // 2.2.1.0 (2022-2-18)

                lov_corr_type_regen = lov_corr_type_regen                                // 2.2.1.0 (2022-2-18)
            };

            lovs = TypeMerger.Merger.Merge(lovs, lovs_d2c);

            // 2.0.9.0 (2019-11-14)     BSOMPO: Send SMS
            // 2.2.1.0 (2022-2-8)       EII:  Xendit
            // 2.3.2.0 (2025-6-7)       BSOMPO: Mark NOT USE Code
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {

                if (rs._OperatingClient.ToLower() == "bsompo") {

                    //// 2.1.3.0 (2021-4-23)      BSOMPO: Change Plan Rule      
                    //var lov_chgplan_rule = lv.LOV_ChangePlanRule
                    //                         .Where(c => pbs.Contains(c.PB))
                    //                         .Select(c => new {
                    //                             p = c.ProductCode,
                    //                             bo = c.BL_Prev,
                    //                             bn = c.BL_Curr
                    //                         }).ToList();

                    //// 2.1.3.0 (2021-5-7)       BSOMPO: Change Plan Rule
                    //var lov_chgplan_rule_prod = lv.LOV_ChangePlanRule.Select(c => c.ProductCode).Distinct();

                    //var lovs_bsompo = new {
                       
                    //    lov_chgplan_rule = lov_chgplan_rule,
                    //    lov_chgplan_rule_prod = lov_chgplan_rule_prod               // 2.1.3.0 (2021-5-7)
                    //};
                    //lovs = TypeMerger.Merger.Merge(lovs, lovs_bsompo);

                    ////if (lov_smstype != null) {
                    ////    var lovs_bsompo = new {
                    ////        lov_smstype = lov_smstype.Select(c => new 
                    ////        {
                    ////            id = c.LookupId,
                    ////            value = c.LookupValue,
                    ////            key = c.LookupKey,
                    ////            order = c.SortOrder
                    ////        })

                    ////    };
                    ////    lovs = TypeMerger.Merger.Merge(lovs, lovs_bsompo);
                    ////}



                }
                else if (rs._OperatingClient.ToLower() == "eii") {
                    // EII
                    try {
                        
                        // Xendit Avaible Banks
                        sql_cmd = "SELECT * FROM [dbo].[Xendit_AvailbleBanks] order by BankCode";
                        var lov_available_banks = lv.Database.SqlQuery<XenditAvailbleBank>(sql_cmd).ToList();
                        foreach (var r in lov_available_banks) {
                            r.value = string.Format("{0} ({1})", r.BankCode, r.BankName);
                        }

                        // Payment Source
                        List<LOVResult> lov_paymentsource = null;
                        sql_cmd = "select * from r2_LOV_PaymentSource order by SortOrder";
                        lov_paymentsource = lv.Database.SqlQuery<LOV_Result>(sql_cmd)
                                         .Select(c => new LOVResult {
                                             id = c.LookupId,
                                             value = c.LookupValue,
                                             key = c.LookupKey,
                                             order = c.SortOrder
                                         }).ToList();

                        var lovs_eii = new {
                            lov_available_banks = lov_available_banks,
                            lov_paymentsource = lov_paymentsource
                        };
                        lovs = TypeMerger.Merger.Merge(lovs, lovs_eii);


                    } catch(Exception ex) {

                    }
                   
                }

            }

        }

        public class XenditAvailbleBank
        { 
            public string value { get; set; }
            public string BankCode { get; set; }
            public string BankName { get; set; }
        }

        #endregion

        #region "Claim"
        partial void Customize_LOV_Claim(ref object lovs)
        {
            var lv = new LOV_Entities();

            var lov_claimpaymenttype = lv.LOV_ClaimPaymentType.OrderBy(c => c.SortOrder)
                                       .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                       .ToList();

            var lov_claimpaymentmedia = lv.LOV_PaymentMedia.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            var lov_claimpaymentstatus = lv.LOV_ClaimPaymentStatus.OrderBy(c => c.SortOrder)
                                      .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                      .ToList();

            // ----------------------------------------------------------------------------------
            var lovs_d2c = new
            {
                lov_claimpaymenttype = lov_claimpaymenttype,
                lov_claimpaymentmedia = lov_claimpaymentmedia,
                lov_claimpaymentstatus = lov_claimpaymentstatus
            };
            lovs = TypeMerger.Merger.Merge(lovs, lovs_d2c);
        }

        // 2.0.5.0 (2019-3-11)  BSOMPO: Change Caption - Policy No. => Cover Note No.
        partial void Customize_LOV_Claim_LoadEntity_DataField(ref List<string> exclude_lst, ref List<RenameDisplayNameModel> rename_lst)
        {
            PolicyController.Customize_Policy_LoadEntity_DataField(ref exclude_lst, ref rename_lst);
        }
        #endregion

        #region "Product"
        partial void Customize_LOV_Product(ref object lovs)
        {
            var lv = new LOV_Entities();
            var lov_productunderwritingtype = lv.LOV_ProductUnderwritingType.OrderBy(c => c.SortOrder)
                                                 .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                                 .ToList();
            var lov_producttaxcategory = lv.LOV_ProductTaxCategory.OrderBy(c => c.SortOrder)
                                       .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                       .ToList();

            var lov_gender = lv.LOV_Gender.OrderBy(c => c.SortOrder)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            var lov_smokingstatus = lv.LOV_SmokingStatus.OrderBy(c => c.SortOrder)
                                 .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                 .ToList();

            var lov_occupationclass = lv.LOV_OccupationClass.OrderBy(c => c.LookupValue)
                                .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                .ToList();

            // ----------------------------------------------------------------------------------
            var lovs_d2c = new
            {
               lov_productunderwritingtype = lov_productunderwritingtype,
                lov_producttaxcategory = lov_producttaxcategory,
                lov_gender = lov_gender,
                lov_smokingstatus = lov_smokingstatus,
                lov_occupationclass = lov_occupationclass
            };
            lovs = TypeMerger.Merger.Merge(lovs, lovs_d2c);
        }
        #endregion

    }
}