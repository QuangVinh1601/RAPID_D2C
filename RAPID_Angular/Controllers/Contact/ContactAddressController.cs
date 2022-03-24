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
    [Permission(form_name = Permission.Contact, form_name2 = Permission.Contact_Address)]
    public partial class ContactAddressController : RapidBaseController
    {

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? contactId)
        {
            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                return GetQuerySubData(GetDataQuery(contactId.Value));
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
        }

        private IOrderedQueryable<Scr_Contact_Addresses> GetDataQuery(int contact_id)
        {
            var db = new RL2_Entities();
            ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
            ObjectQuery<Scr_Contact_Addresses> query = new ObjectQuery<Scr_Contact_Addresses>("RL2_Entities.Scr_Contact_Addresses", objContext);
            IOrderedQueryable<Scr_Contact_Addresses> ioq = query.Where(c => c.ContactId == contact_id).OrderByDescending(c => c.PrimaryAddress).ThenBy(c => c.AddressType);
            return ioq;   
        }
        #endregion

        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {
                new dgcInfo { order=1, header=Resource.dgc_AddressType, binding="AddressType", width="100", readOnly="true"},
                new dgcInfo { order=2, header=Resource.dgc_PrimaryAddress, binding="PrimaryAddress", width="125", readOnly="true"},
                new dgcInfo { order=3, header=Resource.dgc_Address1, binding="Address1", width="200", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_Address2, binding="Address2", width="200", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_Address3, binding="Address3", width="200", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_Address4, binding="Address4", width="200", readOnly="true" },
                new dgcInfo { order=7, header=Resource.dgc_State, binding="State", width="150", readOnly="true" },
                new dgcInfo { order=8, header=Resource.dgc_Country, binding="Country", width="150", readOnly="true" },
                new dgcInfo { order=9, header=Resource.dgc_PostalCode, binding="PostCode", width="100", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_StartDate, binding="StartDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=11, header=Resource.dgc_EndDate, binding="EndDate", width=null, readOnly="true", datatype="Date", format=ValueFormat.ShortDate},
                new dgcInfo { order=12, header=Resource.dgc_Updated, binding="Updated", width="150", readOnly="true", datatype="Date", format=ValueFormat.LongDate},
                new dgcInfo { order=13, header=Resource.dgc_UpdatedBy, binding="UpdatedBy", width="200", readOnly="true" }

            };

            // Customization
            Customize_LoadDgcInfo(ref dgci);        // 1.9.2.0 (2018-4-18)

            // Revise Order and Width based on UserProfile
            string edit_form = Permission.Contact_Address;
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }

        // 1.9.2.0 (2018-4-18)
        static partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci);
        #endregion

        #region "LoadCxtMenu"
        static public List<cxtMenu> LoadCxtMenu()
        {
            var cxtMenus = new List<cxtMenu>();
            var perm = SessionManager.LoadLOVPermission(Permission.Contact_Address);
            if (perm != null) {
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
                // Seperator
                cxtMenus.Add(new cxtMenu() { isSeperator = true });
                // Delete
                cxtMenus.Add(new cxtMenu()
                {
                    header = Resource.popup_menuDelete,
                    action = "delete",
                    isAllow = perm.Delete.Value
                });
            }
            return cxtMenus;
        }
        #endregion

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "NewRecord"
        [ValidateFormToken]
        public ActionResult NewRecord(int? contactId)
        {
            try {
                if (!contactId.HasValue || contactId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // Output Result
                return new ContentResult { Content = JsonSerialization(GetNewAddress(contactId.Value)), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

        // 2.0.5.0 (2019-1-30)
        // 2.2.2.0 (2022-1-21) Fix: Use of a Broken or Risky Cryptographic Algorithm (CWE ID 327)
        public static Scr_Contact_Addresses GetNewAddress(int contactId)
        {
            var db = new RL2_Entities();
            var lv = new LOV_Entities();

            // New Record
            var rec = new Scr_Contact_Addresses();

            SetRecordDefaultValue(ref rec);

            // 2.0.5.0 (2019-1-30)

            rec.ContactAddressId = GetTempId();     // 2.2.2.0 (2022-1-21)
            
            //var rand = new Random();
            //rec.ContactAddressId = rand.Next();   // Trick put random integer as index to avoid duplicate key error when inserting data. (real PK should be generated by database.)

            // ContactId
            rec.ContactId = contactId;

            // Primary Address
            rec.PrimaryAddress = true;

            // Address Type
            rec.AddressType = lv.LOV_AddressType.Where(c => c.LookupKey == "IDX_ADDRESSTYPE_HOME").Select(c => c.LookupValue).FirstOrDefault();

            // State
            var key1 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingState").Select(c => c.ControlValue).FirstOrDefault();
            rec.State = lv.LOV_State.Where(c => c.LookupKey == key1).Select(c => c.LookupValue).FirstOrDefault();

            // Country
            var key2 = db.Scr_SystemSetting.Where(c => c.Argument == "OperatingCountry").Select(c => c.ControlValue).FirstOrDefault();
            rec.Country = lv.LOV_Country.Where(c => c.LookupKey == key2).Select(c => c.LookupValue).FirstOrDefault();

            // StartDate 
            rec.StartDate = DateTime.Today;

            // End Date
            rec.EndDate = null;

            DoEncryptTextField(rec);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            return rec;
        }

        #endregion

        #region "AddNew"

        #region "ValidateAddNew"

        public class ContactAddressValidateOptions
        {
            public IEnumerable<Scr_Contact_Addresses> items { get; set; }           // Existing loaded ContactAddresses
            public IEnumerable<Options> options { get; set; }                       // Save/Validate Options
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateAddNew(ValidateModel<Scr_Contact_Addresses, ContactAddressValidateOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            string title = Resource.msg_title_Invalid_Address;

            // 1) Validate Record
            bool isOK = ValidateRecord(data.rec1, ref strErr);

            // 2) Validate Post Code
            if (isOK) {
                isOK = ValidatePostCode(data.rec1, ref strErr);
            }

            // 3) Validate Address
            if (isOK) {
                isOK = ValidateAddress(data.rec1, ref strErr);
            }

            // 4) DetectChanged
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = DoDetectChanged(data, ref strErr);
                if (!isOK) {
                    isDetectedChanged = true;
                    title = Resource.msg_title_DetectChanged;
                }
            }

            // Output Result 
            int contact_id = data.rec1.ContactId.Value;
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                // 1-3
                dynamic dlg1 = new
                {
                    title = title,
                    icon = (isDetectedChanged) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);

                // 4  
                if (isDetectedChanged) {

                    // load Updated Contact and ContactAddressess and then web page.
                    var db = new RL2_Entities();
                    var cnt = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        main = cnt,
                        child = GetDataQuery(contact_id).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        // 2.0.5.0 (2019-1-30)      Support Commit/Rollback
        #region "AddNew"
        public class ContactAddressSaveOptions
        {
            public IEnumerable<Scr_Contact_Addresses> items { get; set; }           // Existing loaded ContactAddresses
            public IEnumerable<Options> options { get; set; }                       // Save/Validate Options
            public Scr_Contact_ServiceRequests sr { get; set; }                     // Service Request
        }

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult AddNew(SaveModel<Scr_Contact_Addresses, ContactAddressSaveOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            Scr_Contact selected = null;            // 2.0.2.0 (2018-10-10)
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {

                    try {

                        int? newSRId = null;
                        int contact_id = data.rec1.ContactId.Value;

                        // 1) Save Service Request (if exists)
                        if (data.rec2.sr != null) {

                            db.Scr_Contact_ServiceRequests.Add(data.rec2.sr);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.sr.ServiceRequestId != 0) {
                                newSRId = data.rec2.sr.ServiceRequestId;
                            }
                        }

                        // 2) Save ContactAddress New
                        // If newSRId has value , it should update this to @ServiceRequestId when save Contact.
                        // Of course, not all version has ServiceRequestId_ value in Scr_Contact.
                        SetServiceRequestId(data.rec1, newSRId);

                        data.rec1.Modification_Num = GetModificationNum(data.rec2.items, data.rec2.options);

                        // CreatedBy, Updated By 
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                        }
                        SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                        db.Scr_Contact_Addresses.Add(data.rec1);
                        db.SaveChanges();

                        // 3) Save ContactAddress Existing if New Record is Primary Address
                        AddNew_Update_PrimaryAddress(db, newSRId, rs, data.rec1, data.rec2.items);      // 2.0.3.0 (2018-12-21)


                        // 4) Get latest Contact Record refresh to MainGrid
                        selected = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                        var cnvt = new ConvertData();                                                     // 2.0.2.0 (2018-10-10)
                        cnvt.Convert_Contact(selected);

                        // Commit all Transactions
                        tx.Commit();

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Contact
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_ContactAddress_InsertRecord,
                    icon =  "error",
                    content =TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        public static void AddNew_Update_PrimaryAddress(RL2_Entities db, int? newSRId, RapidSession rs, Scr_Contact_Addresses addr, IEnumerable<Scr_Contact_Addresses> items)
        {
            var isSetEndDate = db.Scr_SystemSetting.Where(c => c.Argument == "Address_NonPrimary_SetEndDate").Select(c => c.ControlValue).FirstOrDefault();
            int mod_num = addr.Modification_Num.Value;     // Modification_Num ??
            if (addr.PrimaryAddress.Value) {
                foreach (Scr_Contact_Addresses rec in items) {
                    if (rec.ContactAddressId != addr.ContactAddressId && rec.PrimaryAddress.Value) {

                        mod_num = mod_num + 1;                      // Trick
                        rec.Modification_Num = mod_num;             // Trick

                        if (rs != null) {
                            rec.UpdatedBy = rs._UserName;
                        }

                        rec.PrimaryAddress = false;

                        // 1.3.3.247 (2015-11-10)
                        SetServiceRequestId(rec, newSRId);

                        // 1.2.3.102 
                        if (isSetEndDate == "1")
                            rec.EndDate = System.DateTime.Today;    // Set End Date for Non-Primary Address
                        else
                            rec.EndDate = null;

                        // Save
                        db.Entry(rec).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                }
            }

        }
        #endregion

        #endregion

        // 2.0.5.0 (2019-1-30)      Support Commit/Rollback
        #region "Update"

        #region "ValidateUpdate"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateUpdate(ValidateModel<Scr_Contact_Addresses, ContactAddressValidateOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            string title = Resource.msg_title_Invalid_Address;

            // 1) Validate Record
            bool isOK = ValidateRecord(data.rec1, ref strErr);

            // 2) Validate Post Code
            if (isOK) {
                isOK = ValidatePostCode(data.rec1, ref strErr);
            }

            // 3) Validate Address
            if (isOK) {
                isOK = ValidateAddress(data.rec1, ref strErr);
            }

            // 4) Existing Primary Address ?
            if (isOK) {
                if (!data.rec2.items.ToList().Any(c => c.PrimaryAddress == true)) {
                    isOK = false;
                    strErr.AppendLine(Resource.msg_msg_NotAllowWithoutPrimaryAddress);
                }
            }

            // 5) DetectChanged  
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = DoDetectChanged(data, ref strErr);
                if (!isOK) {
                    isDetectedChanged = true;
                    title = Resource.msg_title_DetectChanged;
                }
            }

            // Output Result 
            int contact_id = data.rec1.ContactId.Value;
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                // 1-4
                dynamic dlg1 = new
                {
                    title = title,
                    icon = (isDetectedChanged) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);

                // 5  
                if (isDetectedChanged) {

                    // load Updated Contact and ContactAddressess and then web page.
                    var db = new RL2_Entities();
                    var cnt = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        cnt = cnt,
                        cnt_addr = GetDataQuery(contact_id).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Update"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Update(SaveModel<Scr_Contact_Addresses, ContactAddressSaveOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            Scr_Contact selected = null;                    // 2.0.2.0 (2018-10-10)
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {
                        int? newSRId = null;
                        int contact_id = data.rec1.ContactId.Value;
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 1) Save Service Request (if exists)
                        if (data.rec2.sr != null) {

                            db.Scr_Contact_ServiceRequests.Add(data.rec2.sr);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.sr.ServiceRequestId != 0) {
                                newSRId = data.rec2.sr.ServiceRequestId;
                            }
                        }


                        // 2) Save ContactAddress 
                        if (!data.rec1.PrimaryAddress.Value) {
                            // non-primaryaddress => save directly
                            if (rs != null) {
                                data.rec1.UpdatedBy = rs._UserName;
                            }
                            SetNullStringEmpty(data.rec1);      // 2.0.2.0 (2018-10-24)
                            db.Entry(data.rec1).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        else {
                            // Set the address (previously primary) to non-primary address but set primary address for selected item
                            var isSetEndDate = db.Scr_SystemSetting.Where(c => c.Argument == "Address_NonPrimary_SetEndDate").Select(c => c.ControlValue).FirstOrDefault();
                            var saved = new List<Scr_Contact_Addresses>();
                            foreach (Scr_Contact_Addresses rec in data.rec2.items) {
                                if (rec.ContactAddressId != data.rec1.ContactAddressId && rec.PrimaryAddress.Value) {
                                    rec.PrimaryAddress = false;
                                    SetServiceRequestId(rec, newSRId);
                                    if (rs != null) {
                                        rec.UpdatedBy = rs._UserName;
                                    }
                                    if (isSetEndDate == "1")
                                        rec.EndDate = System.DateTime.Today;                            // Set End Date for Non-Primary Address
                                    saved.Add(rec);
                                }
                                else if (rec.ContactAddressId == data.rec1.ContactAddressId) {
                                    if (rs != null) {
                                        rec.UpdatedBy = rs._UserName;
                                    }
                                    SetServiceRequestId(rec, newSRId);
                                    if (isSetEndDate == "1")
                                        rec.EndDate = null;        // Set End Date for Non-Primary Address
                                    saved.Add(rec);
                                }
                            }
                            // Save order by ContactAddressId
                            int i = 0;
                            int mod_num = data.rec2.items.FirstOrDefault().Modification_Num.Value;
                            foreach (Scr_Contact_Addresses s in saved.OrderBy(c => c.ContactAddressId)) {
                                s.Modification_Num = mod_num + i;
                                i = i + 1;
                                SetNullStringEmpty(s);      // 2.0.2.0 (2018-10-24)
                                db.Entry(s).State = EntityState.Modified;
                                db.SaveChanges();
                            }
                        }

                        // 3) Get latest Contact Record refresh to MainGrid
                        selected = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                        var cnvt = new ConvertData();                                                     // 2.0.2.0 (2018-10-10)
                        cnvt.Convert_Contact(selected);

                        // Commit all Transactions
                        tx.Commit();

                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }


            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Contact
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_ContactAddress_UpdateRecord,
                    icon =  "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion

        #endregion

        // 2.0.5.0 (2019-1-30)      Support Commit/Rollback
        #region "Delete"
        #region "ValidateDelete"
        
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult ValidateDelete(ValidateModel<Scr_Contact_Addresses, ContactAddressValidateOptions> data)
        {   
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            // Validate
            var strErr = new StringBuilder();
            string title = Resource.msg_title_ContactAddress_DeleteRecord;
            bool isOK = true;

            // 1) Not Allow Delete only ONE record
            if (data.rec2.items.Count() == 1) {
                isOK = false;
                strErr.AppendLine(Resource.msg_msg_NotAllowDeleteAddress);
            }

            // 2) DetectChanged  
            bool isDetectedChanged = false;
            if (isOK) {
                isOK = DoDetectChanged(data, ref strErr);
                if (!isOK) {
                    isDetectedChanged = true;
                    title = Resource.msg_title_DetectChanged;
                }
            }

            // Output Result 
            int contact_id = data.rec1.ContactId.Value;
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                // 1
                dynamic dlg1 = new
                {
                    title = title,
                    icon = (isDetectedChanged) ? "warning" : "error",
                    content = TextToHtml(strErr.ToString()),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg1);

                // 2  
                if (isDetectedChanged) {

                    // load Updated Contact and ContactAddressess and then web page.
                    var db = new RL2_Entities();
                    var cnt = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                    dynamic updated = new
                    {
                        cnt = cnt,
                        cnt_addr = GetDataQuery(contact_id).ToList()
                    };
                    result = TypeMerger.Merger.Merge(result, updated);
                }

            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
        #endregion

        #region "Delete"

        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult Delete(SaveModel<Scr_Contact_Addresses, ContactAddressSaveOptions> data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DoDecryptTextField(data.rec1);                  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            DoDecryptTextFieldList(data.rec2.items);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            bool isOK = true;
            Scr_Contact selected = null;            // 2.0.2.0 (2018-10-10)
            string msg = string.Empty;

            using (var db = new RL2_Entities()) {
                using (var tx = db.Database.BeginTransaction()) {
                    try {
                        int? newSRId = null;
                        int contact_id = data.rec1.ContactId.Value;
                        RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");

                        // 1) Save Service Request (if exists)
                        if (data.rec2.sr != null) {

                            db.Scr_Contact_ServiceRequests.Add(data.rec2.sr);
                            db.SaveChanges();

                            // In some version of RaPID, after inserting Service Request, it will return new Service Request
                            // But  SLM version will not return.
                            if (data.rec2.sr.ServiceRequestId != 0) {
                                newSRId = data.rec2.sr.ServiceRequestId;
                            }
                        }

                        // 2) Delete ContactAddress

                        // If deleted record is primary address, then set other record as Primary Address
                        int i = 0;
                        if (data.rec1.PrimaryAddress.Value) {
                            var new_primary_addr = data.rec2.items.Where(c => c.ContactAddressId != data.rec1.ContactAddressId).FirstOrDefault();
                            if (new_primary_addr != null) {
                                if (rs != null) {
                                    new_primary_addr.UpdatedBy = rs._UserName;
                                }
                                new_primary_addr.PrimaryAddress = true;
                                SetServiceRequestId(new_primary_addr, newSRId);
                                new_primary_addr.Modification_Num = new_primary_addr.Modification_Num + i;
                                db.Entry(new_primary_addr).State = EntityState.Modified;
                                db.SaveChanges();
                                i = i + 1;
                            }
                        }

                        // delete record
                        if (rs != null) {
                            data.rec1.UpdatedBy = rs._UserName;
                            data.rec1.CreatedBy = rs._UserName;
                        }
                        SetServiceRequestId(data.rec1, newSRId);
                        data.rec1.Modification_Num = data.rec1.Modification_Num + i;
                        db.Entry(data.rec1).State = EntityState.Deleted;
                        db.SaveChanges();

                        // 3) Get latest Contact Record refresh to MainGrid
                        selected = db.Scr_Contact.Where(c => c.ContactId == contact_id).FirstOrDefault();
                        var cnvt = new ConvertData();                                                     // 2.0.2.0 (2018-10-10)
                        cnvt.Convert_Contact(selected);

                        // Commit all Transactions
                        tx.Commit();
                    }
                    catch (Exception ex) {
                        isOK = false;
                        msg = ParseException(ex, GetMethodName());

                        // Rollback all transactions
                        tx.Rollback();
                    }
                }
            }

            // Output Result 
            dynamic result = new
            {
                isOK = isOK,
                selected = selected         // Contact
            };

            if (!isOK) {
                dynamic dlg = new
                {
                    title = Resource.msg_title_ContactAddress_UpdateRecord,
                    icon = "error",
                    content = TextToHtml(msg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }

        #endregion
        #endregion

        #region "Validate Rule"
        private bool ValidateRecord(Scr_Contact_Addresses rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;
            var db = new RL2_Entities();

            // Address1 
            var chk_addr1 = db.Scr_SystemSetting.Where(c => c.Argument == "Address1_Validate").Select(c => c.ControlValue).FirstOrDefault();
            if (chk_addr1 == "1") {
                // Trim up Address1 in order to avoid from enter blank Address1 (1.0.5.29)
               // rec.Address1 = rec.Address1.Trim();
                if (string.IsNullOrEmpty(rec.Address1)) {
                    strErr.AppendLine(Resource.msg_msg_NullAddress1);
                    ret = false;
                }
            }

            // Postal Code 
            var chk_pstcd = db.Scr_SystemSetting.Where(c => c.Argument == "Address_PostCode_NotNull").Select(c => c.ControlValue).FirstOrDefault();
            if (chk_pstcd == "1") {
                // Trim up the Post Code in order to avoid from enter blank Post Code (1.0.5.29)
              //  rec.PostCode = rec.PostCode.Trim();
                if (string.IsNullOrEmpty(rec.PostCode)) {
                    strErr.AppendLine(Resource.msg_msg_NullPostCode);
                    ret = false;
                }
            }

            return ret;
        }

        private bool ValidatePostCode(Scr_Contact_Addresses rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var sv = new StoredProcedure_SV();

            ret = sv.ContactAddress_ValidatePostCode(rec.PostCode);
            if (!ret) {
                strErr.AppendLine(Resource.msg_msg_InvalidPostCode);
            }

            return ret;
        }

        // 2.0.11.0 (2020-1-9)      
        private bool ValidateAddress(Scr_Contact_Addresses rec, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var sv = new StoredProcedure_SV();
            var par = new StoredProcedure_SV.ContactAddress_Validate_Parameter {
                addr1 = rec.Address1,
                addr2 = rec.Address2,
                addr3 = rec.Address3,
                addr4 = rec.Address4,
                state = rec.State,
                postcode = rec.PostCode
            };
            Customize_ContactAddressValidateParameter(rec, par);        // 2.0.11.0 (2020-1-9)

            string result = sv.ContactAddress_Validate(par);

            if (!string.IsNullOrWhiteSpace(result)) {
                strErr.AppendLine(result);
                ret = false;
            }

            return ret;
        }
        // 2.0.11.0 (2020-1-9)
        partial void Customize_ContactAddressValidateParameter(Scr_Contact_Addresses rec, StoredProcedure_SV.ContactAddress_Validate_Parameter par);

        private bool DoDetectChanged(ValidateModel<Scr_Contact_Addresses, ContactAddressValidateOptions> data, ref StringBuilder strErr, CRUD operation_mode = CRUD.Update)
        {
            bool ret = true;

            var sv = new StoredProcedure_SV();
            int? mod_num = GetModificationNum(data.rec2.items, data.rec2.options);
            var result = sv.ContactAddress_DetectChanged(data.rec1.ContactId.Value, mod_num.Value).ToList();
            if (result.Count > 0) {
                string msg = string.Format(Resource.msg_msg_ContactAddress_DetectChanged, result.FirstOrDefault().UpdatedBy, result.FirstOrDefault().Updated);
                strErr.AppendLine(msg);
                ret = false;
            }

            return ret;
        }

        #endregion

        #region "Utilities"
        public static int? GetModificationNum(IEnumerable<Scr_Contact_Addresses> items, IEnumerable<Options> options)
        {
            int? mod_num = null;
            foreach (Scr_Contact_Addresses r in items) {
                if (r.Modification_Num.HasValue) {
                    mod_num = r.Modification_Num;
                }
            }
            if (!mod_num.HasValue) {
                if (options.Any(c => c.key == "addr_modification_num")) {
                    mod_num = Convert.ToInt32(options.Where(c => c.key == "addr_modification_num").Select(c => c.value).FirstOrDefault());
                }
            }
            return mod_num;
        }

        public static void SetServiceRequestId(Scr_Contact_Addresses rec, int? newSRId)
        {
            PropertyInfo pi = rec.GetType().GetProperty("ServiceRequestId_");
            if (pi != null && newSRId.HasValue) {
                pi.SetValue(rec, newSRId, null);
            }
        }
        #endregion

    }
}