using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.Export_BillFile, form_name2 = Permission.Export_BillFile)]
    public class ExportBillFileArchiveController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "Page"
        [ValidateFormToken]
        public ActionResult Page()
        {
            try {
                var data = GetServerPathFileList("ServerBillArchivePath");
                var scr = new {
                    data = data,
                    paging = Paging.Calc(1, data.Count),            //  Although there is no paging control show, that is to standarize format 
                    qry = Resource.tooltip_AllRecords
                };

                return new ContentResult { Content = JsonSerialization(scr), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
              new dgcInfo { order=1, header=Resource.dgc_FileName, binding="file_name", width="300", readOnly="true"},
              new dgcInfo { order=2, header=Resource.dgc_Selected, binding="selected", width="100", readOnly= SessionManager.CheckPermission(Permission.Export_BillFile, CRUD.Update) ? "false" : "true"},

              new dgcInfo { order=3, header=Resource.dgc_FileSize, binding="file_size", width="150", readOnly="true"},
              new dgcInfo { order=4, header=Resource.dgc_Created, binding="date_created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
              new dgcInfo { order=5, header=Resource.dgc_LastModified, binding="date_modified", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate}
            };


            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Export_BillFile, CRUD.Update)) {
                var col = dgci.Where(c => c.binding == "file_name").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Revise Order and Width based on UserProfile
            string edit_form = "Export Bill Files_Archive";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadConfig_Form"
        static public dynamic LoadConfig_Form()
        {
            var result = new
            {
                formId = "temp_storage",
                dgc = LoadDgcInfo(),
                perm = SessionManager.LoadPermission(Permission.Export_BillFile, "Export Bill Files_Archive")
            };
            return result;
        }
        #endregion

   

    }
}