using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{

    #region "r2_PolicyBilling_PaidDebit_SLM_QueryResult"
    public partial class r2_PolicyBilling_PaidDebit_SLM_QueryResult
    {
        public bool IsRefunded { get; set; } = false;
        public double ActualAmount { get; set; } = 0.00;
    }
    #endregion

    // SLM
    #region "Scr_ClaimPayment_OFS"
    public partial class Scr_ClaimPayment_OFS
    {
        public double? Total_Fund { get; set; } = null;
    }
    #endregion

    #region "Scr_PaymentVoucher_Creator"
    public partial class Scr_PaymentVoucher_Creator
    {
        public bool Selected_ { get; set; } = false;
    }
    #endregion

    #region "Scr_PaymentVoucher_Approver"
    public partial class Scr_PaymentVoucher_Approver
    {
        public bool Selected_ { get; set; } = false;
    }
    #endregion

    #region "UserPaymentVoucher"
    public partial class UserPaymentVoucher
    {
        public Scr_User_PaymentVoucher_CA ca { get; set; }
        public IEnumerable<Scr_User_PaymentVoucher> conv { get; set; }
        public IEnumerable<Scr_User_PaymentVoucher> tak { get; set; }
    }
    #endregion

    #region "Scr_User_PaymentVoucher"
    public partial class Scr_User_PaymentVoucher
    {
        public string CRUD { get; set; } = "r";     // default: r;  c/r/u/d

        public int PrevTypeId { get; set; }


    }
    #endregion

    #region "Scr_User_PaymentVoucher_CA"
    public partial class Scr_User_PaymentVoucher_CA
    {
        public string CRUD { get; set; } = "u";     // default: u; c/u
    }
    #endregion


    // SLM and D2C
    #region "Scr_PolicyPrintInvoice_TaxInvoice"
    public partial class Scr_PolicyPrintInvoice_TaxInvoice
    {
        public bool Selected_Prev { get; set; }
    }
    #endregion

    #region "Scr_PolicyPrintInvoice_CreditNote"
    public partial class Scr_PolicyPrintInvoice_CreditNote
    {
        public bool Selected_Prev { get; set; }
    }
    #endregion
}