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

namespace RAPID_Angular.Helper
{
   


    // This one may be moved into single file later.
    // Customize for  StoreProcedure_SV
    #region "StoredProcedure_SV

    public partial class StoredProcedure_SV
{

    // 1.3.3.247 (2016-1-29)  Fix to Customize -------------------------------------------------------
    //
    // 1. Policy_Billing_Insert
    // 2. ImportReconFile
    //
    #region "MUST BE CUSTOMIZE"

    // 1.4.0.300 (2016-3-22)   Move to MUST BE CUSTOMIZE and Input parameter as Collection
    #region "Policy_BillingUpdate"

    #region "PolicyBillingUpdate_InputParameters"
    [DataContract]
    public class PolicyBillingUpdate_InputParameters
    {
        [DataMember]
        public int BillingId;
        [DataMember]
        public int PolicyId;
        [DataMember]
        public bool RebillFlag;
        [DataMember]
        public string BillingType;
        [DataMember]
        public string Notes;
        [DataMember]
        public string UpdatedBy;
        [DataMember]
        public int AddLog;
        [DataMember]
        public double Amount;
        [DataMember]
        public double TaxAmount;
        [DataMember]
        public double TaxablePremiumAmount;     // TaxablePremiumAmount for SLM/D2C Only
    }
    #endregion


    [OperationContract()]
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


    // 1.3.0.203 (2013-6-27)
    // 1.3.1.210 (2013-8-5)   Move to PollingDuplex web service
    // 1.3.3.247 (2015-11-11) Input parameter as collection
    // 1.4.1.320 (2016-12-15) OFS Project
    #region "Policy Billing Insert"

    #region "PolicyBilling_InputParameters"
    [DataContract]
    public class PolicyBilling_InputParameters
    {
        [DataMember]
        public int PolicyId;
        [DataMember]
        public DateTime PremiumDateFrom;
        [DataMember]
        public DateTime PremiumDateTo;
        [DataMember]
        public bool Rebillflag;
        [DataMember]
        public double Amount;
        [DataMember]
        public string Paymentfreq;
        [DataMember]
        public string BillMethod;
        [DataMember]
        public string BillingType;
        [DataMember]
        public string AdjReason;
        [DataMember]
        public string Notes;
        [DataMember]
        public string CreatedBy;
        [DataMember]
        public string UpdatedBy;
        [DataMember]
        public string BranchCode;
        [DataMember]
        public string BankCode;
        [DataMember]
        public string AccountNumber;
        [DataMember]
        public string AccountHolder;
        [DataMember]
        public string BankAddress;
        [DataMember]
        public string PaymentMedia;
        [DataMember]
        public string AccountHolderId;          // SLM 1.0.4.31
        [DataMember]
        public bool PartialPremium;
        [DataMember]
        public double TaxAmount;
        [DataMember]
        public double TaxablePremiumAmount;
        [DataMember]
        public bool PettyCash;                 // 1.4.1.320 (2016-12-19)
        [DataMember]
        public int OFS_PolicyAltAccountId;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentMethod;       // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentTypeDesc;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_Remark;              // 1.4.1.320 (2016-12-15)
        [DataMember]
        public double SurrenderFee;            // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTax;         // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTotal;       // 1.4.1.320 (2017-1-5)
        [DataMember]
        public int OFS_Cheque_ContactId;       // 1.4.1.329 (2017-3-20)
    }
    #endregion

