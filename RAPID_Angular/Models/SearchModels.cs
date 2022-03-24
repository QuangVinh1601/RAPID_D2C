using RAPID_Angular.Helper;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web;

namespace RAPID_Angular.Models
{
    // Its old name is SelectionField
    public partial class SearchField
    {
        // Property
        public string field { get; set; }
        public string name { get; set; }                     // = display_field
        public string type { get; set; }                     // Revise to string
        public int? order { get; set; }                      // Newly Added
        public bool? hitcount { get; set; } = false;         // Newly Added for Colour Text


        
        // Static Function
        static public List<SearchField> LoadEntity_DataField<T>(T entity, 
                                                                string[] exclude_lst = null, 
                                                                IEnumerable<RenameDisplayNameModel> rename_lst = null,
                                                                IEnumerable<SearchField> extra_lst = null)
        {
            var sb = new SearchField();
            return sb._LoadEntity_DataField(entity, exclude_lst, rename_lst, extra_lst);  // 2.0.12.0  (2020-4-9)    extra_lst which list of extra field out of Original Entity
        } 

        // It is because old rapid saved SearchBar_HitCount using control as "ResponderLite2.RL2WebService.XXXXXX"
        static public string ConvertEntityName(string entity_name)
        {
            string ret = entity_name;
            int index = entity_name.LastIndexOf(".");
            if (index > 0) {
                ret = "ResponderLite2.RL2WebService" + entity_name.Substring(index, entity_name.Length - index);
            }
            return ret;
        }

        // 2.2.2.0 (2022-1-29)  Veracode Fix: Improper Resource Shutdown or Release (CWE ID 404)
        static public void SaveHitCount<T>(T entity, string field)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                HitCount hitcount = LoadHitCount(entity);
                var y = HitCountRecord.GetYear();
                var w = HitCountRecord.GetWeekOfYear();
                HitCountRecord hitrec = hitcount.Items.Where(c => c.Field == field).FirstOrDefault();
                if (hitrec == null) {
                    hitrec = new HitCountRecord(field);
                    hitcount.Items.Add(hitrec);
                }
                HitCountPerWeek weekrec = hitrec.Records.Where(c => c.YearNo == y && c.WeekNo == w).FirstOrDefault();
                if (weekrec == null) {
                    weekrec = new HitCountPerWeek(y, w, 1);
                    hitrec.Records.Add(weekrec);
                }
                else {
                    weekrec.Count = weekrec.Count + 1;
                }

                // Save the latest 5 weeks
                if (hitrec.Records.Count > 5) {
                    hitrec.Records = hitrec.Records.OrderByDescending(c => c.YearNo).OrderByDescending(c => c.WeekNo).Take(5).ToList();
                    //var result = hitrec.Records.OrderByDescending(c => c.YearNo).OrderByDescending(c => c.WeekNo).Take(5);
                    //var newlist = new List<HitCountPerWeek>();
                    //foreach (HitCountPerWeek r in result) {
                    //    newlist.Add(r);
                    //}
                    //hitrec.Records = newlist;
                }

