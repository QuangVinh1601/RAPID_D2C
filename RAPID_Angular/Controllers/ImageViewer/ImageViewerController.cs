using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RAPID_Angular.Helper;
using System.Data.SqlClient;

namespace RAPID_Angular.Controllers
{
    [NoCache]
    public class ImageViewerController : RapidBaseController
    {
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
                }
                else {
                    err_msg = jwt.err_msg;
                }

            }
            catch (Exception ex) {
                err_msg = ParseException(ex, GetMethodName());
            }

            if (!string.IsNullOrEmpty(err_msg)) {
                return new HttpStatusCodeResult(403, err_msg);  // Forbidden
            }
            else {
                try {
                    if (id.HasValue) {
                        LoadImage(id.Value, perm_name);
                    }
                    return View();
                } catch {
                    return new HttpStatusCodeResult(503);  // Unavailable
                }
            }

        }

        
        private void LoadImage(int id, string perm_name) 
        {
            switch (perm_name) {
                case Permission.Policy_ID_Image:
                    LoadPolicyDocumentImage(id);
                    break;
            }

        }
        
        // 2.2.1.0 (2021-10-13)   VeraCode Fix:  SQL Injection
        // Load Image from PolicyDocumentImage table
        private void LoadPolicyDocumentImage(int id) 
        {
            string sql = "select top 1 Id, FileName, DocumentImage from PolicyDocumentImage where Id = @id";
            
            var db = new RL2_Entities();
            string image = "";
            var data = db.Database.SqlQuery<LoadImageResult>(sql, new SqlParameter("@id", id)).FirstOrDefault();
            if (data != null) {

                string extension = Path.GetExtension(data.FileName);
                if (!string.IsNullOrEmpty(extension)) {
                    extension = extension.ToLower();
                }

                string mime = "";
                switch (extension) {
                    case ".jpeg":
                    case ".jpg":
                        mime = "image/jpeg";
                        break;
                    case ".gif":
                        mime = "image/gif";
                        break;
                    case ".png":
                        mime = "image/png";
                        break;
                }


                image = "data:" + mime + ";base64," + Convert.ToBase64String(data.DocumentImage);

                ViewBag.ImageSrc = image;
                ViewBag.ImageTitle = data.FileName;
            }

        }

     

    }
}