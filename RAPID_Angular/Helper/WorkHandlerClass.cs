using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using System.Web;

// 1.4.0.302 (2016-5-20)  This is wrapped classes for Work Handler 
namespace RAPID_Angular.Helper
{

    #region "WorkParameters Class"
    public class WorkParameters<T>
    {
        public Guid procid;
        public T par;
    }
    #endregion

    #region "Work Session Class"
    public class WorkSession
    {
        public Guid proc_id;
        public Thread wt;
        public WorkInformation wi;

        public WorkSession(Guid pid, Thread pwt, WorkInformation pwi)
        {
            proc_id = pid;
            wt = pwt;
            wi = pwi;
            wi.proc_task_name = wt.Name;    // 1.3.3.247 (2016-2-23) Update proc_task_name here.
        }
    }
    #endregion

    // Data Serialization Class which is for WCF Service Implementation
    #region "PROC_STATUS"
    public enum PROC_STATUS
    {
        Created = 0,
        InProgress = 1,
        Completed = 2,
        CompletedWithError = 3
    }
    #endregion

    // Data Serialization Class which is for WCF Service Implementation
    #region "WorkInformation Class

    // 1.3.3.247 (2016-2-23)    Rename proc_created as proc_created_date 
    // 1.3.3.247 (2016-2-23)    Add proc_query_date and proc_task_name
    // 1.4.0.302 (2016-5-20)    Change variable to properties
    //                          Same Data Structure as WFC_WindowsServices
    // 1.5.0.0   (2018-1-25)
    public class WorkInformation
    {
        public Guid proc_id { get; set; }
        public string proc_task_name { get; set; }                   // 1.3.3.247 (2016-2-23)
        public string proc_description { get; set; }                 // 1.4.0.302 (2016-5-20)
        public string proc_parameters { get; set; }                  // 1.4.0.302 (2016-5-20)
        public DateTime? proc_created_date { get; set; }             // 1.4.0.302 (2016-5-20)  Change to Nullable
        public DateTime? proc_query_date { get; set; }               // 1.4.0.302 (2016-5-20)  Change to Nullable
        public DateTime? proc_completed_date { get; set; }           // 1.4.0.302 (2016-5-20)  New Added
        public PROC_STATUS proc_status { get; set; }	             // 0: created, 1: in progress, 2: Completed, 3: Completed (with error)
        public string proc_result { get; set; }                      // 1.4.0.302 (2016-5-20)  Rename from proc_errmsg to proc_result
        public int db_user_id { get; set; }                          // 1.3.3.247 (2016-2-23)  UserId
        public int db_proclog_id { get; set; }
        public int proc_current_record { get; set; }                // 1.4.0.302 (2016-5-20)   New Added
        public int proc_total_record { get; set; }                  // 1.4.0.302 (2016-5-20)   New Added
        public string sql_connection_string { get; set; }           // 1.4.0.302 (2016-5-20)   New Added
        public ProcessLog db_proc_logs { get; set; }
        //public string output_file { get; set; }                     // 1.5.0.0 (2018-1-25)     New Added

        public WorkInformation(Guid p_id, int db_pl_id = -1, int db_u_id = -1, string sql_connstr = "")
        {
            proc_id = p_id;
            proc_created_date = DateTime.Now;       // 1.3.3.247 (2016-2-23)  Renamed as proc_created_date
            proc_query_date = DateTime.Now;         // 1.3.3.247 (2016-2-23)  New Field for recording datetime which the client query proc status.
            proc_status = PROC_STATUS.Created;
            proc_result = string.Empty;
            db_proclog_id = db_pl_id;
            db_proc_logs = null;
            db_user_id = db_u_id;                   // 1.3.3.247 (2016-2-23)  Add UserId
            sql_connection_string = sql_connstr;    // 1.4.0.302 (2016-5-20)  New Added
            proc_current_record = 0;                // 1.4.0.302 (2016-5-20)
            proc_total_record = 0;
        }
    }