                // 2.2.2.0 (2022-3-8)  Veracode Fix: Improper Resource Shutdown or Release (CWE ID 404)
#if !VRCS
                using (MemoryStream ms = new MemoryStream()) {
                    DataContractSerializer dcs = new DataContractSerializer(typeof(HitCount));
                    dcs.WriteObject(ms, hitcount);
                    string str = System.Text.Encoding.UTF8.GetString(ms.ToArray(), 0, (int)ms.Length);
                    SessionManager.SaveProfileValue("SearchBar_HitCount", ConvertEntityName(entity.ToString()), "All", str);
                }
#endif

            }
        }

        static public HitCount LoadHitCount<T>(T entity)
        {
            HitCount hitcount = null;
            string data = SessionManager.LoadProfileValue("SearchBar_HitCount", ConvertEntityName(entity.ToString()), "All", null);
            if (!string.IsNullOrWhiteSpace(data)) {
                try {
                    DataContractSerializer dcs = new DataContractSerializer(typeof(HitCount));
                    MemoryStream ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(data));
                    hitcount = (HitCount)dcs.ReadObject(ms);
                }
                catch (Exception ex) {
                    Debug.WriteLine("Hit Count Class: " + ex.Message);
                }
            }
            else {
                hitcount = new HitCount();
            }
            return hitcount;
        }


        // Initial Function
        #region "initial function"


        #region "LoadEntity_DataField"

        // 1.9.2.0   (2018-4-18)   check null or length = 0
        // 2.0.12.0  (2020-4-9)    extra_lst which list of extra field out of Original Entity
        public List<SearchField> _LoadEntity_DataField<T>(T entity, string[] exclude_lst = null, 
                                                          IEnumerable<RenameDisplayNameModel> rename_lst = null, IEnumerable<SearchField> extra_lst = null)
        {
            // ----------------------------------------------------------------------------------------------------
            // Insert Search Field

            var lst = new List<SearchField>();

            string[] exclude_lst1 = { "_", "_LookupKey", "_Key" };
            string[] exclude_lst2 = { "PolicyHolderId", "RecordType_SortOrder", "RecordTypeId" };
            string[] exclude_lst3 = { "Scr_" };


            // 1.9.2.0 (2018-4-18) check null or length = 0
            bool has_excl_lst = false;
            if(exclude_lst != null) {
                if (exclude_lst.Length > 0) {
                    has_excl_lst = true;
                }
            }

            IEnumerable<PropertyInfo> properties = null;
            if (has_excl_lst) {
                properties = entity.GetType()
                                  .GetProperties()
                                  .Where(p =>
                                       !exclude_lst.Any(q => p.Name == q) &&
                                       !exclude_lst1.Any(r => p.Name.EndsWith(r)) &&
                                       !exclude_lst2.Any(s => p.Name == s) &&
                                       !exclude_lst3.Any(t => p.Name.Contains(t))
                                  );

            } else {
                properties = entity.GetType()
                                   .GetProperties()
                                   .Where(p =>
                                        !exclude_lst1.Any(r => p.Name.EndsWith(r)) &&
                                        !exclude_lst2.Any(s => p.Name == s) &&
                                        !exclude_lst3.Any(t => p.Name.Contains(t))
                                   );
            }



            foreach (PropertyInfo p in properties) {

                

                string type = p.PropertyType.ToString();

                // Skip Field Type IEnumerable
                if (type.Contains("IEnumerable")) {
                    continue;
                }


                var sf = new SearchField();

                // -----------------------------------------------------------------------------------------
                // Field
                sf.field = p.Name;

                // -----------------------------------------------------------------------------------------
                // Display Name

                // Rename Display Name if need
                string rename_display = string.Empty;

                // 1.9.2.0 (2018-4-18) check null or length = 0
                bool has_rename_lst = false;
                if(rename_lst != null) {
                    if(rename_lst.Count() > 0) {
                        has_rename_lst = true;
                    }
                }

                if (has_rename_lst) {
                    rename_display = rename_lst.Where(c => c.field == p.Name).Select(c => c.new_display_field).FirstOrDefault();
                }   
                string display = (string.IsNullOrEmpty(rename_display)) ? Resource.ResourceManager.GetString("lbl_" + p.Name) : rename_display;
                sf.name = (!string.IsNullOrWhiteSpace(display)) ? StringRemoveColon(display) : p.Name;

                // -----------------------------------------------------------------------------------------
                // Data Type

                if (type.Contains("DateTime")) {    // 
                    sf.type = "DateTime";
                }
                else if (type.Contains("Boolean")) {
                    sf.type = "Boolean";
                }
                else if (type.Contains("String")) {
                    sf.type = "String";
                }
                else {
                    sf.type = "DoubleOrInt32";
                }

                lst.Add(sf);

            }

            // -----------------------------------------------------------------------------------------------------
            // 2.0.12.0  (2020-4-9)  
            // Extra Field out of Entity
            if (extra_lst != null) {
                foreach(var sf in extra_lst) {
                    lst.Add(sf);
                }
            }


            // -----------------------------------------------------------------------------------------
            // Set Sequence Order
            if (lst.Count() > 0) {

                int order = 1;
                string[] field_lst = { "Created", "CreatedBy", "Updated", "UpdatedBy" };

                // ---------------------------------------------------------------------------------------------
                // Load Top Hit Count Firstly
                //
                HitCount hitcount = LoadHitCount(entity);
                if (hitcount.Items.Count > 0) {
                    // No. of Fields would be put into top. (Max 10)
                    int numhit = 4 + Convert.ToInt32((lst.Count - 5) / 5);
                    if (numhit > 10)
                        numhit = 10;

                    var lst_hcr = new List<HitCountResult>();
                    foreach (HitCountRecord r in hitcount.Items) {
                        lst_hcr.Add(new HitCountResult(r.Field, r.GetCount()));
                    }

                    var top = lst_hcr.OrderByDescending(c => c.GetCount).Take(numhit);
                    foreach (HitCountResult ri in top) {
                        Debug.WriteLine("Top Order -- Field : {0}; Count: {1}.", ri.Field, ri.GetCount);
                        SearchField sf = lst.Where(c => c.field == ri.Field).FirstOrDefault();
                        if (sf != null) {
                            sf.order = order;
                            sf.hitcount = true;       // IsHitCount for Colouring Text
                            order = order + 1;
                        }
                    }

                }


                // ----------------------------------------------------------------------------------------------
                // Load Not on Hit Count

                // ResponderID
                SearchField sf0 = lst.Where(c => c.name == Resource.str_ResponderID).FirstOrDefault();
                if (sf0 != null) {
                    if (!sf0.order.HasValue) {
                        sf0.order = order;
                        order = order + 1;
                    }
                }

                // 1.9.2.0 (2018-4-18)   Change to Order by Display Name
                // Other Fields
                foreach (SearchField sf in lst.Where(c => !field_lst.Any(d => c.field == d)).OrderBy(c => c.name)) {
                    if (!sf.order.HasValue) {
                        sf.order = order;
                        order = order + 1;
                    }
                }

                // Created, CreatedBy, Updated, UpdatedBy
                foreach (SearchField sf in lst.Where(c => field_lst.Any(d => c.field == d)).OrderBy(c => c.field)) {
                    if (!sf.order.HasValue) {
                        sf.order = order;
                        order = order + 1;
                    }
                }

            }


            // Customize per project here.
            Customize_LoadEntity_DataField(entity, ref lst);


            return lst.OrderBy(c => c.order).ToList();
        }


        partial void Customize_LoadEntity_DataField<T>(T entity, ref List<SearchField> lst);
        #endregion

        static public string StringRemoveColon(string str)
        {
            string ret = str;
            if (ret.Length > 0) {
                if (ret.EndsWith(":")) {
                    ret = ret.Substring(0, ret.Length - 1);
                }
            }
            return ret;
        }

        #endregion
    }

    // This is migrated Rapid but revise some properties name
    #region "SearchParameter"
    public partial class SearchParameter
    {
        public string type { get; set; }                    // String, DoubleOrInt32, DateTime, Boolean

        public string field { get; set; }
        public string parameter { get; set; }
        public string oper { get; set; }

        public string display_field { get; set; }
        public string display_parameter { get; set; }
        public string display_oper { get; set; }

    }
    #endregion

    // This is for Advanced Search
    #region "SearchOperator"
    public partial class SearchOperator
    {
        public string type { get; set; }                    // String, DoubleOrInt32, DateTime, Boolean
        public string oper { get; set; }
        public string name { get; set; }                    // Display Name

        static public List<SearchOperator> LoadData()
        {
            var lst = new List<SearchOperator>();

            string type = "String";
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_Like, oper = "lk" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_BeginWith, oper = "bw" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_EqualTo, oper = "eq" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_NotEqualTo, oper = "ne" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_EndWith, oper = "ew" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_Contain, oper = "ct" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_IsNull, oper = "sn" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_String_IsNotNull, oper = "nn" });

            type = "DoubleOrInt32";
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_EqualTo, oper = "=" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_NotEqualTo, oper = "<>" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_GreaterThan, oper = ">" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_EqualToGreaterThan, oper = ">=" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_LessThan, oper = "<" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_EqualToLessThan, oper = "<=" });

            type = "DateTime";
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Date_On, oper = "=" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Date_After, oper = ">" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Date_Before, oper = "<" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Date_Between, oper = "?" });

            type = "Boolean";
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Boolean_EqualTo, oper = "=" });
            lst.Add(new SearchOperator() { type = type, name = Resource.op_Boolean_NotEqualTo, oper = "<>" });


            type = "Additional";
            lst.Add(new SearchOperator() { type = type, name = Resource.op_DoubleOrInt32_And, oper = "and" });

            return lst;
        }

    }
    #endregion

    // RenameDisplayNameModel
    #region "RenameDisplayNameModel"
    public partial class RenameDisplayNameModel
    {
        public string field { get; set; }
        public string new_display_field { get; set; }
    }
    #endregion


    // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
    // rename from SimpleSearchParams -> SimpleSearchModel
    #region "SimpleSearchModel"
    public partial class SimpleSearchModel
    {
        [StringLength(2550)]
        public string type { get; set; }                     // String, DoubleOrInt32, DateTime, Boolean

        [StringLength(2550)]
        public string field { get; set; }
        [StringLength(10000)]
        public string parameter { get; set; }

        [StringLength(2550)]
        public string display_field { get; set; }
        [StringLength(2550)]
        public string display_parameter { get; set; }

        public int? page_num { get; set; }
    }
    #endregion

    #region "AdvancedSearchModel"
    public partial class AdvancedSearchModel
    {
        public IEnumerable<SearchParameter> par { get; set; }
        public int? page_num { get; set; } = 1;
        public bool? bSaveRequest { get; set; } = true;
        public bool? show_all_users { get; set; } = false;              // For SFU
    }
    #endregion


}