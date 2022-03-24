using Newtonsoft.Json;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    // 2.1.0.0 (2020-9-8)   Add JsonProperty
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class ExportFileData
    {
        [JsonProperty("file_name")]
        [StringLength(2550)]
        public string file_name { get; set; }

        [JsonProperty("archive_file_name")]
        [StringLength(2550)]
        public string archive_file_name { get; set; } = null;

        [JsonProperty("size")]
        public int? size { get; set; }

        [JsonProperty("file_type")]
        [StringLength(2550)]
        public string file_type { get; set; } = null;

        [JsonProperty("desc")]
        [StringLength(10000)]
        public string desc { get; set; } = null;

        [JsonProperty("path_arg")]
        [StringLength(2550)]
        public string path_arg { get; set; }


        #region "ParseExportFileInfo"
        // For example, desc = "SLMIARF_160118.TXT,32,DDA Text;"
        static public List<ExportFileData> ParseExportFileInfo(string desc, string path_arg)
        {
            var lst = new List<ExportFileData>();
            try {
                if (!string.IsNullOrEmpty(desc)) {
                    char[] det1 = { ';' };
                    string[] strCriteria = desc.Split(det1);
                    foreach (string sc in strCriteria) {
                        if (string.IsNullOrEmpty(sc) == false) {
                            char[] det2 = { ',' };
                            string[] strArgument = sc.Split(det2);
                            if (!string.IsNullOrEmpty(strArgument[0]) &&
                                !string.IsNullOrEmpty(strArgument[1]) &&
                                !string.IsNullOrEmpty(strArgument[2])) {
                                int size = Convert.ToInt32(strArgument[1]);
                                lst.Add(new ExportFileData
                                {
                                    file_name = strArgument[0],
                                    size = size,
                                    file_type = strArgument[2],
                                    desc = string.Format(Resource.msg_msg_DownloadBillFiles_Info, strArgument[2], size),
                                    path_arg = path_arg
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) {
                Debug.WriteLine("ParseExportFileInfo: " + ex.Message);
            }
            return lst;
        }
        #endregion
    }

    public partial class ExportFileInfo
    {
        public string title { get; set; }
        public string content { get; set; }
        public IEnumerable<ExportFileData> files { get; set; }
        public string no_click_reminder { get; set; }
    }



    public partial class ServerFileInfo
    {
        public int id { get; set; }
        public string file_name { get; set; }
        public long length { get; set; } = 0;
        public DateTime date_created { get; set; }
        public DateTime date_modified { get; set; }
        public string path_arg { get; set; }
        public bool selected { get; set; } = false;

        // Covert length to Text Format
        public string file_size {
            get {
                int KILOBYTES = 1024;
                int MEGABYTES = 1024 * 1024;

                string ret = "0";
                double s = 0.0;
                string u = string.Empty;

                int filesize = System.Convert.ToInt32(this.length);
                if (filesize <= KILOBYTES) {
                    s = (double)filesize;
                    u = Resource.unit_byte;
                }
                else if (filesize > KILOBYTES & filesize <= MEGABYTES) {
                    s = (double)filesize / (double)KILOBYTES;
                    u = Resource.unit_KB;
                }
                else if (filesize > MEGABYTES) {
                    s = (double)filesize / (double)MEGABYTES;
                    u = Resource.unit_MB;
                }
                if (u != Resource.unit_byte) {
                    ret = string.Format("{0:#,###.00} {1}", s, u);
                }
                else {
                    if (s > 0) {
                        ret = string.Format("{0:#,###} {1}", s, u);
                    }
                    else {
                        ret = string.Format("0 {0}", u);
                    }
                }

                return ret;
            }
        }

    }


}