    #endregion

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation(CWE ID 1174)
    // Data Serialization Class which is for WCF Service Implementation
    // RaPID ProcessLog Table 
    #region "Process Log Class"
    public class ProcessLog
    {
        public int? ProcessLogId { get; set; }
        public int? ProcessType { get; set; }
        public int? ProcessStatus { get; set; }
        public DateTime? ProcessStart { get; set; }
        public DateTime? ProcessEnd { get; set; }
        public DateTime? BillPeriod { get; set; }
        public DateTime? PostDate { get; set; }
        [StringLength(2500)]                                   
        public string Parameters { get; set; }
        [StringLength(2500)]                                   
        public string ProcessPath { get; set; }
        [StringLength(100000)]
        public string ProcessDescription { get; set; }
        public int? ProcessingMethod { get; set; }
        public int? CurrentRecords { get; set; }
        public int? TotalRecords { get; set; }
        public int? CurFile { get; set; }
        public int? TotalFile { get; set; }
        public int? SuccessRecords { get; set; }
        public int? FailRecords { get; set; }
        public DateTime? Created { get; set; }
        public int? CreatedBy { get; set; }
        public bool? Pending { get; set; }
        public int? FirstTimeBilling { get; set; }
        public int? FirstTimeBilling_Rebill { get; set; }
        public int? SubSeqBilling { get; set; }
        public int? SubSeqBilling_Rebill { get; set; }
        public int? DebitAdj { get; set; }
        public int? CreditAdj { get; set; }
        public int? Reins_Debit { get; set; }
        public int? Tabarru_Debit { get; set; }
        public int? Tabarru_Credit { get; set; }
        public bool? AllMethods { get; set; }


        // 1.4.0.302 (2016-5-20)    Move here
        // 2.2.1.0   (2021-10-13)   VeraCode:  SQL Injection
        #region "Get ProcessLog"
        public void GetProcessLog(int ProcessLogId, string sql_connection_string)
        {
            try {
                SqlConnection conn = new SqlConnection(sql_connection_string);
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from ProcessLog where ProcessLogId = @ProcessLogId";        // 2.2.1.0 (2021-10-13)
                cmd.Parameters.Add("@ProcessLogId", SqlDbType.Int).Value = ProcessLogId;                // 2.2.1.0 (2021-10-13)
                cmd.Connection = conn;
                SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                if (rdr.Read()) {

                    // Mapping SQL Result into related field of ProcessLog Class
                    foreach (PropertyInfo pi in this.GetType().GetProperties()) {

                        string type_name = string.Empty;
                        bool isNullable = false;
                        string field_name = pi.Name;
                        Type pt = pi.PropertyType;
                        if (pt.IsGenericType && pt.GetGenericTypeDefinition() == typeof(Nullable<>)) {
                            isNullable = true;
                            Type u_pt = Nullable.GetUnderlyingType(pt);
                            type_name = u_pt.Name;
                        } else {
                            type_name = pt.Name;
                        }

                     //   Debug.WriteLine("Name: " + field_name + "; Type: " + type_name + "; Nullable: " + isNullable.ToString());

                        // Set Value for non-null and the field exist.
                        int index = -1;
                        try {
                            index = rdr.GetOrdinal(field_name);
                        }
                        catch (IndexOutOfRangeException ex) {
                            Debug.WriteLine("GetProcessLog(): Field: " + ex.Message + " not exists.");
                        }

                        if (index != -1) {
                            if (!rdr.IsDBNull(index)) {
                                switch (type_name) {
                                    case "String":
                                        pi.SetValue(this, System.Convert.ToString(rdr[field_name]), null);
                                        break;
                                    case "Int32":
                                        pi.SetValue(this, System.Convert.ToInt32(rdr[field_name]), null);
                                        break;
                                    case "Boolean":
                                        pi.SetValue(this, System.Convert.ToBoolean(rdr[field_name]), null);
                                        break;
                                    case "DateTime":
                                        pi.SetValue(this, System.Convert.ToDateTime(rdr[field_name]), null);
                                        break;
                                }
                            }
                        }
                    }

                }
                conn.Close();
                conn.Dispose();     // 2016-5-18
            }
            catch (Exception ex) {
                Debug.WriteLine("GetProcessLog(): " + ex.Message);

            }
        }

        #endregion
    }
    #endregion

   
}