using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public partial class tabInfo
    {
        #region "SalesFileUpload"
        partial void Customize_Load_SalesFileUpload(ref List<tabInfo> lst)
        {
            if (lst != null) {

                
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {

                    // Home Content Address (For D2C)
                    if (rs._OperatingClient == "D2C") {
                        int i = lst.FindIndex(c => c.id == "tab_products");
                        if (i > -1) {
                            var tab_home_content_addr = new tabInfo {
                                order = 3,
                                id = "tab_home_content_addr",
                                name = Resource.tab_HomeContentAddress,
                                pane = "partial_home_content_addr",
                                liNgShowFunc = "showTabHomeContactAddr()"
                            };
                            lst.Insert(i + 1, tab_home_content_addr);
                        }
                    }

                    // Underwriting
                    int j = lst.FindIndex(c => c.id == "tab_segmentation");
                    if (j > -1) {
                        var tab_underwriting = new tabInfo {
                            order = 4,
                            id = "tab_underwriting",
                            name = Resource.tab_UnderWriting,
                            pane = "partial_underwriting"
                        };
                        lst.Insert(j + 1, tab_underwriting);
                    }
                }

                // Rearrange Order
                int order = 1;
                foreach (var r in lst) {
                    r.order = order;
                    order = order + 1;
                }

            }

        }
        #endregion

        // 2.0.6.0 (2019-3-20)    ATUM:  Add Loan Info Tab
        // 2.1.1.0 (2020-11-2)    STMB:  change to use partial_attachment_stmb
        // 2.1.3.0 (2021-5-4)     BSOMPO
        // 2.2.2.0 (2022-8-11)    EII
        #region "Policy"
        partial void Customize_Load_Policy(ref List<tabInfo> lst)
        {
            if (lst != null) {
               
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    // ----------------------------------------------------------------------------------------
                    // Policy Details (STMB has his own partial_details_stmb.cshtml)
                    var tab_details = lst.Where(c => c.id == "tab_details").FirstOrDefault();

                    if (rs._OperatingClient == "STMB") {

                        if (tab_details != null) {
                            tab_details.pane = "partial_details_stmb";
                        }

                        // 2.1.1.0 (2020-11-2)
                        var tab_attachment = lst.Find(c => c.id == "tab_attachment");
                        if (tab_attachment != null) {
                            tab_attachment.pane = "partial_attachment_stmb";
                        }

                    }
                    else if (rs._OperatingClient.ToLower() == "bsompo") {
                        // 2.3.2 (2025-6-7) BSOMPO NOT USE
                        //// 2.1.3.0 (2021-5-4)  BSOMPO
                        
                        //if (tab_details != null) {
                        //    tab_details.pane = "partial_details_bsompo";
                        //}
                        //var tab_benefit = lst.Where(c => c.id == "tab_benefit").FirstOrDefault();
                        //if (tab_benefit != null) {
                        //    tab_benefit.pane = "partial_benefit_bsompo";
                        //}
                    }
                    else if (rs._OperatingClient.ToLower() == "eii") {
                        if (tab_details != null) {
                            tab_details.pane = "partial_details_eii";
                        }
                    }

                    // ----------------------------------------------------------------------------------------
                    // Home Content Address  (for D2C)
                    if (rs._OperatingClient == "D2C" ) {
                        int i1 = lst.FindIndex(c => c.id == "tab_benefit");
                        if (i1 > -1) {
                            var tab_home_content_addr = new tabInfo {
                                order = 4,
                                id = "tab_home_content_addr",
                                name = Resource.tab_HomeContentAddress,
                                pane = "partial_home_content_addr",
                                evnts = new List<string> { "policyhomecontentaddr:getdata" }
                            };
                            lst.Insert(i1 + 1, tab_home_content_addr);

                        }
                    }


                    // ----------------------------------------------------------------------------------------
                    // Add Print Invoice after  Transaction 
                    int i2 = lst.FindIndex(c => c.id == "tab_transaction");
                    if (i2 > -1) {

                        // Print Invoice
                        var tab_printinvoice = new tabInfo { order = 6, id = "tab_printinvoice", name = Resource.tab_PrintInvoice, pane = "partial_printinvoice", evnts = new List<string> { "policyprintinvoicetaxinvoice:getdata", "policyprintinvoicecreditnote:getdata" } };
                        lst.Insert(i2 + 1, tab_printinvoice);

                    }


                    // ----------------------------------------------------------------------------------------
                    // 2.0.6.0 (2019-3-20)    ATUM: Add Loan Info Tab
                    if (rs._OperatingClient.ToLower() == "atum") {

                        var tab_loan_info = new tabInfo {
                            order = 0,
                            id = "tab_loan_info",
                            name = Resource.tab_LoanInfo,
                            pane = "partial_loan_info",
                            evnts = new List<string> { "policyloaninfo:getdata" }
                        };
                        lst.Add(tab_loan_info);
                    }

                    // ------------------------------------------------------------------------------------------
                    // 2.0.9.0 (2019-11-14)    BSOMPO: Send SMS
                    // 2.2.1.0 (2022-2-18)     SMS and eCorrespondence for All Environments now
                    var tab_sms = new tabInfo {
                        order = 0,
                        id = "tab_sms",
                        name = (rs._OperatingClient.ToLower() == "bsompo") ? Resource.tab_SMS_eCorrespondence : Resource.tab_eCorrespondence,
                        pane = "partial_sms",
                        evnts = new List<string> { "policysms:getdata" }
                    };
                    lst.Add(tab_sms);

                    // 2.3.2 (2025-6-7) BSOMPO NOT USE
                    //// ------------------------------------------------------------------------------------------
                    //// 2.1.3.0 (2021-4-14)     BSOMPO
                    //if (rs._OperatingClient.ToLower() == "bsompo") {
                    //    var tab_changeplandetails = new tabInfo {
                    //        order = 0,
                    //        id = "tab_change_plan_details",
                    //        name = Resource.tab_ChangePlanDetails,
                    //        pane = "partial_change_plan_details",
                    //        aNgClassFunc = "getTabChangePlanDetailsClass()",
                    //        liNgShowFunc = "showTabChangePlanDetails()",
                    //        evnts = new List<string> { "policychangeplan:getdata" }
                    //    };
                    //    lst.Add(tab_changeplandetails);
                    //}

                }


                // ----------------------------------------------------------------------------------------
                // Rearrange Order
                int order = 1;
                foreach (var r in lst) {
                    r.order = order;
                    order = order + 1;
                }


            }
        }
        #endregion

        // 2.1.1.0 (2020-12-22)   BSOMPO: change to use partial_segmentationdata_bsompo
        // 2.2.2.0 (2022-5-18)    EII
        #region "Contact"
        partial void Customize_Load_Contact(ref List<tabInfo> lst)
        {
            if (lst != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient.ToLower() == "bsompo") {
                        var tab1 = lst.Find(c => c.id == "tab_segmentationdata");
                        if (tab1 != null) {
                            tab1.pane = "partial_segmentationdata_bsompo";
                        }
                    }

                    if(rs._OperatingClient.ToLower() == "eii") {
                        var tab2 = lst.Find(c => c.id == "tab_addresses");
                        if (tab2 != null) {
                            tab2.pane = "partial_address_eii";
                        }
                    }

                }
                
            }
        }
        #endregion


        #region "Claim"
        partial void Customize_Load_Claim(ref List<tabInfo> lst)
        {
           if (lst != null) {

                // Home Content Address (For D2C)
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient == "D2C" ) {
                        int i = lst.FindIndex(c => c.id == "tab_details");
                        if (i > -1) {
                            var tab_home_content_addr = new tabInfo {
                                order = 2,
                                id = "tab_home_content_addr",
                                name = Resource.tab_HomeContentAddress,
                                pane = "partial_home_content_addr",
                                liNgShowFunc = "showTabHomeContactAddr()",
                                evnts = new List<string> { "claimhomecontentaddr:getdata" }
                            };
                            lst.Insert(i + 1, tab_home_content_addr);
                        }
                    }
                }
                

                // Rearrange Order
                int order = 1;
                foreach (var r in lst) {
                    r.order = order;
                    order = order + 1;
                }

            }
        }
        #endregion

        #region "Product"
        partial void Customize_Load_Product(ref List<tabInfo> lst)
        {
            if (lst != null) {

                int index = lst.FindIndex(c => c.id == "tab_claim");
                if (index > -1) {

                    var tab_compo = new tabInfo { order = 5, id = "tab_compo", name = Resource.tab_ProductComponent, pane = "partial_productcomponent", evnts = new List<string> { "productcomponent:getdata" } };
                    lst.Insert(index + 1, tab_compo);

                    var tab_rfnd = new tabInfo { order = 6, id = "tab_rfnd", name = Resource.tab_RefundableSchedule, pane = "partial_refundableschedule", evnts = new List<string> { "productrfndschedule:getdata" } };
                    lst.Insert(index + 2 , tab_rfnd);
                }

                // Rearrange Order
                int order = 1;
                foreach (var r in lst) {
                    r.order = order;
                    order = order + 1;
                }

            }
        }
        #endregion

        // 2.0.2.0 (2018-9-5)
        #region "ChangeRequest"
        public List<tabInfo> Load_ChangeRequest()
        {
            var lst = new List<tabInfo>()
            {
                new tabInfo {order=1, id = "tab_details", name=Resource.tab_Details, pane="partial_details" }
            };

            return lst;
        }
        #endregion


        // 2.0.6.0 (2019-3-21)   ATUM:  Change to use partial_details_atum.cstml
        #region "AllTransaction"
        partial void Customize_Load_AllTransaction(ref List<tabInfo> lst)
        {
            if (lst != null) {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs != null) {
                    if (rs._OperatingClient.ToLower() == "atum") {
                        var tab = lst.Where(c => c.id == "tab_details").FirstOrDefault();
                        if (tab != null) {
                            tab.pane = "partial_details_atum";
                        }
                    }
                }
               
            }
        }
        #endregion


    }
}