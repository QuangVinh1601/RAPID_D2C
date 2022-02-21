using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{

    // 1.9.2.0 (2018-5-2)
    #region "Scr_Policy"
    public partial class Scr_Policy
    {
        public string AccountNumPrev { get; set; }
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

    // 2.2.1.0 (2022-2-9)  EII
    #region "Scr_PolicyBilling"
    public partial class Scr_PolicyBilling 
    { 
        public double? OriginalAmount { get; set; }
        public double? EndorsementFee { get; set; }
        public string BankCodeValue { get; set; }
    }
    #endregion

    #region "Scr_PolicyBilling_PaidDebit"
    public partial class Scr_PolicyBilling_PaidDebit
    {
        public double? OriginalAmount { get; set; }
        public double? EndorsementFee { get; set; }
        public double? PolicyCost { get; set; }
        public bool? InitialBillFlag { get; set; }
    }
    #endregion

}