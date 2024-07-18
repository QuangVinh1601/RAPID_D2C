using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Diagnostics;
using System.Web.Helpers;
using WFC_wcf_ClientLib;
using System.Threading;
using RAPID_Angular.Models;
using System.Text.RegularExpressions;
using RAPID_Angular.Resources;
using System.Text;
using System.Text.Json;
using AngleSharp.Io;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using Microsoft.AspNet.SignalR;

namespace RAPID_Angular.Controllers
{
    [System.Web.Http.RoutePrefix("api/uploadfile")]
    public partial class UploadFileController : ApiController
    {

        // 2.1.3.0 (2021-7-8)       Pen Test fix: File Path Traversal
        // 2.1.4.0 (2021-8-3)       Pen Test fix: Malicious File Upload
        // 2.1.4.0 (2021-8-9)       Pen Test Fix: ARBITRARY HOST HEADER ACCEPTED
        // 2.2.0.0 (2021-9-30)      Add Customize_Post_CheckPermission()
        // 2.2.2.0 (2022-5-10)      HOST HEADER ISSUE: Check if HOST HEADER EXISTS
        // 2.2.3.0 (2022-9-1)       CheckURI
        // 2.2.4.0 (2024-7-12)      REQUEST HEADER from .U_JWT to _u_jwt
        public async Task<HttpResponseMessage> Post()
        {
            string err = "";

            // --------------------------------------------------------------------------------------------
            // Validate REFERER HEADER
            try {
                string referer = Request.Headers.GetValues("Referer").FirstOrDefault();
                if (referer != null) {
                    var uri = new Uri(referer);
                    if (!IPAddressHelper.CheckURI(uri, "UploadFileController:Post()")) {
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "");
                    }
                }
            } catch(Exception ex) {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "");
            }


