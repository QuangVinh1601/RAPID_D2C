using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Diagnostics;

using RAPID_Angular.Models;
using System.Dynamic;
using System.ServiceModel;
using System.Runtime.Serialization;
using System.Threading;
using System.Data.Linq;
using RAPID_Angular.Resources;
using static RAPID_Angular.Controllers.PolicyBillingController;
using RAPID_Angular.Controllers;

namespace RAPID_Angular.Helper
{
    public partial class StoredProcedure_SV
    {
        // 1.3.3.247 (2016-1-29)  Fix to Customize -------------------------------------------------------
        //
        // 1. Policy_Billing_Insert
        // 2. ImportReconFile
        //
        #region "MUST BE CUSTOMIZE"
        // 1.3.0.203 (2013-6-27)
        // 1.3.1.210 (2013-8-5)   Move to PollingDuplex web service
        // 1.3.3.247 (2015-11-11) Input parameter as collection
        // 2.0.4.0   (2019-1-22)  Change to use Property
        #region "Policy Billing Insert"

        #region "PolicyBilling_InputParameters"
        //[DataContract]
        public class PolicyBilling_InputParameters
        {
            //[DataMember]
            public int PolicyId { get; set; }
            //[DataMember]
            public DateTime PremiumDateFrom { get; set; }
            //[DataMember]
            public DateTime PremiumDateTo { get; set; }
            //[DataMember]
            public bool Rebillflag { get; set; }
            //[DataMember]
            public double Amount { get; set; }
            //[DataMember]
            public string Paymentfreq { get; set; }
            //[DataMember]
            public string BillMethod { get; set; }
            //[DataMember]
            public string BillingType { get; set; }
            //[DataMember]
            public string AdjReason { get; set; }
            //[DataMember]
            public string Notes { get; set; }
            //[DataMember]
            public string CreatedBy { get; set; }
            //[DataMember]
            public string UpdatedBy { get; set; }
            //[DataMember]
            public string BranchCode { get; set; }
            //[DataMember]
            public string BankCode { get; set; }
            //[DataMember]
            public string AccountNumber { get; set; }
            //[DataMember]
            public string AccountHolder { get; set; }
            //[DataMember]
            public string BankAddress { get; set; }
            //[DataMember]
            public string PaymentMedia { get; set; }
            //[DataMember]
            public bool PartialPremium { get; set; }
            //[DataMember]
            public double TaxAmount { get; set; }
            //[DataMember]
            public double TaxablePremiumAmount { get; set; }
        }
        #endregion

        //[OperationContract()]
        public string Policy_Billing_Insert(PolicyBilling_InputParameters pb)
        {
            string ret = string.Empty;
            try {
                var db = new StoredProdDataContext();
                db.CommandTimeout = int.MaxValue;
                db.r2_PolicyBilling_Insert(
                            pb.PolicyId,
                            pb.PremiumDateFrom,
                            pb.PremiumDateTo,
                            pb.Rebillflag,
                            pb.Amount,
                            pb.Paymentfreq,
                            pb.BillMethod,
                            pb.BillingType,
                            pb.AdjReason,
                            pb.Notes,
                            pb.CreatedBy,
                            pb.UpdatedBy,
                            pb.BranchCode,
                            pb.BankCode,
                            pb.AccountNumber,
                            pb.AccountHolder,
                            pb.BankAddress,
                            pb.PaymentMedia,
                            pb.PartialPremium,
                            pb.TaxAmount,
                            pb.TaxablePremiumAmount);
            }
            catch (Exception ex) {
                ret = ex.Message;
            }


            return ret;
        }


        #endregion

        // 1.4.0.300 (2016-3-22)   Move to MUST BE CUSTOMIZE and Input parameter as Collection
        // 2.0.4.0   (2019-1-22)  Change to use Property
        #region "Policy_BillingUpdate"

        #region "PolicyBillingUpdate_InputParameters"
        // [DataContract]
        public class PolicyBillingUpdate_InputParameters
        {
           //    [DataMember]
            public int BillingId { get; set; }
            // [DataMember]
            public int PolicyId { get; set; }
            //[DataMember]
            public bool RebillFlag { get; set; }
            //[DataMember]
            public string BillingType { get; set; }
            //[DataMember]
            public string Notes { get; set; }
            //[DataMember]
            public string UpdatedBy { get; set; }
            //[DataMember]
            public int AddLog { get; set; }
            //[DataMember]
            public double Amount { get; set; }
            //[DataMember]
            public double TaxAmount { get; set; }
            //[DataMember]
            public double TaxablePremiumAmount { get; set; }   // TaxablePremiumAmount for SLM/D2C Only
        }
        #endregion


        //[OperationContract()]
        public int Policy_BillingUpdate(PolicyBillingUpdate_InputParameters par)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyBilling_Update(par.BillingId,
                                              par.PolicyId,
                                              par.RebillFlag,
                                              par.BillingType,
                                              par.Notes,
                                              par.UpdatedBy,
                                              par.AddLog,
                                              par.Amount,
                                              par.TaxAmount,
                                              par.TaxablePremiumAmount      // TaxablePremiumAmount for SLM/D2C only
                                              );
        }
        #endregion

        // 1.2.1.78   (2012-5-23)
        // 1.2.2.80   (2012-6-6)
        // 1.2.2.85   (2012-7-20)
        // 1.2.3.108  (2013-1-28)
        // 1.3.3.240  (2015-9-2)     Add Optional Paramter InputClaimNumber
        // 1.3.3.241  (2015-9-16)    Add Back Optional Parameter Sign Date
        // 1.3.3.247  (2015-11-20)   Change to Input Collection
        // 1.3.3.247  (2016-2-5)     Move to Customize
        // 1.5.0.0    (2017-10-24)   Change Some Fields to Nullable
        // 1.5.0.0    (2017-10-24)   Remove  [DataContract] and  [DataMember] attribute
        // 1.5.0.0    (2017-10-24)   Change to Properties
        // 2.0.12.0   (2020-1-9)     Add ClaimSubType
        #region "Claim Insert"

