using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading;
using RAPID_Angular.Models;

// Convert .NET value format for AngularJS
// Reference: https://docs.angularjs.org/api/ng/filter/date
// Reference: http://www1.cs.columbia.edu/~lok/csharp/refdocs/System.Globalization/types/DateTimeFormatInfo.html
namespace RAPID_Angular.Helper
{
    public class ValueFormat
    {
        // .NET Date Format Character "d"
        static public string AngularShortDate {
            get {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return dtf.ShortDatePattern;
            }
        }

        // .NET Date Format Character "G"
        static public string AngularLongDate {
            get {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return dtf.ShortDatePattern + " " + dtf.LongTimePattern.Replace("tt", "a");
            }
        }

        static public string AngularMeridian {
            get
            {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return  (dtf.LongTimePattern.Contains("tt")) ? "true" : "false";
            }
        }

        static public string AngularTimePickerFormat
        {
            get
            {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return (dtf.LongTimePattern.Contains("tt")) ? "hh:mm a" : "HH:mm";
            }
        }

        static public string AngularTimePickerHourStep
        {
            get {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                return rs._Time_HourStep.ToString();
            }
        }

        static public string AngularTimePickerMinStep
        {
            get
            {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                return rs._Time_MinStep.ToString();
            }
        }



        static public string AngularCurrency {
            get {
                return "\"\" :  2";                 // Not Currency sign and 2 decimal ?
            }
        }

        static public string AngularCurrency_4_Decml
        {
            get
            {
                return "\"\" :  4";               
            }
        }

        static public string TimeZone {
            get {
                 return DateTime.Now.ToString("zzz");
            }
        }

        static public string CardExpiryDate {
            get {
                return "MM/yyyy";
            }
        }

        // 2.0.5.0 (2019-1-30)
        static public string CardExpiryDate_Delimiter {
            get
            {
                return "/";
            }
        }

        // 2.0.5.0 (2019-1-30)
        static public int CardExpiryDate_Month_Pos {
            get
            {
                return 0;
            }
        }

        // 2.0.5.0 (2019-1-30)
        static public int CardExpiryDate_Year_Pos
        {
            get
            {
                return 1;
            }
        }


        static public string ShortDate
        {
            get
            {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return dtf.ShortDatePattern;
            }
        }

        static public string LongDate
        {
            get
            {
                var dtf = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
                return dtf.ShortDatePattern + " " + dtf.LongTimePattern;
            }
        }
    }

}