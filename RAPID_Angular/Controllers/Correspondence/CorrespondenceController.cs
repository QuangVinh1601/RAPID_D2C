using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static RAPID_Angular.Helper.StoredProcedure_SV;
using System.Diagnostics;
using System.Text;
using System.Net;

namespace RAPID_Angular.Controllers
{
    // Devired by RapidBaseController
    [Permission(form_name = Permission.WFC_Correspondences, form_name2 = Permission.WFC_Correspondences)]
    public partial class CorrespondenceController : RapidBaseController
    {
        [IndexView]
        public ActionResult Index()
        {
            // These 4 ViewBag Variables must be included.
            ViewBag.ControllerName = "Correspondence";
            ViewBag.WidgetConfig = LoadConfig();
            ViewBag.Reminder = LoadChangePasswordReminder();    // 1.9.3.0 (2018-5-29)
            ViewBag.BaseUrl = Request.Url.GetLeftPart(UriPartial.Authority);                    // 1.9.5.0 (2018-6-8)

       

            return View();
        }

        // 2.1.3.0 (2021-6-23)  Output BASE64
        #region "LoadConfig"
        public override dynamic LoadConfig()
        {
            // ---------------------------------------------------------------------------------------
            // Load Basic Config firstly
            dynamic basic = LoadBasicConfig();



            //// Any Task still Running 
            //dynamic running_task = null;
            //var tasks = CheckRunningTask();
            //if (tasks.Count > 0) {
            //    running_task = tasks.Select(c => new
            //    {
            //        guid = c.proc_id.ToString(),
            //        task_name = c.wi.proc_task_name,
            //        all_processing_method = string.IsNullOrEmpty(GetProcessingMethodFromWS(c)) ? true : false,
            //        processing_method = GetProcessingMethodFromWS(c)
            //    }).FirstOrDefault();
            //}


            dynamic result = new
            {
                formId = "task_event",
                perm = SessionManager.LoadPermission(Permission.WFC_Correspondences, "WFC_CorrespondenceGenerate"),
                dgc = LoadDgcInfo(),

                permHistories = SessionManager.LoadPermission(Permission.WFC_Correspondences, "WFC_CorrespondenceHistory"),
                dgcHistories = LoadDgcInfo_History(),
               
                rsx = LoadRsx(),

                lov_correspondence = LoadCorrespondenceType()

            };
            result = TypeMerger.Merger.Merge(result, basic);

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
        #endregion

        #region "LoadRsx"
        public override dynamic LoadRsx()
        {
            dynamic rsx = base.LoadRsx();

            dynamic corr = new
            {
                status_LoadingCorrespondenceType = Resource.status_LoadingCorrespondenceType,
                status_LoadingAllTypes = Resource.status_LoadingAllTypes,
                status_GenerateCorrespondence = Resource.status_GenerateCorrespondence
            };
            rsx = TypeMerger.Merger.Merge(rsx, corr);

            Customize_LoadRsx(ref rsx);
            return rsx;

        }
        partial void Customize_LoadRsx(ref dynamic rsx);
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {

                new dgcInfo { order=1, header=Resource.dgc_CorrespondenceType, binding="CorrespondenceType", width="250", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_ProductType, binding="ProductType", width="250", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Count, binding="RecordCount", width="100", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Selected, binding="Selected", width="100", readOnly= SessionManager.CheckPermission(Permission.WFC_Correspondences) ? "false" : "true"}
            };


            // Revise Order and Width based on UserProfile
            SetDgcOrder_Width(ref dgci, "WFC_CorrespondenceGenerate");


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region"LoadDgcInfo_History"
        static public List<dgcInfo> LoadDgcInfo_History()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                  new dgcInfo { order=1, header=Resource.dgc_Created, binding="Created", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                  new dgcInfo { order=2, header=Resource.dgc_Selected, binding="Cleared", width="100", readOnly= SessionManager.CheckPermission(Permission.WFC_Correspondences, CRUD.Update) ? "false" : "true"},
                  new dgcInfo { order=3, header=Resource.dgc_ProductType, binding="ProductType", width="200", readOnly="true" },
                  new dgcInfo { order=4, header=Resource.dgc_CorrespondenceType, binding="CorrespondenceType", width="200", readOnly="true" },
                  new dgcInfo { order=5, header=Resource.dgc_FileName, binding="FileName", width="400", readOnly="true" },
                  new dgcInfo { order=6, header=Resource.dgc_CreatedBy, binding="CreatedBy", width="200", readOnly="true" },
                  new dgcInfo { order=7, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                  new dgcInfo { order=8, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }
            };


            // Revise Order and Width based on UserProfile
            SetDgcOrder_Width(ref dgci, "WFC_CorrespondenceHistory");

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.WFC_Correspondences, CRUD.Update)) {
                var col = dgci.Where(c => c.binding == "FileName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }
        #endregion

        #region "LoadCorrespondenceType"
        private List<string> LoadCorrespondenceType()
        {
            List<string> lst = null;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._RoleBased) {

                // 1.9.2.0 (2018-4-20)
                var db = new RL2_Entities();
                lst = db.Scr_User_Correspondence.Where(c => c.UserId == rs._UserId.Value && c.CorrespondenceType != null && c.ProductType != null)
                                                .Select(c => c.CorrespondenceType)
                                                .Distinct()
                                                .ToList();
            } else {
                var lv = new LOV_Entities();
                lst = lv.LOV_PrintCorrespondence.OrderBy(c => c.CorrespondenceType).Select(c => c.CorrespondenceType).Distinct().ToList();
            }
            return lst;

        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetCorrespondenceProduct"
        [ValidateFormToken]
        public ActionResult GetCorrespondenceProduct(string corr_type = null, bool? show_zerorec = true)
        {


            try {

                if (!show_zerorec.HasValue) throw new ArgumentOutOfRangeException();            // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var sv = new StoredProcedure_SV();
                var result = sv.GetCorrespondence_ProdTypeCount(corr_type, rs._UserId.Value, show_zerorec.Value)
                               .OrderBy(c => c.CorrespondenceType).ThenBy(c => c.ProductType)
                               .ToList();
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }
        #endregion

        #region "GetHistory"
        [ValidateFormToken]
        public ActionResult GetHistory()
        {
           
            var db = new RL2_Entities();
            var result = db.Scr_CorrespondenceHistory
                            .OrderByDescending(c => c.Created)
                            //.Select(c => new
                            //{
                            //    ID = c.ID,
                            //    ProductType = c.ProductType,
                            //    CorrespondenceType = c.CorrespondenceType,
                            //    Cleared = c.Cleared,
                            //    FileName = c.FileName,
                            //    Created = c.Created,
                            //    CreatedBy = c.CreatedBy,
                            //    Updated = c.Updated,
                            //    UpdatedBy = c.UpdatedBy,
                            //    FileExtension = ".pdf"  //System.IO.Path.GetExtension(c.FileName)
                            //})
                            .ToList();
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion
        
        #region "ClearCorrespondenceHistory"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ClearCorrespondenceHistory(IEnumerable<CorrespondenceInfo> docs)
        {

            bool isOK = true;
            string errmsg = string.Empty;

            try {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                sv.ClearCorrespondenceHistoryAndDeleteFile("ServerCorrExcelPath", docs.ToList(), rs._UserId.Value);
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());    // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
            }




            // -------------------------------------------------------------------------------------------
            // Result
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {

                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_ClearCorrespondence,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
        #endregion


        // Generate Correspondence
        #region "GenerateCorrespondence"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GenerateCorrespondence(Correspondence_ProdTypeCount_Result data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Guid guid = new Guid(); // Dummy
            string errmsg = null;
            bool isOK = true;
            try {
                var sv = new StoredProcedure_SV();
                var rs = SessionManager.Get<RapidSession>("rapid_session");

                // Generate Correspondence or Generate PrintDataFile
                bool bExtactDataFile = data.ExtractDataFile.HasValue ? data.ExtractDataFile.Value : false;
                if (bExtactDataFile) {
                    string file_ext = !string.IsNullOrEmpty(data.ExtractDataFile_Ext) ? data.ExtractDataFile_Ext : "csv";
                    string file_name = string.Format("PrintData_{0}_{1}.{2}",
                                        DateTime.Now.ToString("yyyyMMddHHmmss"),
                                        rs._UserId.Value.ToString("0000"),
                                        file_ext);
                    var par = new WFC_ExportToDataFile_InputParameters
                    {
                        ProductType = data.ProductType,
                        CorrespondenceType = data.CorrespondenceType,
                        UserId = rs._UserId.Value,
                        FileName = file_name
                    };
                    guid = sv.WFC_ExportToDataFile(par).Value;

                }
                else {
                    string result = sv.WS_GenerateCorrespondence(data.ProductType, data.CorrespondenceType, rs._UserId.Value);

                    if (!Guid.TryParse(result, out guid)) {
                        isOK = false;
                        errmsg = result;
                    }
                }
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());

            }


            // -----------------------------------------------------------------------------------------------------
            // Return Value
            if (isOK) {
                return Json(new
                {
                    isOK = true,
                    //guid = guid.ToString(),                                                     //  2.1.4.0 (2021-7-13)
                    jwt = Generate_SignalR_JWT(guid.ToString(), HttpContext.Session.SessionID)    //  2.1.4.0 (2021-7-13) 
                }, JsonRequestBehavior.AllowGet);
            }
            else {

                // Return ActionResult
                return Json(new
                {
                    isOK = false,
                    icon = "error",
                    title = Resource.msg_title_Correspondence,
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK

                }, JsonRequestBehavior.AllowGet);
            }

        }


        #endregion
    }
}