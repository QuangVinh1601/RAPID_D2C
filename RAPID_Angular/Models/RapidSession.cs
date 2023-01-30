
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Web;
using RAPID_Angular.Helper;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;

namespace RAPID_Angular.Models
{
    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    public partial class RapidSession
    {
        public int PAGESIZE { get; set; } = 50;
 
        public long _MaxUploadFileSize { get; set; }                // 2.0.8.0 (2019-7-11)
  
        public int? _UserId { get; set; }                           // Change to int?
        public int _SessionId { get; set; }
        [StringLength(250)]
        public string _UserName { get; set; }
        [StringLength(500)]
        public string _LoginName { get; set; }                         // 1.5.0.0 (2018-2-12)

        [StringLength(500)]
        public string _DefaultForms { get; set; }
        [StringLength(2500)]
        public string _ProjName { get; set; }
        [StringLength(500)]
        public string _OperatingClient { get; set; }                 // 1.4.0.301 (2016-4-12)


        // For Attachment File (Encrypt and Decrypt)
        [StringLength(5000)]
        public string _Salt { get; set; }
        [StringLength(5000)]
        public string _Password { get; set; }

        public bool _PasswordChangeReminder { get; set; } = true;
        public bool _FirstLogon { get; set; } = false;
        public bool _Administrator { get; set; } = false;
        public bool _AltProvider { get; set; } = false;

        public bool _PasswordNeverExpire { get; set; } = false;                     // 1.3.3.247 (2016-1-4)
        public bool _BlockAccess { get; set; } = false;                             // 1.3.3.247 (2016-1-4)
        public bool _PasswordExpired { get; set; } = false;                         // 1.3.3.247 (2016-1-5)
        public bool _PasswordReset { get; set; } = false;                           // 1.3.3.247 (2016-1-7)
        public bool _RoleBased { get; set; } = false;                               // 1.4.1.310 (2016-6-2)
        public bool _ExcludePasswordMinAge { get; set; } = false;                   // 1.4.1.332 (2017-4-18) 
        public bool _EnforcePasswordChange { get; set; } = false;                   // 1.9.3.0   (2018-5-29)

        [StringLength(2500)]
        public string _Function { get; set; }                                       // 1.4.1.320 (2016-12-14)
        
        [StringLength(2500)]
        public string _Department { get; set; }                                     // 1.4.1.320 (2016-12-14)

        public DateTime? _LastPasswordChangedDate { get; set; }
        
        public DateTime? _Expiration { get; set; }

        public AuthenticationMode _AuthMode { get; set; } = AuthenticationMode.Forms_ADMember;

        public UserProfile _UserProfile { get; set; }

        public int? _ProfileId { get; set; }                                        // New for Rapid 2.0

        public bool _IsCheckScheduledJob { get; set; }                              // New for Rapid 2.0 

        public List<Entity_DataAccessStatus> _enDAS { get; set; } = new List<Entity_DataAccessStatus>();
        
        public int? _Time_HourStep { get; set; } = 1;                               // New for Rapid 2.0
        
        public int? _Time_MinStep { get; set; } = 5;                                // New for Rapid 2.0

        public bool _PasswordChangeReminderPrompted { get; set; } = false;          // 1.9.3.0 (2018-5-29)

        // Encryption Field Flag
        public bool _Is_Encrypt_AccountNum { get; set; } = false;                   // 2.0.4.0 (2019-1-10)

        // Json Web Token Secret (or using for pass_code)
        [StringLength(5000)]
        public string _JWT_Secret { get; set; }                                    // 2.1.0.0 (2020-9-8)
        
        [StringLength(5000)]
        public string _PassPhrase { get; set; }                                     // 2.1.5.0 (2021-9-2)

        public int? _AccessLevel { get; set; }                                      // 2.2.4.0 (2023-1-6)
    }


    // Entity  Access Status
    public partial class Entity_DataAccessStatus
    {
        public Entities Entity { get; set; }
        public FetchDataModes FetchDataMode { get; set; }
        public List<SearchParameter> SearchParameters { get; set; } = new List<SearchParameter>();
    }


}