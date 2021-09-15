using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{
    public class NoAccessHandler : IHttpHandler
    {
        #region IHttpHandler Members

        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            
            context.Response.StatusCode = 404;
        }

        #endregion
    }
}