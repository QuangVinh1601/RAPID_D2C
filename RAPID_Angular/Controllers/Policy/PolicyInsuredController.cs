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
using System.Reflection;
using System.Data.Entity;
using System.Net;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Insured)]
    public partial class PolicyInsuredController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)      Fix Pen Test: APPLICATION ERROR
        // 2.2.3.0 (2022-8-31)      AppScan Fix: API Mass Assignment
        // 2.2.3.0 (2022-9-6)       Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(GetDataModel data)
        {
            // 2.2.3.0 (2022-9-6)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            try {

                // 2.2.3.0 (2022-8-31)   AppScan Fix: API Mass Assignment
                var parseData = TryExactParseInputModel<GetDataModel>();

                if (!data.policyId.HasValue ||  data.policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_PolicyInsured> query = new ObjectQuery<Scr_PolicyInsured>("RL2_Entities.Scr_PolicyInsured", objContext);
                IOrderedQueryable<Scr_PolicyInsured> ioq = query.Where(c => c.PolicyId == data.policyId).OrderBy(c => c.InsuredTypeId).ThenBy(c => c.TerminationDate);

                // Set default Value = 0.0 if null value
                List<DefaultValues> d_lst = new List<DefaultValues>();
                d_lst.Add(new DefaultValues("GrossPremium", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("NetPremium", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));
                d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C, SLM but ok to put here.
                d_lst.Add(new DefaultValues("TotalPaidPremium", typeof(double), 0.00, true));

                return GetQuerySubData(ioq, d_lst);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        public class GetDataModel 
        {
            [JsonProperty("PolicyId")]
            public int? policyId { get; set; }
        }


        #endregion

        #region"LoadDgcInfo"
      
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_InsuredType, binding="InsuredType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_Name, binding="InsuredName", width="300", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_AlternativeID, binding="AlternativeId", width="125", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_CurrentAge, binding="Age", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_BirthDate, binding="BirthDate", width="150", readOnly="true" , datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=7, header=Resource.dgc_InceptionDate, binding="InceptionDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=8, header=Resource.dgc_TerminationDate, binding="TerminationDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=9, header=Resource.dgc_GrossPremium, binding="GrossPremium", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=10, header=Resource.dgc_NetPremium, binding="NetPremium", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=11, header=Resource.dgc_TaxAmount, binding="TaxAmount", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=12, header=Resource.dgc_PaidToDate, binding="PaidToDate", width="150", readOnly="true", datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=13, header=Resource.dgc_TotalPaidPremium, binding="TotalPaidPremium", width="150", readOnly="true" , datatype="Number", format="n2"},
                new dgcInfo { order=14, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=15, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "InsuredName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Insured;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        // 2.1.3.0 (2021-4-26)
        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_Insured);
            if (perm != null) {
                var lv = new LOV_Entities();
                if (!lv.LOV_SystemConfiguration.Any(c => c.Argument == "Insured_GroupUpdate" && c.ControlValue == "1")) {
                    // Add New 
                    cxtMenus.Add(new cxtMenu() {
                        header = Resource.popup_menuAddInsuredPerson,
                        action = "addnew",
                        isAllow = perm.Add.Value
                    });
                    // Edit
                    cxtMenus.Add(new cxtMenu() {
                        header = Resource.popup_menuRemoveInsuredPerson,
                        action = "edit",
                        isAllow = perm.Edit.Value
                    });
                } else {
                    // Group Edit Mode
                    cxtMenus.Add(new cxtMenu() {
                        header = Resource.popup_menuModifyInsuredRecord,
                        action = "addnew",
                        isAllow = perm.Add.Value & perm.Edit.Value
                    });

                }

                  

            }
            return cxtMenus;
        }
        #endregion

        // 2.1.3.0 (2021-4-21)
        // 2.2.3.0 (2022-10-31)   Check with Benefit Level ReadOnly
        #region "LoadModifyDgcInfo"
        private List<dgcInfo> LoadModifyDgcInfo(CRUD crud = CRUD.Update)
        {

            // ------------------------------------------------------------------------------------------------
            // Modify Insured Person Datagrid
            List<dgcInfo> dgc = LoadDgcInfo();
            if (crud == CRUD.Update) {
                // Insert "Applied" Column in the first position
                var lv = new LOV_Entities();
                string read_only = "false";
                if (lv.LOV_SystemConfiguration.Any(c => c.Argument == "Policy_BenefitLevel_ReadOnly" && c.ControlValue == "1")) {
                    read_only = "true";
                }
                var col = new dgcInfo { order = 1, header = Resource.dgc_Terminate, binding = "Applied", width = "150", readOnly = read_only };
                dgc.Insert(0, col);
                int i = 0;
                foreach (dgcInfo r in dgc) {
                    r.order = i;
                    i = i + 1;
                }
            }

            return dgc;

           

        }

        #endregion

        // 2.1.3.0 (2021-4-23)
        #region "LoadOtherCfg"
        private dynamic LoadOtherCfg(Scr_Policy pol)
        {

            var lv = new LOV_Entities();

            // ------------------------------------------------------------------------------------------------
            // LOV

            string[] insr_type = { "IDX_INSUREDTYPE_INSURED-MAIN", "IDX_INSUREDTYPE_POLICYHOLDER" };
            var lov_insuredtype = lv.LOV_InsuredType
                                    .Where(c => !insr_type.Contains(c.LookupKey))
                                    .OrderBy(c => c.InsuredType)
                                    .Select(c => new {
                                        id = c.InsuredTypeId,
                                        value = c.InsuredType,
                                        key = c.LookupKey
                                    })
                                    .ToList();

            var lov_coverage = lv.LOV_Coverage
                                 .Where(c => c.ProductCode == pol.ProductCode && c.PaymentFrequency == pol.PaymentFrequency)
                                 .OrderBy(c => c.Coverage)
                                 .Select(c => new {
                                     id = c.CoverageId,
                                     value = c.Coverage,
                                     key = c.LookupKey,
                                     benefit_level = c.BenefitLevel
                                 })
                                 .ToList();


            // ------------------------------------------------------------------------------------------------
            // Policy Rerate Information
            var pol_ib = new PolicyRerate_IB {
                PolicyId = pol.PolicyId,
                ProductId = pol.ProductId_.Value,
                ProductCode = pol.ProductCode,
                PaymentFrequency = pol.PaymentFrequency,
                BenefitLevel = pol.BenefitLevel,
                BenefitLevel_Prev = pol.BenefitLevel,
                InceptionDate = GetEffectiveDate(pol, 0),
                TerminationDate = GetEffectiveDate(pol, 0),
                EffDate_Opt0 = GetEffectiveDate(pol, 0),
                EffDate_Opt1 = GetEffectiveDate(pol, 1)
            };

           
            // -------------------------------------------------------------------------------------------------
            // Output Result
            dynamic result = new {
                pol_ib = pol_ib,
                lov_insuredtype = lov_insuredtype,
                lov_coverage = lov_coverage
            };
            return result;

        }
        #endregion

        // 1.9.6.0  (2018-7-9)
        // 2.1.3.0  (2021-4-21)         
        #region "AddInsuredCfg"
        [ValidateFormToken]
        public ActionResult AddInsuredCfg(int policyId)
        {
            var lv = new LOV_Entities();

            var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)


            // ------------------------------------------------------------------------------------------------
            // Output Result
            dynamic result = new {
                data = GetNewInsured(pol),
                dgc = LoadModifyDgcInfo(CRUD.Create)
            };


            // ------------------------------------------------------------------------------------------------
            // Configuration
            dynamic cfg = LoadOtherCfg(pol);


            result = TypeMerger.Merger.Merge(result, cfg);
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        // 2.1.3.0 (2021-4-23)
        private Scr_PolicyInsured GetNewInsured(Scr_Policy pol)
        {
            var rec = new Scr_PolicyInsured {
                PolicyId = pol.PolicyId,
                ContactId = -1,
                PaidToDate = pol.PaidToDate,
                InceptionDate = GetEffectiveDate(pol),      // 2.1.3.0 (2021-4-21)
                GrossPremium = 0.0,
                NetPremium = 0.0,
                //TaxablePremiumAmount = 0.0,               // HANDLE LATER
                TaxAmount = 0.0,
                TotalPaidPremium = 0.0
            };
            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C, SLM but ok to put here.
            SetRecordDefaultValue(ref rec, d_lst);
            DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            return rec;
        }

        // 2.1.3.0 (2021-4-21)
        // 2.1.3.0 (2021-5-6)    Change Plan Anniversary Date counting from BillToDate
        private DateTime? GetEffectiveDate(Scr_Policy pol, int option = 0)
        {
            DateTime? ret = null;
            if (option == 0) {
                // Immediately
                ret = (pol.BillToDate.HasValue) ? pol.BillToDate.Value : DateTime.Today;
            } else if (option == 1) {
                // Next Policy Anniversary Date
                int num_year = ((pol.BillToDate.Value.Month - pol.EffectiveDate.Value.Month) + 12 * (pol.BillToDate.Value.Year - pol.EffectiveDate.Value.Year) - 1) / 12 + 1;
                ret = pol.EffectiveDate.Value.AddYears(num_year);
            }


            //var db = new RL2_Entities();
            //if (db.Scr_SystemSetting.Any(c => c.Argument == "ChangePlanOption" && c.ControlValue == "1")) {
            //    // Next Policy Anniversary Date
            //    int num_year = ((pol.PaidToDate.Value.Month - pol.EffectiveDate.Value.Month) + 12 * (pol.PaidToDate.Value.Year - pol.EffectiveDate.Value.Year)) / 12 + 1;
            //    ret = pol.EffectiveDate.Value.AddYears(num_year);
            //} else {
            //    // Immediately
            //    ret = (pol.BillToDate.HasValue) ? pol.BillToDate.Value : DateTime.Today;
            //}
            return ret;
        }
        #endregion

        #region "RemoveInsuredCfg"
        [ValidateFormToken]
        public ActionResult RemoveInsuredCfg(int policyId)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

            // ------------------------------------------------------------------------------------------------
            // Output Result
            dynamic result = new {
                data = GetExistInsured(pol, db),
                dgc = LoadModifyDgcInfo(CRUD.Update)
            };

            // ------------------------------------------------------------------------------------------------
            // Configuration
            dynamic cfg = LoadOtherCfg(pol);


            result = TypeMerger.Merger.Merge(result, cfg);
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        // 2.1.3.0 (2021-4-23)
        private List<Scr_PolicyInsured> GetExistInsured(Scr_Policy pol, RL2_Entities db)
        {
            // Except Insured Main
            var data = db.Scr_PolicyInsured.Where(c => c.PolicyId == pol.PolicyId && !c.TerminationDate.HasValue && c.InsuredType_Key != "IDX_INSUREDTYPE_INSURED-MAIN").ToList();

            // Set default Value = 0.0 if null value
            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("GrossPremium", typeof(double), 0.00, true));
            d_lst.Add(new DefaultValues("NetPremium", typeof(double), 0.00, true));
            d_lst.Add(new DefaultValues("TaxAmount", typeof(double), 0.00, true));
            d_lst.Add(new DefaultValues("TaxablePremiumAmount", typeof(double), 0.00, true));           // For D2C, SLM but ok to put here.
            d_lst.Add(new DefaultValues("TotalPaidPremium", typeof(double), 0.00, true));
            foreach (Scr_PolicyInsured r in data) {
                DoSetRecordDefaultValue(r, d_lst);
                DoEncryptTextField(r);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            }
            return data;
        }
        #endregion

        // 2.1.3.0 (2021-4-27)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "ReCalculatePremium"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ReCalculatePremium(ValidateModel<IEnumerable<Scr_PolicyInsured>, PolicyRerate_IB, bool> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            double? gross_prem = null;
            bool isCalculate = false;
            CRUD operation_mode = (data.rec3) ? CRUD.Create : CRUD.Update;

            // 2.1.3.0 (2021-4-27)
            // Validate
            bool isOK = true;
            if(operation_mode == CRUD.Create) {
                isOK = Validate(data.rec1, null, data.rec2, ref strErr);
            } else {
                isOK = Validate(null, data.rec1, data.rec2, ref strErr);
            }
           // bool isOK = Validate(data.rec1, data.rec2, ref strErr, operation_mode);
           

            // ReCalculatePremium
            if (isOK) {

                isCalculate = true;

                var lv = new LOV_Entities();
                var sv = new StoredProcedure_SV();

                var coverage_id = lv.LOV_CoverCode.Where(c => c.LookupValue == data.rec2.Coverage).Select(c => c.LookupId).FirstOrDefault();
                var benefitlevel_id = lv.LOV_BenefitLevel
                                         .Where(c => c.BenefitLevel == data.rec2.BenefitLevel && c.ProductCode == data.rec2.ProductCode)
                                         .Select(c => c.BenefitLevelId)
                                         .FirstOrDefault();
                var paymentfreq_id = lv.LOV_CoverDuration
                                       .Where(c => c.LookupValue == data.rec2.PaymentFrequency)
                                       .Select(c => c.LookupId)
                                       .FirstOrDefault();
                string insr_arr = string.Empty;
                var lst_insr = (operation_mode == CRUD.Create) ? data.rec1 : data.rec1.Where(c => c.Applied.Value);
                foreach (Scr_PolicyInsured r in lst_insr) {
                    int ins_id = lv.LOV_InsuredType.Where(c => c.InsuredType == r.InsuredType).Select(c => c.InsuredTypeId).FirstOrDefault();
                    insr_arr = insr_arr + string.Format("{0},{1};", r.ContactId, ins_id);
                }
                DateTime date = (operation_mode == CRUD.Create) ? data.rec2.InceptionDate.Value : data.rec2.TerminationDate.Value;
                var res_ib = sv.ReCalcIndividualRate_IB(data.rec2.PolicyId, data.rec2.ProductId,
                                                        coverage_id, paymentfreq_id,
                                                        benefitlevel_id, insr_arr,
                                                        date, data.rec3).ToList();

                // Check Error First
                var res_err = res_ib.Where(r => r.NetPremium.HasValue && !r.TerminationDate.HasValue && r.NetPremium < 0.0);
                if (res_err.Count() > 0) {
                    isOK = false;
                    foreach (r2_PolicyRerate_Indv_Calculate_IBResult r in res_err) {
                        string err_rate = PolicyController.RerateErrorMessage(Convert.ToInt32(r.NetPremium));
                        var i = data.rec1.Where(s => s.ContactId == r.ContactId).FirstOrDefault();
                        strErr.AppendLine(string.Format(Resource.msg_msg_InvalidPremiumCalc_AddInsuredPerson,
                                            i.InsuredName, i.InsuredType, i.Age, err_rate));
                    }
                }
                else {
                    // New Gross Premium
                    var res_sum = res_ib.Where(r => r.NetPremium.HasValue && !r.TerminationDate.HasValue && r.NetPremium >= 0.0);
                    if (res_sum.Count() > 0) {
                        gross_prem = 0.0;
                        foreach (r2_PolicyRerate_Indv_Calculate_IBResult s in res_sum) {
                            gross_prem = gross_prem + ((s.NetPremium.HasValue) ? s.NetPremium.Value : 0.0)
                                            + ((s.TaxAmount.HasValue) ? s.TaxAmount.Value : 0.0);
                        }
                    }
                    else {
                        // No Value is calculated
                        isOK = false;
                        strErr.AppendLine(Resource.msg_msg_InvalidPremiumCalc);
                    }
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (isOK) {
                // Return pol_ib with new Grosss Premium
                data.rec2.GrossPremium = gross_prem;
                dynamic pol = new { pol_ib = data.rec2 };
                result = TypeMerger.Merger.Merge(result, pol);
            }
            else {
                dynamic fail_result = new
                {
                    title = (isCalculate) ? Resource.msg_title_InvalidPremiumCalc : Resource.msg_title_Invalid_PolicyInsured,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, fail_result);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.1.3.0 (2021-4-28)
        // 2.2.2.0 (2022-1-21)      Fix: Use of a Broken or Risky Cryptographic Algorithm (CWE ID 327)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "AddInsured"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddInsured(SaveModel<IEnumerable<Scr_PolicyInsured>, Scr_Policy, Scr_PolicyServiceRequest> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextField(data.rec2);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;            // Policy

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 1) Save New Insured Persons in Database firstly
                        //Random rand = new Random();         // 1.9.3.0 (2018-5-15) Workaround
                        foreach (Scr_PolicyInsured r in data.rec1) {
                            //r.InsuredId = rand.Next();      // Trick put random integer as index to avoid duplicate key error when inserting data. (real PK should be generated by database.)
                            r.InsuredId = GetTempId();        // 2.2.2.0 (2022-1-21)
                            r.CreatedBy = rs._UserName;
                            SetPendingFlag(r, data.rec2, db);              // 2.1.3.0 (2021-4-28)      If Pending Case, skip and insert record to PolicyInsuredPending Table
                            SetNullStringEmpty(r);                         // 2.0.2.0 (2018-10-24)
                            db.Scr_PolicyInsured.Add(r);
                            db.SaveChanges();
                        }

                        // 3) Calculate New Premiums
                        var pol_rerate = PolicyController.ReCalculatePremium(data.rec2, ref msg, db);       // 2.0.5.0 (2019-1-31)
                        if (pol_rerate == null) {
                            isOK = false;       // error
                            tx.Rollback();      // Rollback all transactions
                        }
                        else {
                            int? newSRId = null;

                            // 4a) Save Service Request (if exists)
                            if (data.rec3 != null) {
                                db.Scr_PolicyServiceRequest.Add(data.rec3);
                                db.SaveChanges();

                                // In some version of RaPID, after inserting Service Request, it will return new Service Request
                                // But  SLM version will not return.
                                if (data.rec3.ServiceRequestId != 0) {
                                    newSRId = data.rec3.ServiceRequestId;
                                }
                            }

                            // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
                            // 2.1.3.0 (2021-4-29)     If Pending case, skip update
                            // 4b) UpdateIndividualPremiums 
                            if (pol_rerate.lst_insured != null && !IsPendingCase(data.rec2, db)) {
                                PolicyController.UpdateIndvPolicyRerate(db, pol_rerate.lst_insured, rs._UserId.Value);
                            }

                            // 4c) Save Policy
                            // If newSRId has value , it should update this to @ServiceRequestId when save Policy.
                            // Of course, not all version has ServiceRequestId_ value in Scr_Policy.
                            PropertyInfo pi = data.rec2.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec2, newSRId, null);
                            }

                            // Update New Premium Fields
                            foreach (PropertyInfo r in pol_rerate.prems.GetType().GetProperties()) {
                                PropertyInfo pi1 = pol_rerate.prems.GetType().GetProperty(r.Name);
                                PropertyInfo pi2 = data.rec2.GetType().GetProperty(r.Name);
                                if (pi1 != null & pi2 != null) {
                                    pi2.SetValue(data.rec2, pi1.GetValue(pol_rerate.prems, null), null);
                                }
                            }

                            // Updated By 
                            data.rec2.UpdatedBy = rs._UserName;
                            SetNullStringEmpty(data.rec2);      // 2.0.2.0 (2018-10-24)
                            db.Entry(data.rec2).State = EntityState.Modified;
                            db.SaveChanges();

                            // Commit all Transactions
                            tx.Commit();

                        }

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }

                }
            }

            // 2.0.5.0 (2019-1-31)      
            // 5) Get Update Policy
            if (isOK) {
                try {
                    selected = PolicyController.GetPolicy(data.rec2.PolicyId);        // 2.0.4.0 (2019-1-10)
                }
                catch (Exception ex) {
                    isOK = false;
                    msg = ParseException(ex, GetMethodName());
                }
            }

            // ----------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PolicyInsured,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
        // 2.1.3.0 (2021-4-28)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "RemoveInsured"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult RemoveInsured(SaveModel<IEnumerable<Scr_PolicyInsured>, Scr_Policy, Scr_PolicyServiceRequest> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextField(data.rec2);          // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;            // Policy

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 1)  Terminate  Insured Persons in Database firstly
                        foreach (Scr_PolicyInsured r in data.rec1.Where(c => c.Applied.Value)) {

                            // 1.0.4.23 (2012-2-8)
                            // In some cases, some of insured person that will be removed , however their DOB had been changed
                            // from Contact Screen but their calculated age is over/under age 
                            // there is no checking (-1, -2, -3, -4) at here and hence the system will set their premium as zero
                            // in order to avoid from errors.
                            //    If r.NetPremium < 0.0 Then
                            r.GrossPremium = 0.0;
                            r.NetPremium = 0.0;
                            r.TaxAmount = 0.0;

                            r.UpdatedBy = rs._UserName;
                            SetPendingFlag(r, data.rec2, db);              // 2.1.3.0 (2021-4-28)      If Pending Case, skip and insert record to PolicyInsuredPending Table
                            SetNullStringEmpty(r);                         // 2.0.2.0 (2018-10-24)
                            db.Entry(r).State = EntityState.Modified;
                            db.SaveChanges();
                        }

                        // 2) Calculate New Premiums
                        var pol_rerate = PolicyController.ReCalculatePremium(data.rec2, ref msg, db);       // 2.0.5.0 (2019-1-31)
                        if (pol_rerate == null) {
                            isOK = false;       // error
                            tx.Rollback();      // Rollback all transactions
                        }
                        else {
                            int? newSRId = null;

                            // 3a) Save Service Request (if exists)
                            if (data.rec3 != null) {
                                db.Scr_PolicyServiceRequest.Add(data.rec3);
                                db.SaveChanges();

                                // In some version of RaPID, after inserting Service Request, it will return new Service Request
                                // But  SLM version will not return.
                                if (data.rec3.ServiceRequestId != 0) {
                                    newSRId = data.rec3.ServiceRequestId;
                                }
                            }

                            // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
                            // 2.1.3.0 (2021-4-29)     If Pending case, skip update
                            // 3b) UpdateIndividualPremiums 
                            if (pol_rerate.lst_insured != null && !IsPendingCase(data.rec2, db)) {
                                PolicyController.UpdateIndvPolicyRerate(db, pol_rerate.lst_insured, rs._UserId.Value);
                            }

                            // 3c) Save Policy
                            // If newSRId has value , it should update this to @ServiceRequestId when save Policy.
                            // Of course, not all version has ServiceRequestId_ value in Scr_Policy.
                            PropertyInfo pi = data.rec2.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec2, newSRId, null);
                            }

                            // Update New Premium Fields
                            foreach (PropertyInfo r in pol_rerate.prems.GetType().GetProperties()) {
                                PropertyInfo pi1 = pol_rerate.prems.GetType().GetProperty(r.Name);
                                PropertyInfo pi2 = data.rec2.GetType().GetProperty(r.Name);
                                if (pi1 != null & pi2 != null) {
                                    pi2.SetValue(data.rec2, pi1.GetValue(pol_rerate.prems, null), null);
                                }
                            }

                            // Updated By 
                            data.rec2.UpdatedBy = rs._UserName;

                            SetNullStringEmpty(data.rec2);      // 2.0.2.0 (2018-10-24)
                            db.Entry(data.rec2).State = EntityState.Modified;
                            db.SaveChanges();

                            // Commit all Transactions
                            tx.Commit();

                        }

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }

                }
            }

            // 2.0.5.0 (2019-1-31)      
            // 4) Get Update Policy 
            if (isOK) {
                try {
                    selected = PolicyController.GetPolicy(data.rec2.PolicyId);        // 2.0.4.0 (2019-1-10)
                }
                catch (Exception ex) {
                    isOK = false;
                    msg = ParseException(ex, GetMethodName());
                }
            }

            // ----------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PolicyInsured,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion

        // 2.1.3.0 (2021-4-21)     Support Group Mode 
        //                         Change Input Parameter from IEnumerable<Scr_PolicyInsured> lst_insr, PolicyRerate_IB pol_ib, ref StringBuilder strErr, CRUD crud = CRUD.Update
        //                                                to   IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr
        // 2.2.1.0 (2021-10-13)    VeraCode Fix: SQL Injection
        #region "Validate"
        private bool Validate(IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr)
        {
            bool ret = true;

            var lv = new LOV_Entities();
            var db = new RL2_Entities();
            var sv = new StoredProcedure_SV();

            // 2.1.3.0 (2021-4-27)
            Customize_Validate(ref ret, lst_insr_add, lst_insr_rmv,  pol_ib, ref strErr);

            if (ret) {

                // 2.1.3.0 (2021-4-27)      Check Insured Person Add
                if (lst_insr_add != null) {
                    if (lst_insr_add.Count() > 0) {
                        // -------------------------------------------------------------------------
                        // Check whenever only one spouse if this is AllowMultiSpouse = 0
                        var bAllowMultiSpouse = lv.LOV_SystemConfiguration.Where(c => c.Argument == "AllowMultiSpouse").Select(c => c.ControlValue).FirstOrDefault();
                        if (bAllowMultiSpouse == null)
                            bAllowMultiSpouse = "0";
                        if (bAllowMultiSpouse == "0") {
                            string insured_spouse = lv.LOV_InsuredType.Where(c => c.LookupKey == "IDX_INSUREDTYPE_INSURED-SPOUSE").Select(c => c.InsuredType).FirstOrDefault();

                            // Existing
                            int count = db.Scr_PolicyInsured
                                        .Where(c => c.PolicyId == pol_ib.PolicyId && c.InsuredType == insured_spouse && !c.TerminationDate.HasValue)
                                        .Count();
                            // New Added
                            int count_new = lst_insr_add.Where(c => c.PolicyId == pol_ib.PolicyId && c.InsuredType == insured_spouse && !c.TerminationDate.HasValue).Count();

                            if ((count + count_new) > 1) {
                                strErr.AppendLine(Resource.msg_msg_MoreThanOneSpouse);
                                ret = false;
                            }
                        }

                        // -------------------------------------------------------------------------
                        // Check whenever same person being insured.
                        var cnt_lst = new List<int?>();

                        // Existing
                        var cnt = db.Scr_PolicyInsured.Where(c => c.PolicyId == pol_ib.PolicyId && !c.TerminationDate.HasValue).Select(c => c.ContactId).ToList();
                        cnt_lst.AddRange(cnt);

                        // New Added
                        var cnt_new = lst_insr_add.Where(c => c.PolicyId == pol_ib.PolicyId && !c.TerminationDate.HasValue).Select(c => c.ContactId).ToList();
                        cnt_lst.AddRange(cnt_new);

                        // Checking
                        var cnt_dup = cnt_lst.GroupBy(x => x, (x, g) => new { ContactId = x, rec_cnt = g.Count() });
                        if (cnt_dup.Count() > 0) {
                            foreach (var r in cnt_dup) {
                                //  Debug.WriteLine("ContactId : " + r.ContactId.ToString() + "; Rec_Cnt :" + r.rec_cnt.ToString());
                                if (r.rec_cnt > 1) {
                                    var person = lst_insr_add.Where(c => c.ContactId == r.ContactId).FirstOrDefault();
                                    strErr.AppendLine(string.Format(Resource.msg_msg_MoreThanOneSameInsuredPerson, person.InsuredName, person.InsuredType));
                                    ret = false;
                                }
                            }
                        }

                    }
                }
              

                // 2.1.3.0 (2021-4-27)      Check Insured Person Remove
                if (lst_insr_rmv != null) {
                    if (lst_insr_rmv.Count() > 0) {

                        // -------------------------------------------------------------------------------
                        // Check whenever Termination Date is earlier than Inception Date
                        ret = !lst_insr_rmv.Any(c => c.Applied.Value && c.TerminationDate.HasValue && c.InceptionDate.HasValue && c.InceptionDate > c.TerminationDate);
                        if (!ret) {
                            strErr.AppendLine(Resource.msg_msg_InceptionDateNotGreaterThanTerminationDate);
                            ret = false;
                        }
                    }
                }

                // 2.1.3.0 (2021-5-27)     Check Max Number of Children
                // 2.2.1.0 (2021-10-13)    VeraCode Fix: SQL Injection
                try {
                    string sql = "select MaxNumberOfChild from Product where ProductId = @ProductId";
                    int? max_children = db.Database.SqlQuery<int?>(sql, new SqlParameter("@ProductId", pol_ib.ProductId)).FirstOrDefault();
                    if (max_children.HasValue) {
                        int? count_0 = 0, count_1 = 0, count_2 = 0;
                        string insured_children = lv.LOV_InsuredType.Where(c => c.LookupKey == "IDX_INSUREDTYPE_INSURED-CHILD").Select(c => c.InsuredType).FirstOrDefault();

                        // Existing Children
                        count_0 = db.Scr_PolicyInsured
                                      .Where(c => c.PolicyId == pol_ib.PolicyId && c.InsuredType == insured_children && !c.TerminationDate.HasValue)
                                      .Count();
                        // Add Children
                        if (lst_insr_add != null) {
                            count_1 = lst_insr_add.Where(c => c.PolicyId == pol_ib.PolicyId && c.InsuredType == insured_children && !c.TerminationDate.HasValue).Count();
                        }
                        // Remove Children
                        if (lst_insr_rmv != null) {
                            count_2 = lst_insr_rmv.Where(c => c.PolicyId == pol_ib.PolicyId && c.InsuredType == insured_children && c.TerminationDate.HasValue).Count();
                        }

                        int? total_children = count_0 + count_1 - count_2;
                        if (total_children > max_children) {
                            string err = (max_children.Value > 0) ?
                                         string.Format(Resource.str_Product_MaxChildrenAccept, max_children) :
                                         Resource.str_Product_MaxChidrenAcceptZero;
                            strErr.AppendLine(string.Format(Resource.msg_msg_Exceed_MaxChildren, total_children, err));
                            ret = false;
                        }

                    }
                } catch (Exception ex) {

                }
                


            }

            return ret;
        }

        // 2.1.3.0 (2021-4-21)     Support Group Mode 
        //                         Change Input Parameter from IEnumerable<Scr_PolicyInsured> lst_insr, PolicyRerate_IB pol_ib, ref StringBuilder strErr, CRUD crud = CRUD.Update
        //                                                to   IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr

        partial void Customize_Validate(ref bool isOK, IEnumerable<Scr_PolicyInsured> lst_insr_add, IEnumerable<Scr_PolicyInsured> lst_insr_rmv, PolicyRerate_IB pol_ib, ref StringBuilder strErr);
        #endregion

        // 2.1.3.0 (2021-4-28)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "PolicyRerate_IB"
        public partial class PolicyRerate_IB
        {
            public int PolicyId { get; set; }
            public int ProductId { get; set; }
            [StringLength(2550)]
            public string ProductCode { get; set; }
            [StringLength(2550)]
            public string PaymentFrequency { get; set; }
            [StringLength(2550)]
            public string BenefitLevel { get; set; }
            [StringLength(2550)]
            public string Coverage { get; set; }
            public DateTime? InceptionDate { get; set; }
            public DateTime? TerminationDate { get; set; }
            public double? GrossPremium { get; set; }
            public DateTime? EffDate_Opt0 { get; set; }     //  Effective Date for ChangePlanOption = 0 (immediately)
            public DateTime? EffDate_Opt1 { get; set; }     //  Effective Date for ChangePlanOption = 1 (Policy Anniversary)
            [StringLength(2550)]
            public string BenefitLevel_Prev { get; set; }
           
        }
        #endregion

        // ----------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-23)     Group Mode
        #region "GrpInsuredCfg"
        [ValidateFormToken]
        public ActionResult GrpInsuredCfg(int policyId)
        {
            var lv = new LOV_Entities();
            var db = new RL2_Entities();

            var pol = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)


            // ------------------------------------------------------------------------------------------------
            // Output Result
            dynamic result = new {
                data = new {
                    add = GetNewInsured(pol),
                    rmv = GetExistInsured(pol, db)
                },
                dgc = new {
                    add = LoadModifyDgcInfo(CRUD.Create),
                    rmv = LoadModifyDgcInfo(CRUD.Update)
                }
            };


            // ------------------------------------------------------------------------------------------------
            // Configuration
            dynamic cfg = LoadOtherCfg(pol);


            result = TypeMerger.Merger.Merge(result, cfg);
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        #endregion

        // 2.1.3.0 (2021-4-27)     Group Mode
        //  rec1:  Add Insured Person
        //  rec2:  Remove Insured Person
        //  rec3:  Rerate IB
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GrpReCalculatePremium"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GrpReCalculatePremium(ValidateModel<IEnumerable<Scr_PolicyInsured>, IEnumerable<Scr_PolicyInsured>, PolicyRerate_IB> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            var strErr = new StringBuilder();
            double? gross_prem = null;
            bool isCalculate = false;


            // Validate
            bool isOK = Validate(data.rec1, data.rec2, data.rec3, ref strErr);

            // ReCalculatePremium
            if (isOK) {

                isCalculate = true;

                var db = new RL2_Entities();
                var lv = new LOV_Entities();
                var sv = new StoredProcedure_SV();

                DateTime date = data.rec3.InceptionDate.Value;

                var coverage_id = lv.LOV_CoverCode.Where(c => c.LookupValue == data.rec3.Coverage).Select(c => c.LookupId).FirstOrDefault();
                var benefitlevel_id = lv.LOV_BenefitLevel
                                         .Where(c => c.BenefitLevel == data.rec3.BenefitLevel && c.ProductCode == data.rec3.ProductCode)
                                         .Select(c => c.BenefitLevelId)
                                         .FirstOrDefault();
                var paymentfreq_id = lv.LOV_CoverDuration
                                       .Where(c => c.LookupValue == data.rec3.PaymentFrequency)
                                       .Select(c => c.LookupId)
                                       .FirstOrDefault();
                string insr_arr = string.Empty;

                // Add Insured
                if (data.rec1 != null) {
                    foreach (var r in data.rec1) {
                        int ins_id = lv.LOV_InsuredType.Where(c => c.InsuredType == r.InsuredType).Select(c => c.InsuredTypeId).FirstOrDefault();
                        insr_arr = insr_arr + string.Format("{0},{1},1;", r.ContactId, ins_id);
                    }
                }

                // Remove Insured
                if (data.rec2 != null) {
                    foreach (var r in data.rec2.Where(c => c.Applied.Value)) {
                        int ins_id = lv.LOV_InsuredType.Where(c => c.InsuredType == r.InsuredType).Select(c => c.InsuredTypeId).FirstOrDefault();
                        insr_arr = insr_arr + string.Format("{0},{1},0;", r.ContactId, ins_id);
                    }
                }
  

                var res_ib = sv.ReCalcIndividualRate_IB(data.rec3.PolicyId, data.rec3.ProductId,
                                                        coverage_id, paymentfreq_id,
                                                        benefitlevel_id, insr_arr,
                                                        date, null).ToList();

                //Check Error First
                var res_err0 = res_ib.Where(r => r.NetPremium.HasValue && !r.TerminationDate.HasValue && r.NetPremium < 0.0);
                var res_err1 = res_ib.Where(r => r.ProductRatesId.HasValue && !r.TerminationDate.HasValue && r.ProductRatesId < 0);    // 2.1.3.0 (2021-5-27)
                if (res_err0.Count() > 0) {
                    
                    foreach (r2_PolicyRerate_Indv_Calculate_IBResult r in res_err0) {
                        string msg = FormatReRateErrMsg(data.rec1, data.rec2, data.rec3, r.ContactId, Convert.ToInt32(r.NetPremium));
                        if (!string.IsNullOrEmpty(msg)) {
                            strErr.AppendLine(msg);
                            isOK = false;
                        }
                    }
                } else if (res_err1.Count() > 0) {
                    foreach (r2_PolicyRerate_Indv_Calculate_IBResult r in res_err1) {
                        string msg = FormatReRateErrMsg(data.rec1, data.rec2, data.rec3, r.ContactId, Convert.ToInt32(r.ProductRatesId));
                        if (!string.IsNullOrEmpty(msg)) {
                            strErr.AppendLine(msg);
                            isOK = false;
                        }
                    }
                }
                else {
                    // New Gross Premium
                    var res_sum = res_ib.Where(r => r.NetPremium.HasValue && !r.TerminationDate.HasValue && r.NetPremium >= 0.0);
                    if (res_sum.Count() > 0) {
                        gross_prem = 0.0;
                        foreach (r2_PolicyRerate_Indv_Calculate_IBResult s in res_sum) {
                            gross_prem = gross_prem + ((s.NetPremium.HasValue) ? s.NetPremium.Value : 0.0)
                                            + ((s.TaxAmount.HasValue) ? s.TaxAmount.Value : 0.0);
                        }
                    }
                    else {
                        // No Value is calculated
                        isOK = false;
                        strErr.AppendLine(Resource.msg_msg_InvalidPremiumCalc);
                    }
                }
            }

            // Output Result 
            dynamic result = new {
                isOK = isOK
            };
            if (isOK) {
                // Return pol_ib with new Grosss Premium
                data.rec3.GrossPremium = gross_prem;
                dynamic pol = new { pol_ib = data.rec3 };
                result = TypeMerger.Merger.Merge(result, pol);
            }
            else {
                dynamic fail_result = new {
                    title = (isCalculate) ? Resource.msg_title_InvalidPremiumCalc : Resource.msg_title_Invalid_PolicyInsured,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, fail_result);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }

        private string FormatReRateErrMsg(IEnumerable<Scr_PolicyInsured> lst_add, IEnumerable<Scr_PolicyInsured> lst_rmv, PolicyRerate_IB ib, int? ContactId, int err_num)
        {
            string result = string.Empty;

            string err_rate = PolicyController.RerateErrorMessage(err_num, ib);
            
            // Check Added Insured
            if (string.IsNullOrEmpty(result)) {
                var insr = lst_add.Where(s => s.ContactId == ContactId).FirstOrDefault();
                if (insr != null) {
                    result = Resource.str_NewAdded + string.Format(Resource.msg_msg_InvalidPremiumCalc_ModifyInsuredPerson,
                                insr.InsuredName, insr.InsuredType, insr.Age, err_rate);
                }
            }

            // Check Removed Insured
            if (string.IsNullOrEmpty(result)) {
                var insr = lst_rmv.Where(s => s.ContactId == ContactId).FirstOrDefault();
                if (insr != null) {
                    result = Resource.str_Existing + string.Format(Resource.msg_msg_InvalidPremiumCalc_ModifyInsuredPerson,
                                insr.InsuredName, insr.InsuredType, insr.Age, err_rate);
                }
            }

            return result;
        }



        #endregion

        // 2.1.3.0 (2021-4-27)      Group Mode
        // 2.2.2.0 (2022-1-21)      Fix: Use of a Broken or Risky Cryptographic Algorithm (CWE ID 327)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        //
        // rec1:  Add Insured Person
        // rec2:  Remove Insured Person
        // rec3:  Policy
        // rec4:  PolicyServiceRequest
        //
        #region "GrpModifyInsured"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GrpModifyInsured(SaveModel<IEnumerable<Scr_PolicyInsured>, IEnumerable<Scr_PolicyInsured>, Scr_Policy, Scr_PolicyServiceRequest> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextField(data.rec3);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;            // Policy

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 1) Add Insured Persons
                        if(data.rec1 != null) {
                            //Random rand = new Random();         // 1.9.3.0 (2018-5-15) Workaround
                            foreach (Scr_PolicyInsured r in data.rec1) {
                                //r.InsuredId = rand.Next();      // Trick put random integer as index to avoid duplicate key error when inserting data. (real PK should be generated by database.)
                                r.InsuredId = GetTempId();        // 2.2.2.0 (2022-1-21)
                                r.CreatedBy = rs._UserName;
                                SetPendingFlag(r, data.rec3, db);              // 2.1.3.0 (2021-4-28)      If Pending Case, skip and insert record to PolicyInsuredPending Table
                                SetNullStringEmpty(r);                         // 2.0.2.0 (2018-10-24)
                                db.Scr_PolicyInsured.Add(r);
                                db.SaveChanges();
                            }
                        }
                       
                        // 2)  Terminate  Insured Persons
                        if (data.rec2 != null) {
                            foreach (Scr_PolicyInsured r in data.rec2.Where(c => c.Applied.Value)) {

                                // 1.0.4.23 (2012-2-8)
                                // In some cases, some of insured person that will be removed , however their DOB had been changed
                                // from Contact Screen but their calculated age is over/under age 
                                // there is no checking (-1, -2, -3, -4) at here and hence the system will set their premium as zero
                                // in order to avoid from errors.
                                //    If r.NetPremium < 0.0 Then
                                r.GrossPremium = 0.0;
                                r.NetPremium = 0.0;
                                r.TaxAmount = 0.0;

                                r.UpdatedBy = rs._UserName;

                                SetPendingFlag(r, data.rec3, db);              // 2.1.3.0 (2021-4-28)      If Pending Case, skip and insert record to PolicyInsuredPending Table
                                SetNullStringEmpty(r);                         // 2.0.2.0 (2018-10-24)
                                db.Entry(r).State = EntityState.Modified;
                                db.SaveChanges();
                            }
                        }

                        // 3) Calculate New Premiums
                        var pol_rerate = PolicyController.ReCalculatePremium(data.rec3, ref msg, db);       // 2.0.5.0 (2019-1-31)
                        if (pol_rerate == null) {
                            isOK = false;       // error
                            tx.Rollback();      // Rollback all transactions
                        }
                        else {
                            int? newSRId = null;

                            // 4a) Save Service Request (if exists)
                            if (data.rec4 != null) {
                                db.Scr_PolicyServiceRequest.Add(data.rec4);
                                db.SaveChanges();

                                // In some version of RaPID, after inserting Service Request, it will return new Service Request
                                // But  SLM version will not return.
                                if (data.rec4.ServiceRequestId != 0) {
                                    newSRId = data.rec4.ServiceRequestId;
                                }
                            }

                            // 2.0.5.0 (2019-1-30)     Support Commit/RollBack
                            // 2.1.3.0 (2021-4-29)     If Pending case, skip update
                            // 4b) UpdateIndividualPremiums 
                            if (pol_rerate.lst_insured != null && !IsPendingCase(data.rec3, db)) {
                                PolicyController.UpdateIndvPolicyRerate(db, pol_rerate.lst_insured, rs._UserId.Value);
                            }


                            // 4c) Save Policy
                            // If newSRId has value , it should update this to @ServiceRequestId when save Policy.
                            // Of course, not all version has ServiceRequestId_ value in Scr_Policy.
                            PropertyInfo pi = data.rec3.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec3, newSRId, null);
                            }

                            // Update New Premium Fields
                            foreach (PropertyInfo r in pol_rerate.prems.GetType().GetProperties()) {
                                PropertyInfo pi1 = pol_rerate.prems.GetType().GetProperty(r.Name);
                                PropertyInfo pi2 = data.rec3.GetType().GetProperty(r.Name);
                                if (pi1 != null & pi2 != null) {
                                    pi2.SetValue(data.rec3, pi1.GetValue(pol_rerate.prems, null), null);
                                }
                            }


                            // Updated By 
                            data.rec3.UpdatedBy = rs._UserName;
                            SetNullStringEmpty(data.rec3);      // 2.0.2.0 (2018-10-24)
                            db.Entry(data.rec3).State = EntityState.Modified;
                            db.SaveChanges();

                            // Commit all Transactions
                            tx.Commit();

                        }

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }

                }
            }

            // 2.0.5.0 (2019-1-31)      
            // 5) Get Update Policy
            if (isOK) {
                try {
                    selected = PolicyController.GetPolicy(data.rec3.PolicyId);        // 2.0.4.0 (2019-1-10)
                }
                catch (Exception ex) {
                    isOK = false;
                    msg = ParseException(ex, GetMethodName());
                }
            }

            // ----------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new {
                    title = Resource.msg_title_Invalid_PolicyInsured,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion


        // 2.1.3.0 (2021-4-28)
        #region "SetPendingFlag"
        private void SetPendingFlag(Scr_PolicyInsured rec, Scr_Policy pol, RL2_Entities db)
        {
            rec.Applied = IsPendingCase(pol, db);
        }

        private bool IsPendingCase(Scr_Policy pol, RL2_Entities db)
        {
            // Pending for Change Benefit Level if ChangePlanOption = 1 (Anniversary Date) and Benefit Level should be changed
            if (db.Scr_SystemSetting.Any(c => c.Argument == "ChangePlanOption" && c.ControlValue == "1")) {
                return !db.Scr_Policy.Any(c => c.PolicyId == pol.PolicyId && c.BenefitLevel == pol.BenefitLevel);
            }
            else {
                return false;
            }
        }
        #endregion
    }
}