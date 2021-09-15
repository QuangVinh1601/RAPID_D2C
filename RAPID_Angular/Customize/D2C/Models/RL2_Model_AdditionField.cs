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



}