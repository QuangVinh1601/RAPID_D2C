using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public partial class tabInfo
    {
        #region "Contact"
        partial void Customize_Load_Contact(ref List<tabInfo> lst)
        {
           if (lst != null) {

                // Add AML after Contact Address
                int index = lst.FindIndex(c => c.id == "tab_addresses");
                if (index > -1) {
                    var tab_aml = new tabInfo { order = 3, id = "tab_aml", name = Resource.tab_AML, pane = "partial_aml", evnts = new List<string> { "contactaml:getdata" } };
                    lst.Insert(index + 1, tab_aml);
                }

                // Rearrange Order
                int order = 1;
                foreach(var r in lst) {
                    r.order = order;
                    order = order + 1;
                }

            }

        }
        #endregion

        #region "Policy"
        partial void Customize_Load_Policy(ref List<tabInfo> lst)
        {
            if (lst != null) {


                // tab_billing: Add GetData Events
                var tab_billing = lst.Where(c => c.id == "tab_billing").FirstOrDefault();
                if (tab_billing != null) {
                    if (tab_billing.evnts != null) {
                        var evnts = tab_billing.evnts.ToList();
                        evnts.Add("policybilling:get_alt_accnt");
                        tab_billing.evnts = evnts;
                    }
                }



                // Add Print Invoice, ePayment after  Transaction 
                int index = lst.FindIndex(c => c.id == "tab_transaction");
                if (index > -1) {

                    // Print Invoice
                    var tab_printinvoice = new tabInfo { order = 6, id = "tab_printinvoice", name = Resource.tab_PrintInvoice, pane = "partial_printinvoice", evnts = new List<string> { "policyprintinvoicetaxinvoice:getdata", "policyprintinvoicecreditnote:getdata" } };
                    lst.Insert(index + 1, tab_printinvoice);

                    // ePayment
                    var tab_epayment = new tabInfo { order = 7, id = "tab_epayment", name = Resource.tab_ePayment, pane = "partial_epayment", evnts = new List<string> { "policy_epayment:getdata" } };
                    lst.Insert(index + 2, tab_epayment);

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

                int index = lst.FindIndex(c => c.id == "tab_payment");
                if (index > -1) {
                    var tab_dacc = new tabInfo { order = 7, id = "tab_dacc", name = Resource.tab_ProductDACC, pane = "partial_dacc", evnts = new List<string> { "productdacc:getdata" } };
                    lst.Insert(index + 1, tab_dacc);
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

        #region "UserSetup"
        partial void Customize_Load_UserSetup(ref List<tabInfo> lst)
        {
            if (lst != null) {

                int index = lst.FindIndex(c => c.id == "tab_details");
                if (index > -1) {
                    var tab_paymentvoucher = new tabInfo { order = 2, id = "tab_paymentvoucher", name = Resource.tab_PaymentVoucher, pane = "partial_user_paymentvoucher", evnts = new List<string> { "paymentvoucher:getdata" } };
                    lst.Insert(index + 1, tab_paymentvoucher);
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

    }
}