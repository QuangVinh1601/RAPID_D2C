using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public partial class DefaultValues
    {
        public string FieldName { get; set; }
        public Type FieldType { get; set; }            
        public Object DefaultValue { get; set; }
        public bool SetValueOnlyForNull { get; set; }
        public string FieldName_Copy { get; set; }

        public DefaultValues(string fn, Type ft, Object dv, bool sv_null = false, string fnc = null)
        {
            FieldName = fn;
            FieldType = ft;
            DefaultValue = dv;
            SetValueOnlyForNull = sv_null;
            FieldName_Copy = fnc;
        }

    }
}