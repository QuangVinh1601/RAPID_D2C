using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{
    public partial class ConvertData
    {
        #region "Contact"
        public void Convert_Contact(Scr_Contact rec)
        {
            Customize_Convert_Contact(rec);
        }

        partial void Customize_Convert_Contact(Scr_Contact rec);
        #endregion
    }
}