        #region "Claim_Insert_InputParameters"
        public class Claim_Insert_InputParameters
        {
            public int? PolicyId { get; set; }
            
            public int? InsuredId { get; set; }
            
            public int? ClaimantId { get; set; }
            
            public int? ClaimBenefitId { get; set; }
            
            public int? ClaimNatureId { get; set; }
            
            public string BenefitCodeArr { get; set; }
            
            public bool FurtherCase { get; set; }
            
            public int? RelatedClaimId { get; set; }
            
            public DateTime? ClaimRecvDate { get; set; }
            
            public DateTime? IncidentDate { get; set; }
            
            public int CreatedById { get; set; }
            
            public string BranchCode { get; set; }
            
            public string BranchName { get; set; }
            
            public string ClaimDesc { get; set; }
            
            public DateTime? ClaimSubmitDate { get; set; }
            
            public string SkipValidate { get; set; }
            
            public DateTime? SignDate { get; set; }                              // 1.9.3.0 (2018-5-14)
            
            public string InputClaimNumber { get; set; } = "";                  // 1.9.3.0 (2018-5-14)

            public int? ClaimSubType { get; set; }                              // 2.0.12.0 (2020-1-9)
        }
        #endregion

        public IEnumerable<r2_Claim_InsertResult> Claim_Insert(Claim_Insert_InputParameters par)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            if (string.IsNullOrWhiteSpace(par.InputClaimNumber)) {
                par.InputClaimNumber = "";
            }

