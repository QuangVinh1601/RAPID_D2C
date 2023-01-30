namespace RAPID_Angular.Helper
{
    #region "Enum Service Request From Num"
    public enum SRFrom
    {
        None = 0,
        Policy = 1,
        Policy_Underwriting = 2,
        Policy_Beneficiary = 3,
        Policy_Insured = 4,
        Policy_AltAccount = 8,          // 1.3.3.247 (2016-2-15)  SLM (1.0.4.30 2014-8-25)
        Contact = 5,
        Contact_Addresses = 6,
        Contact_Segmentation = 7,
        Contact_AML = 9                 // 1.4.1.331 (2016-8-22) SLM
    }
    #endregion

    //1.2.0.63 (2012-3-8) Change to starting from 1
    #region "Enum Authenication Mode"
    public enum AuthenticationMode
    {
        None = 0,		            // 1.2.1.72 (2012-4-3)
        Forms_SQLMember = 1,		//
        Forms_ADMember = 2,
        Windows = 3
    }
    #endregion

    // 1.5.0.0 (2018-2-13)
    #region "Enum PasswordReset Mode"
    public enum PasswordResetMode
    {
        FirstLogon = 1,
        ResetDefault = 2,
        PasswordExpired = 3
    }
    #endregion


    //1.0.4.23 (2012-2-15)
    #region "Enum Change Plan Status"
    public enum PolicyRerateStatus
    {
        None,
        ByPolicy,
        ByInsured
    }
    #endregion

    // SFU RecordType Enum
    #region "Enum SFU Record Type"
    public enum SFU_RecordType
    {
        MainInsured = 1,
        Spouse = 2,
        Child = 3,
        Beneficiary = 4
    }
    #endregion

    #region "Enum Refund Type"
    public enum Refund_Type
    {
        None,
        //  System
        // Manual
        Reminder,
        SetRefund
    }
    #endregion

    // Entity Enums
    #region "Enum Entities"
    public enum Entities
    {
        LoginScreen,
        Policy,
        CreditCardMapping,
        DDProcess,
        Contact,
        Product,
        Claim,
        LookupValue,
        SalesFileUpload,
        SalesFileUpload_PreCheck,       // 1.5.0.0
        ExecuteBilling,
        PostReconciliation,
        DownloadBillFile,
        ExportBillFile,
        ImportReconFile,
        ResetPassword,
        UserAdmin,
        UserAdmin_Template,             // 1.5.0.0 
        UserAdmin_History,              // 1.9.1.0
        UserAdmin_Role,                 // 1.9.1.0     
        ScheduledTasks,
        SystemSetting,
        AllTransactions,
        WFC_PrinterSetup,
        WFC_CorrespondenceSetup,
        WFC_Correspondences,
        WFC_Reports,
        ClearCorrespondence,
        ActuarialDataExtraction,
        Compensation,           		// 1.2.1.74
        CampaignManagementModule,		// 1.3.0.200
        ExportPolicyFiles,      		// 1.3.3.243 (2015-4-30)
        PaymentVoucher_Creator,         // 1.4.1.321 (2017-1-5)
        PaymentVoucher_Approver,        // 1.4.1.321 (2017-1-5)
        PaymentVoucherCancellation_Creator,  // 2.0.8.0 (2019-8-24)
        PaymentVoucherCancellation_Approver, // 2.0.8.0 (2019-8-24)
        Auto_SurplusProfit_PV_Creation,       // 2.0.9.0 (2019-9-10)
        PolicyBenefitProcess,           // 1.4.1.355 (2018-10-29)
        PolicyMaturityProcess,          // 2.0.8.0 (2019-8-14)
        PolicyRPUProcess,               // 2.0.12.0 (2020-5-22)
        EmployeeInfo,                   // 2.1.1.0 (2021-2-17)
        PolicyBenefitUserManagement,           // 2.1.3.0 (2021-6-29)
        PolicyMaturityUserManagement,          // 2.1.3.0 (2021-6-29)
        PolicyRPUUserManagement,               // 2.1.3.0 (2021-6-29)
        MaintenanceSchedule,            // 2.1.4.0 (2021-8-13)
        PromotionSchedule,              // 2.1.4.0 (2021-8-16)
        ChangeRequest,                  // 2.0.2.0 (2018-9-5)
        Hierarchy,                      // 2.2.2.0 (2022-6-6)
        Hierarchy_Employee,             // 2.2.4.0 (2023-1-27)
        Hierarchy_Branch,
        Hierarchy_SaleTeam,
        Hierarchy_Channel,
        Hierarchy_MovementRequest,
        Hierarchy_MovementRequestApprove,
        ServicePrincipal,               // 2.2.2.0 (2022-6-23)
        Dummy
    }
    #endregion

    #region "Enum CRUD"
    public enum CRUD
    {
        Create,
        Read,
        Update,
        Delete
    }
    #endregion

    #region "Enum LoginMode"
    public enum LoginMode
    {
        Login,
        PasswordReset
    }
    #endregion

    #region "Enum FetchDataModes"
    public enum FetchDataModes
    {
        AllRecords,
        SimpleSearch,
        AdvancedSearch
    }
    #endregion

    #region "Enum UploadFileType"
    public enum UploadFileType
    {
        SalesFile,
        ReconFile,
        CreditCardMappingFile,
        RecertificationFile,    // 1.4.1.314 (2016-9-8)
        AttachmentFile,
        DDAFile,
        TextFile		        // 1.3.3.244 (2015-5-20)
    }
    #endregion

    #region "Enum SalesRecordUpload"
    public enum SalesRecordUploadStage
    {
        Import,
        Validation,
        Upload,
        None,
        Complete
    }
    #endregion

    #region "Enum BillingProcessStatus"
    public enum BillingProcessStatus
    {
        None,
        FirstTimeBilling,
        FirstTimeBilling_ReBill,
        SubsequentBilling,
        SubsequentBilling_ReBill
    }
    #endregion

    #region "Enum DDA_aci"
    public enum DDA_aci
    {
        HandleCase = 0,
        NewCase = 1,
        ImportExport = 2
    }
    #endregion

    #region "Enum ProcessFileStatus"
    public enum ProcessFileStatus
    {
        Init,
        SentCommandToProc,
        ProcessSuccess,
        ProcessFail
    }
    #endregion

    #region "Enum FormType"
    public enum FormType
    {
        EntityForm,
        TaskEntityForm
    }
    #endregion

    // 1.2.2.83
    #region "Enum MenuMode"
    public enum MenuMode
    {
        RAPID,
        WFC
    }
    #endregion



    //  ' 1.3.3.247 (2015-10-30)     Prepare C# Translate
    //                               Due to C# Switch/Case Limitation
    //                               Revise to use public const string for Display Text (AuthMode_DisplayText)
    #region "AuthMode_DisplayText"
    public partial class AuthMode_DisplayText
    {
        public const string BuiltIn = "Built-In";
        public const string SQLProvider = "SQL Provider";
        public const string ADProvider = "AD Provider";
        public const string WindowsAuth = "Windows Auth";

    }
    #endregion

    // Claim Forms
    #region "Claim Forms"
    public partial class ClaimForms
    {
        // 1.3.0.202 (2013-5-31) Change Partial
        public const string Death = "Death_Forms";
        public const string Loss = "Loss_Forms";
        public const string MedicineExpense = "MedicineExpense_Forms";
        public const string CashSubsidy = "CashSubsidy_Forms";
        public const string HIP = "HIP_Forms";			        // 1.2.2.80   (2012-5-30)
        public const string YIB = "YIB_Forms";			        // 1.2.3.107  (2012-11-30)
        public const string DIB = "DIB_Forms";			        // 1.2.4.134  (2013-3-25)
        public const string CEB = "CEB_Forms";			        // 1.2.4.136  (2013-4-20)
        public const string WIB = "WIB_Forms";
        public const string HOME = "HomeContent_Forms";         // 1.4.0.301  (2016-4-27)   D2C
        public const string FMA = "FMA_Forms";                  // 1.4.0.301  (2016-5-3)    D2C
        //  Public Const CIL As String = "CIL_Forms"   ' 1.3.0.202  (2013-5-31)
    }
    #endregion

    // Last Upated at 2017-4-27
    // Permission Class
    #region "Permission"
    public partial class Permission
    {
        // Dummy  (This is not a real permission key)
        public const string Dummy = "Dummies";

        // Claim
        public const string Claim = "Claims";
        public const string Claim_Assessment = "Claim: Assessment";
        public const string Claim_Claimant = "Claim: Claimant";
        public const string Claim_ServiceRequest = "Claim: Service Requests";
        public const string Claim_Activity = "Claim: Activities";
        public const string Claim_Attachment = "Claim: Attachments";
        public const string Claim_PendingItems = "Claim: Pending Items";                    // 1.2.3.100
        public const string Claim_Assessment_Remark = "Claim: Assessment - Remark";         // 1.3.0.201


        // Policies
        public const string Policy = "Policies";
        public const string Policy_Activity = "Policy: History Log";
        public const string Policy_Attachment = "Policy: Attachments";
        public const string Policy_Beneficiary = "Policy: Beneficiaries";
        public const string Policy_Billing = "Policy: Billing";
        public const string Policy_Insured = "Policy: Insureds";
        public const string Policy_ServiceRequest = "Policy: Service Requests";
        public const string Policy_Transaction = "Policy: Transactions";
        public const string Policy_Claim = "Policy: Claims";
        public const string Policy_DDProcess = "Policy: DD Process";
        public const string Policy_Benefit = "Policies";
        public const string Policy_Underwriting = "Policy: Underwriting";
        public const string Policy_Reinstatement_Calc = "Policy: Reinstatement - Calculation";          // 1.3.3.245 (2015-6-16)
        public const string Policy_HomeContentAddress = "Policy: Home Content Address";                 // 1.4.0.301 (2016-4-15)  D2C
        public const string Policy_PrintInvoice = "Policy: PrintInvoice";
        public const string Policy_Hierarchy = "Policy: Hierarchy";                                     // 2.2.3.0 (2022-12-5)
        
        // Export Import Files
        public const string ExportPolicyFiles = "Export / Import Policy Files";

        // DD Process
        public const string DDProcess = "DD Process Handle";

        // Credit Card Mapping
        public const string CreditCardMapping = "Credit Card Mapping";

        // Actuarial Data Extraction
        public const string ActuarialDataExtraction = "Actuarial Data Extraction";

        // Contacts
        public const string Contact = "Contacts";
        public const string Contact_Activity = "Contact: Activities";
        public const string Contact_Address = "Contact: Address";
        public const string Contact_Attachement = "Contact: Attachments";
        public const string Contact_Billing = "Contact: Billings";
        public const string Contact_Policies = "Contact: Policies";
        public const string Contact_RelatedContact = "Contact: Related Contacts";
        public const string Contact_Segmentation = "Contact: Segmentation";
        public const string Contact_ServiceRequest = "Contact: Service Requests";
        public const string Contact_Transaction = "Contact: Transactions";
        public const string Contact_Claim = "Contact: Claims";

        // Products
        public const string Product = "Products";
        public const string Product_BenefitCodeDesc = "Benefit Level: Benefits";
        public const string Product_BenefitLevel = "Benefit Levels";
        public const string Product_Campaign = "Product: Campaigns";
        public const string Product_CoverageOptions = "Benefit Level: Coverage Options";
        public const string Product_IndividualRate = "Benefit Level: Individual Rates";
        public const string Product_PaymentMethod = "Product: Payment Methods";
        public const string Product_TransactionCharges = "Payment Methods: Transaction Charges";
        public const string Product_Takaful = "Products: Takaful";
        public const string Product_Reinsurance = "Products";               // 1.3.3.247 (2015-10-30)
        public const string Product_ClaimSetup = "Products: Claim Setup Details";
        public const string Product_NCBSchedule = "Products: NCB Schedule Details";
        // Sales File Upload
        public const string SalesFileUpload = "Sales File Upload";

        // Billing
        public const string All_Transactions = "Reconciliation";
        public const string Execute_Billing = "Execute Billing";
        public const string Export_BillFile = "Export Bill Files";
        public const string Import_ReconFile = "Import Recon Files";
        public const string Post_Recon = "Post Reconciliation";

        // Administrator
        public const string LookupLists = "Lookup Lists";
        public const string UserSetup = "Users";
        public const string ScheduledTasks = "Scheduled Task";
        public const string SystemSettings = "System Setting";
        public const string PasswordReset = "Password Reset";

        // Workflow Center
        public const string WFC_Management = "Workflow Center: Management";
        public const string WFC_Correspondences = "Workflow Center: Printing Correspondences";
        public const string WFC_Reports = "Workflow Center: Printing Reports";

        // Clear Correspondence
        public const string ClearCorrespondence = "Clear Correspondence";

        // 1.2.1.74 (2012-5-12)
        public const string Compensation = "Compensation";

        // 1.3.0.200 (2013-5-8)
        public const string Campaign_Management = "Campaign Management Module";


        // 1.4.1.321 (2017-1-5)  (Virtual Permission)
        public const string PaymentVoucher_Creator = "Payment Voucher: Creator";
        public const string PaymentVoucher_Approver = "Payment Voucher: Approver";

        // 2.0.8.0 (2019-8-23)  (Virtual Permission)
        public const string PaymentVoucherCancellation_Creator = "Payment Voucher Cancellation: Creator";
        public const string PaymentVoucherCancellation_Approver = "Payment Voucher Cancellation: Approver";

        // 2.0.9.0 (2019-9-10)
        public const string Auto_SurplusProfit_PV_Creation = "Auto Surplus Profit PV Creation";

        // 1.4.1.355 (2018-10-25)
        public const string Policy_Benefit_Process = "Policy Benefit Process";

        // 2.0.8.0 (2019-8-14)
        public const string Policy_Maturity_Process = "Policy Maturity Process";

        // 2.0.12.0 (2020-5-22)
        public const string Policy_RPU_Process = "Policy RPU Process";

        // 2.0.2.0  (2018-9-5)
        public const string ChangeRequest = "Change Request";

        // 2.0.12.0 (2020-4-7)
        public const string Policy_Reinstatement_Proc = "Policy: Reinstatement - Processing";
        public const string Policy_Request_CSV = "Policy: Request CSV";
        public const string Policy_Request_RPU = "Policy: Request RPU";
        public const string Policy_Request_Maturity = "Policy: Request Maturity";
        public const string Policy_Lapse_To_Inforce = "Policy: Turn Lapse To Inforce";      // 2.0.12.0 (2020-5-27)

        // 2.1.1.0 (2020-9-17)
        public const string Policy_Attachment_SendEmail = "Policy: Attachments: Send Email";
        public const string Policy_Attachment_Print = "Policy: Attachments: Print";

        // 2.1.1.0 (2021-2-16)
        public const string Employee_Info = "Employee Info";

        // 2.1.3.0 (2021-6-29)
        public const string Policy_Benefit_User_Management = "Policy Benefit User Management";
        public const string Policy_RPU_User_Management = "Policy RPU User Management";
        public const string Policy_Maturity_User_Management = "Policy Maturity User Management";

        // 2.1.4.0 (2021-8-10)
        public const string Policy_ID_Image = "Policy: ID Image";
        public const string Maintenance_Schedule = "Maintenance Schedule";
        public const string Promotion_Schedule = "Promotion Schedule";

        // 2.2.2.0 (2022-6-2)   
        public const string Hierarchy = "Hierarchy";

        // 2.2.2.0 (2022-6-23)
        public const string ServicePrincipal = "Service Principal";

    }
    #endregion


    // 1.9.9.0 (2018-8-8)
    // 2.1.5.0 (2021-9-1)
    #region "RapidConst"
    public partial class RapidConst
    {
        public const string COOKIES_TIME_STAMP = "_Polling";
        public const string COOKIES_ASPNET_SESSION_ID = ".R2_SID";
    }
    #endregion


    // 2.0.4.0 (2019-1-10)
    // 2.1.5.0 (2021-9-7)
    // 2.2.1.0 (2021-10-19)
    // 2.2.4.0 (2023-1-6)
    #region "SQLStatement"
    public partial class SQLStatement
    {
        public const string OpenSymKeyPAN = "OPEN SYMMETRIC KEY SymKey_RaPID_PAN DECRYPTION BY CERTIFICATE cert_RaPID_SAPwd;";
        public const string CloseSymKeyPAN = "close SYMMETRIC KEY SymKey_RaPID_PAN;";
        public const string ProcesssLog_top250 = "select top 250 * from r2_Scr_ProcessLog where [LookupKey] in ({0}) order by Created desc";
        public const string StoredProc = "[{0}] ";
        public const string StoredProc_P = "@{0} = @{1}, ";

        // 2.2.4.0 (2023-1-6)
        public const string AccessLevel_SQL = "select top 1 AccessLevel from UserName where UserId = {0}";
        //        public const string LOV_Generic = @"select a.LookupId as [id], a.LookupValue as [value], a.LookupKey as [key], a.SortOrder as [order] 
        //from LookupList a inner join LookupListType b on a.LookupListTypeID = b.LookupListTypeID where b.LookupListTypeName = '{0}' 
        //and a.LookupVisible = 1 ";

        //public const string ProcesssLog_top250 = "select top 250 * from r2_Scr_ProcessLog where [LookupKey] in ({0}) and [ProcessStatus] <> 'Completed'  order by Created desc";


       

    }
    #endregion

    //// 2.1.4.0 (2021-7-13)
    //public partial class SignalR_Hub 
    //{
    //    public const string jwt_secret = "4,S2s&f<22aq1flxa356;";
    //}

    //// 2.1.5.0 (2021-8-19)
    //public partial class CJS 
    //{
    //    public const string pass_code = ">!su@7S~uD102$SsP9e#i8w3";
    //}

}