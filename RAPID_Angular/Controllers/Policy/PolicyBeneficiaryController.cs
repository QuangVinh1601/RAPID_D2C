using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Text;
using System.Reflection;
using System.Data.Entity;
using System.Net;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Policy, form_name2 = Permission.Policy_Beneficiary)]
    public partial class PolicyBeneficiaryController : RapidBaseController
    {
        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? policyId)
        {
            try {

                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                ContentResult result = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_PolicyBeneficiary> query = new ObjectQuery<Scr_PolicyBeneficiary>("RL2_Entities.Scr_PolicyBeneficiary", objContext);
                        IOrderedQueryable<Scr_PolicyBeneficiary> ioq = query.Where(c => c.PolicyId == policyId).OrderBy(c => c.TerminationDate).ThenBy(c => c.BeneficiaryType).ThenBy(c => c.BeneficiaryTypeId);

                        result = GetQuerySubData(ioq);

                        // Close Symmetric Key
                        CloseSymKeyPAN(db);
                    }
                }

                return result;
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

      
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_BeneficiaryType, binding="BeneficiaryType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_BeneficiaryRelationship, binding="BeneficiaryRelationship", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Name, binding="BeneficiaryName", width="300", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Percentage, binding="Percentage", width="150", readOnly="true" , datatype="Number", format="n2" },

                // SLM: these 3 field will be removed from SLM version
                new dgcInfo { order=5, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="150", readOnly="true" , datatype="Number", format="n2" },
                new dgcInfo { order=6, header=Resource.dgc_AlternativeID, binding="AlternativeId", width="150", readOnly="true" , datatype="Number", format="n2" },
                new dgcInfo { order=7, header=Resource.dgc_BirthDate, binding="BirthDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},

                new dgcInfo { order=8, header=Resource.dgc_InceptionAge, binding="Age", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_InceptionDate, binding="InceptionDate", width="150", readOnly="true"  , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=10, header=Resource.dgc_TerminationDate, binding="TerminationDate", width="150", readOnly="true"  , datatype="Date", format=ValueFormat.ShortDate },
                new dgcInfo { order=11, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=12, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);

            // Fields that may use Hyperlink
            if (SessionManager.CheckPermission(Permission.Contact)) {
                var col = dgci.Where(c => c.binding == "BeneficiaryName").FirstOrDefault();
                if (col != null) {
                    col.href = true;
                }
            }

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Policy_Beneficiary;
            SetDgcOrder_Width(ref dgci, edit_form);

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Policy_Beneficiary);
            if (perm != null) {
                var lv = new LOV_Entities();
                if (!lv.LOV_SystemConfiguration.Any(c => c.Argument == "Beneficiary_GroupUpdate" && c.ControlValue == "1")) {
                    // Add New 
                    cxtMenus.Add(new cxtMenu()
                    {
                        header = Resource.popup_menuAddNew,
                        action = "addnew",
                        isAllow = perm.Add.Value
                    });
                    // Edit
                    cxtMenus.Add(new cxtMenu()
                    {
                        header = Resource.popup_menuEdit,
                        action = "edit",
                        isAllow = perm.Edit.Value
                    });
                    //// Seperator
                    //cxtMenus.Add(new cxtMenu() { isSeperator = true });
                    //// Delete
                    //cxtMenus.Add(new cxtMenu()
                    //{
                    //    header = Resource.popup_menuDelete,
                    //    action = "delete",
                    //    isAllow = perm.Delete.Value
                    //});
                } else {
                    // Group Edit Mode
                    cxtMenus.Add(new cxtMenu()
                    {
                        header = Resource.popup_menuModifyBeneficiary,
                        action = "addnew",
                        isAllow = perm.Add.Value & perm.Edit.Value
                    });
                }
            }
            return cxtMenus;
        }
        #endregion

        #region"LoadDgcInfo_Grp"
        static public List<dgcInfo> LoadDgcInfo_Grp()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_BeneficiaryType, binding="BeneficiaryType", width="150", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_BeneficiaryRelationship, binding="BeneficiaryRelationship", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_Name, binding="BeneficiaryName", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Percentage, binding="Percentage", width="150", readOnly="true" , datatype="Number", format="n2" },
                new dgcInfo { order=5, header=Resource.dgc_InceptionAge, binding="Age", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_InceptionDate, binding="InceptionDate", width="150", readOnly="true"  , datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=7, header=Resource.dgc_BirthDate, binding="BirthDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=8, header=Resource.dgc_IntegrationID, binding="IntegrationId", width="125", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_Address, binding="Address", width=null, readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_AlternativeID, binding="AlternativeId", width=null, readOnly="true" }
            };

            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }


        #endregion

        #region "BeneficiaryData"
        public partial class BeneficiaryData
        {
            public int? PolicyId { get; set;}
            public int? ContactId { get; set; }
            public string IntegrationId { get; set; }
            public string AlternativeId { get; set; }
            public string Address { get; set; }
            public DateTime? BirthDate { get; set; }
            public int? BeneficiaryTypeId { get; set; }
            public int? BeneficiaryRelationshipId { get; set; }
            public string BeneficiaryName { get; set; }
            public string BeneficiaryType { get; set; }
            public string BeneficiaryRelationship { get; set; }
            public int? Age { get; set; }
            public double Percentage { get; set; } = 0.0;
            public DateTime? InceptionDate { get; set; }
            public DateTime? TerminationDate { get; set; }
            public string CreatedBy { get; set; }
            public string UpdatedBy { get; set; }


        }
        #endregion

        #region "Beneficiary_Count"
        public class Beneficiary_Count
        {
            public int ContactId { get; set; }
            public string BeneficiaryName { get; set; }
            public string BeneficiaryType { get; set; }              // 1.4.1.343 (2017-10-3)
            public int Id_Count { get; set; }
        }
        #endregion

        #region "BenefitPercentage"
        public class BenefitPercentage
        {
            public string BeneficiaryType { get; set; }
            public double TotalPercentage { get; set; }
        }
        #endregion
     
        #region "Validation Rule"
        private bool ValidateRecord(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            // Check Beneficiary Name firstly
            if (lst.Where(c => string.IsNullOrEmpty(c.BeneficiaryName)).Count() > 0) {
                strErr.AppendLine(Resource.msg_msg_NullBeneficiaryName);
                ret = false;
            }
            else {
                foreach (Scr_PolicyBeneficiary r in lst) {
                    // Beneficiary Type
                    if (string.IsNullOrEmpty(r.BeneficiaryType)) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_Nominee, r.BeneficiaryName) + Resource.msg_msg_NullBeneficiaryType);
                        ret = false;
                    }

                    // Beneficiary Relationship
                    if (string.IsNullOrEmpty(r.BeneficiaryRelationship)) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_Nominee, r.BeneficiaryName) + Resource.msg_msg_NullBeneficiaryRelationship);
                        ret = false;
                    }

                    // 1.9.2.0 (2018-5-11)
                    // If Termination Date exist, it should be greater than Inception date
                    if (r.TerminationDate.HasValue && r.InceptionDate.HasValue) {
                        if (r.InceptionDate > r.TerminationDate) {
                            strErr.AppendLine(string.Format(Resource.msg_msg_Beneficiary_Nominee, r.BeneficiaryName) + Resource.msg_msg_InceptionDateNotGreaterThanTerminationDate);
                            ret = false;
                        }
                    }

                }

                Customize_ValidateRecord(lst, options, ref strErr, ref ret);
            }

            return ret;
        }

        partial void Customize_ValidateRecord(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode = CRUD.Update);

        // Declare as partial method, this is because this part is very different project from project.
        partial void ValidatePercentage(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options, ref StringBuilder strErr, ref bool ret, CRUD operation_mode = CRUD.Update);

        // Declare as partial method, this is because this part is very different project from project.
        // After validation without error, this part is to check any reminder.
        partial void CheckReminder(IEnumerable<Scr_PolicyBeneficiary> lst, IEnumerable<Options> options_in, 
                                   ref string strTitle, ref StringBuilder strReminder, 
                                   ref List<Options> options_out, ref bool ret, 
                                   CRUD operation_mode = CRUD.Update);
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var rec = new Scr_PolicyBeneficiary {
                    PolicyId = policyId,
                    ContactId = -1,
                    InceptionDate = DateTime.Today,
                    Percentage = 0.0
                };
                SetRecordDefaultValue(ref rec);
                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                return new ContentResult { Content = JsonSerialization(rec), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        #endregion

        #region "AddNew"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult ValidateAddNew(ValidateModel<Scr_PolicyBeneficiary, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // Validate
            var strErr = new StringBuilder();

            // 1. Validate Model 
            var lst = new List<Scr_PolicyBeneficiary> { data.rec1 };
            isOK = ValidateRecord(lst, data.rec2, ref strErr, CRUD.Create);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PolicyBeneficiary,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.0.11.0 (2019-12-10)    Support Full Contact Information (new_cnt)
        public partial class PolicyBeneficiarySaveOptions
        {
            public Scr_Contact new_cnt { get; set; }                             // New Contact
            public IEnumerable<Options> options { get; set; }                    // Save/Validate Options
            public Scr_PolicyServiceRequest sr { get; set; }                     // Service Request
        }

        // 2.0.5.0   (2019-1-30)      Support Commit/RollBack
        // 2.0.11.0  (2019-12-10)     Support to save new_cnt as full contact information
        // 2.2.2.0   (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_PolicyBeneficiary, PolicyBeneficiarySaveOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);           // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextField(data.rec2.new_cnt);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isOKPct = true;

            dynamic selected = null;                    // Policy
            List<Scr_PolicyBeneficiary> lst = null;
            var strErr = new StringBuilder();

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {
                        var rs = SessionManager.Get<RapidSession>("rapid_session");
                        int? newSRId = null;
                        int policy_id = data.rec1.PolicyId.Value;

                        // 1) Save Service Request (if exists)
                        if (data.rec2.sr != null) {

                            db.Scr_PolicyServiceRequest.Add(data.rec2.sr);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.sr.ServiceRequestId != 0) {
                                newSRId = data.rec2.sr.ServiceRequestId;
                            }
                        }

                        // 2) Save New Contact (if exists)
                        if (data.rec1.ContactId == -1 && data.rec2.new_cnt != null) {
                            //var lv = new LOV_Entities();
                            //var contact = new Scr_Contact();

                            //SetRecordDefaultValue(ref contact);         // Handle Customize ????

                            //contact.WholeName = data.rec2.new_cnt.Name;
                            //contact.IntegrationId = data.rec2.new_cnt.ID;
                            //contact.BirthDate = data.rec2.new_cnt.BirthDate;
                            //contact.Gender = data.rec2.new_cnt.Gender;

                            //// Address Type
                            //contact.AddressType_ = lv.LOV_AddressType.Where(c => c.LookupKey == "IDX_ADDRESSTYPE_HOME").Select(c => c.LookupValue).FirstOrDefault();

                            //// State
                            //var key1 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingState").Select(c => c.ControlValue).FirstOrDefault();
                            //contact.State = lv.LOV_State.Where(c => c.LookupKey == key1).Select(c => c.LookupValue).FirstOrDefault();

                            //// Country
                            //var key2 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingCountry").Select(c => c.ControlValue).FirstOrDefault();
                            //contact.Country = lv.LOV_Country.Where(c => c.LookupKey == key2).Select(c => c.LookupValue).FirstOrDefault();

                            //contact.OptOut = false;
                            //contact.SpouseIndicator = false;
                            //contact.FirstNameLast = false;

                            //Customize_AddNew_Contact(contact, data.rec2.new_cnt);   // 2.0.8.0 (2019-7-5)       
                            //SetNullStringEmpty(contact);      // 2.0.2.0 (2018-10-24)
                            //db.Scr_Contact.Add(contact);
                            //db.SaveChanges();

                         

                            // 2.0.11.0 (2019-12-10)
                            db.Scr_Contact.Add(data.rec2.new_cnt);
                            db.SaveChanges();

                            // Update ContactId for Scr_PolicyBeneficiary
                            if (data.rec2.new_cnt.ContactId != 0) {
                                data.rec1.ContactId = data.rec2.new_cnt.ContactId;
                            }

                        }

                        // 3) Insert Scr_PolicyBeneficiary
                        // If newSRId has value , it should update this to @ServiceRequestId when save Contact.
                        // Of course, not all version has Scr_PolicyBeneficiary value in Scr_Contact.
                        PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null && newSRId.HasValue) {
                            pi.SetValue(data.rec1, newSRId, null);
                        }
                        // Updated By 
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }
                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                        db.Scr_PolicyBeneficiary.Add(data.rec1);
                        db.SaveChanges();


                        // 4) Get Data for Validate Percent
                        lst = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policy_id).ToList();


                        // Commit all Transactions
                        tx.Commit();

                        // 5) Get latest Policy Record refresh to MainGrid
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)

                 
                      

                    }
                    catch (Exception ex) {
                        isOK = false;
                        strErr.AppendLine(ParseException(ex, GetMethodName()));

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }


            // Validate Beneficiary Percentage
            if (isOK) {
                ValidatePercentage(lst, null, ref strErr, ref isOKPct, CRUD.Create);
                isOK = isOKPct;
            }



            // -------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = (!isOKPct) ? Resource.msg_title_BeneficiaryPercentage :  Resource.msg_title_Insert_PolicyBeneficiary,
                    icon = (!isOKPct) ? "info" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.0.8.0 (2019-7-5)
        //partial void Customize_AddNew_Contact(Scr_Contact contact, SearchContactModel new_cnt);
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord_GrpMode"
        [ValidateFormToken]
        public ActionResult NewRecord_Grp(int? policyId)
        {
            try {
                if (!policyId.HasValue || policyId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                
                var rec = new Scr_PolicyBeneficiary {
                    PolicyId = policyId,
                    ContactId = -1,
                    InceptionDate = DateTime.Today,
                    Percentage = 0.0

                };
                SetRecordDefaultValue(ref rec);
                DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                // Output Result
                var result = new {
                    data = rec
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }

        #endregion

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GrpEdit"
        [ValidateFormToken]
        public ActionResult ValidateGrpEdit(ValidateModel<IEnumerable<Scr_PolicyBeneficiary>, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // Validate
            var strErr = new StringBuilder();

            // Reminder
            var strRmdr = new StringBuilder();
            string strTitle = string.Empty;
            var options_out = new List<Options>();


            // 1. Validate Model 
            isOK = ValidateRecord(data.rec1, data.rec2, ref strErr);

            // 2. Validate Percentage
            bool isValPrct = false;
            if (isOK) {
                // Declare as partial method, this is because this part is very different project from project.
                isValPrct = true;
                ValidatePercentage(data.rec1, data.rec2, ref strErr, ref isOK);
            }
            // 3. Check any reminder for the case
            bool isReminder = false;
            if (isOK) {
                isReminder = true;
                CheckReminder(data.rec1, data.rec2,  ref strTitle, ref strRmdr, ref options_out, ref isOK);
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = (isReminder) ?  strTitle :  ((!isValPrct) ? Resource.msg_title_Invalid_PolicyBeneficiary : Resource.msg_title_BeneficiaryPercentage),
                    icon = (isReminder) ?  "info" : ((!isValPrct) ? "error" : "info"),
                    content = (isReminder) ? TextToHtml(strRmdr.ToString()) : TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK,
                    options = options_out.ToList()
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
          

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-1-21)      Fix: Use of a Broken or Risky Cryptographic Algorithm (CWE ID 327)
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GrpEdit(SaveModel<IEnumerable<Scr_PolicyBeneficiary>, Scr_PolicyServiceRequest, DateTime?> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;            // Policy

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {


                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");


                        // ----------------------------------------------------------------------------------
                        int? policyId = data.rec1.Select(c => c.PolicyId).FirstOrDefault();
                        var lst_old = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policyId && !c.TerminationDate.HasValue).ToList();
                        var lst_insert = new List<Scr_PolicyBeneficiary>();
                        var lst_update = new List<Scr_PolicyBeneficiary>();

                        // 1a. Compare GroupSave list and existing list.
                        foreach (Scr_PolicyBeneficiary r in data.rec1) {
                            var x = lst_old.Where(c => c.PolicyId == r.PolicyId && c.ContactId == r.ContactId && c.BeneficiaryType == r.BeneficiaryType).FirstOrDefault();
                            if (x != null) {
                                // Existing
                                lst_old.Remove(x);      // Remove from Old List firstly;
                                TransferData(r, x);     // Transfer Data
                                x.UpdatedBy = rs._UserName;
                                lst_update.Add(x);
                            }
                            else {
                                // New Insert
                                r.UpdatedBy = rs._UserName;
                                lst_insert.Add(r);
                            }
                        }

                        // 1b. Reminder from Old List => Terminate
                        foreach (Scr_PolicyBeneficiary s in lst_old) {
                            s.TerminationDate = (data.rec3.HasValue) ? data.rec3.Value : DateTime.Now;
                            s.UpdatedBy = rs._UserName;
                            lst_update.Add(s);
                        }

                        // ----------------------------------------------------------------------------------

                        int? newSRId = null;

                        // 2) Save Service Request (if exists)
                        if (data.rec2 != null) {

                            db.Scr_PolicyServiceRequest.Add(data.rec2);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.ServiceRequestId != 0) {
                                newSRId = data.rec2.ServiceRequestId;
                            }
                        }

                        // ----------------------------------------------------------------------------------
                        // 3) Save Data
                        // Update TransEffDate,  and SRId
                        // If newSRId has value , it should update this to @ServiceRequestId when save Data.
                        //Random rand = new Random();
                        foreach (Scr_PolicyBeneficiary t in lst_insert) {
                            //t.BeneficiaryId = rand.Next();              // Trick put random integer as index to avoid duplicate key error when inserting data. (real PK should be generated by database.)
                            t.BeneficiaryId = GetTempId();      // 2.2.2.0 (2022-1-21)
                            t.C_TransEffDate = data.rec3;
                            PropertyInfo pi = t.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec1, newSRId, null);
                            }
                            db.Scr_PolicyBeneficiary.Add(t);
                            db.SaveChanges();
                        }

                        foreach (Scr_PolicyBeneficiary u in lst_update) {
                            u.C_TransEffDate = data.rec3;
                            PropertyInfo pi = u.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec1, newSRId, null);
                            }
                            db.Entry(u).State = EntityState.Modified;
                            db.SaveChanges();
                        }


                        // Commit all Transactions
                        tx.Commit();


                        // 4) Get latest Policy Record refresh to MainGrid
                        selected = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

                       

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }

                }

            }
     
  
            // ----------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PolicyBeneficiary,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        // 2.1.1.0 (2021-1-21)
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "GrpTerminate"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult GrpTerminate(SaveModel<IEnumerable<Scr_PolicyBeneficiary>, Scr_PolicyServiceRequest, DateTime?> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextFieldList(data.rec1);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            string msg = string.Empty;
            dynamic selected = null;            // Policy

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {

                        var rs = SessionManager.Get<RapidSession>("rapid_session");

                        // ----------------------------------------------------------------------------------
                        int? policyId = data.rec1.Select(c => c.PolicyId).FirstOrDefault();
                        int? newSRId = null;

                        // 1) Save Service Request (if exists)
                        if (data.rec2 != null) {

                            db.Scr_PolicyServiceRequest.Add(data.rec2);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.ServiceRequestId != 0) {
                                newSRId = data.rec2.ServiceRequestId;
                            }
                        }

                        // ----------------------------------------------------------------------------------
                        // 2) Save Data
                        // Update TransEffDate,  and SRId
                        // If newSRId has value , it should update this to @ServiceRequestId when save Data.
                        foreach(var r in data.rec1.Where(c => !c.TerminationDate.HasValue)) {
                            r.C_TransEffDate = (data.rec3.HasValue) ? data.rec3.Value : DateTime.Now;
                            r.TerminationDate = (data.rec3.HasValue) ? data.rec3.Value : DateTime.Now;
                            r.UpdatedBy = rs._UserName;
                            PropertyInfo pi = r.GetType().GetProperty("ServiceRequestId_");
                            if (pi != null && newSRId.HasValue) {
                                pi.SetValue(data.rec1, newSRId, null);
                            }
                            db.Entry(r).State = EntityState.Modified;
                            db.SaveChanges();
                        }

                        // Commit all Transactions
                        tx.Commit();


                        // 3) Get latest Policy Record refresh to MainGrid
                        selected = PolicyController.GetPolicy(policyId);        // 2.0.4.0 (2019-1-10)

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }

            // ----------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new {
                    title = Resource.msg_title_Invalid_PolicyBeneficiary,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }

            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "TransferData"
        // 1.4.1.310 (2016-8-12) Transfer Scr_PolicyBeneficiary excluding some fields
        private void TransferData(Scr_PolicyBeneficiary scr, Scr_PolicyBeneficiary dsc)
        {
            string[] exclude_flds = { "BeneficiaryId", "PolicyId", "BeneficiaryName", "BeneficiaryTypeId", "BeneficiaryType", "Created" };
            foreach (PropertyInfo s in scr.GetType().GetProperties()) {
                if (!exclude_flds.Any(c => s.Name.Contains(c))) {
                    PropertyInfo pi1 = scr.GetType().GetProperty(s.Name);
                    PropertyInfo pi2 = dsc.GetType().GetProperty(s.Name);
                    try {
                        if (pi1 != null && pi2 != null) {
                            pi2.SetValue(dsc, pi1.GetValue(scr, null), null);
                        }
                    }
                    catch (Exception ex) {

                    }
                }
            }
        }

        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        public ActionResult ValidateUpdate(ValidateModel<Scr_PolicyBeneficiary, IEnumerable<Options>> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;

            // Validate
            var strErr = new StringBuilder();

            // 1. Validate Model 
            var lst = new List<Scr_PolicyBeneficiary> { data.rec1 };
            isOK = ValidateRecord(lst, data.rec2, ref strErr, CRUD.Update);

            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_Invalid_PolicyBeneficiary,
                    icon = "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }


            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        // 2.0.5.0 (2019-1-30)      Support Commit/RollBack
        // 2.2.2.0 (2022-2-22)      Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_PolicyBeneficiary, PolicyBeneficiarySaveOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            bool isOKPct = true;

            dynamic selected = null;                    // Policy
            List<Scr_PolicyBeneficiary> lst = null;
            var strErr = new StringBuilder();

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {
                        var rs = SessionManager.Get<RapidSession>("rapid_session");
                        int? newSRId = null;
                        int policy_id = data.rec1.PolicyId.Value;

                        // 1) Save Service Request (if exists)
                        if (data.rec2.sr != null) {

                            db.Scr_PolicyServiceRequest.Add(data.rec2.sr);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.sr.ServiceRequestId != 0) {
                                newSRId = data.rec2.sr.ServiceRequestId;
                            }
                        }


                        // 2) Update Scr_PolicyBeneficiary
                        // If newSRId has value , it should update this to @ServiceRequestId when save Contact.
                        // Of course, not all version has Scr_PolicyBeneficiary value in Scr_Contact.
                        PropertyInfo pi = data.rec1.GetType().GetProperty("ServiceRequestId_");
                        if (pi != null && newSRId.HasValue) {
                            pi.SetValue(data.rec1, newSRId, null);
                        }
                        // Updated By 
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }
                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                        db.Entry(data.rec1).State = EntityState.Modified;
                        db.SaveChanges();
                        // 4) Get Data for Validate Percent
                        lst = db.Scr_PolicyBeneficiary.Where(c => c.PolicyId == policy_id).ToList();

                        // Commit all Transactions
                        tx.Commit();


                        // 5) Get latest Policy Record refresh to MainGrid
                        selected = PolicyController.GetPolicy(policy_id);        // 2.0.4.0 (2019-1-10)


                    }
                    catch (Exception ex) {
                        isOK = false;
                        strErr.AppendLine(ParseException(ex, GetMethodName()));

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }

           

            // Validate Beneficiary Percentage
            if (isOK) {
                ValidatePercentage(lst, null, ref strErr, ref isOKPct, CRUD.Create);
                isOK = isOKPct;
            }



            // -------------------------------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Policy
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = (!isOKPct) ? Resource.msg_title_BeneficiaryPercentage : Resource.msg_title_Insert_PolicyBeneficiary,
                    icon = (!isOKPct) ? "info" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion


    }
}