            return db.r2_Claim_Insert(par.PolicyId,
                                      par.InsuredId,
                                      par.ClaimantId,
                                      par.ClaimBenefitId,
                                      par.ClaimNatureId,
                                      par.BenefitCodeArr,
                                      par.FurtherCase,
                                      par.RelatedClaimId,
                                      par.ClaimRecvDate,
                                      par.IncidentDate,
                                      par.CreatedById,
                                      par.BranchCode,
                                      par.BranchName,
                                      par.ClaimDesc,
                                      par.ClaimSubmitDate,
                                      par.SkipValidate,
                                      par.SignDate,
                                      par.InputClaimNumber,
                                      par.ClaimSubType).AsEnumerable();
        }
        #endregion

        // 1.2.3.92   (2012-8-21)
        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // Import Recon File
        #region "Import Recon File"

        #region "ImportReconFile_InputParameters"
        //[DataContract]
        public class ImportReconFile_InputParameters
        {
            //[DataMember]
            public int UserId { get; set; }
            //[DataMember]
            public int ProcessingMethodId { get; set; }
            //[DataMember]
            public string SvrPath { get; set; }
            //[DataMember]
            public string FileName { get; set; }
            //[DataMember]
            public int ProcessLogId { get; set; }
            //[DataMember]
            public DateTime CashInCompanyAccountDate { get; set; }	// Not for SLM
            //[DataMember]
            public DateTime ReconFileReceivedDate { get; set; }	// Not for SLM

        }
        #endregion

        #region "ImportReconFile_Work"
        public class ImportReconFile_Work
        {
            public void DoImportReconFile(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<ImportReconFile_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_Billing_ImportReconciliation_UI(wp.par.UserId,
                                                      wp.par.ProcessingMethodId,
                                                      wp.par.SvrPath,
                                                      wp.par.FileName,
                                                      wp.par.ProcessLogId,
                                                      wp.par.CashInCompanyAccountDate, 	// Not for SLM
                                                      wp.par.ReconFileReceivedDate);	// Not for SLM


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoImportReconFile: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();                  // 1.4.0.302 (2016-5-20)  Rename to proc_result

                            }

                        }

                    }

                }

            }

        }

        #endregion


       // [OperationContract()]
        public Nullable<Guid> ImportReconFile(ImportReconFile_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "ImportReconFile";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name) == 0) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, par.ProcessLogId);

                    var wp = new WorkParameters<ImportReconFile_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new ImportReconFile_Work();
                    var wt = new Thread(w.DoImportReconFile);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // -- Update at 1.1.0.31 (2011-6-16)
        // 1.3.3.247  (2015-11-12)  Change Input Parameter as Collection
        // Validate Account Number  
        #region "Validate Account Number"

        #region "Validate_AccNumber_InputParameters"
        //[DataContract]
        public class Validate_AccNumber_InputParameters
        {
            //[DataMember]
            public int PolicyId { get; set; }
            //[DataMember]
            public string AccountNum { get; set; }
            //[DataMember]
            public string AccountNum_Prev { get; set; }      // SLM don't have this value
            //[DataMember]
            public int ProdId { get; set; }
            //[DataMember]
            public int AccTypeId { get; set; }
            //[DataMember]
            public string BankCode { get; set; }
            //[DataMember]
            public string BranchCode { get; set; }
        }
        #endregion


        //[OperationContract()]
        public IEnumerable<r2_Validate_AccNumber_TblResult> Validate_AccountNumber(Validate_AccNumber_InputParameters van)
        {
            // this is obselete
            //    Return db.r2_Validate_AccNumber(ProdId, AccTypeId, BankCode, BranchCode)

            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_Validate_AccNumber_Tbl(van.PolicyId,
                                                van.AccountNum,
                                                van.AccountNum_Prev,
                                                van.ProdId,
                                                van.AccTypeId,
                                                van.BankCode,
                                                van.BranchCode).AsEnumerable();


        }
        #endregion



        // 1.4.1.342 (2017-9-14)    ContactDOB_Calculate Move to Customize
        // 2.0.4.0   (2019-1-22)    Fix issue Contact DOB Calculate not work
        #region "Contact DOB Calculate"


        #region "ContactDOB_Calculate_InputParameters"
        //[DataContract]
        public class ContactDOB_Calculate_InputParameters
        {
            //[DataMember]
            public int ContactId { get; set; }
            //[DataMember]
            public DateTime? BirthDate { get; set; }
            //[DataMember]
            //public string Gender;               // This is for BPLAC_CITI 
        }
        #endregion



        //[OperationContract()]
        public IEnumerable<r2_ContactDOB_CalculateResult> ContactDOB_Calculate(ContactDOB_Calculate_InputParameters par)
        {

            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_ContactDOB_Calculate(par.ContactId, par.BirthDate).AsEnumerable();
        }

        #endregion


        #endregion

        // 1.3.3.247 (2015-11-27)
        // CUSTOMIZE
        #region CUSTOMIZE"

        // 1.2.3.94  (2012-9-12)
        // 1.3.3.247 (2016-2-5)   Move to Customize
        // 2.0.4.0   (2019-1-22)  Not Use
        #region "PolicyUnderWriting_DetectChanged"
        ////[OperationContract()]
        //public IEnumerable<r2_PolicyUnderWriting_DetectChangedResult> PolicyUnderWriting_DetectChanged(int PolicyId, int ModificationNum)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_PolicyUnderWriting_DetectChanged(PolicyId, ModificationNum);
        //}
        #endregion

        // 1.2.2.80
        // 1.3.3.247 (2016-2-5)   Move to Customize
        // 1.9.2.0   (2018-5-4)   Revise Input Parameter to  ReinstatementModel
        // 2.0.4.0   (2019-1-29)  Not Use
        #region "Reinstatement_Update"
        //public int ReinstatementUpdate(ReinstatementModel rec)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_Policy_Reinstatement_Update(rec.policy_id, rec.premium_waived, rec.reinstatement_date, rec.total_outstanding_amt);
        //}
        #endregion

        // 1.2.4.133 (2013-3-13)
        // 1.3.3.247 (2016-2-5)   Move to Customize
        // 2.0.4.0   (2019-1-22)  Not Use
        #region "Policy BenefitInfo ProdFeature"
        ////[OperationContract()]
        //public IEnumerable<r2_Policy_BenefitInfo_GetFeatureResult> Policy_BenefitInfo_GetFeature(int PolicyId)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_Policy_BenefitInfo_GetFeature(PolicyId);
        //}

        #endregion

        // 1.3.0.202 (2013-6-6)
        // 1.3.3.247 (2016-2-5)   Move to Customize
        // 2.0.4.0   (2019-1-22)  Not Use
        #region "Policy BenefitInfo PostBenefit"
        //[OperationContract()]
        //public IEnumerable<r2_Policy_BenefitInfo_GetPostBenefitResult> Policy_BenefitInfo_GetPostBenefit(int PolicyId)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_Policy_BenefitInfo_GetPostBenefit(PolicyId);
        //}
        #endregion

        // 1.3.3.247 (2015-11-14)   Use collection as input parameter
        //                          Use Thread for long operation function
        // 2.0.4.0   (2019-1-22)    Not Use
        #region "Actuarial Data File Extraction"

        //#region "ActuarialDataFileExtraction_InputParameters"
        //[DataContract]
        //public class ActuarialDataFileExtraction_InputParameters
        //{
        //    [DataMember]
        //    public string FileName;
        //    [DataMember]
        //    public DateTime PeriodTime;
        //    [DataMember]
        //    public int ProcessLogId;

        //}
        //#endregion

        //#region "ActuarialDataFileExtraction_Work"
        //public class ActuarialDataFileExtraction_Work
        //{
        //    public void DoActuarialDataFileExtraction(object data)
        //    {
        //        if (data != null) {
        //            var wp = (WorkParameters<ActuarialDataFileExtraction_InputParameters>)data;
        //            if (wp != null) {
        //                // find my work session
        //                var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
        //                if (ws != null) {
        //                    try {
        //                        // declare in progress
        //                        ws.wi.proc_status = PROC_STATUS.InProgress;

        //                        StoredProdDataContext db = new StoredProdDataContext();
        //                        db.CommandTimeout = int.MaxValue;
        //                        db.r2_ActuarialDataExtraction_UI(wp.par.FileName,
        //                                                         wp.par.PeriodTime,
        //                                                         wp.par.ProcessLogId);
        //                        // declare complete
        //                        ws.wi.proc_status = PROC_STATUS.Completed;
        //                    }
        //                    catch (Exception ex) {
        //                        Debug.WriteLine("DoActuarialDataFileExtraction: " + ex.Message.ToString());

        //                        // declare complete (with error) and set error message
        //                        ws.wi.proc_status = PROC_STATUS.CompletedWithError;
        //                        ws.wi.proc_result = ex.Message.ToString();          // 1.4.0.302 (2016-5-20)  Rename to proc_result

        //                    }

        //                }

        //            }

        //        }

        //    }

        //}

        //#endregion


        //[OperationContract()]
        //public Nullable<Guid> ActuarialDataFileExtraction(ActuarialDataFileExtraction_InputParameters par)
        //{
        //    Nullable<Guid> procid = null;
        //    string task_name = "ActuarialDataFileExtraction";

        //    // Check whenever the task is not running.
        //    if (WorkSession_TaskCount(task_name) == 0) {
        //        try {
        //            procid = Guid.NewGuid();

        //            var wi = new WorkInformation(procid.Value, par.ProcessLogId);

        //            var wp = new WorkParameters<ActuarialDataFileExtraction_InputParameters>();
        //            wp.procid = procid.Value;
        //            wp.par = par;

        //            var w = new ActuarialDataFileExtraction_Work();
        //            var wt = new Thread(w.DoActuarialDataFileExtraction);
        //            wt.Name = task_name;

        //            var ws = new WorkSession(procid.Value, wt, wi);
        //            _worksessions.Add(ws);

        //            wt.Start(wp);

        //        }
        //        catch (Exception ex) {
        //            Debug.WriteLine(task_name + ": " + ex.Message.ToString());
        //            procid = null;
        //        }
        //    }

        //    return procid;
        //}

        #endregion

        // AIAIND Customize Stored Proc
        // 1.2.3.97 (2012-9-28)
        // 2.0.4.0  (2019-1-22)   Not Use
        #region "AIAIND Query Policy History"
        //[OperationContract()]
        //public IEnumerable<r2_AIAIND_PolicyHistory_QueryResult> AIAIND_PolicyHistoryQuery(int PolicyId)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return db.r2_AIAIND_PolicyHistory_Query(PolicyId);
        //}
        #endregion

        // 1.3.0.203 (2013-7-12)
        // 1.3.3.247 (2015-10-30)
        // 2.0.4.0   (2019-1-22)    Not Use
        // AIAIND Customize Stored Proc
        #region "AIAIND Check Umbrella Product"
        //[OperationContract()]
        //public bool AIAIND_Claim_Is_UmbrellaProduct(int PolicyId)
        //{
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    return Convert.ToBoolean(db.r2_Claim_Is_UmbrellaProduct(PolicyId));
        //}
        #endregion

        // ----------------------------------------------------------------------------------------------------
        //
        // 1.3.3.240 (2015-9-7) (1.0.4.32 (2015-1-2))
        #region "UpdateIndividualPremium_SLM"
       // [OperationContract()]
        public int UpdateIndividualPremium_SLM(int PolicyContactsId, int ProductRateId, double GrossPremium, double TaxAmount, double TaxablePremiumAmount, double NetPremium, int UpdatedById)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            return db.r2_PolicyRerate_Indv_Update_SLM(PolicyContactsId, ProductRateId, GrossPremium, TaxAmount, NetPremium, UpdatedById, TaxablePremiumAmount);
        }
        #endregion

        // 1.3.3.242 (2014-9-19)
        // 1.3.3.247 (2015-11-27)  Change to input collection
        // 2.0.4.0   (2019-1-22)   Not Use
        #region "PolicyUpdatePendingFields"

        //#region "PolicyUpdatePendingFields_InputParameters"
        //[DataContract]
        //public class PolicyUpdatePendingFields_InputParameters
        //{
        //    [DataMember]
        //    public int PolicyId;
        //    [DataMember]
        //    public int UpdatedById;
        //    [DataMember]
        //    public int PendingChangeBenefitLevelId;
        //    [DataMember]
        //    public double PendingChangeBenefitLevelIdGrossPremium;
        //    [DataMember]
        //    public DateTime PendingChangeBenefitLevelEffectiveDate;
        //    [DataMember]
        //    public DateTime PendingChangeBenefitLevelProcessingDate;
        //    [DataMember]
        //    public int PendingChangePaymentFrequency;
        //}
        //#endregion

        //[OperationContract()]
        //public int PolicyUpdatePendingFields(PolicyUpdatePendingFields_InputParameters par)
        //{
        //    int ret = 0;
        //    try {
        //        StoredProdDataContext db = new StoredProdDataContext();
        //        ret = db.r2_Policy_Update_PendingFields(par.PolicyId,
        //                                                par.UpdatedById,
        //                                                par.PendingChangeBenefitLevelId,
        //                                                par.PendingChangeBenefitLevelIdGrossPremium,
        //                                                par.PendingChangeBenefitLevelEffectiveDate,
        //                                                par.PendingChangeBenefitLevelProcessingDate,
        //                                                par.PendingChangePaymentFrequency);

        //    }
        //    catch (Exception ex) {
        //    }
        //    return ret;
        //}
        #endregion

        // 1.3.3.242 (2014-9-19)
        // 2.0.4.0   (2019-1-22)  Not Used
        #region "Policy Update Benefit Level or Payment Freq"

        //#region "PolicyUpdate_BLPF_InputParameters"
        //[DataContract]
        //public class PolicyUpdate_BLPF_InputParameters
        //{
        //    [DataMember]
        //    public int PolicyId;
        //    [DataMember]
        //    public int UpdatedById;
        //    [DataMember]
        //    public bool bInsertSMS;
        //}
        //#endregion

        //[OperationContract()]
        //public string PolicyUpdate_BLPF(PolicyUpdate_BLPF_InputParameters par)
        //{
        //    string strRet = string.Empty;
        //    try {
        //        StoredProdDataContext db = new StoredProdDataContext();
        //        db.r2_Policy_Update_Plan_PayFreq(par.PolicyId,
        //                                         par.UpdatedById,
        //                                         par.bInsertSMS);
        //    }
        //    catch (Exception ex) {
        //        strRet = ex.Message;
        //    }
        //    return strRet;
        //}
        #endregion

        // PolicyBilling_Insert_Update_Refund_PaidDebit
        // 1.3.3.247 (2015-12-4)
        // 1.5.0.0   (2018-4-10)   Support multi transactions
        #region "PolicyBilling_Insert_Update_Refund_PaidDebit"

        #region "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters"
        //[DataContract]
        public class PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters
        {
            //[DataMember]
            public int DR_BillingId { get; set; }
            //[DataMember]
            public int PolicyId { get; set; }
            //[DataMember]
            public DateTime PremiumDateFrom { get; set; }
            //[DataMember]
            public DateTime PremiumDateTo { get; set; }
            //[DataMember]
            public bool RebillFlag { get; set; }
            //[DataMember]
            public double Amount { get; set; }
            //[DataMember]
            public string PaymentFreq { get; set; }
            //[DataMember]
            public string BillMethod { get; set; }
            //[DataMember]
            public string BillingType { get; set; }
            //[DataMember]
            public string AdjReason { get; set; }
            //[DataMember]
            public string Notes { get; set; }
            //[DataMember]
            public string CreatedBy { get; set; }
            //[DataMember]
            public string UpdatedBy { get; set; }
            //[DataMember]
            public string BranchCode { get; set; }
            //[DataMember]
            public string BankCode { get; set; }
            //[DataMember]
            public string AccountNumber { get; set; }
            //[DataMember]
            public string AccountHolder { get; set; }
            //[DataMember]
            public string BankAddress { get; set; }
            //[DataMember]
            public string PaymentMedia { get; set; }
            //[DataMember]
            public bool PartialPremium { get; set; }
            //[DataMember]
            public double TaxAmount { get; set; }
            //[DataMember]
            public double TaxablePremiumAmount { get; set; }

        }
        #endregion

        #region "Single Transaction"
        #region "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Work"
        public class PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Work
        {
            public void DoPolicyBilling_Insert_Update_Refund_PaidDebit_Execute(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_PolicyBilling_Insert_Update_Refund_PaidDebit(wp.par.DR_BillingId,
                                                                                    wp.par.PolicyId,
                                                                                    wp.par.PremiumDateFrom,
                                                                                    wp.par.PremiumDateTo,
                                                                                    wp.par.RebillFlag,
                                                                                    wp.par.Amount,
                                                                                    wp.par.PaymentFreq,
                                                                                    wp.par.BillMethod,
                                                                                    wp.par.BillingType,
                                                                                    wp.par.AdjReason,
                                                                                    wp.par.Notes,
                                                                                    wp.par.CreatedBy,
                                                                                    wp.par.UpdatedBy,
                                                                                    wp.par.BranchCode,
                                                                                    wp.par.BankCode,
                                                                                    wp.par.AccountNumber,
                                                                                    wp.par.AccountHolder,
                                                                                    wp.par.BankAddress,
                                                                                    wp.par.PaymentMedia,
                                                                                    wp.par.PartialPremium,
                                                                                    wp.par.TaxAmount,
                                                                                    wp.par.TaxablePremiumAmount);
                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoPolicyBilling_Insert_Update_Refund_PaidDebit_Execute: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();          // 1.4.0.302 (2016-5-20)  Rename to proc_result

                            }

                        }

                    }

                }

            }

        }

        #endregion

        //[OperationContract()]
        public Nullable<Guid> PolicyBilling_Insert_Update_Refund_PaidDebit_Execute(PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name) == 0) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1);

                    var wp = new WorkParameters<PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Work();
                    var wt = new Thread(w.DoPolicyBilling_Insert_Update_Refund_PaidDebit_Execute);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        #region "Multi Transactions"

        #region "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi_Work"
        public class PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi_Work
        {
            public void DoPolicyBilling_Insert_Update_Refund_PaidDebit_Multi_Execute(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<IEnumerable<PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters>>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;

                                foreach (PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters p in wp.par) {


                                    // Update Status here...
                                    ws.wi.proc_result = string.Format(Resource.str_InsertingBillingRecord,
                                                                        p.BillingType, p.PremiumDateFrom, p.PremiumDateTo, p.Amount);

                                    //Thread.Sleep(2500);

                                    db.r2_PolicyBilling_Insert_Update_Refund_PaidDebit(p.DR_BillingId,
                                                                                    p.PolicyId,
                                                                                    p.PremiumDateFrom,
                                                                                    p.PremiumDateTo,
                                                                                    p.RebillFlag,
                                                                                    p.Amount,
                                                                                    p.PaymentFreq,
                                                                                    p.BillMethod,
                                                                                    p.BillingType,
                                                                                    p.AdjReason,
                                                                                    p.Notes,
                                                                                    p.CreatedBy,
                                                                                    p.UpdatedBy,
                                                                                    p.BranchCode,
                                                                                    p.BankCode,
                                                                                    p.AccountNumber,
                                                                                    p.AccountHolder,
                                                                                    p.BankAddress,
                                                                                    p.PaymentMedia,
                                                                                    p.PartialPremium,
                                                                                    p.TaxAmount,
                                                                                    p.TaxablePremiumAmount
                                                                                    );



                                }


                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoPolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi(IEnumerable<PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters> par, int? user_id)
        {
            Nullable<Guid> procid = null;
            string task_name = "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi";



            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, user_id.Value) == 0)   // 1.3.3.247 (2016-2-25)
            {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1, user_id.Value);      // 1.3.3.247 (2016-2-25)

                    var wp = new WorkParameters<IEnumerable<PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters>>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_Multi_Work();
                    var wt = new Thread(w.DoPolicyBilling_Insert_Update_Refund_PaidDebit_Multi_Execute);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }

        #endregion



        #endregion

        // 1.4.0.301 (2016-4-12)
        #region "Query Policy Home Content Address"
        //[OperationContract()]
        public IEnumerable<r2_Policy_HomeContentAddress_QueryResult> PolicyHomeContentAddressQuery(int PolicyId)
        {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return db.r2_Policy_HomeContentAddress_Query(PolicyId);
        }
        #endregion

        // 1.4.0.301 (2016-4-14)
        #region "Update Policy Home Content Address"
        //[OperationContract()]
        public string PolicyHomeContentAddressUpdate(int PolicyId, int HomeContentAddressId, int UserId)
        {
            string ret = string.Empty;
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            try {
                db.r2_Policy_HomeContentAddress_Update(PolicyId, HomeContentAddressId, UserId);
            }
            catch (Exception ex) {
                ret = ex.Message;
            }
            return ret;
        }
        #endregion

        // 1.5.0.0   (2017-9-15)
        // 2.0.4.0   (2019-1-19)    Not Use here
        // Replace UpdateIndividualPremium  or UpdateIndividualPremium_SLM
        #region "UpdateIndividualPremiums"
        //public bool UpdateIndividualPremiums(IEnumerable<r2_PolicyRerate_Indv_CalculateResult> lst_prem, int user_id)
        //{
        //    bool isOK = true;
        //    StoredProdDataContext db = new StoredProdDataContext();
        //    foreach (r2_PolicyRerate_Indv_CalculateResult r in lst_prem) {
        //        try {

        //            // Caculate Gross Premium
        //            double GrossPremium = Convert.ToDouble(r.NetPremium.Value) + Convert.ToDouble(r.TaxAmount.Value);

        //            double TaxAmount = Convert.ToDouble(r.TaxAmount.Value);
        //            double NetPremium = Convert.ToDouble(r.NetPremium);
        //            double TaxablePremiumAmount = Convert.ToDouble(r.TaxablePremiumAmount);

        //            // Update Individual Premium
        //            db.r2_PolicyRerate_Indv_Update_SLM(
        //                    r.PolicyContactsId,
        //                    r.ProductRatesId,
        //                    GrossPremium,
        //                    TaxAmount,
        //                    NetPremium,
        //                    user_id,
        //                    TaxablePremiumAmount
        //                );

        //        }
        //        catch (Exception ex) {
        //            //  err_msg = ex.Message;
        //            isOK = false;
        //        }
        //    }
        //    return isOK;
        //}
        #endregion

        // 1.9.5.0 (2018-6-14)
        #region "InsertPaymentExpressLog"
        public void InsertPaymentExpressLog(int? SessionId,
                                            int? PolicyId,
                                            int? UserId,
                                            string ProcessType,
	                                        string ProcessResult,
	                                        string ReferenceCode,
	                                        string RequestData,
	                                        string ResponseData)
        {
            try {
                var db = new StoredProdDataContext();
                db.r2_PaymentExpressLog_Insert(SessionId,
                                               PolicyId,
                                               UserId,
                                               ProcessType,
                                               ProcessResult,
                                               ReferenceCode,
                                               RequestData,
                                               ResponseData);
            }
            catch {

            }
           
        }
        #endregion

        // 1.9.5.0 (2018-7-11)
        #region "UpdateAccountNumMasked"
        public void UpdateAccountNumMasked(int? policy_id, string account_num_masked, int? updated_by_id)
        {
            try {
                var db = new StoredProdDataContext();
                db.r2_Policy_AccountNumMasked_Update(policy_id, account_num_masked, updated_by_id);
            }
            catch {

            }
        }
        #endregion

        // 2.0.10.0 (2019-12-3)
        #region "Regenrate eCorrespondence (ePolicy)"

        #region "RegenECorr_InputParameters"
        public class RegenECorr_InputParameters
        {
            public int? PolicyId { get; set; }
            public int? UserId { get; set; }
            public int? CorrespondenceType { get; set; }
            public bool? IsEPolicy { get; set; } = false;
        }
        #endregion

        // 2.1.0.0  (2020-8-17)  Keep Original Correspondence Type Value after generating
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        #region "RegenECorr_Work"
        public class RegenECorr_Work
        {
            public void DoRegenECorr(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<RegenECorr_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {

                            var db = new RL2_Entities();
                            db.Database.CommandTimeout = 300;

                            try {

                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
                                const string sql = "[r2_eCorrespondence_Regenerate] @PolicyId = @PolicyId_P, @UserId = @UserId_P, @CorrespondenceType = @CorrespondenceType_P, @IsEPolicy = @IsEPolicy_P";
                                db.Database.ExecuteSqlCommand(sql, RapidBaseController.ConvertSQLParams(wp.par).ToArray());

                                //RapidBaseController.EfSqlCommand(db, "r2_eCorrespondence_Regenerate", wp.par);

                                ResumeCorrespondenceType(ws.wi.proc_parameters, db);

                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;

                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoRegenECorr: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                                ResumeCorrespondenceType(ws.wi.proc_parameters, db);
                            }

                        }

                    }

                }

            }

            private void ResumeCorrespondenceType(string parameters, RL2_Entities db)
            {


                string[] par = parameters.Split('|');
                if (par.Count() >= 4) {

                    int? corr_id = null;
                    int policy_id = -1, user_id = -1;
                    bool is_policy_id = false, is_user_id = false;

                    string tmp = par[2];
                    var lv = new LOV_Entities();


                    corr_id = lv.LOV_CorrespondenceType.Where(c => c.LookupValue == tmp).Select(c => c.LookupId).FirstOrDefault();
                    is_policy_id = Int32.TryParse(par[0], out policy_id);
                    is_user_id = Int32.TryParse(par[3], out user_id);

                    string corr_type = (corr_id.HasValue) ? corr_id.ToString() : "NULL";
                    string sql = string.Format("update Policy set CorrespondenceType = {0}, Updated = getdate(), UpdatedBy = {1}, Modification_Num = ISNULL(Modification_Num, 1 ) + 1 from Policy where PolicyId = {2}",
                                                   corr_type, user_id, policy_id);

                    db.Database.ExecuteSqlCommand(sql);

                }


            }
        }


        #endregion

        // 2.1.0.0  (2020-8-17)  Keep Original Correspondence Type Value after generating
        public Nullable<Guid> RegenECorr(RegenECorr_InputParameters par, string org_corr_type = "")
        {
            Nullable<Guid> procid = null;
            string task_name = "RegenECorr";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.UserId.Value) == 0) {                  // 1.5.0.0 (2018-1-17)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1, par.UserId.Value);       // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<RegenECorr_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    // Put PolicyId , IsEPolicy, Original Correspondence Type, UserId into proc_parameters
                    wi.proc_parameters = par.PolicyId.ToString()
                                            + "|" + (par.IsEPolicy.Value ? "1" : "0")
                                            + "|" + (!string.IsNullOrWhiteSpace(org_corr_type) ? org_corr_type : "")
                                            + "|" + par.UserId.Value.ToString();


                    //Debug.WriteLine("proc_par: " + wi.proc_parameters);

                    var w = new RegenECorr_Work();
                    var wt = new Thread(w.DoRegenECorr);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 1.9.8.0 (2018-7-30)
        // 2.0.6.0 (2019-3-26)   Support eCorrespondence
        #region "Send eMail from PolicyAttachment"

        #region "SendEMail_InputParameters"
        public class SendEMail_InputParameters
        {
            public int? policy_att_id { get; set; }          // 2.0.6.0 (2019-3-26)
            public int? policy_id { get; set; }
            public string file_path { get; set; }
            public int? user_id { get; set; }
            public int? send_mode { get; set; } = 1;            // 1: ePolicy; 2: eCorrespondence; 3: e-Invoice
        }
        #endregion

        #region "SendEMail_Work"
        public class SendEMail_Work
        {
            public void DoSendEMail(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<SendEMail_InputParameters>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;

                                StoredProdDataContext db = new StoredProdDataContext();
                                db.CommandTimeout = int.MaxValue;
                                db.r2_PolicyAttachment_Send_eMail(wp.par.policy_att_id, wp.par.policy_id, wp.par.file_path, wp.par.user_id);  // 2.0.6.0 (2019-3-26)
                                
                                // db.r2_eMail_ePolicy_Request(wp.par.policy_id, wp.par.file_path);

                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoSendEMail: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();

                            }

                        }

                    }

                }

            }

        }

        #endregion

        public Nullable<Guid> SendEMail(SendEMail_InputParameters par)
        {
            Nullable<Guid> procid = null;
            string task_name = "SendEMail";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, par.user_id.Value) == 0) {                  // 1.5.0.0 (2018-1-17)
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1, par.user_id.Value);       // 1.5.0.0 (2018-1-17)

                    var wp = new WorkParameters<SendEMail_InputParameters>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    // Put send_mode into proc_parameters
                    if (par.send_mode.HasValue)
                        wi.proc_parameters = par.send_mode.ToString();                          // 2.0.6.0 (2019-3-26)

                    var w = new SendEMail_Work();
                    var wt = new Thread(w.DoSendEMail);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        // 2.0.2.0 (2018-9-5)
        #region "ChangeRequestGetPendingItems"
        public IEnumerable<r2_ChangeRequest_GetPendingItemsResult> ChangeRequestGetPendingItems(int id)
        {
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return db.r2_ChangeRequest_GetPendingItems(id);
        }
        #endregion

        // 2.0.2.3 (2018-12-19)
        #region "ChangeRequestGetProcessedItems"
        public IEnumerable<r2_ChangeRequest_GetProcessedItemsResult> ChangeRequestGetProcessedItems(int id)
        {
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return db.r2_ChangeRequest_GetProcessedItems(id);
        }
        #endregion

        // 2.0.3.0 (2018-12-17)
        #region "ChangeRequestInsert"

        public partial class ChangeRequestInsert_Parameter
        {
            public string rec_id { get; set; }
            public string submission_id { get; set; }
            public int? createdby_id { get; set; }
        }


        public IEnumerable<r2_ChangeRequest_InsertResult> ChangeRequestInsert(ChangeRequestInsert_Parameter par)
        {
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            return db.r2_ChangeRequest_Insert(
                par.rec_id,
                par.submission_id,
                par.createdby_id);
        }
        #endregion

        // 2.0.3.0 (2018-12-17)
        #region "ChangeRequestUpdate"

        public partial class ChangeRequestUpdate_Parameter
        {
            public string rec_id { get; set; }
            public int? approver_id { get; set; }
            public string comment { get; set; }
            public string status_lk { get; set; }
        }


        public void ChangeRequestUpdate(ChangeRequestUpdate_Parameter par)
        {
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_ChangeRequest_Update(
                    par.rec_id,
                    par.approver_id,
                    par.comment,
                    par.status_lk
                );
        }
        #endregion

        // 2.0.3.0 (2018-12-17)
        #region "ChangeRequestInsertItem"

        public partial class ChangeRequestInsertItem_Parameter
        {
            public int? request_id { get; set; }
            public int? policy_id { get; set; }
            public int? insured_id { get; set; }
            public int? type_id { get; set; }
            public int? sub_type_id { get; set; }
            public bool? approve { get; set; }
            public string comment { get; set; }
            public string old_value { get; set; }
            public string new_value { get; set; }
        }


        public void ChangeRequestInsertItem(ChangeRequestInsertItem_Parameter par)
        {
            var db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_ChangeRequest_InsertItem(
                    par.request_id,
                    par.policy_id,
                    par.insured_id,
                    par.type_id,
                    par.sub_type_id,
                    par.approve,
                    par.comment,
                    par.old_value,
                    par.new_value
                );
        }
        #endregion

        // 2.2.1.0 (2022-2-15)  EII
        #region "Single Transaction EII"
        #region "PolicyBilling_Insert_EII_Execute_Work"
        public class PolicyBilling_Insert_EII_Execute_Work
        {
            public void DoPolicyBilling_Insert_EII_Execute(object data)
            {
                if (data != null) {
                    var wp = (WorkParameters<MultiAddNewModel>)data;
                    if (wp != null) {
                        // find my work session
                        var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                        if (ws != null) {
                            try {
                                // declare in progress
                                ws.wi.proc_status = PROC_STATUS.InProgress;
                               
                                var db = new RL2_Entities();
                                var cr = wp.par.cr;

                                // Update Status here...
                                ws.wi.proc_result = string.Format(Resource.str_InsertingBillingRecord,
                                                                    cr.BillingType, cr.PremiumDateFrom, cr.PremiumDateTo, cr.Amount);

                                var tp = new PolicyBillingInsert_EII_Param { 
                                    PolicyId = cr.PolicyId.Value,
                                    PremiumDateFrom = cr.PremiumDateFrom.Value,
                                    PremiumDateTo = cr.PremiumDateTo.Value,
                                    Rebillflag = cr.RebillFlag.Value,
                                    Amount = cr.Amount.Value,
                                    Paymentfreq = cr.PaymentFrequency,
                                    BillMethod = cr.BillMethod,
                                    BillingType = cr.BillingType,
                                    AdjReason = cr.AdjustmentReason,
                                    Notes = cr.Notes,
                                    CreatedBy = cr.CreatedBy,
                                    UpdatedBy = cr.UpdatedBy,
                                    BranchCode = cr.BranchCode,
                                    BankCode = cr.BankCode,
                                    AccountNumber = cr.AccountNumber,
                                    AccountHolder = cr.AccountHolder,
                                    BankAddress = cr.BankAddress,
                                    PaymentMedia = cr.PaymentMedia,
                                    PartialPremium = cr.PartialPremium.Value,
                                    TaxAmount = cr.TaxAmount.Value,
                                    TaxablePremiumAmount = cr.TaxablePremiumAmount.Value,
                                    OriginalAmount = cr.OriginalAmount.Value,
                                    EndorsementFee = cr.EndorsementFee.Value
                                };

                                // Insert CR Billing Records
                                var result = RapidBaseController.EfSqlQuery<PolicyBillingInsert_EII_Param, PolicyBillingInsert_EII_Result>(db, "r2_PolicyBilling_Insert", tp).FirstOrDefault();
                                if(result != null) {

                                    int? refund_billing_id = result.RefundBillingId;
                                    double? refund_amount = cr.Amount;

                                    // Update Refund Paid Debit
                                    foreach(var r in wp.par.items) {
                                        var tp3 = new PolicyBillingUpdateRefundPaidDebit_Param { 
                                             BillingId = r.BillingId,
                                             RefundAmount = refund_amount,
                                             RefundBillingId = refund_billing_id,
                                             UpdatedBy = ws.wi.db_user_id
                                        };
                                        RapidBaseController.EfSqlCommand<PolicyBillingUpdateRefundPaidDebit_Param>(db, "r2_PolicyBilling_Update_Refund_PaidDebit", tp3);
                                    }

                                }

                                // declare complete
                                ws.wi.proc_status = PROC_STATUS.Completed;
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoPolicyBilling_Insert_EII_Execute: " + ex.Message.ToString());

                                // declare complete (with error) and set error message
                                ws.wi.proc_status = PROC_STATUS.CompletedWithError;
                                ws.wi.proc_result = ex.Message.ToString();          // 1.4.0.302 (2016-5-20)  Rename to proc_result

                            }

                        }

                    }

                }

            }

        }

        public class PolicyBillingInsert_EII_Param
        {
            public int PolicyId { get; set; }
            public DateTime PremiumDateFrom { get; set; }
            public DateTime PremiumDateTo { get; set; }
            public bool Rebillflag { get; set; }
            public double Amount { get; set; }
            public string Paymentfreq { get; set; }
            public string BillMethod { get; set; }
            public string BillingType { get; set; }
            public string AdjReason { get; set; }
            public string Notes { get; set; }
            public string CreatedBy { get; set; }
            public string UpdatedBy { get; set; }
            public string BranchCode { get; set; }
            public string BankCode { get; set; }
            public string AccountNumber { get; set; }
            public string AccountHolder { get; set; }
            public string BankAddress { get; set; }
            public string PaymentMedia { get; set; }
            public bool PartialPremium { get; set; }
            public double TaxAmount { get; set; }
            public double TaxablePremiumAmount { get; set; }
            public double OriginalAmount { get; set; }
            public double EndorsementFee { get; set; }
        }

        public partial class PolicyBillingInsert_EII_Result 
        {
            public int? RefundBillingId { get; set; }
        }

        public partial class PolicyBillingUpdateRefundPaidDebit_Param 
        {
            public int? BillingId { get; set; }
            public int? RefundBillingId { get; set; }
            public double? RefundAmount { get; set; }
            public int? UpdatedBy { get; set; }
        }

        #endregion

        public Nullable<Guid> PolicyBilling_Insert_EII_Execute(MultiAddNewModel par, int? user_id)
        {
            Nullable<Guid> procid = null;
            string task_name = "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute";

            // Check whenever the task is not running.
            if (WorkSession_TaskCount(task_name, user_id.Value) == 0) {
                try {
                    procid = Guid.NewGuid();

                    var wi = new WorkInformation(procid.Value, -1, user_id.Value);

                    var wp = new WorkParameters<MultiAddNewModel>();
                    wp.procid = procid.Value;
                    wp.par = par;

                    var w = new PolicyBilling_Insert_EII_Execute_Work();
                    var wt = new Thread(w.DoPolicyBilling_Insert_EII_Execute);
                    wt.Name = task_name;

                    var ws = new WorkSession(procid.Value, wt, wi);
                    _worksessions.Add(ws);

                    wt.Start(wp);

                }
                catch (Exception ex) {
                    Debug.WriteLine(task_name + ": " + ex.Message.ToString());
                    procid = null;
                }
            }

            return procid;
        }
        #endregion

        #endregion
    }
}