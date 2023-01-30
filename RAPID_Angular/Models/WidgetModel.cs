using Newtonsoft.Json;
using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace RAPID_Angular.Models
{
    // Data Structure Class similar to Old Silverlight RAPID dgColumnInfo
    // Right now, these attributes apply to Wijmo 5 flexgrid
    public partial class dgcInfo
    {
        public int? order { get; set; }
        public string header { get; set; }
        public string binding { get; set; }
        public string width { get; set; } = null;
        public string readOnly { get; set; } = null;                        // rename from is_read_only to readOnly
        public string datatype { get; set; } = null;
        public string format { get; set; } = null;
        public string wordWrap { get; set; } = null;                        // Column Text Wrap
        public bool? href { get; set; } = null;                             // Does allow hyperlink ?

        public IEnumerable<MappingData> mappingData { get; set; } = null;   // Data Map Listing
 

        //public string align { get; set; } = null;
        //public string allowDragging { get; set; } = "true";
        //public string allowResizing { get; set; } = "true";
        //public string cellTemplate { get; set; } = null;              // Do CellTemplate from ItemFormatter
    }

    // Tab Info for Bootstrap Tab and Panel
    public partial class tabInfo
    {
        public bool isMaster { get; set; } = false;                     // Master Tab ?? or Details Tab
        public string formName { get; set; } = null;                    // distinguish more than 1 MainTab in same page (e.g. User and Role)

        public int? order { get; set; }
        public string id { get; set; }                                  // id for li and a TAG (i.e. <li id="[name]"><a id="a_[name]"></a></li> )
        public string name { get; set; }                                // Tab Display Name
        public string pane { get; set; }
        public IEnumerable<string> evnts { get; set; }                  // Change to IEnumerable Events for GetData                               

        // -------------------------------------------------------------------------------------------------------------
        // HTML5 tag AngularJS ng function declare
        public string liNgShowFunc { get; set; }                        // Specify li tag ng-show function if need
        //public string liNgClickFunc { get; set; }                       // Specify li tab ng-click function if need

        public string aNgClassFunc { get; set; }                        // Specify a tag ng-class function if need

        // 2.2.4.0 (2022-01-10)
        public string spanNgBindFunc { get; set; }                      // Specify span tab ng-bind function if need

        #region "Contact"
        public List<tabInfo> Load_Contact()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" },
                new tabInfo {order=2, id = "tab_addresses", name=Resource.tab_Addresses,  pane="partial_address", evnts= new List<string> { "contactaddress:getdata" } },
                //new tabInfo {order=3, id = "tab_aml", name=Resource.tab_AML,  pane="partial_aml", evnts= new List<string> { "contactaml:getdata" } },
                new tabInfo {order=3, id = "tab_policies", name=Resource.tab_Policies,  pane="partial_policy", evnts= new List<string> { "contactpolicies:getdata" } },
                new tabInfo {order=4, id = "tab_claims", name=Resource.tab_Claims,  pane="partial_claims", evnts= new List<string> { "contactclaims:getdata" } },
                new tabInfo {order=5, id = "tab_billing", name=Resource.tab_Billing, pane="partial_billing", evnts= new List<string> { "contactbillings:getdata" } },
                new tabInfo {order=6, id = "tab_transaction", name=Resource.tab_Transaction, pane="partial_transaction", evnts= new List<string> { "contacttransactions:getdata" } },
                new tabInfo {order=7, id = "tab_relatedcontacts", name=Resource.tab_RelatedContacts, pane="partial_relatedcontact", evnts= new List<string> { "contactrelated:getdata" } },
                new tabInfo {order=8, id = "tab_servicerequest", name=Resource.tab_CustomerService, pane="partial_servicerequest", evnts= new List<string> { "contactservicerequest:getdata" } },
                new tabInfo {order=9, id = "tab_activity", name=Resource.tab_Activity,  pane="partial_activities", evnts= new List<string> { "contactactivities:getdata" } },
                new tabInfo {order=10, id = "tab_attachment", name=Resource.tab_Attachment, pane="partial_attachment", evnts= new List<string> { "contactattachment:getdata" } },
                new tabInfo {order=11, id = "tab_segmentationdata", name=Resource.tab_SegmentationData, pane="partial_segmentationdata", evnts= new List<string> { "contactsegmentation:getdata" } }
            };

            Customize_Load_Contact(ref lst);

            return lst;
        }

        partial void Customize_Load_Contact(ref List<tabInfo> lst);
        #endregion

        #region "Policy"

        public List<tabInfo> Load_Policy()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" },
                new tabInfo {order=2, id = "tab_insurancenbeneficary", name=Resource.tab_InsuredAndBeneficiary,  pane="partial_insuredandbeneficiary",
                               evnts= new List<string> { "policyinsured:getdata", "policybeneficiary:getdata" } },
                new tabInfo {order=3, id = "tab_benefit", name=Resource.tab_Benefit,  pane="partial_benefit", evnts= new List<string> { "policybenefit:getdata" } },

                new tabInfo {order=4, id = "tab_billing", name=Resource.tab_Billing,  pane="partial_billing",
                               evnts = new List<string> {
                                                            "policybilling:getdata",
                                                            //"policybilling:get_alt_accnt",          // This SLM Customization
                                                            "policytakaful:getdata"
                                                        } },


                new tabInfo {order=5, id = "tab_transaction", name=Resource.tab_Transaction,  pane="partial_transaction", evnts = new List<string> { "policytransaction:getdata"}},

                //new tabInfo {order=6, id = "tab_printinvoice", name=Resource.tab_PrintInvoice,  pane="partial_printinvoice" ,evnts= new List<string> { "policyprintinvoicetaxinvoice:getdata", "policyprintinvoicecreditnote:getdata" } },
                //new tabInfo {order=7, id = "tab_epayment", name=Resource.tab_ePayment,  pane="partial_epayment", evnts= new List<string> { "policy_epayment:getdata" }},

                new tabInfo {order=6, id = "tab_ddprocess", name=Resource.tab_DDProcess,  pane="partial_ddprocess", evnts= new List<string> { "policyddprocess:getdata" } },
                new tabInfo {order=7, id = "tab_servicerequest", name=Resource.tab_CustomerService,  pane="partial_servicerequest", evnts = new List<string> { "policyservicerequest:getdata" } },
                new tabInfo {order=8, id = "tab_activity", name=Resource.tab_Activity,  pane="partial_activity", evnts= new List<string> { "policyactivity:getdata" } },
                new tabInfo {order=9, id = "tab_attachment", name=Resource.tab_Attachment,  pane="partial_attachment", evnts = new List<string> { "policyattachment:getdata" } },
                new tabInfo {order=10, id = "tab_claims", name=Resource.tab_Claims,  pane="partial_claims", evnts= new List<string> { "policyclaim:getdata" } }
            };


            Customize_Load_Policy(ref lst);
            return lst;
        }

        partial void Customize_Load_Policy(ref List<tabInfo> lst);
        #endregion

        #region "Product"

        public List<tabInfo> Load_Product()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" },
                new tabInfo {order=2, id = "tab_ben", name=Resource.tab_Benefit, pane="partial_benefit", evnts= new List<string> { "productbenefitlevel:getdata" } },
                new tabInfo {order=3, id = "tab_claim", name=Resource.tab_ClaimSetup, pane="partial_claimsetup", evnts= new List<string> { "productclaimsetup:getdata" } },
                new tabInfo {order=4, id = "tab_ncb", name=Resource.tab_NCBSchedule, pane="partial_ncbschedule", evnts= new List<string> { "productncbschedule:getdata" } },
                new tabInfo {order=5, id = "tab_campaign", name=Resource.tab_Campaign, pane="partial_campaign" , evnts= new List<string> { "productcampaign:getdata" } },
                new tabInfo {order=6, id = "tab_payment", name=Resource.tab_PaymentMethod, pane="partial_paymentmethod", evnts= new List<string> { "productpaymentmethod:getdata" } },

                // -----------------------------------
                // SLM
                //new tabInfo {order=7, id = "tab_dacc", name=Resource.tab_ProductDACC, pane="partial_dacc", evnts= new List<string> { "productdacc:getdata" } },


                new tabInfo {order=7, id = "tab_reinsurance", name=Resource.tab_Reinsurance, pane="partial_reinsurance", evnts= new List<string> { "productreinsurance:getdata" } }
            };

            Customize_Load_Product(ref lst);
            return lst;
        }
        partial void Customize_Load_Product(ref List<tabInfo> lst);
        #endregion

        #region "Claim"

        public List<tabInfo> Load_Claim()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details", evnts = new List<string> { "claim:tab_details" } },    // 1.9.3.0 (2018-5-21)
                new tabInfo {order=2, id = "tab_claimant", name=Resource.tab_Claimant, pane="partial_claimant" , evnts = new List<string> { "claimclaimant:getdata" } },
                new tabInfo {order=3, id = "tab_assessment", name=Resource.tab_Assessment, pane="partial_assessment" , evnts = new List<string> { "claimassessment:getdata", "claimpayment:getdata", "claimpolicyinformation:getdata" } },
                new tabInfo {order=4, id = "tab_pendingitems", name=Resource.tab_PendingItem, pane="partial_pendingitems", evnts = new List<string> { "claimpendingitems:getdata" } },
                new tabInfo {order=5, id = "tab_servicerequest", name=Resource.tab_CustomerService, pane="partial_servicerequest", evnts = new List<string> { "claimservicerequest:getdata" } },
                new tabInfo {order=6, id = "tab_activity", name=Resource.tab_Activity, pane="partial_activity" , evnts = new List<string> { "claimactivity:getdata" } },
                new tabInfo {order=7, id = "tab_attachment", name=Resource.tab_Attachment, pane="partial_attachment", evnts = new List<string> { "claimattachment:getdata" } },
            };

            Customize_Load_Claim(ref lst);          // 1.9.3.0 (2018-5-17)
            return lst;
        }

        // 1.9.3.0 (2018-5-17)
        partial void Customize_Load_Claim(ref List<tabInfo> lst);
        #endregion

        #region "SalesFileUpload"
        public List<tabInfo> Load_SalesFileUpload()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_ContactDetails, pane="partial_details" }
               ,new tabInfo {order=2, id = "tab_products", name=Resource.tab_ProductPaymentDetails, pane="partial_product_and_payment",
                                 liNgShowFunc="showTabProduct()" }
               ,new tabInfo {order=3, id = "tab_segmentation", name=Resource.tab_SegmentationData, pane="partial_segmentation_data" }
               ,new tabInfo {order=4, id = "tab_update", name=Resource.tab_UpgradeDetails, pane="partial_update_details" }
               ,new tabInfo {order=5, id = "tab_error", name=Resource.tab_ErrorDetails, pane="partial_error_details",
                                evnts = new List<string> { "salesfileuploaderrordetails:getdata" }, aNgClassFunc="getTabErrorClass()" }           // Please remember to build getTabErrorClass() at  "appCtrlSalesUploadErrorDetails" AngularJS Controller
            };

            Customize_Load_SalesFileUpload(ref lst);    // 1.9.2.0 (2018-4-24)
            return lst;
        }

        // 1.9.2.0 (2018-4-24)
        partial void Customize_Load_SalesFileUpload(ref List<tabInfo> lst); 
        #endregion

        #region "SalesFileUploadMaster"
        public List<tabInfo> Load_SalesFileUploadMaster()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {isMaster=true, order=1, id = "tab_salesuploadevents", name=Resource.tab_SalesUploadEvents, pane="partial_upload_events"},
                new tabInfo {isMaster=true, order=2, id = "tab_salesuploadstaging", name=Resource.tab_SalesUploadStaging, pane="partial_stagingtable" },
                new tabInfo {isMaster=true, order=3, id = "tab_salesfilesprecheck", name=Resource.tab_SalesFilesPrecheck, pane="partial_salesfilesprecheck",
                                aNgClassFunc ="getTabErrorClass()", liNgShowFunc="showPreCheckTab()" },
           };

            return lst;

        }
        #endregion


        #region "UserSetup"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        public List<tabInfo> Load_UserSetup()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_user_details" },
            };

            // 1.9.1.0 (2018-4-10)
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {
                lst.Add(new tabInfo { order = 2, id = "tab_permission", name = Resource.tab_Permission, pane = "partial_user_permission" });
                lst.Add(new tabInfo { order = 3, id = "tab_corr_rpt", name = Resource.tab_CorrespondenceReport, pane = "partial_user_corr_rpt" });
            }

            Customize_Load_UserSetup(ref lst);
            return lst;
        }

        partial void Customize_Load_UserSetup(ref List<tabInfo> lst);
        #endregion

        #region "UserSetupMaster"
        // 1.9.1.0 (2018-4-10) Support Role Based
        public List<tabInfo> Load_UserSetupMaster()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {isMaster=true, order=1, id = "tab_user", name=Resource.tab_User, pane="partial_user"},
            };

            // 1.9.1.0 (2018-4-10)
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {
                lst.Add(new tabInfo { isMaster = true, order = 2, id = "tab_role", name = Resource.tab_Role, pane = "partial_role" });
                lst.Add(new tabInfo { isMaster = true, order = 3, id = "tab_history", name = Resource.tab_History, pane = "partial_history" });
            }
            else {
                lst.Add(new tabInfo { isMaster = true, order = 2, id = "tab_template", name = Resource.tab_Template, pane = "partial_template" });
            }

            Customize_Load_UserSetupMaster(ref lst);
            return lst;

        }
        partial void Customize_Load_UserSetupMaster(ref List<tabInfo> lst);
        #endregion

        #region "Role"
        // 1.9.1.0 (2018-4-10)   Support Role Based
        public List<tabInfo> Load_Role()
        {
            var lst = new List<tabInfo>() {
                new tabInfo { formName = "role", order = 1, id = "tab_role_details", name = Resource.tab_Details, pane = "partial_role_details" },
                new tabInfo { formName = "role", order = 2, id = "tab_role_corr_rpt", name = Resource.tab_CorrespondenceReport, pane = "partial_role_corr_rpt" },
                new tabInfo { formName = "role", order = 3, id = "tab_role_member", name = Resource.tab_Members, pane = "partial_role_member" }
            };

            Customize_Load_Role(ref lst);
            return lst;
        }

        partial void Customize_Load_Role(ref List<tabInfo> lst);
        #endregion


        // 2.0.6.0 (2019-3-21) 
        #region "AllTransaction"
        public List<tabInfo> Load_AllTransaction()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" }
            };

            Customize_Load_AllTransaction(ref lst);
            return lst;
        }

        partial void Customize_Load_AllTransaction(ref List<tabInfo> lst);
        #endregion



        #region "LookupValue"
        public List<tabInfo> Load_LookupValue()
        {
            var lst = new List<tabInfo>() {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" }
            };

            return lst;
        }
        #endregion

    }

    // Data format for Wijmo 5 treeview
    public partial class treeviewItem
    {
        public string header { get; set; }

        public IEnumerable<treeviewItem> items { get; set; } = null;
    }

    // Context Menu (popup Menu)
    public partial class cxtMenu
    {
        public string header { get; set; } = null;         // menu item (text only with HTML tag)
        public string action { get; set; } = null;
        //public string option { get; set; } = null;         
        public bool isAllow { get; set; } = false;
        public bool isSeperator { get; set; } = false;
    }

    // Resource string
    public partial class rsxStr
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public partial class MappingData
    {
        public int id { get; set; }
        public string value { get; set; }
    }

    // LOV Generic Result
    public partial class LOV_GenericResult
    {
        public int id { get; set; }
        public string key { get; set; }
        public string value { get; set; }
        public string type { get; set; } = null;
        public int? order { get; set; }
    }

    // 2.1.3.0 (2021-5-13)
    // LOV Generic Result (Type2)
    public partial class LOV_GenericResult2
    {
        public int id { get; set; }
        public string key { get; set; }
        public string value { get; set; }
        public int? order { get; set; }
        public bool? enable { get; set; } = true;
    }

    // 2.0.2.0 (2018-8-29)
    // LOV Product Related Result
    public partial class LOV_ProdRelatedResult
    {
        public int id { get; set; }
        public string prod_code { get; set; }
        public string value { get; set; }
        public bool disabled { get; set; } = false;             // 2.1.3.0 (2021-4-23)
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    // Contact Search Model
    public partial class SearchContactModel
    {
        [StringLength(10000)]
        public string Name { get; set; } = null;
        [StringLength(10000)]
        public string ID { get; set; } = null;
        public DateTime? BirthDate { get; set; } = null;        // 1.9.2.0 (2018-5-11)  For Add New Contact
        [StringLength(2550)]
        public string Gender { get; set; } = null;              // 1.9.2.0 (2018-5-11)  For Add New Contact
        public int? Age { get; set; } = null;                   // 1.9.2.0 (2018-5-11)  For Add New Contact
    }

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    // Policy Search Model
    public partial class SearchPolicyModel
    {
        [StringLength(10000)]
        public string field { get; set; }
        [StringLength(10000)]
        public string parameter { get; set; }
        [StringLength(10000)]
        public string type { get; set; }
    }

    public partial class ChangePasswordModel
    {
        public string loginName { get; set; }
        public string oldPassword { get; set; }
        public string newPassword { get; set; }
        public string confirmPassword { get; set; }
    }

    public partial class UserInfoResult
    {
        public string loginName { get; set; }
        public bool isEnabled { get; set; }
        public string reason { get; set; }
        public string reasonClsName { get; set; }
        public string loginInfo { get; set; }
    }

    // 2.0.9.0 (2019-11-14)
    public partial class LOV_Result
    {
        public int LookupId { get; set; }
        public string LookupValue { get; set; }
        public string LookupKey { get; set; }
        public int SortOrder { get; set; }
    }

    // 2.1.1.0 (2020-9-11)
    public partial class AttachmentVerifyResult
    {
        public bool is_ok { get; set; } = true;
        public string err_msg { get; set; }
        public int att_id { get; set; }
        public string perm { get; set; }
        public string att_filename { get; set; }
        public string org_filename { get; set; }
        public string att_fullpath { get; set; }
    }

    public partial class DownloadVerifyResult
    {
        public bool is_ok { get; set; } = true;
        public string err_msg { get; set; }
        //public string fullpath { get; set; }
        public string path_name { get; set; }        // 2.2.2.0 (2022-1-24)
        public string file_name { get; set; }       // 2.2.2.0 (2022-1-24)
    }

    // 2.1.1.0 (2020-9-11)
    public partial class JWTVerifyResult
    {
        public bool is_ok { get; set; } = true;
        public string err_msg { get; set; }
        public IDictionary<string, object> payload {get; set; }
        public string json { get; set; }
    }

    // 2.1.4.0 (2021-7-29)
    public partial class SchedulerTaskResult
    {
        public DateTime? Created { get; set; }
        public string ProcessDescription { get; set; }
        public string ProcessStatus { get; set; }
        public int? TotalRecords { get; set; }
        public DateTime? ProcessStart { get; set; }
        public DateTime? ProcessEnd { get; set; }
        public string CreatedBy { get; set; }

    }

    // 2.1.4.0 (2021-7-29)
    public partial class FilterPattern
    {
        public string Pattern { get; set; }
        public string Replacement { get; set; }
    }

    // 2.2.0.0 (2021-9-18)
    // RapidException:  Error Message can be visible for frontend.
    [Serializable]
    class RapidException : Exception
    {
        public RapidException() 
        { 
        
        }

        public RapidException(string err_msg)
            : base(err_msg)
        {

        }
    }

    // 2.2.0.0 (2021-9-29)
    public partial class FindDocByPolicyIdModel
    {
        public bool isOK { get; set; } = true;
        public string msg { get; set; } = string.Empty;
        public IndvCorrespondenceModel indv_corr { get; set; }
    }

    // 2.2.0.0 (2021-9-29)
    public partial class FindDocByPolicyIdParam 
    { 
        public int? PolicyId { get; set; }
    }

    // 2.2.0.0 (2021-9-29)
    public partial class FindDocByPolicyIdResult 
    { 
        public int? DocId { get; set; }
        public string ProdType { get; set; }
        public string CorrType { get; set; }
        public string DocPath { get; set; }
        public string DocSQL { get; set; }
        public bool? SaveAsPDF { get; set; }
        public bool? IsPrintDoc { get; set; }
        public string PDF_Password { get; set; }
    
    }

    // 2.2.3.0 (2022-9-1)
    public partial class PageModel 
    {
        [JsonProperty("id")]
        public int? id { get; set; } 
        
    }


}