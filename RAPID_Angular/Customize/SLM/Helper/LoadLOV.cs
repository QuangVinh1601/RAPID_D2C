using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{

    #region "Load_LOV"
    public partial class LoadLOV
    {
        #region "Policy"

        partial void Customize_LOV_Policy(ref object lovs)
        {

            var lv = new LOV_Entities();

            // -----------------------------------------------------------------------------
            //  1.4.1.320 (2016-12-30)  OFS Project

            // -----------------------------------------------------------------------------
            // Billing Type (For User)

            var lst_lk = new List<string>();

            // Basic Billing Type
            lst_lk.Add("IDX_INVOICETYPE_DEBIT-ADJUSTMENT");
            lst_lk.Add("IDX_INVOICETYPE_CREDIT-ADJUSTMENT");


            // OFS Billing Type which user has PV permission
            var sv = new StoredProcedure_SV();
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            string[] excl_lk = { "IDX_INVOICETYPE_CREDIT-ADJUSTMENT" };
            var ofs_lst_lk = sv.Get_PVBillingType(rs._UserId.Value);
            if (ofs_lst_lk != null) {
                lst_lk.AddRange(ofs_lst_lk.Except(excl_lk));
            }

            // For SLM OFS, insert additional field "type" here.
            var lov_billingtype = lv.LOV_BillingType.OrderBy(c => c.SortOrder)
                                    .Where(c => lst_lk.Contains(c.LookupKey))
                                    .AsEnumerable()
                                    .Select(c => new
                                        LOV_GenericResult
                                    {
                                        id = c.BillingTypeId,
                                        type = Convert_OFS_BillingType(c.LookupKey),
                                        value = c.BillingType,
                                        key = c.LookupKey,
                                        order = c.SortOrder
                                    })
                                    .ToList();



            // Billing Type (All Type)
            var lov_billingtype_all = lv.LOV_BillingType.OrderBy(c => c.SortOrder)
                                    .Select(c => new { id = c.BillingTypeId, value = c.BillingType, key = c.LookupKey, order = c.SortOrder })
                                    .ToList();

            // -----------------------------------------------------------------------------------
            // OFS Payment Type


            var lov_1 = lv.LOV_OFSPaymentType
                          .OrderBy(c => c.LookupValue)
                          .Where(c => c.LookupKey == "IDX_OFSPAYMENTTYPE_NULL")
                          .AsEnumerable()
                           .Select(c => new LOV_GenericResult
                           {
                               id = c.LookupId,
                               type = "*",                              // All type
                               value = c.LookupValue,
                               key = c.LookupKey,
                               order = c.SortOrder

                           })
                           .ToList();


            string dept_lk = lv.LOV_DepartmentalCategory.Where(c => c.LookupValue == rs._Department).Select(c => c.LookupKey).FirstOrDefault();
            string dd = string.Empty;
            if (dept_lk != null) {
                switch (dept_lk) {
                    case "IDX_DEPARTMENTALCATEGORY_PS":
                        dd = "PS";
                        break;
                    case "IDX_DEPARTMENTALCATEGORY_NB":
                        dd = "NB";
                        break;
                    case "IDX_DEPARTMENTALCATEGORY_CM":
                        dd = "CM";
                        break;
                }
            }
            string payment_type_lk = "IDX_OFSPAYMENTTYPE_";     // OFS Payment Type LookupKey
            if (!string.IsNullOrWhiteSpace(dd))
                payment_type_lk = payment_type_lk + dd + "_";


            var lov_2 = lv.LOV_OFSPaymentType
                           .OrderBy(c => c.LookupValue)
                           .Where(c => c.LookupKey.StartsWith(payment_type_lk))
                           .AsEnumerable()
                           .Select(c => new LOV_GenericResult
                           {
                               id = c.LookupId,
                               type = Get_OFS_BillingType(c.LookupKey),
                               value = c.LookupValue,
                               key = c.LookupKey,
                               order = c.SortOrder

                           })
                           .ToList();

            var lov_ofspaymenttype = new List<LOV_GenericResult>();
            lov_ofspaymenttype.AddRange(lov_1);
            lov_ofspaymenttype.AddRange(lov_2);



            // ----------------------------------------------------------------------------------
            // OFS Payment Method

            var lov_ofspaymentmethod = lv.LOV_OFSPaymentMethod.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();

            // -----------------------------------------------------------------------------------
            // OFS Petty Cash Staff
            var lov_ofspettycashstaff = lv.LOV_PettyCash_Staff.OrderBy(c => c.id)
                                          .Select(c => new {
                                              id = c.id,
                                              name = c.StaffName,
                                              nric = c.StaffNRIC

                                          })
                                          .ToList();

            // ------------------------------------------------------------------------------------
            // OFS Bank Name
            var lov_ofsbankname = lv.LOV_OFSBankName.OrderBy(c => c.LookupValue)
                                    .Select(c => new {
                                        id = c.LookupId,
                                        value = c.LookupValue
                                    })
                                    .ToList();

            // -------------------------------------------------------------------------------------
            // OFS Account Type
            var lov_ofsaccounttype = from t1 in lv.LOV_OFS_BankInformation
                                     join t2 in lv.LOV_OFSAccountType
                                     on t1.AccountTypeId.Value equals t2.LookupId
                                     join t3 in lv.LOV_OFSBankName
                                     on t1.BankNameId.Value equals t3.LookupId
                                     group t1 by new
                                     {
                                         account_type_id = t2.LookupId,
                                         account_type = t2.LookupValue,
                                         bank_name_id = t3.LookupId,
                                         bank_name = t3.LookupValue
                                     } into g
                                     select new
                                     {
                                         g.Key.account_type_id,
                                         g.Key.account_type,
                                         g.Key.bank_name_id,
                                         g.Key.bank_name
                                     };

            lov_ofsaccounttype = lov_ofsaccounttype.OrderBy(c => c.bank_name).ThenBy(c => c.account_type);


            // -------------------------------------------------------------------------------------
            var lovs_slm = new
            {

                lov_billingtype_all = lov_billingtype_all,
                lov_billingtype = lov_billingtype,

                lov_ofspaymenttype = lov_ofspaymenttype,
                lov_ofspettycashstaff = lov_ofspettycashstaff,
                lov_ofspaymentmethod = lov_ofspaymentmethod,
                lov_ofsbankname = lov_ofsbankname,
                lov_ofsaccounttype = lov_ofsaccounttype
            };

            lovs = TypeMerger.Merger.Merge(lovs, lovs_slm);

        }

        public string Convert_OFS_BillingType(string key)
        {
            string type = null;

            switch (key) {
                case "IDX_INVOICETYPE_CREDIT-ADJUSTMENT":
                case "IDX_INVOICETYPE_SUSPENSE-PAYMENT":
                    type = "REFUND";
                    break;
                case "IDX_INVOICETYPE_BENEFIT-MATURITY":
                    type = "MATURITY";
                    break;
                case "IDX_INVOICETYPE_NOCLAIMBONUS":
                    type = "NCR";
                    break;
                case "IDX_INVOICETYPE_BENEFIT-GENERALSURPLUSPAYMENT":
                    type = "SURPLUS";
                    break;
                case "IDX_INVOICETYPE_BENEFIT-SURRENDERPAYMENT":
                    type = "SURRENDER";
                    break;
            }

            return type;
        }


        // IDX_OFSPAYMENTTYPE_[DD]_[PPPP]_[NNN] 
        // DD: PS, NB, CM
        // PPPP: NCR, REFUND, SURRENDER, MATURITY, CLAIMS (but no need to select)
        // NNN: 001,....034 (but no need to select)
        //
        // 
        public string Get_OFS_BillingType(string key)
        {
            string type = null;

            if (!string.IsNullOrWhiteSpace(key)) {
                string[] strs = key.Split('_');
                if (strs.Length > 4) {
                    type = strs[3];
                }
            }


            return type;

        }

        #endregion

        #region "Contact"
        partial void Customize_LOV_Contact(ref object lovs)
        {

            var lv = new LOV_Entities();

            // PEP Indicator
            var lov_pepindicator = lv.LOV_PEPIndicator.OrderBy(c => c.SortOrder)
                                     .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                     .ToList();
            var lovs_slm = new { lov_pepindicator = lov_pepindicator };

            lovs = TypeMerger.Merger.Merge(lovs, lovs_slm);


        }
        #endregion

        #region "Claim"
        partial void Customize_LOV_Claim(ref object lovs)
        {
            var lv = new LOV_Entities();


            // ----------------------------------------------------------------------------------
            // OFS Payment Method

            var lov_ofspaymentmethod = lv.LOV_OFSPaymentMethod.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();


            // -----------------------------------------------------------------------------------
            // OFS Payment Type
            var lov_1 = lv.LOV_OFSPaymentType
                          .OrderBy(c => c.LookupValue)
                          .Where(c => c.LookupKey == "IDX_OFSPAYMENTTYPE_NULL")
                          .AsEnumerable()
                           .Select(c => new LOV_GenericResult
                           {
                               id = c.LookupId,
                               type = "*",                              // All type
                               value = c.LookupValue,
                               key = c.LookupKey,
                               order = c.SortOrder

                           })
                           .ToList();


            string payment_type_lk = "IDX_OFSPAYMENTTYPE_CM_";     // OFS Payment Type LookupKey (Claim Only)
            var lov_2 = lv.LOV_OFSPaymentType
                           .OrderBy(c => c.LookupValue)
                           .Where(c => c.LookupKey.StartsWith(payment_type_lk))
                           .AsEnumerable()
                           .Select(c => new LOV_GenericResult
                           {
                               id = c.LookupId,
                               type = Get_OFS_BillingType(c.LookupKey),
                               value = c.LookupValue,
                               key = c.LookupKey,
                               order = c.SortOrder

                           })
                           .ToList();

            var lov_ofspaymenttype = new List<LOV_GenericResult>();
            lov_ofspaymenttype.AddRange(lov_1);
            lov_ofspaymenttype.AddRange(lov_2);


            // ------------------------------------------------------------------------------------
            // OFS Bank Name
            var lov_ofsbankname = lv.LOV_OFSBankName.OrderBy(c => c.LookupValue)
                                    .Select(c => new {
                                        id = c.LookupId,
                                        value = c.LookupValue
                                    })
                                    .ToList();

            // -------------------------------------------------------------------------------------
            // OFS Account Type
            var lov_ofsaccounttype = from t1 in lv.LOV_OFS_BankInformation
                                     join t2 in lv.LOV_OFSAccountType
                                     on t1.AccountTypeId.Value equals t2.LookupId
                                     join t3 in lv.LOV_OFSBankName
                                     on t1.BankNameId.Value equals t3.LookupId
                                     group t1 by new
                                     {
                                         account_type_id = t2.LookupId,
                                         account_type = t2.LookupValue,
                                         bank_name_id = t3.LookupId,
                                         bank_name = t3.LookupValue
                                     } into g
                                     select new
                                     {
                                         g.Key.account_type_id,
                                         g.Key.account_type,
                                         g.Key.bank_name_id,
                                         g.Key.bank_name
                                     };

            lov_ofsaccounttype = lov_ofsaccounttype.OrderBy(c => c.bank_name).ThenBy(c => c.account_type);


            // ----------------------------------------------------------------------------------
            var lovs_slm = new
            {
                lov_ofspaymentmethod = lov_ofspaymentmethod,
                lov_ofspaymenttype = lov_ofspaymenttype,
                lov_ofsbankname = lov_ofsbankname,
                lov_ofsaccounttype = lov_ofsaccounttype

            };
            lovs = TypeMerger.Merger.Merge(lovs, lovs_slm);
        }
        #endregion

        #region "Product"
        partial void Customize_LOV_Product(ref object lovs)
        {
            var lv = new LOV_Entities();

            var lov_producttaxcategory = lv.LOV_ProductTaxCategory.OrderBy(c => c.SortOrder)
                                         .Select(c => new { id = c.LookupId, value = c.LookupValue, key = c.LookupKey, order = c.SortOrder })
                                         .ToList();

            // ----------------------------------------------------------------------------------
            var lovs_slm = new
            {
                lov_producttaxcategory = lov_producttaxcategory

            };
            lovs = TypeMerger.Merger.Merge(lovs, lovs_slm);
        }
        #endregion
    }
    #endregion
}