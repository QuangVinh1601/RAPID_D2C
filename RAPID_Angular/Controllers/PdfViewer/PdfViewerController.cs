using JWT.Algorithms;
using JWT.Builder;
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using RAPID_Angular.Resources;
using System.Net;
using System.Text;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations;

namespace RAPID_Angular.Controllers
{
    [NoCache]
    public partial class PdfViewerController : RapidBaseController
    {
        // 2.1.4.0 (2021-8-12)   Add PolicyIDImage
        [IndexView]
        public ActionResult Index(string token)
        {
            int? id = null;
            string perm_name = string.Empty;
            string err_msg = string.Empty;
            try {

                // -------------------------------------------------------------------
                // Decode JWT
                var jwt = VerifyJWT(token);

                if (jwt.is_ok) {
                    id = Int32.Parse(jwt.payload["att_id"].ToString());
                    perm_name = jwt.payload["perm"].ToString();
                } else {
                    err_msg = jwt.err_msg;
                }

            }
            catch (Exception ex) {
                err_msg = ParseException(ex, GetMethodName());       // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
            }

            if (!string.IsNullOrEmpty(err_msg)) {
                return new HttpStatusCodeResult(403, err_msg);  // Forbidden
            } else {
                if (id.HasValue) {
                    var db = new RL2_Entities();
                    string url = string.Empty;
                    string file_name = string.Empty;
                    switch (perm_name) {
                        case Permission.Policy_Attachment:
                            url = "~/PolicyAttachment/DownloadAndDecryptFile_ByToken";
                            file_name = db.Scr_PolicyAttachment
                                          .Where(c => c.PolicyAttachmentId == id)
                                          .Select(c => c.FileName)
                                          .FirstOrDefault();
                            PolicyActivityInsertOpenFileLog(id.Value, db);    //  Policy Activity Log for Opening PDF
                            break;
                        case Permission.Contact_Attachement:
                            url = "~/ContactAttachment/DownloadAndDecryptFile_ByToken";
                            break;
                        case Permission.Claim_Attachment:
                            url = "~/ClaimAttachment/DownloadAndDecryptFile_ByToken";
                            break;
                        case Permission.Policy_ID_Image:                    // 2.1.4.0 (2021-8-12)   Add PolicyIDImage
                            url = "~/PolicyIDImage/DownloadPDF_ByToken";
                            break;
                    }

                    ViewBag.Parameter1 = Url.Content(url);

                    ViewBag.Parameter2 = Url.Content("~/PdfViewer");

                    ViewBag.Parameter3 = token;


                    // Version Number for Reload cached JS if version change
#if DEBUG
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    ViewBag.Version = timestamp;
#else
                    ViewBag.Version = Convert.ToBase64String(Encoding.UTF8.GetBytes(LogFile.GetVersion()));
#endif

                    // File Name
                    ViewBag.FileName = file_name;

                    // Toolbar Button Show/Hide
                    ViewBag.OpenButtonHidden = "hidden";
                    ViewBag.DownloadButtonHidden = "hidden";

                    // Disable Function
                    ViewBag.OpenButtonDisable = "1";
                    ViewBag.DownloadButtonDisable = "1";

                    // Print function/ Button
                    if (SessionManager.CheckPermission(Permission.Policy_Attachment_Print, CRUD.Update)) {
                        ViewBag.PrintButtonHidden = "";
                        ViewBag.PrintButtonDisable = "0";
                    } else {
                        ViewBag.PrintButtonHidden = "hidden";
                        ViewBag.PrintButtonDisable = "1";
                    }
                   
                }
                return View();
            }
           
        }

