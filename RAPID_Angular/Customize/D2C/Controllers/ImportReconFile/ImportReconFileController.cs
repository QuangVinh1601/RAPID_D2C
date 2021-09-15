using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;

namespace RAPID_Angular.Controllers
{
    public partial class ImportReconFileController
    {
        partial void Customize_InitImportReconFile_Parameters(ref StoredProcedure_SV.ImportReconFile_InputParameters par, ImportFileModel task_params)
        {
            var lv = new LOV_Entities();
            if(lv.LOV_SystemConfiguration.Any(c => c.Argument == "ImportRecon_FinanceDate" && c.ControlValue == "1")) {
                par.CashInCompanyAccountDate = task_params.data.date1.Value;
                par.ReconFileReceivedDate = task_params.data.date2.Value;
            } else {
                par.CashInCompanyAccountDate = Convert.ToDateTime("1753-1-1");
                par.ReconFileReceivedDate = Convert.ToDateTime("1753-1-1");
            }
        }
    }
}