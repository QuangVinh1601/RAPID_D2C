using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using RAPID_Angular.Helper;

// 
namespace RAPID_Angular.Models
{

    #region "UserProfile"
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/ResponderLite2")]
    public partial class UserProfile
    {

        public UserProfile()
        {
            Records = new List<ProfileRecord>();
            OperationMode = CRUD.Create;                // New One;
        }

        [DataMember()]
        public CRUD OperationMode { get; set; }         // Create : New One; Update: existing one;
        [DataMember()]
        public List<ProfileRecord> Records { get; set; }

    }
    #endregion

    #region "ProfileRecord"
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/ResponderLite2")]
    public partial class ProfileRecord
    {
        public ProfileRecord(string form, string ctrl, string fld, string val)
        {
            EditForm = form;
            Control = ctrl;
            Field = fld;
            Value = val;
        }

        [DataMember()]
        public string EditForm { get; set; }
        [DataMember()]
        public string Control { get; set; }
        [DataMember()]
        public string Field { get; set; }
        [DataMember()]
        public string Value { get; set; }

    }
    #endregion

    // Hit Count Class
    #region "HitCount"
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/ResponderLite2")]
    public partial  class HitCount
    {
        public HitCount()
        {
            Items = new List<HitCountRecord>();
        }

        [DataMember()]
        public List<HitCountRecord> Items { get; set; }

    }
    #endregion

    // Hit Count Record 
    #region "Hit Count Record"
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/ResponderLite2")]
    public partial class HitCountRecord
    {
        public HitCountRecord(string fld)
        {
            Field = fld;
            Records = new List<HitCountPerWeek>();
        }

        [DataMember()]
        public string Field { get; set; }
        [DataMember()]
        public List<HitCountPerWeek> Records { get; set; }


        public int GetCount()
        {
            int countnum = 0;
            if (Records.Count() > 0) {
                countnum = (from c in Records orderby c.YearNo descending, c.WeekNo descending select c.Count).Take(5).Sum();
            }
            return countnum;
        }

        public static int GetWeekOfYear(System.Nullable<DateTime> dt = null)
        {
            if (dt.HasValue == false) {
                dt = System.DateTime.Now;
            }
            CultureInfo cul = new CultureInfo("no");
            System.Globalization.Calendar cal = cul.Calendar;
            int weekNo = cal.GetWeekOfYear(dt.Value, cul.DateTimeFormat.CalendarWeekRule, cul.DateTimeFormat.FirstDayOfWeek);
            return weekNo;
        }

        public static int GetYear(System.Nullable<DateTime> dt = null)
        {
            if (dt.HasValue == false) {
                dt = System.DateTime.Today;
            }
            var cul = new CultureInfo("en-US");
            int yr = Convert.ToInt32(dt.Value.ToString("yyyy", cul));
            int week = GetWeekOfYear(dt);
            int mth = dt.Value.Month;
            if (week >= 52 & mth == 1) {
                yr = yr - 1;
            }
            return yr;
        }

    }
    #endregion

    // Hit Count Per Week
    #region "HitCountPerWeek"
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/ResponderLite2")]
    public partial class HitCountPerWeek
    {
        public HitCountPerWeek(int year, int week, int cnt)
        {
            YearNo = year;
            WeekNo = week;
            Count = cnt;
        }

        [DataMember()]
        public int YearNo { get; set; }
        [DataMember()]
        public int WeekNo { get; set; }
        [DataMember()]
        public int Count { get; set; }

    }
    #endregion

    // Hit Count Result
    #region "Hit Count Result"
    public partial class HitCountResult
    {
        public HitCountResult(string f, int gc)
        {
            Field = f;
            GetCount = gc;
        }
        public string Field { get; set; }
        public int GetCount { get; set; }
    }
    #endregion

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "SaveDgcOrderModel"
    public partial class SaveDgcOrderModel
    {
        public IEnumerable<dgcInfo> dgci { get; set; }

        [StringLength(2550)]
        public string form_name { get; set; }
    }
    #endregion

    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    #region "SaveDgcWidthModel"
    public partial class SaveDgcWidthModel
    {
        public dgcInfo dgc { get; set; }

        [StringLength(2550)]
        public string form_name { get; set; }
    }
    #endregion

}