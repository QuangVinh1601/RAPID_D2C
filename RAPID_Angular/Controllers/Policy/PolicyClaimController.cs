using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Text;
using System.Net;
using Microsoft.Security.Application;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Claim)]
    public partial class PolicyClaimController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PolicyClaims> query = new ObjectQuery<Scr_PolicyClaims>("RL2_Entities.Scr_PolicyClaims", objContext);
                IOrderedQueryable<Scr_PolicyClaims> ioq = query.Where(c => c.PolicyId == policyId).OrderBy(c => c.Created);
                return GetQuerySubData(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }


        #endregion

        // 2.0.5 (2019-2-25)    Support ClaimNumber_ColumnNotShow
        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=2, header=Resource.dgc_ClaimNumber, binding="ClaimNumber", width="150", readOnly="true" },
              new dgcInfo { order=3, header=Resource.dgc_ClaimReceiveDate, binding="ClaimReceiveDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=4, header=Resource.dgc_ClaimNature, binding="ClaimNature", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=5, header=Resource.dgc_ClaimBenefit, binding="ClaimBenefit", width="150", readOnly="true" },
              new dgcInfo { order=6, header=Resource.dgc_AssessmentStatus, binding="AssessmentStatus", width="150", readOnly="true" },
              new dgcInfo { order=7, header=Resource.dgc_AssessmentDeclineReason, binding="DeclineReason", width="150", readOnly="true" },
              new dgcInfo { order=8, header=Resource.dgc_AssessmentStartDate, binding="AssessmentDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
              new dgcInfo { order=9, header=Resource.dgc_AssessorBy, binding="Assessor", width="200", readOnly="true" },
              new dgcInfo { order=10, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=11, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // 2.0.5 (2019-2-25)    Support ClaimNumber_ColumnNotShow
            var col = dgci.Where(c => c.binding == "ClaimNumber").FirstOrDefault();
            if (col != null) {
                var lv = new LOV_Entities();
                if(lv.LOV_SystemConfiguration.Any(c => c.Argument == "ClaimNumber_ColumnNotShow" && c.ControlValue == "1")) {
                    dgci.Remove(col);
                } else {
                    // Fields that may use Hyperlink
                    if (SessionManager.CheckPermission(Permission.Claim)) {
                        col.href = true;
                    }
                }
            }


            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Claim;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_BenefitCode"
        static public List<dgcInfo> LoadDgcInfo_BenefitCode()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_BenefitCode, binding="BenefitCode", width="100", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_Description, binding="BenefitDesc", width="500", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Amount, binding="BenefitAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=4, header=Resource.dgc_Applied, binding="Applied", width="150", readOnly="false" }
            };


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_RelatedCase"
        static public List<dgcInfo> LoadDgcInfo_RelatedCase()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_ClaimNumber, binding="ClaimNumber", width="150", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_ClaimReceiveDate, binding="ClaimReceiveDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=3, header=Resource.dgc_IncidentDate, binding="IncidentDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=4, header=Resource.dgc_AssessmentStatus, binding="AssessmentStatus", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_Description, binding="Description", width="400", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_ClaimReason, binding="ClaimReason", width="200", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_AmountPayable, binding="AmountPayable", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=8, header=Resource.dgc_TotalClaimsAmount, binding="TotalClaimsAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=9, header=Resource.dgc_FinalPaidAmount, binding="FinalAmountPayable", width="150", readOnly="true", datatype="Number", format="n2" }
            };


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_Claim);
            if (perm != null) {

                // Copy
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuCopy,
                    action = "copy",
                    isAllow = perm.Add.Value
                });


                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });

                // Add New 
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuAddNew,
                    action = "addnew",
                    isAllow = perm.Add.Value
                });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuDelete,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });

            }
            return cxtMenus;
        }
        #endregion

        // 2.0.12.0 (2020-1-8)      lov_clm_claimnaturebenefit as has_subtype
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        //[SchudulerJobRunning]
        public ActionResult NewRecord(int? policyId = null, int? claimId = null, string claimNumber = "")
        {

            try {
                
                if (policyId.HasValue && policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var rec = new StoredProcedure_SV.Claim_Insert_InputParameters();
                var db = new RL2_Entities();
                var lv = new LOV_Entities();

                rec.ClaimRecvDate = DateTime.Today;
                rec.IncidentDate = DateTime.Today;
                rec.ClaimSubmitDate = DateTime.Today;
                rec.CreatedById = rs._UserId.Value;
                rec.FurtherCase = false;

                List<InsuredData> lov_clm_insured = null;
                List<ClaimantData> lov_clm_claimant = null;
                List<ClaimNatureBenefit> lov_clm_claimnaturebenefit = null;

                // If insert PolicyId
                if (policyId.HasValue) {

                    var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)


                    rec.PolicyId = policyId.Value;


                    if (claimId.HasValue) {
                        var clm = db.Scr_ClaimDetails.Where(c => c.ClaimId == claimId).FirstOrDefault();
                        rec.ClaimRecvDate = clm.ClaimReceiveDate.Value;
                        rec.IncidentDate = clm.IncidentDate.Value;
                        rec.ClaimSubmitDate = clm.ClaimSubmitDate.Value;
                        rec.InsuredId = clm.InsuredId;
                        rec.ClaimantId = clm.ClaimantId;
                        rec.ClaimBenefitId = clm.ClaimBenefit;
                        rec.ClaimNatureId = clm.ClaimNature;
                    }


                    // ------------------------------------------------------------------------------
                    // Insured Name 
                    lov_clm_insured = db.Scr_PolicyInsured
                                            .Where(c => c.PolicyId == policyId && !c.TerminationDate.HasValue)
                                            .OrderBy(c => c.InsuredId)
                                            .AsEnumerable()
                                            .Select(c => new InsuredData {
                                                value = FormatInsured(c.InsuredName, c.InsuredType),
                                                contact_id = c.ContactId,
                                                insuredtype_id = c.InsuredTypeId
                                            })
                                            .ToList();

                    int? i = 0;
                    foreach (InsuredData r in lov_clm_insured) {
                        r.id = i;
                        i = i + 1;
                    }

                    // ------------------------------------------------------------------------------
                    // Claimant Name
                    lov_clm_claimant = LoadClaimantData(policyId);


                    // -----------------------------------------------------------------------------------------------------------
                    int? benefitlevel_id = lv.LOV_BenefitLevel
                                             .Where(c => c.ProductCode == pol.ProductCode && c.BenefitLevel == pol.BenefitLevel)
                                             .Select(c => c.BenefitLevelId)
                                             .FirstOrDefault();
                    lov_clm_claimnaturebenefit = db.Scr_ClaimBenefitCodeInsert
                                                       .Where(c => c.PolicyId == policyId && c.BenefitLevelId == benefitlevel_id)
                                                       .GroupBy(x => new {
                                                           x.PolicyId,
                                                           x.BenefitLevelId,
                                                           x.BenefitType,
                                                           x.ClaimBenefitId,
                                                           x.ClaimNatureId,
                                                           x.ClaimBenefit,
                                                           x.ClaimNature,
                                                           x.ClaimDesc,
                                                           x.AllowFurtherClaim,
                                                           x.HasSubType
                                                       })
                                                       .AsEnumerable()
                                                       .Select(z => new ClaimNatureBenefit {
                                                           policy_id = z.Key.PolicyId,
                                                           benefitlevel_id = z.Key.BenefitLevelId,
                                                           insuredtype_id = z.Key.BenefitType,
                                                           claimbenefit_id = z.Key.ClaimBenefitId,
                                                           claimnature_id = z.Key.ClaimNatureId,
                                                           claim_desc = z.Key.ClaimDesc,
                                                           allow_furthercase = z.Key.AllowFurtherClaim,
                                                           has_subtype = z.Key.HasSubType,
                                                           claimbenefit = z.Key.ClaimBenefit,                   // 2.1.3.0 (2021-10-29)
                                                           value = FormatClaimDesc(z.Key.ClaimNature, z.Key.ClaimBenefit, z.Key.ClaimDesc)

                                                       })
                                                       .ToList();
                    int? k = 0;
                    foreach (ClaimNatureBenefit r in lov_clm_claimnaturebenefit) {
                        r.id = k;
                        k = k + 1;
                    }
                }


                // Title
                string edit_form_title = (!claimId.HasValue) ? Resource.msg_title_Insert_Claim : Resource.msg_title_Insert_Claim + string.Format(Resource.msg_title_CopyClaimInfo, claimNumber);


                // -----------------------------------------------------------------------------------------------------------
                // Output Result

                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                var result = new {
                    dgc_benefitcode = LoadDgcInfo_BenefitCode(),
                    dgc_relatedcase = LoadDgcInfo_RelatedCase(),

                    data = rec,

                    edit_form_title = edit_form_title,

                    lov_clm_insured = lov_clm_insured,
                    lov_clm_claimant = lov_clm_claimant,
                    lov_clm_claimnaturebenefit = lov_clm_claimnaturebenefit.OrderBy(c => c.value)           // 2.1.3.0 (2021-10-29)
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           

        }

        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddNew"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<StoredProcedure_SV.Claim_Insert_InputParameters, IEnumerable<ClaimBenefitCode>, IEnumerable<RelatedCaseGroup>, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string icon = "error";
            var strErr = new StringBuilder();
            int? new_clm_id = null;
            string skipValidate = string.Empty;

            bool isOK = ValidateRecord(data.rec1, data.rec2, data.rec3, ref strErr );
            if (isOK) {

                // Benefit Code Array
                string bc_arr = string.Empty;
                foreach (ClaimBenefitCode r in data.rec2.Where(c => c.Applied)) {
                    bc_arr = bc_arr + r.BenefitCodeId.ToString() + ",";
                }
                if (bc_arr.Length > 0) {
                    bc_arr = bc_arr.Substring(0, bc_arr.Length - 1);
                }
                data.rec1.BenefitCodeArr = bc_arr;

                // Further Case 
                if (data.rec1.FurtherCase) {
                    data.rec1.RelatedClaimId = data.rec3.Where(c => c.selected).FirstOrDefault().claim_id;
                }

                try {

                    // 1)  Insert New Case
                    var sv = new StoredProcedure_SV();
                    var clm = sv.Claim_Insert(data.rec1).FirstOrDefault();
                    if (clm != null) {
                        int id = clm.ClaimId.Value;            // New ClaimId 
                        if (id > 0) {
                            new_clm_id = id;

                            // 2) Copy  Claim Content to Other ones
                            if (data.rec4 != null) {
                                if (data.rec4.Any(c => c.key == "scr_clm_id")) {
                                    int scr_clm_id;
                                    if (int.TryParse(data.rec4.Where(c => c.key == "scr_clm_id").Select(c => c.value).FirstOrDefault(), out scr_clm_id)) {
                                        sv.Claim_Copy(scr_clm_id, new_clm_id.Value);
                                    }
                                }
                            }
                        }
                        else {
                            strErr.AppendLine(clm.ErrMsg);
                            skipValidate = clm.SkipValidate;
                            icon = (id == 0) ? "warning" : "error";         // id < 0 => error
                            isOK = false;
                        }
                    }
                }
                catch (Exception ex) {
                    isOK = false;
                    strErr.AppendLine(ParseException(ex, GetMethodName()));      // 2.1.4.0 (2021-8-4)
                }
            }

            // ------------------------------------------------------------------------------------
            dynamic result = new
            {
                isOK = isOK,
                new_clm_id = new_clm_id
            };

            if (!isOK) {
                dynamic dlg1 = new
                {
                    title = Resource.msg_title_NewClaimValidate,
                    icon = icon,
                    skipValidate = skipValidate,
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);
            }

           return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }


        #endregion

        #region "Delete"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(int policyId, int claimId)
        {
            bool isOK = true;
            string err_msg = string.Empty;
            dynamic selected = null;
            try {

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();
                sv.Claim_Delete(claimId, rs._UserId.Value);

                var db = new RL2_Entities();
                selected = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

            }
            catch (Exception ex) {
                isOK = false;
                err_msg = ParseException(ex, GetMethodName());       // 2.1.4.0 (2021-8-4)
            }


            // ------------------------------------------------------------------------------------
            dynamic result = new
            {
                isOK = isOK,
                selected = selected
            };

            if (!isOK) {
                dynamic dlg1 = new
                {
                    title = Resource.msg_title_Delete_ClaimRecord,
                    icon = "error",
                    content = TextToHtml(err_msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.0.12.0 (2020-1-8)      Add Claim SubType
        // 2.1.3.0  (2021-5-5)
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.1.0 (2021-11-6)      VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GetBenefitCode"
        [ValidateFormToken]
        public ActionResult GetBenefitCode(ClaimNatureBenefit rec)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if (!rec.policy_id.HasValue || rec.policy_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.benefitlevel_id.HasValue || rec.benefitlevel_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.insuredtype_id.HasValue || rec.insuredtype_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.claimbenefit_id.HasValue || rec.claimbenefit_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (!rec.claimnature_id.HasValue || rec.claimnature_id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                var db = new RL2_Entities();

                // ------------------------------------------------------------------------------------------------------------
                // Benefit Code
                List<ClaimBenefitCode> benefitcode;
                benefitcode = db.Scr_ClaimBenefitCodeInsert
                                    .Where(c => c.PolicyId == rec.policy_id &&
                                                c.BenefitLevelId == rec.benefitlevel_id &&
                                                c.BenefitType == rec.insuredtype_id &&
                                                c.ClaimBenefitId == rec.claimbenefit_id &&
                                                c.ClaimNatureId == rec.claimnature_id)
                                    .AsEnumerable()
                                    .Select(c => new ClaimBenefitCode {
                                        ClaimBenefitCodeId = c.ClaimBenefitCodeId,
                                        BenefitCodeId = c.BenefitCodeId,
                                        BenefitType = c.BenefitType,
                                        ClaimBenefitId = c.ClaimBenefitId,
                                        ClaimNatureId = c.ClaimNatureId,
                                        BenefitCode = c.BenefitCode,
                                        BenefitDesc = c.BenefitDesc,
                                        BenefitAmount = c.BenefitAmount
                                    })
                                    .ToList();

                // --------------------------------------------------------------------------------------------------------------
                // Relate Case
                List<Scr_ClaimRelatedCase> relatedcase = null;
                List<RelatedCaseGroup> group = null;
                if (rec.allow_furthercase.Value) {
                    relatedcase = db.Scr_ClaimRelatedCase
                                    .Where(c => c.PolicyId == rec.policy_id &&
                                                c.ClaimBenefit == rec.claimbenefit_id &&
                                                c.ClaimNature == rec.claimnature_id)
                                    .OrderBy(c => c.ClaimSeqNo).ThenBy(c => c.ClaimCode).ThenBy(c => c.ClaimSerialNo)
                                    .ToList();
                    group = relatedcase.GroupBy(x => x.ClaimGroupNumber)
                                       .AsEnumerable()
                                       .Select(c => new RelatedCaseGroup {
                                           group = c.Key,
                                           claim_id = c.Max(y => y.ClaimId)
                                       })
                                       .ToList();
                }

                // ----------------------------------------------------------------------------------------------------
                // 2.0.12.0 (2020-1-8)
                // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
                // Claim Sub Type
                List<LOVResult> lov_claimsubtype = null;
                if (rec.has_subtype.HasValue && benefitcode.Count > 0) {
                    if (rec.has_subtype.Value) {
                        var tp = new ClaimSubTypeParameter {
                            BenefitCodeId = benefitcode.FirstOrDefault().BenefitCodeId         // Trick: Get First Benefit Code
                        };
                        const string sql = "[r2_Claim_Get_ClaimSubType] @BenefitCodeId = @BenefitCodeId_P";
                        lov_claimsubtype = db.Database.SqlQuery<ClaimSubTypeResult>(sql, ConvertSQLParams(tp).ToArray())
                                             .OrderBy(c => c.ClaimBenefit)
                                             .Select(c => new LOVResult {
                                                id = c.SubTypeId.Value,
                                                value = FormatClaimSubTypeDesc(c.ClaimBenefit, c.Description)
                                             })
                                             .ToList();
                    }
                }

                // ------------------------------------------------------------------------------------------------------------
                // 2.1.3.0 (2021-5-5)
                Customize_GetBenefitCode(db, rec, ref benefitcode);

                var result = new {
                    benefitcode = benefitcode,
                    relatedcase = relatedcase,
                    group = group,
                    lov_claimsubtype = lov_claimsubtype
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

        partial void Customize_GetBenefitCode(RL2_Entities db, ClaimNatureBenefit rec, ref List<ClaimBenefitCode> benefitcode);

        #endregion

        #region "Validation Rule"
        private bool ValidateRecord(StoredProcedure_SV.Claim_Insert_InputParameters rec, 
                                    IEnumerable<ClaimBenefitCode> lst_benefitcode,
                                    IEnumerable<RelatedCaseGroup> lst_grp, 
                                    ref StringBuilder strErr)
        {
            bool ret = true;

            // claim nature claim benefit
            if (!rec.ClaimBenefitId.HasValue && !rec.ClaimNatureId.HasValue) {
                strErr.AppendLine(Resource.msg_msg_ClaimNatureClaimBenefitSelectNone);
                ret = false;
            }

            // Benefit Code Selection
            if (lst_benefitcode != null) {
                if (!lst_benefitcode.Any(c => c.Applied)) {
                    strErr.AppendLine(Resource.msg_msg_ClaimBenefitCodeSelectNone);
                    ret = false;
                }
            }

            // Further Case
            if (rec.FurtherCase && lst_grp != null) {
                int cnt = lst_grp.Where(c => c.selected).Count();
                if (cnt == 0) {
                    strErr.AppendLine(Resource.msg_msg_ClaimRelatedCaseSeletedNone);
                    ret = false; 
                }
                else if (cnt > 1) {
                    strErr.AppendLine(Resource.msg_msg_ClaimRelatedCaseSelectMoreThanOne);
                    ret = false;
                }
            }

            // 1.9.3.0 (2018-5-15)
            Customize_ValidateRecord(rec, lst_benefitcode, lst_grp, ref strErr, ref ret);

            return ret;
        }

        // 1.9.3.0 (2018-5-15)
        partial void Customize_ValidateRecord(
                                    StoredProcedure_SV.Claim_Insert_InputParameters rec,
                                    IEnumerable<ClaimBenefitCode> lst_benefitcode,
                                    IEnumerable<RelatedCaseGroup> lst_grp,
                                    ref StringBuilder strErr,
                                    ref bool ret);
        #endregion

        #region "Common"

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string FormatInsured(string name, string type)
        {
            return Sanitizer.GetSafeHtmlFragment(string.Format("{0} ({1})", name, type));
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string FormatBeneficiary(string name, string type, string relationship)
        {
            return Sanitizer.GetSafeHtmlFragment(string.Format("{0} ({1} <{2}>)", name, type, relationship));
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string FormatClaimDesc(string nature, string benefit, string desc)
        {
            return Sanitizer.GetSafeHtmlFragment(string.Format("{0} | {1} ({2})", nature, benefit, desc));
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        static public string FormatClaimSubTypeDesc(string benefit, string desc)
        {
            return Sanitizer.GetSafeHtmlFragment(string.Format("{0} ({1})",  benefit, desc));
        }

        static public List<ClaimantData> LoadClaimantData(int? policyId, bool bUnChanged = false)
        {
            List<ClaimantData> lov_clm_claimant = new List<ClaimantData>();
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

            // policyholder
            string policy_owner = lv.LOV_InsuredType.Where(c => c.LookupKey == "IDX_INSUREDTYPE_POLICYHOLDER").Select(c => c.InsuredType).FirstOrDefault();
            lov_clm_claimant.Add(new ClaimantData
            {
                value = FormatInsured(pol.PolicyHolderName, policy_owner),
                contact_id = pol.PolicyHolderId
            });

            // insured person
            var insured = db.Scr_PolicyInsured
                                   .Where(c => c.PolicyId == policyId && !c.TerminationDate.HasValue)
                                   .OrderBy(c => c.InsuredId)
                                   .AsEnumerable()
                                   .Select(c => new ClaimantData
                                   {
                                       value = FormatInsured(c.InsuredName, c.InsuredType),
                                       contact_id = c.ContactId
                                   })
                                   .ToList();
            lov_clm_claimant.AddRange(insured);

            // beneficiary
            var benef = db.Scr_PolicyBeneficiary
                          .Where(c => c.PolicyId == policyId && !c.TerminationDate.HasValue)
                          .OrderBy(c => c.BeneficiaryId)
                          .AsEnumerable()
                          .Select(c => new ClaimantData
                          {
                              value = FormatBeneficiary(c.BeneficiaryName, c.BeneficiaryType, c.BeneficiaryRelationship),
                              contact_id = c.ContactId
                          })
                          .ToList();
            lov_clm_claimant.AddRange(benef);

            // Other Person
            var other_person = new ClaimantData
            {
                value = (bUnChanged) ? Resource.str_UnchangeClaimantInformation : Resource.str_OtherPerson,
                contact_id = 0,
                other = true
            };
            lov_clm_claimant.Add(other_person);

            int? j = 0;
            foreach (ClaimantData r in lov_clm_claimant) {
                r.id = j;
                j = j + 1;
            }


            return lov_clm_claimant;
        }

        #endregion

    }
}