            // --------------------------------------------------------------------------------------------
            // Validate HOST HEADER
            try {
                string host = Request.Headers.GetValues("Host").FirstOrDefault();
                if (!string.IsNullOrEmpty(host)) {
                    bool isValidIP = IPAddressHelper.CheckIPAddress(host, "UploadFileController:Post()");
                    if (!isValidIP) {
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "");
                    }
                }
            } catch(Exception ex) {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "");
            }

            // --------------------------------------------------------------------------------------------
            // Validate AntiForgery Token
            try {
                if(Request.Headers != null) {

                    string form_token = Request.Headers.GetValues("__RequestVerificationToken").FirstOrDefault();
                    string cookie_token = string.Empty;
                    var cvh = Request.Headers.GetCookies().FirstOrDefault();
                    if (cvh != null) {
                        if(cvh.Cookies != null) {
                            cookie_token = cvh.Cookies.Where(c => c.Name.Contains(AntiForgeryConfig.CookieName)).FirstOrDefault().Value;
                        }
                    }

                    AntiForgery.Validate(cookie_token, form_token);
                }

            } catch(Exception ex) {
#if DEBUG
                err = ex.Message;
#endif
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, err);

            }

            // --------------------------------------------------------------------------------------------
            // Validate JWT
            string module = "";    // 2.2.0.0 (2021-10-8)
            try {
                if (Request.Headers != null) {
                    bool perm = false;


                    //// Get all the request headers
                    //IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers = Request.Headers;

                    //// Create a dictionary to store the headers
                    ////Dictionary<string, IEnumerable<string>> headerDict = new Dictionary<string, IEnumerable<string>>();

                    //// Populate the dictionary with the headers
                    //string log = "";
                    //foreach (KeyValuePair<string, IEnumerable<string>> header in headers)
                    //{
                    //    //headerDict[header.Key] = header.Value;
                    //    log += string.Format("key= {0}; ", header.Key);
                    //}
                    ////Debug.WriteLine(log);
                    //throw new RapidException(log);


                    //string jwt = "";
                    //IEnumerable<string> headerValues;
                    //if (Request.Headers.TryGetValues(".U_JWT", out headerValues))
                    //{
                    //    jwt = headerValues.FirstOrDefault();
                    //}

                    //string jwt = Request.Headers.GetValues(".U_JWT").FirstOrDefault();
                    string jwt = Request.Headers.GetValues("_u_jwt").FirstOrDefault();        // 2.2.4.0 (2024-7-12)      REQUEST HEADER from .U_JWT to _u_jwt
                    var jwt_vr = RapidBaseController.VerifyJWT(jwt);
                    if (jwt_vr.is_ok) {
                        if (jwt_vr.payload != null) {
                            if (jwt_vr.payload.TryGetValue("controller", out object value))
                            {
                                //module = ((string)value).ToLower();

                                // 2.2.4.0 (2024-7-4) output object is changed to JsonElement (but not string). ?
                                if (value.GetType() != typeof(JsonElement)) throw new RapidException("wrong JsonElement Type."); 
                                JsonElement je = (JsonElement)value;
                                module = je.ToString().ToLower();
                                switch (module)
                                {
                                    case "policyattachment":
                                        perm = SessionManager.CheckPermission(Permission.Policy_Attachment, CRUD.Create);
                                        break;
                                    case "contactattachment":
                                        perm = SessionManager.CheckPermission(Permission.Contact_Attachement, CRUD.Create);
                                        break;
                                    case "claimattachment":
                                        perm = SessionManager.CheckPermission(Permission.Claim_Attachment, CRUD.Create);
                                        break;
                                    case "salesfileuploaduploadevents":
                                        perm = SessionManager.CheckPermission(Permission.SalesFileUpload, CRUD.Update);
                                        break;
                                    case "importreconfile":
                                        perm = SessionManager.CheckPermission(Permission.Import_ReconFile, CRUD.Update);
                                        break;
                                    case "ddprocess":
                                        perm = SessionManager.CheckPermission(Permission.DDProcess, CRUD.Update);
                                        break;
                                }

                                // 2.2.0.0 (2021-9-30)
                                Customize_Post_CheckPermission(module, ref perm);
                            }

                            if (!perm) {
                                err = "No Access to upload.";
                            }

                            //Debug.WriteLine(perm);
                        }
                    }
                    else {
#if DEBUG
                        err = jwt_vr.err_msg;
#endif
                    }

                    if (!perm) {
                        return Request.CreateErrorResponse(HttpStatusCode.Forbidden, err);
                    }

                }
            }
            catch (Exception ex) {
                return Request.CreateErrorResponse(
                               HttpStatusCode.Forbidden,
                               RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName()));       // 2.2.0.0 (2021-9-17)
            }

            // --------------------------------------------------------------------------------------------------------- 
            string localFileName = string.Empty;
            string fileName = string.Empty;
            bool isOK = true;
            string uploadPath = HttpContext.Current.Server.MapPath("~/Uploads");      // For Rapid2, there is only one folder "Uploads" for storing temparory uploaded files

            


            if (!Request.Content.IsMimeMultipartContent("form-data")) {
                return Request.CreateErrorResponse(HttpStatusCode.UnsupportedMediaType, "Unsupported media type");
            }

            // 2.2.0.0 (2021-10-11)  For File Upload size is depending on <httpRuntime targetFramework="4.8" maxRequestLength="16384" enableVersionHeader="false" />
            try {

                var multipartFormDataStreamProvider = new UploadMultipartFormProvider(uploadPath);

                // Read the MIME multipart asynchronously 
                await Request.Content.ReadAsMultipartAsync(multipartFormDataStreamProvider);

                 localFileName = multipartFormDataStreamProvider
                    .FileData.Select(multiPartData => multiPartData.LocalFileName).FirstOrDefault();
                 fileName = FileUtilities.GetFileName(localFileName);            // 2.1.3.0 (2021-7-8)

                // 2.2.0.0 (2021-10-8)  Validate Extension
                if (!ValidateExtension(localFileName, module)) {
                    throw new Exception(string.Format(Resource.msg_msg_UploadFile_Invalid_File, fileName));
                }

              

            }
            catch (Exception ex) {
                  isOK = false;
                   return Request.CreateErrorResponse(
                            HttpStatusCode.BadRequest, 
                            RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName()));       // 2.2.0.0 (2021-9-17)
            }

            // Request Scan
            isOK = RequestVirusScan(uploadPath, fileName);                          // 2.1.4.0 (2021-8-6)

            // Safe File After Virus Scanning and check whenever this is executable file.
            if (isOK) {
                try {
                    // 2.2.0.0 (2021-10-11)  Is Execuatable
                    // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
                    string fullPath = FileUtilities.Combine(uploadPath, fileName);
                    if (CheckIfFileIsExecutable(fullPath) && CheckIfFileIsBinary(fullPath)) {
                        DeleteFile(fileName);       // 2.2.2.0 (2022-2-11)
                        throw new RapidException(string.Format(Resource.msg_msg_UploadFile_IsExecutable, fileName));
                    }

                } catch(Exception ex) {
                    isOK = false;
                    return Request.CreateErrorResponse(
                             HttpStatusCode.BadRequest,
                             RapidBaseController.ParseException(ex, RapidBaseController.GetMethodName()));       // 2.2.0.0 (2021-9-17)

                }

            }



            // Return Result
            var result = new
            {
                isOK = isOK,                                                        // 2.1.4.0 (2021-8-6)
               // localFilePath = _localFileName,
                fileName = fileName                                                 // 2.1.3.0 (2021-7-8)
            };
            return this.Request.CreateResponse(HttpStatusCode.OK, result);

        }

        // 2.2.0.0 (2021-9-30)
        partial void Customize_Post_CheckPermission(string module, ref bool perm);



        // 2.1.4.0 (2021-8-4)   Request Virus Scan on related web server local path by Command line 
        #region "RequestVirusScan"
        public bool RequestVirusScan(string local_path, string local_file)
        {
            bool ret = true;

            // Work for RELEASE MODE
#if !DEBUG
            try {
                int wait_exit_sec = 30;
                var db = new RL2_Entities();
                if (db.Scr_SystemSetting.Any(c => c.Argument == "UploadPathScanEnable" && c.ControlValue == "1")) {
                    string exec_file = db.Scr_SystemSetting.Where(c => c.Argument == "UploadPathScanToolCmd").Select(c => c.ControlValue).FirstOrDefault();
                    if (!string.IsNullOrEmpty(exec_file)) {

                        DateTime start_date = DateTime.Now;

                        exec_file = exec_file.Replace("<<path>>", local_path);

                        string url = StoredProcedure_SV.WS_URL;
                        string domain = StoredProcedure_SV.WS_DOMAIN;
                        string user = StoredProcedure_SV.WS_USER;
                        string password = StoredProcedure_SV.WS_PASSWORD;

                        string std_out = WFC_Client.ExecCmdPrompt(exec_file, null, wait_exit_sec, url, domain, user, password);


                        // Analysis Scan Result
                        string result_regex = db.Scr_SystemSetting.Where(c => c.Argument == "UploadPathScanResultRegex").Select(c => c.ControlValue).FirstOrDefault();
                        if (!string.IsNullOrEmpty(result_regex)) {
                            ret = !Regex.IsMatch(std_out, result_regex);
                        }


                        // Pause at least 100 ms
                        int timeout_ms = 100;
                        string scan_pause = db.Scr_SystemSetting.Where(c => c.Argument == "UploadPathScanPause").Select(c => c.ControlValue).FirstOrDefault();
                        if (!string.IsNullOrEmpty(scan_pause)) {
                            if (!Int32.TryParse(scan_pause, out timeout_ms)) {
                                timeout_ms = 100;
                            }
                            else {
                                if (timeout_ms < 100)
                                    timeout_ms = 100;
                            }
                        }
                        Thread.Sleep(timeout_ms);

                        DateTime end_date = DateTime.Now;

                        //Add Log into Database
                        if (!string.IsNullOrEmpty(exec_file)) {
                            exec_file = exec_file.Replace("'", "''");
                        }
                        if (!string.IsNullOrEmpty(std_out)) {
                            std_out = std_out.Replace("'", "''");
                        }

                        string sql = "INSERT INTO [UploadPathScanLog]([StartDate],[EndDate],[UploadFile],[ExecCmd],[CmdOutput]) ";
                        sql = sql + string.Format("VALUES('{0}', '{1}', '{2}', '{3}', '{4}');",
                                    start_date.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                                    end_date.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                                    local_file,
                                    exec_file,
                                    std_out);
                        db.Database.ExecuteSqlCommand(sql);


                    }
                }
            }
            catch (Exception ex) {
                Debug.WriteLine("RequestVirusScan: " + ex.Message);
            }

#endif
            return ret;

        }
        #endregion

        // 2.2.0.0 (2021-10-8)
        #region "ValidateExtension"
        public bool ValidateExtension(string fileName, string module) 
        {
            bool ret = false;

            switch (module) {
                case "policyattachment":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "ATT");
                    break;
                case "contactattachment":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "ATT");
                    break;
                case "claimattachment":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "ATT");
                    break;
                case "salesfileuploaduploadevents":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "SFU");
                    break;
                case "importreconfile":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "RECON");
                    break;
                case "ddprocess":
                    ret = RapidBaseController.ValidateUploadFileExtension(fileName, "DDA");
                    break;
            }

            Customize_ValidateExtension(fileName, module, ref ret);

            return ret;
        }

        partial void Customize_ValidateExtension(string fileName, string module, ref bool ret);
        #endregion


        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        #region "DeleteFile"
        private void DeleteFile(string file_name) 
        {
            try {
                FileUtilities.Delete(file_name);     // 2.2.2.0 (2022-2-11)
            }
            catch {

            }
        }
        #endregion


        // 2.2.0.0 (2021-10-12)
        #region "CheckIfFileIsExecutable"
        private bool CheckIfFileIsExecutable(string file)
        {
            try {
                var firstTwoBytes = new byte[2];

                using (var fileStream = File.Open(file, FileMode.Open)) {
                    fileStream.Read(firstTwoBytes, 0, 2);
                }
                return Encoding.UTF8.GetString(firstTwoBytes) == "MZ";
            }
            catch (Exception ex) {
                //handle the exception your way
            }
            return false;
        }
        #endregion

        // 2.2.0.0 (2021-10-12)
        #region "CheckIfFileIsBinary"
        private bool CheckIfFileIsBinary(string file, int requiredConsecutiveNul = 1)
        {
            const int charsToCheck = 8000;
            const char nulChar = '\0';

            int nulCount = 0;
            try {
                using (var streamReader = new StreamReader(file)) {
                    for (var i = 0; i < charsToCheck; i++) {
                        if (streamReader.EndOfStream)
                            return false;

                        if ((char)streamReader.Read() == nulChar) {
                            nulCount++;

                            if (nulCount >= requiredConsecutiveNul)
                                return true;
                        }
                        else {
                            nulCount = 0;
                        }
                    }
                }
            }
            catch {

            }


            return false;
        }
        #endregion

    }
}