        // 2.2.0.0 (2021-10-4)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GetParams"
        [ValidateFormToken]
        public ActionResult GetParams(GetParamsModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if (string.IsNullOrEmpty(data.token)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(data.ts)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                //// Verify Timestamp
                //if (string.IsNullOrEmpty(data.ts)) {
                //    return new HttpStatusCodeResult(403, Resource.msg_msg_invalid_ts);  // Forbidden
                //}

                //if (string.IsNullOrEmpty(data.token)) {
                //    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                //}

                // Verify Token
                string password = "";
                int? id = null;
                string perm_name = string.Empty;
                string err_msg = string.Empty;
                try {

                    // -------------------------------------------------------------------
                    // Decode JWT
                    var jwt = VerifyJWT(data.token);

                    if (jwt.is_ok) {
                        id = Int32.Parse(jwt.payload["att_id"].ToString());
                        perm_name = jwt.payload["perm"].ToString();
                    }
                    else {
                        err_msg = jwt.err_msg;
                    }

                }
                catch (Exception ex) {
                    err_msg = ParseException(ex, GetMethodName());   // 2.1.5.0 (2021-9-14)  Pen Test Fix: Application Error
                }

                if (!string.IsNullOrEmpty(err_msg)) {
                    return new HttpStatusCodeResult(403, err_msg);  // Forbidden
                }
                else {
                    // 2.1.1.0 (2020-10-14)
                    if (id.HasValue) {
                        password = GetAttachmentPassword(perm_name, id.Value);
                    }
                }

                var cjs = new CryptoJS();
                var result = new {
                    p = !string.IsNullOrEmpty(password) ? cjs.OpenSSLEncrypt(password, data.ts) : null,
                    id = id,
                    perm = perm_name
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public partial class GetParamsModel 
        {
            [StringLength(5000)]
            public string token { get; set; } = "";
            [StringLength(5000)]
            public string ts { get; set; } = "";
        }

        #endregion

        // 2.2.0.0 (2021-10-4)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "LogPrint"
        [ValidateFormToken]
        public ActionResult LogPrint(LogPrintParams data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Insert Activity Log
            try {

                if (!data.id.HasValue || data.id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(data.perm)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // 2.2.0.0 (2021-10-4)   Missing Function Level Access Control
                if (!SessionManager.CheckPermission(Permission.Policy_Attachment_Print, CRUD.Update)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                if (data != null) {
                    if (data.id.HasValue) {
                        switch (data.perm) {
                            case Permission.Policy_Attachment:
                                PolicyActivityInsertPrintLog(data.id.Value);
                                break;
                            case Permission.Contact_Attachement:
                                break;
                            case Permission.Claim_Attachment:
                                break;
                        }
                    }
                }
            } catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return new HttpStatusCodeResult(HttpStatusCode.OK);  // OK = 200
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        public partial class LogPrintParams
        {
            public int? id { get; set; }

            [StringLength(255)]
            public string perm { get; set; }
        }

        // 2.1.1.0 (2020-10-21)
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        private void PolicyActivityInsertPrintLog(int id)
        {
            try {
                if (SessionManager.CheckPermission(Permission.Policy_Attachment_Print, CRUD.Update)) {
                    var db = new RL2_Entities();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    var att = db.Scr_PolicyAttachment.Where(c => c.PolicyAttachmentId == id).FirstOrDefault();
                    if (att != null) {
                        var pol = db.Scr_Policy.Where(c => c.PolicyId == att.PolicyId).FirstOrDefault();
                        const string sql1 = "select top 1 LookupId from LookupList where LookupKey = 'IDX_ACTIVITYTYPE_CORRESPONDENCE'";
                        int? activity_type = db.Database.SqlQuery<int?>(sql1).FirstOrDefault();
                        var par = new PolicyActivityInsertParams {
                            PolicyId = pol.PolicyId,
                            ContactId = pol.PolicyHolderId,
                            ActivityType = activity_type,
                            CreatedBy = rs._UserId,
                            TransEffDate = DateTime.Today,
                            Description = string.Format(Resource.str_Activity_Desc_PrintingPrintPreview, att.FileName, att.Comments)
                        };
                        const string sql2 = "[r2_PolicyActivity_Insert] @PolicyId = @PolicyId_P, @ContactId = @ContactId_P, @ActivityType = @ActivityType_P, @Field = @Field_P, @OldValue = @OldValue_P, @NewValue = @NewValue_P, @CreatedBy = @CreatedBy_P, @TransEffDate = @TransEffDate_P, @CurrentPremium = @CurrentPremium_P, @ServiceRequestId = @ServiceRequestId_P, @Description = @Description_P";
                        db.Database.ExecuteSqlCommand(sql2, ConvertSQLParams(par).ToArray());
                        //EfSqlCommand(db, "r2_PolicyActivity_Insert", par);
                    }
                }
            }
            catch (Exception ex){
                Debug.WriteLine(ex.Message);
            }

        }

        // 2.1.1.0 (2020-10-21)
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        private void PolicyActivityInsertOpenFileLog(int id, RL2_Entities db = null)
        {
            try {
                if (db == null)
                    db = new RL2_Entities();

                var rs = SessionManager.Get<RapidSession>("rapid_session");
                var att = db.Scr_PolicyAttachment.Where(c => c.PolicyAttachmentId == id).FirstOrDefault();
                if (att != null) {
                    var pol = db.Scr_Policy.Where(c => c.PolicyId == att.PolicyId).FirstOrDefault();
                    const string sql1 = "select top 1 LookupId from LookupList where LookupKey = 'IDX_ACTIVITYTYPE_CORRESPONDENCE'";
                    int? activity_type = db.Database.SqlQuery<int?>(sql1).FirstOrDefault();
                    var par = new PolicyActivityInsertParams {
                        PolicyId = pol.PolicyId,
                        ContactId = pol.PolicyHolderId,
                        ActivityType = activity_type,
                        CreatedBy = rs._UserId,
                        TransEffDate = DateTime.Today,
                        Description = string.Format(Resource.str_Activity_Desc_OpenFileFromPDFViewer, att.FileName, att.Comments)
                    };
                    const string sql2 = "[r2_PolicyActivity_Insert] @PolicyId = @PolicyId_P, @ContactId = @ContactId_P, @ActivityType = @ActivityType_P, @Field = @Field_P, @OldValue = @OldValue_P, @NewValue = @NewValue_P, @CreatedBy = @CreatedBy_P, @TransEffDate = @TransEffDate_P, @CurrentPremium = @CurrentPremium_P, @ServiceRequestId = @ServiceRequestId_P, @Description = @Description_P";
                    db.Database.ExecuteSqlCommand(sql2, ConvertSQLParams(par).ToArray());

                    //EfSqlCommand(db, "r2_PolicyActivity_Insert", par);
                }
            } catch (Exception ex) {
                Debug.WriteLine(ex.Message);
            }
            
        }
        #endregion

    }
}