    [OperationContract()]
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
                        pb.AccountHolderId,             // SLM 1.0.4.31
                        pb.PartialPremium,
                        pb.TaxAmount,
                        pb.TaxablePremiumAmount,
                        pb.PettyCash,                   // 1.4.1.320 (2016-12-19)
                        pb.OFS_PolicyAltAccountId,      // 1.4.1.320 (2016-12-15)
                        pb.OFS_PaymentMethod,
                        pb.OFS_PaymentTypeDesc,
                        pb.OFS_Remark,
                        pb.SurrenderFee,                // 1.4.1.320 (2017-1-5)
                        pb.SurrenderFeeTax,
                        pb.SurrenderFeeTotal,
                        pb.OFS_Cheque_ContactId);       // 1.4.1.329 (2017-3-20)
        }
        catch (Exception ex) {
            ret = ex.Message;
        }


        return ret;
    }


    #endregion


    // 1.2.1.78   (2012-5-23)
    // 1.2.2.80   (2012-6-6)
    // 1.2.2.85   (2012-7-20)
    // 1.2.3.108  (2013-1-28)
    // 1.3.3.240  (2015-9-2)     Add Optional Paramter InputClaimNumber
    // 1.3.3.241  (2015-9-16)    Add Back Optional Parameter Sign Date
    // 1.3.3.247  (2015-11-20)   Change to Input Collection
    // 1.3.3.247  (2016-2-5)     Move to customize
    #region "Claim Insert"

    // 1.5.0.0 (2017-10-24)   Change Some Fields to Nullable
    // 1.5.0.0 (2017-10-24)   Remove  [DataContract] and  [DataMember] attribute
    // 1.5.0.0 (2017-10-24)   Change to Properties
    #region "Claim_Insert_InputParameters"
    //[DataContract]
    public partial class Claim_Insert_InputParameters
    {
        //[DataMember]
        public int PolicyId { get; set; }
        //[DataMember]
        public int? InsuredId { get; set; }
        //[DataMember]
        public int? ClaimantId { get; set; }
        //[DataMember]
        public int? ClaimBenefitId { get; set; }
        //[DataMember]
        public int? ClaimNatureId { get; set; }
        //[DataMember]
        public string BenefitCodeArr { get; set; }
        //[DataMember]
        public bool FurtherCase { get; set; }
        //[DataMember]
        public int? RelatedClaimId { get; set; }
        //[DataMember]
        public DateTime ClaimRecvDate { get; set; }
        //[DataMember]
        public DateTime IncidentDate { get; set; }
        //[DataMember]
        public int CreatedById { get; set; }
        //[DataMember]
        //public string BranchCode;
        //[DataMember]
        //public string BranchName;
        //[DataMember]
        public string ClaimDesc { get; set; }
        //[DataMember]
        public DateTime ClaimSubmitDate { get; set; }
        //[DataMember]
        public string SkipValidate { get; set; }
        //[DataMember]
        //public DateTime SignDate;
        //[DataMember]
        //public string InputClaimNumber;
    }
    #endregion


    //[OperationContract()]
    public IEnumerable<r2_Claim_InsertResult> Claim_Insert(Claim_Insert_InputParameters par)
    {
        StoredProdDataContext db = new StoredProdDataContext();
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
                                    par.ClaimDesc,
                                    par.ClaimSubmitDate,
                                    par.SkipValidate).AsEnumerable();
    }
    #endregion

    // 1.2.3.92   (2012-8-21)
    // 1.3.3.247 (2015-11-14)   Use collection as input parameter
    //                          Use Thread for long operation function
    // 1.3.3.247  (2016-2-3)    SLM Migration
    // Import Recon File
    #region "Import Recon File"

    #region "ImportReconFile_InputParameters"
    public class ImportReconFile_InputParameters
    {
        public int UserId { get; set; }
        public int ProcessingMethodId { get; set; }
        public string SvrPath { get; set; }
        public string FileName { get; set; }
        public int ProcessLogId { get; set; }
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
                                                    wp.par.ProcessLogId);


                            // declare complete
                            ws.wi.proc_status = PROC_STATUS.Completed;
                        }
                        catch (Exception ex) {
                            Debug.WriteLine("DoImportReconFile: " + ex.Message.ToString());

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


    public Nullable<Guid> ImportReconFile(ImportReconFile_InputParameters par)
    {
        Nullable<Guid> procid = null;
        string task_name = "ImportReconFile";

        // Check whenever the task is not running.
        if (WorkSession_TaskCount(task_name, par.UserId) == 0) {
            try {
                procid = Guid.NewGuid();

                var wi = new WorkInformation(procid.Value, par.ProcessLogId, par.UserId);      // 1.5.0.0 (2018-1-17)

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
    [DataContract]
    public class Validate_AccNumber_InputParameters
    {
        [DataMember]
        public int PolicyId;
        [DataMember]
        public string AccountNum;
        [DataMember]
        public int ProdId;
        [DataMember]
        public int AccTypeId;
        [DataMember]
        public string BankCode;
        [DataMember]
        public string BranchCode;
    }
    #endregion


    [OperationContract()]
    public IEnumerable<r2_Validate_AccNumber_TblResult> Validate_AccountNumber(Validate_AccNumber_InputParameters van)
    {
        // this is obselete
        //    Return db.r2_Validate_AccNumber(ProdId, AccTypeId, BankCode, BranchCode)

        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_Validate_AccNumber_Tbl(van.PolicyId,
                                            van.AccountNum,
                                            van.ProdId,
                                            van.AccTypeId,
                                            van.BankCode,
                                            van.BranchCode).AsEnumerable();


    }
    #endregion

    // 1.4.1.342 (2017-9-14)   ContactDOB_Calculate Move to Customize
    #region "Contact DOB Calculate"


    #region "ContactDOB_Calculate_InputParameters"
    [DataContract]
    public class ContactDOB_Calculate_InputParameters
    {
        [DataMember]
        public int ContactId { get; set; }
        [DataMember]
        public DateTime? BirthDate { get; set; }
        //[DataMember]
        //public string Gender {get; set;}              // This is for BPLAC_CITI 
    }
    #endregion



    [OperationContract()]
    public IEnumerable<r2_ContactDOB_CalculateResult> ContactDOB_Calculate(ContactDOB_Calculate_InputParameters par)
    {

        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_ContactDOB_Calculate(par.ContactId, par.BirthDate).AsEnumerable();
    }

    #endregion

    // 1.5.0.0   (2017-9-15)
    // Replace UpdateIndividualPremium  or UpdateIndividualPremium_SLM
    #region "UpdateIndividualPremiums"
    public bool UpdateIndividualPremiums(IEnumerable<r2_PolicyRerate_Indv_CalculateResult> lst_prem, int user_id)
    {
        bool isOK = true;
        StoredProdDataContext db = new StoredProdDataContext();
        foreach (r2_PolicyRerate_Indv_CalculateResult r in lst_prem) {
            try {

                // Caculate Gross Premium
                double GrossPremium = Convert.ToDouble(r.NetPremium.Value) + Convert.ToDouble(r.TaxAmount.Value);

                // Update Individual Premium
                db.r2_PolicyRerate_Indv_Update_SLM(
                        r.PolicyContactsId,
                        r.ProductRatesId,
                        GrossPremium,
                        r.TaxAmount,
                        r.NetPremium,
                        user_id,
                        r.TaxablePremiumAmount
                    );

            }
            catch (Exception ex) {
                //  err_msg = ex.Message;
                isOK = false;
            }
        }
        return isOK;
    }
    #endregion

    #endregion

    // 1.3.3.247 (2015-11-27)
    // CUSTOMIZE
    #region CUSTOMIZE"

    // --------------------------------------------------------------------------------------
    // SLM Customize

    // 1.0.4.30 (2014-8-25)
    #region "PolicyAltAccount Detect Changed"
    [OperationContract()]
    public IEnumerable<r2_PolicyAltAccount_DetectChangedResult> PolicyAltAccount_DetectChanged(int PolicyAltAccountId, int PolicyId, int Modification_Num)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_PolicyAltAccount_DetectChanged(PolicyAltAccountId, PolicyId, Modification_Num);
    }
    #endregion

    // 1.0.4.34  (2015-7-13)
    #region "PolicyBilling_Insert_Update_Refund_PaidDebit"

    #region "PolicyBilling_Insert_Update_Refund_PaidDebit_InputParameters"
    [DataContract]
    public class PolicyBilling_Insert_Update_Refund_PaidDebit_InputParameters
    {
        [DataMember]
        public int DR_BillingId;
        [DataMember]
        public int PolicyId;
        [DataMember]
        public DateTime PremiumDateFrom;
        [DataMember]
        public DateTime PremiumDateTo;
        [DataMember]
        public bool Rebillflag;
        [DataMember]
        public double Amount;
        [DataMember]
        public string Paymentfreq;
        [DataMember]
        public string BillMethod;
        [DataMember]
        public string BillingType;
        [DataMember]
        public string AdjReason;
        [DataMember]
        public string Notes;
        [DataMember]
        public string CreatedBy;
        [DataMember]
        public string UpdatedBy;
        [DataMember]
        public string BranchCode;
        [DataMember]
        public string BankCode;
        [DataMember]
        public string AccountNumber;
        [DataMember]
        public string AccountHolder;
        [DataMember]
        public string BankAddress;
        [DataMember]
        public string PaymentMedia;
        [DataMember]
        public string AccountHolderId;          // SLM 1.0.4.31
        [DataMember]
        public bool PartialPremium;
        [DataMember]
        public double TaxAmount;
        [DataMember]
        public double TaxablePremiumAmount;
        [DataMember]
        public bool PettyCash;                 // 1.4.1.320 (2016-12-19)
        [DataMember]
        public int OFS_PolicyAltAccountId;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentMethod;       // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentTypeDesc;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_Remark;              // 1.4.1.320 (2016-12-15)
        [DataMember]
        public double SurrenderFee;            // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTax;         // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTotal;       // 1.4.1.320 (2017-1-5)
        [DataMember]
        public int CNR_BillingId;              // 1.4.1.325 (2017-3-7)
        [DataMember]
        public int OFS_Cheque_ContactId;       // 1.4.1.329 (2017-3-20)
    }
    #endregion


    [OperationContract()]
    public string PolicyBilling_Insert_Update_Refund_PaidDebit(PolicyBilling_Insert_Update_Refund_PaidDebit_InputParameters pb)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        string strResult = string.Empty;
        try {
            db.r2_PolicyBilling_Insert_Update_Refund_PaidDebit(
                        pb.DR_BillingId,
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
                        pb.AccountHolderId,             // SLM 1.0.4.31
                        pb.PartialPremium,
                        pb.TaxAmount,
                        pb.TaxablePremiumAmount,
                        pb.PettyCash,                   // 1.4.1.320 (2016-12-19)
                        pb.OFS_PolicyAltAccountId,      // 1.4.1.320 (2016-12-15)
                        pb.OFS_PaymentMethod,
                        pb.OFS_PaymentTypeDesc,
                        pb.OFS_Remark,
                        pb.SurrenderFee,                // 1.4.1.320 (2017-1-5)
                        pb.SurrenderFeeTax,
                        pb.SurrenderFeeTotal,
                        pb.CNR_BillingId,               // 1.4.1.325 (2017-3-7)
                        pb.OFS_Cheque_ContactId         // 1.4.1.329 (2017-3-20)
                );

        }
        catch (Exception ex) {
            Debug.WriteLine("P: " + ex.Message.ToString());
            strResult = ex.Message.ToString();
        }
        return strResult;

    }

    #endregion

    // 1.0.4.40 (2016-1-14)
    #region "Policy Billing PaidDebit Query SLM"
    [OperationContract()]
    public IEnumerable<r2_PolicyBilling_PaidDebit_SLM_QueryResult> PolicyBilling_PaidDebit_Query_SLM(int PolicyId)
    {

        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_PolicyBilling_PaidDebit_SLM_Query(PolicyId);
    }
    #endregion

    // 1.0.4.40 (2016-1-27)
    #region "Policy IsRop SLM"
    [OperationContract()]
    public bool Policy_IsRop_Query_SLM(int PolicyId)
    {

        bool ret = false;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            ISingleResult<r2_Policy_IsRoP_SLMResult> result = db.r2_Policy_IsRoP_SLM(PolicyId);
            if (result != null) {
                ret = result.FirstOrDefault().IsRoP.Value;
            }
        }
        catch (Exception ex) {
            Debug.WriteLine("Policy_IsRop_Query_SLM: " + ex.Message);
        }

        return ret;
    }
    #endregion

    // ----------------------------------------------------------------------------------------------------
    //
    // 1.3.3.240 (2015-9-7) (1.0.4.32 (2015-1-2))
    //#region "UpdateIndividualPremium_SLM"
    //[OperationContract()]
    //public int UpdateIndividualPremium_SLM(int PolicyContactsId, int ProductRateId, double GrossPremium, double TaxAmount, double TaxablePremiumAmount, double NetPremium, int UpdatedById)
    //{
    //    StoredProdDataContext db = new StoredProdDataContext();
    //    return db.r2_PolicyRerate_Indv_Update_SLM(PolicyContactsId, ProductRateId, GrossPremium, TaxAmount, NetPremium, UpdatedById, TaxablePremiumAmount);
    //}
    //#endregion

    // 1.3.3.242 (2014-9-19)
    // 1.3.3.247 (2015-11-27)  Change to input collection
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
    //    try
    //    {
    //        StoredProdDataContext db = new StoredProdDataContext();
    //        ret = db.r2_Policy_Update_PendingFields(par.PolicyId,
    //                                                par.UpdatedById,
    //                                                par.PendingChangeBenefitLevelId,
    //                                                par.PendingChangeBenefitLevelIdGrossPremium,
    //                                                par.PendingChangeBenefitLevelEffectiveDate,
    //                                                par.PendingChangeBenefitLevelProcessingDate,
    //                                                par.PendingChangePaymentFrequency);

    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //    return ret;
    //}
    #endregion

    // 1.3.3.242 (2014-9-19)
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
    //    try
    //    {
    //        StoredProdDataContext db = new StoredProdDataContext();
    //        db.r2_Policy_Update_Plan_PayFreq(par.PolicyId,
    //                                         par.UpdatedById,
    //                                         par.bInsertSMS);
    //    }
    //    catch (Exception ex)
    //    {
    //        strRet = ex.Message;
    //    }
    //    return strRet;
    //}
    #endregion

    // PolicyBilling_Insert_Update_Refund_PaidDebit
    // 1.3.3.247 (2015-12-4)       
    // 1.4.1.320 (2016-12-15)  OFS Project
    // 1.4.1.325 (2017-3-7)    Support CNR
    // 1.5.0.0   (2017-9-29)   Support multi transactions
    #region "PolicyBilling_Insert_Update_Refund_PaidDebit"

    #region "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters"
    [DataContract]
    public class PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters
    {
        [DataMember]
        public int DR_BillingId;
        [DataMember]
        public int PolicyId;
        [DataMember]
        public DateTime PremiumDateFrom;
        [DataMember]
        public DateTime PremiumDateTo;
        [DataMember]
        public bool RebillFlag;
        [DataMember]
        public double Amount;
        [DataMember]
        public string PaymentFreq;
        [DataMember]
        public string BillMethod;
        [DataMember]
        public string BillingType;
        [DataMember]
        public string AdjReason;
        [DataMember]
        public string Notes;
        [DataMember]
        public string CreatedBy;
        [DataMember]
        public string UpdatedBy;
        [DataMember]
        public string BranchCode;
        [DataMember]
        public string BankCode;
        [DataMember]
        public string AccountNumber;
        [DataMember]
        public string AccountHolder;
        [DataMember]
        public string BankAddress;
        [DataMember]
        public string PaymentMedia;
        [DataMember]
        public string AccountHolderId;          // SLM 1.0.4.31
        [DataMember]
        public bool PartialPremium;
        [DataMember]
        public double TaxAmount;
        [DataMember]
        public double TaxablePremiumAmount;
        [DataMember]
        public bool PettyCash;                 // 1.4.1.320 (2016-12-19)
        [DataMember]
        public int OFS_PolicyAltAccountId;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentMethod;       // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_PaymentTypeDesc;     // 1.4.1.320 (2016-12-15)
        [DataMember]
        public string OFS_Remark;              // 1.4.1.320 (2016-12-15)
        [DataMember]
        public double SurrenderFee;            // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTax;         // 1.4.1.320 (2017-1-5)
        [DataMember]
        public double SurrenderFeeTotal;       // 1.4.1.320 (2017-1-5)
        [DataMember]
        public int CNR_BillingId;              // 1.4.1.325 (2017-3-7)
        [DataMember]
        public int OFS_Cheque_ContactId;       // 1.4.1.329 (2017-3-20)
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

                            // Update Status here...
                            ws.wi.proc_result = string.Format(Resource.str_InsertingBillingRecord,
                                                                wp.par.BillingType, wp.par.PremiumDateFrom, wp.par.PremiumDateTo, wp.par.Amount);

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
                                                                                wp.par.AccountHolderId,
                                                                                wp.par.PartialPremium,
                                                                                wp.par.TaxAmount,
                                                                                wp.par.TaxablePremiumAmount,
                                                                                wp.par.PettyCash,
                                                                                wp.par.OFS_PolicyAltAccountId,
                                                                                wp.par.OFS_PaymentMethod,
                                                                                wp.par.OFS_PaymentTypeDesc,
                                                                                wp.par.OFS_Remark,
                                                                                wp.par.SurrenderFee,
                                                                                wp.par.SurrenderFeeTax,
                                                                                wp.par.SurrenderFeeTotal,
                                                                                wp.par.CNR_BillingId,
                                                                                wp.par.OFS_Cheque_ContactId
                                                                                );
                            // declare complete
                            ws.wi.proc_status = PROC_STATUS.Completed;
                        }
                        catch (Exception ex) {
                            Debug.WriteLine("DoPolicyBilling_Insert_Update_Refund_PaidDebit_Execute: " + ex.Message.ToString());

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

    [OperationContract()]
    public Nullable<Guid> PolicyBilling_Insert_Update_Refund_PaidDebit_Execute(PolicyBilling_Insert_Update_Refund_PaidDebit_Execute_InputParameters par)
    {
        Nullable<Guid> procid = null;
        string task_name = "PolicyBilling_Insert_Update_Refund_PaidDebit_Execute";

        // 1.3.3.247 (2016-2-25)
        StoredProdDataContext db = new StoredProdDataContext();
        int? user_id = db.r2_GetUserId_fromWholeName(par.CreatedBy);
        if (!user_id.HasValue) {
            user_id = -1;
        }


        // Check whenever the task is not running.
        if (WorkSession_TaskCount(task_name, user_id.Value) == 0)   // 1.3.3.247 (2016-2-25)
        {
            try {
                procid = Guid.NewGuid();

                var wi = new WorkInformation(procid.Value, -1, user_id.Value);      // 1.3.3.247 (2016-2-25)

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
                                                                                p.AccountHolderId,
                                                                                p.PartialPremium,
                                                                                p.TaxAmount,
                                                                                p.TaxablePremiumAmount,
                                                                                p.PettyCash,
                                                                                p.OFS_PolicyAltAccountId,
                                                                                p.OFS_PaymentMethod,
                                                                                p.OFS_PaymentTypeDesc,
                                                                                p.OFS_Remark,
                                                                                p.SurrenderFee,
                                                                                p.SurrenderFeeTax,
                                                                                p.SurrenderFeeTotal,
                                                                                p.CNR_BillingId,
                                                                                p.OFS_Cheque_ContactId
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

    //// 1.4.0.300 (2016-3-17)
    //#region "Is Scheduler Job Running"
    //[OperationContract()]
    //public bool IsSchedulerJobRunning()
    //{
    //    bool ret = false;
    //    try {
    //        StoredProdDataContext db = new StoredProdDataContext();
    //        ISingleResult<r2_Scheduler_IsJobRunningResult> result = db.r2_Scheduler_IsJobRunning(string.Empty, string.Empty);
    //        if (result != null) {
    //            ret = result.FirstOrDefault().IsRunning.Value;
    //        }
    //    }
    //    catch (Exception ex) {
    //        Debug.WriteLine("r2_Scheduler_IsJobRunning: " + ex.Message);
    //    }

    //    return ret;

    //}
    //#endregion

    // 1.4.0.301 (2016-4-8)
    #region "Policy Rerate Indv Calculate ProRata"

    [DataContract]
    public class PolicyRerateInv_CalcProRata_Result
    {
        [DataMember]
        public int? ResultCode;
        [DataMember]
        public string ErrMsg;
        [DataMember]
        public decimal? GrossPremium;
        [DataMember]
        public decimal? NetPremium;
        [DataMember]
        public decimal? TaxAmount;
        [DataMember]
        public decimal? TaxablePremiumAmount;
        [DataMember]
        public DateTime? PremiumDateFrom;
        [DataMember]
        public DateTime? PremiumDateTo;
        [DataMember]
        public decimal? ProRata_GrossPremium;
        [DataMember]
        public decimal? ProRata_NetPremium;
        [DataMember]
        public decimal? ProRata_TaxAmount;
        [DataMember]
        public decimal? ProRata_TaxablePremiumAmount;
    }



    [OperationContract()]
    public PolicyRerateInv_CalcProRata_Result PolicyRerateInv_CalcProRata(int PolicyId, int NewPaymentFreq, int NewBenefitLevel, int NewCoverage, DateTime ChangeDate)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        PolicyRerateInv_CalcProRata_Result ret = new PolicyRerateInv_CalcProRata_Result();
        db.r2_PolicyRerate_Indv_Calc_ProRataPremium(PolicyId,
                                                    NewPaymentFreq,
                                                    NewBenefitLevel,
                                                    NewCoverage,
                                                    ChangeDate,
                                                    ref ret.ResultCode,
                                                    ref ret.ErrMsg,
                                                    ref ret.GrossPremium,
                                                    ref ret.NetPremium,
                                                    ref ret.TaxAmount,
                                                    ref ret.TaxablePremiumAmount,
                                                    ref ret.PremiumDateFrom,
                                                    ref ret.PremiumDateTo,
                                                    ref ret.ProRata_GrossPremium,
                                                    ref ret.ProRata_NetPremium,
                                                    ref ret.ProRata_TaxAmount,
                                                    ref ret.ProRata_TaxablePremiumAmount);

        return ret;

    }
    #endregion

    // 1.4.1.320 (2016-12-7)
    // 1.4.1.325 (2017-3-7)     Support CNR
    #region "Policy Billing PV Creation Validate"

    [DataContract]
    public class PolicyBilling_PV_Creation_Validate_Parameters
    {
        [DataMember]
        public int? PolicyId;
        [DataMember]
        public int? UserId;
        [DataMember]
        public int? BillingTypeId;
        [DataMember]
        public bool? PettyCash;
        [DataMember]
        public int? BillingId;
    }

    [OperationContract()]
    public IEnumerable<r2_PolicyBilling_PV_Creation_ValidateResult> PolicyBilling_PV_Creation_Validate(PolicyBilling_PV_Creation_Validate_Parameters par)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_PolicyBilling_PV_Creation_Validate(par.PolicyId,
                                                        par.UserId,
                                                        par.BillingTypeId,
                                                        par.PettyCash,
                                                        par.BillingId);
    }
    #endregion

    // 1.4.1.320 (2016-12-16)
    #region "SLM Department Short Name"
    [OperationContract()]
    public string Department_ShortName_SLM(int user_id)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_Departement_ShortName_SLM(user_id);
    }
    #endregion

    // 1.4.1.320 (2016-12-30)
    #region "PVBillingType"
    [OperationContract()]
    public List<string> Get_PVBillingType(int user_id)
    {
        var lst = new List<string>();
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            var results = db.r2_Get_PVBillingType(user_id).AsEnumerable();
            foreach (r2_Get_PVBillingTypeResult r in results) {
                lst.Add(r.BillingType_lk);
            }
        }
        catch (Exception ex) {
        }
        return lst;
    }
    #endregion

    // 1.4.1.321 (2017-1-5)
    #region "PaymentVoucher_Creator"

    // 1.4.1.321 (2017-1-6)
    #region "PaymentVoucher_Creator_Submit"
    public string PaymentVoucher_Creator_Submit(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Creator_Submit(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion

    // 1.4.1.321 (2017-1-6)
    #region "PaymentVoucher_Creator_Void"
    public string PaymentVoucher_Creator_Void(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Creator_Void(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion

    // 1.4.1.324 (2017-2-20)
    #region "PaymentVoucher_Creator_Validate"
    public List<string> PaymentVoucher_Creator_Validate(int user_id, string pv_ids)
    {
        var ret = new List<string>();
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            var results = db.r2_PaymentVoucher_Creator_Validate(user_id, pv_ids).ToList();
            foreach (r2_PaymentVoucher_Creator_ValidateResult r in results) {
                ret.Add(r.err_msg);
            }
        }
        catch (Exception ex) {
            ret.Add(ex.Message);
        }
        return ret;
    }
    #endregion


    #endregion

    // 1.4.1.330 (2017-3-23)
    #region "PaymentVoucher_Creator_Transfer"

    #region "PaymentVoucher_Creator_Transfer"
    public string PaymentVoucher_Creator_Transfer(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Creator_Transfer(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion

    #region "PaymentVoucher_Creator_Transfer_Validate"
    public List<string> PaymentVoucher_Creator_Transfer_Validate(int user_id, string pv_ids)
    {
        var ret = new List<string>();
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            var results = db.r2_PaymentVoucher_Creator_Transfer_Validate(user_id, pv_ids).ToList();
            foreach (r2_PaymentVoucher_Creator_Transfer_ValidateResult r in results) {
                ret.Add(r.err_msg);
            }
        }
        catch (Exception ex) {
            ret.Add(ex.Message);
        }
        return ret;
    }
    #endregion

    #endregion

    // 1.4.1.321 (2017-1-10)
    #region "PaymentVoucher_Approver"

    // 1.4.1.321 (2017-1-6)
    #region "PaymentVoucher_Approver_Approve"
    //[OperationContract()]
    public string PaymentVoucher_Approver_Approve(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Approver_Approve(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion

    // 1.4.1.324 (2017-2-22)
    #region "PaymentVoucher_Approver_Remove"
    //[OperationContract()]
    public string PaymentVoucher_Approver_Remove(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Approver_Remove(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion

    // 1.4.1.324 (2017-2-22)
    #region "PaymentVoucher_Approver_Void"
    //[OperationContract()]
    public string PaymentVoucher_Approver_Void(int user_id, string pv_ids)
    {
        string ret = string.Empty;
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            db.r2_PaymentVoucher_Approver_Void(user_id, pv_ids);
        }
        catch (Exception ex) {
            ret = ex.Message;
        }
        return ret;
    }
    #endregion


    // 1.4.1.324 (2017-2-22)
    #region "PaymentVoucher_Approver_Validate"
    //[OperationContract()]
    public List<string> PaymentVoucher_Approver_Validate(int user_id, string pv_status_lk, string pv_ids)
    {
        var ret = new List<string>();
        try {
            StoredProdDataContext db = new StoredProdDataContext();
            db.CommandTimeout = int.MaxValue;
            var results = db.r2_PaymentVoucher_Approver_Validate(user_id, pv_status_lk, pv_ids).ToList();
            foreach (r2_PaymentVoucher_Approver_ValidateResult r in results) {
                ret.Add(r.err_msg);
            }
        }
        catch (Exception ex) {
            ret.Add(ex.Message);
        }
        return ret;
    }
    #endregion

    #endregion

    // 1.4.1.322 (2016-1-17)
    #region "ClaimPayment OFS PV Creation Validate"

    [DataContract]
    public class ClaimPayment_OFS_PV_Creation_Validate_Parameters
    {
        [DataMember]
        public int? ClaimId;
        [DataMember]
        public int? PolicyId;
        [DataMember]
        public int? UserId;
    }

    [OperationContract()]
    public IEnumerable<r2_ClaimPayment_OFS_PV_Creation_ValidateResult> ClaimPayment_OFS_PV_Creation_Validate(ClaimPayment_OFS_PV_Creation_Validate_Parameters par)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_ClaimPayment_OFS_PV_Creation_Validate(par.ClaimId,
                                                        par.PolicyId,
                                                        par.UserId);
    }
    #endregion

    // 1.4.1.322 (2017-1-24)
    // 1.4.1.325 (2017-3-8)     Support OFS
    #region "ClaimPayment_OFS_AmountQuery"

    [DataContract]
    public class ClaimPayment_OFS_AmountQuery_Parameters
    {
        [DataMember]
        public int? claim_id;
        [DataMember]
        public int? exclude_payment_id;
    }


    [OperationContract()]
    public IEnumerable<r2_ClaimPayment_OFS_AmountQueryResult> ClaimPayment_OFS_AmountQuery(ClaimPayment_OFS_AmountQuery_Parameters par)
    {
        StoredProdDataContext db = new StoredProdDataContext();
        return db.r2_ClaimPayment_OFS_AmountQuery(par.claim_id, par.exclude_payment_id);
    }
    #endregion


    // 1.4.1.328 (2017-3-17)    SFU Export Response Files
    #region "SFU Export Response Files"

    // Add UserId and change to properties
    #region "Export_SFU_Response_Files_InputParameters"
    public class Export_SFU_Response_Files_InputParameters
    {
        public DateTime date_from { get; set; }
        public DateTime date_to { get; set; }
        public int? user_id { get; set; }
    }
    #endregion

    #region "Export_SFU_Response_Files_Work"
    public class Export_SFU_Response_Files_Work
    {
        public void DoExport_SFU_Response_Files(object data)
        {
            if (data != null) {
                var wp = (WorkParameters<Export_SFU_Response_Files_InputParameters>)data;
                if (wp != null) {
                    // find my work session
                    var ws = _worksessions.Where(x => x.proc_id == wp.procid).FirstOrDefault();
                    if (ws != null) {
                        try {
                            // declare in progress
                            ws.wi.proc_status = PROC_STATUS.InProgress;

                            StoredProdDataContext db = new StoredProdDataContext();
                            db.CommandTimeout = int.MaxValue;
                            db.r2_Export_SFU_Response_Files(wp.par.date_from, wp.par.date_to);


                            // declare complete
                            ws.wi.proc_status = PROC_STATUS.Completed;
                        }
                        catch (Exception ex) {
                            Debug.WriteLine("DoExport_SFU_Response_Files: " + ex.Message.ToString());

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

    public Nullable<Guid> Export_SFU_Response_Files(Export_SFU_Response_Files_InputParameters par)
    {
        Nullable<Guid> procid = null;
        string task_name = "Export_SFU_Response_Files";

        // Check whenever the task is not running.
        if (WorkSession_TaskCount(task_name, par.user_id.Value) == 0) {
            try {
                procid = Guid.NewGuid();

                var wi = new WorkInformation(procid.Value, -1, par.user_id.Value);     // There is no ProcessLogId preassign.

                var wp = new WorkParameters<Export_SFU_Response_Files_InputParameters>();
                wp.procid = procid.Value;
                wp.par = par;

                var w = new Export_SFU_Response_Files_Work();
                var wt = new Thread(w.DoExport_SFU_Response_Files);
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

#endregion

}