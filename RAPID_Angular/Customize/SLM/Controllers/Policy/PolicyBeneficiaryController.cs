using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyBeneficiaryController
    {
        // Customize Setting for GrpInit per policy
        #region "GrpEditInit"
        [ValidateFormToken]
        public ActionResult GrpEditInit(int policyId)
        {


            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();

            string[] tak_lks = { "IDX_BENEFICIARYTYPE_WASI", "IDX_BENEFICIARYTYPE_BENEFICIARY" };
            string[] conv_lks = { "IDX_BENEFICIARYTYPE_TRUSTEE", "IDX_BENEFICIARYTYPE_BENEFICIARY" };
            dynamic lov_beneficiarytype;
            if (pol.Takaful_.Value) {
                lov_beneficiarytype = lv.LOV_BeneficiaryType
                                        .OrderBy(c => c.BeneficiaryType)
                                        .Where(c => tak_lks.Contains(c.LookupKey))
                                        .Select(c => new {
                                            id = c.BeneficiaryTypeId,
                                            key = c.LookupKey,
                                            value = c.BeneficiaryType
                                        }).ToList();
            }
            else {
                lov_beneficiarytype = lv.LOV_BeneficiaryType
                                       .OrderBy(c => c.BeneficiaryType)
                                       .Where(c => conv_lks.Contains(c.LookupKey))
                                       .Select(c => new {
                                           id = c.BeneficiaryTypeId,
                                           key = c.LookupKey,
                                           value = c.BeneficiaryType
                                       }).ToList();
            }


            // Output Result
            bool isOK = lv.LOV_PolicyStatus.Any(c => c.LookupKey == "IDX_POLICYSTATUS_ACTIVE" && c.LookupValue == pol.Status);
            dynamic result = new
            {
                lov_beneficiarytype = lov_beneficiarytype,
                isOK = isOK
            };


            // Check whenever this Policy non-inforce
            if (!isOK) {
                var count = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policyId).Count();

                dynamic dlg = new
                {
                    title = (count > 0) ? Resource.msg_title_ModifyBeneficiary : Resource.msg_title_Insert_PolicyBeneficiary,
                    icon = "info",
                    content = TextToHtml(Resource.msg_msg_BeneficiaryUpdate_NonInforce),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        #endregion

        #region "Customize_ValidateRecord"
        partial void Customize_ValidateRecord(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            // -------------------------------------------------------------------------------------------------------------------------
            // Validation Rule 1:     Validate mandatory fields 
            //      Nominee's name      
            //      Nominee's NRIC/Birth Cert Number
            //      Nominee's Date of Birth (DOB)
            //      Nominee's Address
            //
            //      Actually, Nominee's name is not empty because the contact name is validated during Contact Insert.
            var result1 = lst.Where(c => string.IsNullOrEmpty(c.BeneficiaryName) ||
                                                (string.IsNullOrEmpty(c.IntegrationId) && string.IsNullOrEmpty(c.AlternativeId)) ||
                                                string.IsNullOrEmpty(c.Address) ||
                                                !c.BirthDate.HasValue);
            if (result1.Count() > 0) {
                ret = false;
                foreach (Scr_PolicyBeneficiary r in result1.ToList()) {
                    string str_fld = string.Empty;
                    if (string.IsNullOrEmpty(r.BeneficiaryName)) {
                        str_fld = str_fld + Resource.str_Name + "/";
                    }
                    if (string.IsNullOrEmpty(r.IntegrationId) && string.IsNullOrEmpty(r.AlternativeId)) {
                        str_fld = str_fld + Resource.str_NRIC + "/";
                    }
                    if (string.IsNullOrEmpty(r.Address)) {
                        str_fld = str_fld + Resource.str_Address + "/";
                    }
                    if (!r.BirthDate.HasValue) {
                        str_fld = str_fld + Resource.str_DateOfBirth + "/";
                    }
                    if (str_fld.Length > 0) {
                        str_fld = str_fld.Substring(0, str_fld.Length - 1);
                    }
                    strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_MandoryFields_SLM, r.BeneficiaryName, str_fld));
                }
            }


            // -------------------------------------------------------------------------------------------------------------------------
            // Validation Rule 2:   Deduplicated Nominees/Beneficiary Type
            var result2 = from c in lst
                          group c by new { c.ContactId, c.BeneficiaryName, c.BeneficiaryType } into g
                          select new Beneficiary_Count
                          {
                              ContactId = g.Key.ContactId.Value,
                              BeneficiaryName = g.Key.BeneficiaryName,
                              BeneficiaryType = g.Key.BeneficiaryType,       // 1.4.1.343 (2017-10-3)    Revise Validate Rule 2 
                              Id_Count = g.Count()
                          };
            foreach (Beneficiary_Count s in result2) {
                if (s.Id_Count > 1) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_Dup_Benef, s.BeneficiaryName, s.BeneficiaryType, s.ContactId));
                    ret = false;        // Block
                }
            }


            // ----------------------------------------------------------------------------------------------------------------------------
            // Validation Rule 3:   Trustee Not same as PolicyOwner
            int? policyId = lst.Select(c => c.PolicyId).FirstOrDefault();
            if (policyId.HasValue) {
                var db = new RL2_Entities();
                var lv = new LOV_Entities();
                int? ph_id = db.Scr_Policy.Where(c => c.PolicyId == policyId).Select(c => c.PolicyHolderId).FirstOrDefault();
                string trustee = lv.LOV_BeneficiaryType.Where(c => c.LookupKey == "IDX_BENEFICIARYTYPE_TRUSTEE").Select(c => c.BeneficiaryType).FirstOrDefault();
                var result3 = lst.Where(c => c.BeneficiaryType == trustee && !c.TerminationDate.HasValue && c.ContactId == ph_id).ToList();
                foreach (Scr_PolicyBeneficiary t in result3) {
                    strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_PolicyHolder_Not_Trustee, t.BeneficiaryName, t.ContactId));
                    ret = false;
                }

            }

        }
        #endregion

        #region "ValidatePercentage"
        partial void ValidatePercentage(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode)
        {
            var db = new RL2_Entities();
            int? policyId = lst.Select(c => c.PolicyId).FirstOrDefault();
            var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();


            if (pol.Takaful_.Value) {
                // TAKAFUL Product (Muslim/Non-Muslim Cases)
                // Two beneficiary Type:  Executor (Wasi) and Beneficiary
                // Total allocation for both beneficiary type is 100%
                if (Contain_BeneficiaryType(lst, "IDX_BENEFICIARYTYPE_TRUSTEE")) {
                    ret = false;
                    strErr.AppendLine(Resource.msg_msg_Beneficiary_NotAllow_Trustee_Takaful);
                }
                else {
                    ret = DoValidatePercentage_Takaful(lst, ref strErr);     // TAKAFUL (Muslium) and TAKAFUL (Non-Muslium)
                }
            }
            else {
                // COVENTIONAL Product
                // Two beneficiary Type: Trustee and Beneficiary
                // Total allocation for each beneficiary type is 100%
                if (Contain_BeneficiaryType(lst, "IDX_BENEFICIARYTYPE_WASI")) {
                    ret = false;
                    strErr.AppendLine(Resource.msg_msg_Beneficiary_NotAllow_Wasi_Conventional);
                }
                else {
                    ret = DoValidatePercentage_Conventional(lst, ref strErr);            // CONVENTIONAL 
                }
            }




        }

        private bool DoValidatePercentage_Takaful(IEnumerable<Scr_PolicyBeneficiary> lst, ref StringBuilder strErr)
        {
            bool ret = true;

            // 1) Total % Validation
            var r1 = (from c in lst where c.TerminationDate.HasValue == false select c.Percentage).Sum();       // 1.4.1.310 (2016-8-11)
            if (r1 != 100.0) {
                ret = false;
                strErr.AppendLine(Resource.msg_msg_BeneficiaryNotEqualTo100_AllTypes);
            }

            return ret;
        }

        private bool DoValidatePercentage_Conventional(IEnumerable<Scr_PolicyBeneficiary> lst, ref StringBuilder strErr)
        {
            bool ret = true;

            IEnumerable<BenefitPercentage> results = from c in lst
                                                     where c.TerminationDate.HasValue == false
                                                     group c by new { c.BeneficiaryType } into g
                                                     select new BenefitPercentage
                                                     {
                                                         BeneficiaryType = g.Key.BeneficiaryType,
                                                         TotalPercentage = g.Sum(x => x.Percentage.Value)
                                                     };
            var strBenefitType = new StringBuilder();
            foreach (BenefitPercentage r in results.OrderBy(x => x.TotalPercentage)) {
                if (r.TotalPercentage != 100.0) {
                    strBenefitType.AppendLine(Resource.msg_msg_BeneficiaryType + r.BeneficiaryType);
                    ret = false;        // 1.4.1.310
                }
            }
            if (!ret) {
                strErr.AppendLine(string.Format(Resource.msg_msg_BeneficiaryNotEqualTo100, strBenefitType));
            }

            return ret;
        }


        private bool Contain_BeneficiaryType(IEnumerable<Scr_PolicyBeneficiary> lst, string beneficiarytype_lk)
        {
            var lv = new LOV_Entities();
            string beneficiarytype = lv.LOV_BeneficiaryType.Where(c => c.LookupKey == beneficiarytype_lk).Select(c => c.BeneficiaryType).FirstOrDefault();
            return lst.Any(c => c.BeneficiaryType == beneficiarytype && !c.TerminationDate.HasValue);

        }
        #endregion

        #region "CheckReminder"
        partial void CheckReminder(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options_in, ref string strTitle, ref StringBuilder strReminder, ref List<Options> options_out, ref bool ret, CRUD operation_mode)
        {
            var db = new RL2_Entities();
            int? policyId = lst.Select(c => c.PolicyId).FirstOrDefault();
            var pol = db.Scr_Policy.Where(c => c.PolicyId == policyId).FirstOrDefault();
            bool bSoftReminder_Trustee = false;
            if (options_in != null) {
                bSoftReminder_Trustee = options_in.Any(c => c.key == "reminder_trustee_opt");
            }



            // 1.4.1.310 (2016-8-16) Soft Reminder about this is optional for user to insert Trustee record if not insert before.
            // 1.4.1.343 (2017-10-3) This soft reminder is not for CONVETIONAL product only.
            if (!bSoftReminder_Trustee && !Contain_BeneficiaryType(lst, "IDX_BENEFICIARYTYPE_TRUSTEE") && !pol.Takaful_.Value) {
                ret = false;
                int count = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policyId).Count();
                strTitle = (count > 0) ? Resource.msg_title_ModifyBeneficiary : Resource.msg_title_Insert_PolicyBeneficiary;
                strReminder.AppendLine(Resource.msg_msg_Beneficiary_InsertTrusteeOptional);
                options_out.Add(new Options { key = "reminder_trustee_opt", value = "true" });
            }
        }
        #endregion
    }
}