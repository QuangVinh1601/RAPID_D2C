using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Web.Mvc;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;

namespace RAPID_Angular.Controllers
{
    public partial class PolicyActivityController
    {

        // 2.0.10.0 (2019-12-2)
        // 2.2.2.0  (2022-8-18)
        #region "Customize_LoadDgcInfo"
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (rs._OperatingClient.ToLower() == "bsompo") {
                    LoadDgcInfo_BSOMPO(ref dgci);
                }
                else if (rs._OperatingClient.ToLower() == "eii") {
                    LoadDgcInfo_EII(ref dgci);
                }
                else {
                    LoadDgcInfo_D2C(ref dgci);
                }
            }
           
            
        }

        static void LoadDgcInfo_D2C(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var campaign_name = dgci.Where(c => c.binding == "CampaignName").FirstOrDefault();

                int p1 = (campaign_name != null) ? campaign_name.order.Value - 1 : dgci.Count;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_ProcessedTimeStamp, binding = "ProcessedTimeStamp", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });


                var tm_code = dgci.Where(c => c.binding == "TMCode").FirstOrDefault();

                int p2 = (tm_code != null) ? tm_code.order.Value : dgci.Count;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_TSRName, binding = "TSRName", width = "250", readOnly = "true" });

                p2 = p2 + 1;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorCode, binding = "SupervisorCode", width = "250", readOnly = "true" });

                p2 = p2 + 1;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorName, binding = "SupervisorName", width = "250", readOnly = "true" });


                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }

        // 2.2.2.0 (2022-8-18)
        static void LoadDgcInfo_EII(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var campaign_name = dgci.Where(c => c.binding == "CampaignName").FirstOrDefault();

                int p1 = (campaign_name != null) ? campaign_name.order.Value - 1 : dgci.Count;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_ProcessedTimeStamp, binding = "ProcessedTimeStamp", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });


                var tm_code = dgci.Where(c => c.binding == "TMCode").FirstOrDefault();

                int p2 = (tm_code != null) ? tm_code.order.Value : dgci.Count;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SalesSource, binding = "SalesSource", width = "250", readOnly = "true" });

                p2++;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_TSRName, binding = "TSRName", width = "250", readOnly = "true" });

                p2++;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorCode, binding = "SupervisorCode", width = "250", readOnly = "true" });

                p2++;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorName, binding = "SupervisorName", width = "250", readOnly = "true" });

                
               

                

                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i++;
                }
            }
        }


        static  void LoadDgcInfo_BSOMPO(ref List<dgcInfo> dgci)
        {
            if (dgci != null) {

                var campaign_name = dgci.Where(c => c.binding == "CampaignName").FirstOrDefault();

                int p1 = (campaign_name != null) ? campaign_name.order.Value - 1 : dgci.Count;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_ProcessedTimeStamp, binding = "ProcessedTimeStamp", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                p1 = p1 + 1;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Sent_Id, binding = "WS_SMS_Sent_Id", width = "150", readOnly = "true" });

                //p1 = p1 + 1;
                //dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Sent_Result, binding = "WS_SMS_Sent_Result", width = "150", readOnly = "true" });

                //p1 = p1 + 1;
                //dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Return_Process_Date, binding = "WS_SMS_Return_Process_Date", width = "150", readOnly = "true", datatype = "Date", format = ValueFormat.LongDate });

                p1 = p1 + 1;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Return_Status, binding = "WS_SMS_Return_Status", width = "150", readOnly = "true" });

                p1 = p1 + 1;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Return_Result, binding = "WS_SMS_Return_Result", width = "150", readOnly = "true" });

                p1 = p1 + 1;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Return_Attempt, binding = "WS_SMS_Return_Attempt", width = "150", readOnly = "true" });


                p1 = p1 + 1;
                dgci.Insert(p1, new dgcInfo { order = p1, header = Resource.dgc_WS_SMS_Message, binding = "MailMergeMessage", width = "400", readOnly = "true" });


                int i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }


                var tm_code = dgci.Where(c => c.binding == "TMCode").FirstOrDefault();

                int p2 = (tm_code != null) ? tm_code.order.Value : dgci.Count;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_TSRName, binding = "TSRName", width = "250", readOnly = "true" });

                p2 = p2 + 1;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorCode, binding = "SupervisorCode", width = "250", readOnly = "true" });

                p2 = p2 + 1;
                dgci.Insert(p2, new dgcInfo { order = p2, header = Resource.dgc_SupervisorName, binding = "SupervisorName", width = "250", readOnly = "true" });


                i = 0;
                foreach (dgcInfo r in dgci) {
                    r.order = i;
                    i = i + 1;
                }
            }
        }
        #endregion

        // 2.0.10.0 (2019-12-2)
        #region "GetData_BSOMPO"
        [ValidateFormToken]
        public ActionResult GetData_BSOMPO(int policyId)
        {
            var db = new RL2_Entities();
            string sql = string.Format("select * from r2_Scr_PolicyActivity where PolicyId = {0} order by Created desc", policyId);
            var lst = db.Database.SqlQuery<PolicyActivityResult_BSOMPO>(sql).ToList();
            DoEncryptTextFieldList(lst);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            return new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };

        }

        // 2.2.2.0 (2022-8-18)
        public partial class PolicyActivityResult_BSOMPO
        {
            public int? ActivityId { get; set; }
            public int? PolicyId { get; set; }
            public DateTime? Created { get; set; }
            public string ActivityType { get; set; }
            public string FieldName { get; set; }
            public string OldValue { get; set; }
            public string NewValue { get; set; }
            public DateTime? ExchangeDate { get; set; }
            public string Description { get; set; }
            public double? CurrentPremium { get; set; }
            public string CampaignName { get; set; }
            public string TMCode { get; set; }
            public DateTime? Updated { get; set; }
            public string UpdatedBy { get; set; }
            public string TSRName { get; set; }
            public DateTime? ProcessedTimeStamp { get; set; }
            public string SupervisorCode { get; set; }
            public string SupervisorName { get; set; }
            public string WS_SMS_Sent_Id { get; set; }
            public string WS_SMS_Sent_Result { get; set; }
            public DateTime? WS_SMS_Return_Process_Date { get; set; }
            public string WS_SMS_Return_Status { get; set; }
            public string WS_SMS_Return_Result { get; set; }
            public int? WS_SMS_Return_Attempt { get; set; }
            public string MailMergeMessage { get; set; }

        }
        #endregion

        // 2.2.2.0 (2022-08-18)
        #region "GetData_EII"
        [ValidateFormToken]
        public ActionResult GetData_EII(int policyId)
        {
            var db = new RL2_Entities();
            string sql = string.Format("select * from r2_Scr_PolicyActivity where PolicyId = {0} order by Created desc", policyId);
            var lst = db.Database.SqlQuery<PolicyActivityResult_EII>(sql).ToList();
            DoEncryptTextFieldList(lst);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            return new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };

        }

        // 2.2.2.0 (2022-8-18)
        public partial class PolicyActivityResult_EII
        {
            public int? ActivityId { get; set; }
            public int? PolicyId { get; set; }
            public DateTime? Created { get; set; }
            public string ActivityType { get; set; }
            public string FieldName { get; set; }
            public string OldValue { get; set; }
            public string NewValue { get; set; }
            public DateTime? ExchangeDate { get; set; }
            public string Description { get; set; }
            public double? CurrentPremium { get; set; }
            public string CampaignName { get; set; }
            public string TMCode { get; set; }
            public DateTime? Updated { get; set; }
            public string UpdatedBy { get; set; }
            public string TSRName { get; set; }
            public DateTime? ProcessedTimeStamp { get; set; }
            public string SupervisorCode { get; set; }
            public string SupervisorName { get; set; }

            // ---------------------------------------------------------
            public string SalesSource { get; set; }
            
            //public string WS_SMS_Sent_Id { get; set; }
            //public string WS_SMS_Sent_Result { get; set; }
            //public DateTime? WS_SMS_Return_Process_Date { get; set; }
            //public string WS_SMS_Return_Status { get; set; }
            //public string WS_SMS_Return_Result { get; set; }
            //public int? WS_SMS_Return_Attempt { get; set; }
            //public string MailMergeMessage { get; set; }

        }
        #endregion

    }
}