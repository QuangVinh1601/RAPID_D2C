using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    #region "RapidSession"
    public partial class RapidSession
    {

        public bool? _PV_Creator { get; set; } = false;
        public bool? _PV_Approval { get; set; } = false;
    }
    #endregion
}