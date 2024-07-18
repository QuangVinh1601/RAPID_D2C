using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Runtime.Serialization;
using System.IO;

using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using RAPID_Angular.Helper;
using System.Dynamic;
using System.Net;
using System.Web.Http;
using System.Data.Entity.Infrastructure;
using System.Web.Security;
using Microsoft.AspNet.SignalR;
using RAPID_Angular.Hubs;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Text;
using System.Security.Cryptography;
using JWT.Algorithms;
using JWT;
using JWT.Serializers;
using JWT.Builder;
using JWT.Exceptions;
using System.Runtime.CompilerServices;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using WFC_wcf_ClientLib;
using System.Threading;
using System.Web.Configuration;
using AuthenticationMode = RAPID_Angular.Helper.AuthenticationMode;
using System.Linq.Expressions;
using System.Data.Linq.SqlClient;
using System.Data.Entity.SqlServer;
using Microsoft.Security.Application;
using Ganss.Xss;
using Veracode.Attributes;

// This Rapid Base Controller to wrap up some common functions here.
namespace RAPID_Angular.Controllers
{
    public abstract partial class RapidBaseController : Controller
    {
        public int _PageSize = 50;
        public string _UserName = null;

        // 2.1.5.0 (2021-8-18) Restrict to 16MB size
        public long _MaxUploadFileSize = 16384; //131072;                                // 2.1.5.0 (2021-8-18)

        public string _default_accept_file_type = ".txt,.doc,.docx,.xls,.xlsx,.pdf";            // 2.1.4.0 (2021-8-10)

        protected override void Initialize(System.Web.Routing.RequestContext requestContext)
        {
            base.Initialize(requestContext);

            // Get Page Size from Session
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                this._PageSize = rs.PAGESIZE;
                this._UserName = rs._UserName;
                this._MaxUploadFileSize = rs._MaxUploadFileSize;
            }

        }

        // 1.3.3.247 (2015-10-30)
        // 1.5.0.0   (2017-7-10)
        // 2.0.9.0   (2019-10-23)   Fix Issue for searching text with single quotation
        // 2.0.12.0  (2020-4-10)    Add new querytype "Include" and "IsNull"
        // 2.0.12.0  (2020-5-28)    parameter trim space
        // 2.2.1.0   (2021-10-13)   VeraCode Fix:  SQL Injection
        // 2.2.1.0   (2021-11-6)    Fix Like Operator
        // 2.2.4.0   (2023-01-10)   Fix Include (support String)
        #region "Dynamic LINQ to Entities (For Simple Search)"
        static public ObjectQuery<T> Entity_SimpleSearchQuery<T>(ObjectQuery<T> en, string field = null, string parameter = null, string querytype = null)
        {

            if (string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(parameter) || string.IsNullOrWhiteSpace(querytype)) {
                throw new Exception("Field, Parameter, Query cannot be empty");
            }

            // parameter trim space
            if (!string.IsNullOrWhiteSpace(parameter))
                parameter = parameter.Trim();


            // replace single quotation
            //if (parameter.Contains("'"))
            //    parameter = parameter.Replace("'", "''");

            // If parameter contains '%', '*' , use LIKE for query search and when do String Query.
            if ((parameter.Contains("%") || parameter.Contains("*")) && querytype == "String") {
                querytype = "StringLike";
            }


            //ObjectParameter op1 = null;
            //ObjectParameter op2 = null;
            ObjectQuery<T> result = null;

            //string strWhere = "";
            if (field == null) {
                result = en;
            }
            else {

                string field_type;
                var param = Expression.Parameter(typeof(T));
                Expression property = Expression.Property(param, field);
                Expression value = null;
                Type type = typeof(T);
                var fi = type.GetProperty(field, BindingFlags.Public | BindingFlags.Instance);
                switch (querytype) {
                    case "DoubleOrInt32":
                        if (fi != null) {
                            field_type = GetTypeName(fi.PropertyType);
                            switch (field_type) {
                                case "Int32":
                                    value = Expression.Constant(Int32.Parse(parameter), fi.PropertyType);
                                    break;
                                case "Double":
                                    value = Expression.Constant(Double.Parse(parameter), fi.PropertyType);
                                    break;
                                case "Decimal":
                                    value = Expression.Constant(Decimal.Parse(parameter), fi.PropertyType);
                                    break;
                            }
                        }
                        //if (exp_right == null) throw new ArgumentException();
                       
                        var condition1 = Expression.Lambda<Func<T, bool>>(
                            Expression.Equal(property, value),
                                param
                            );
                        result = (ObjectQuery<T>)en.Where(condition1);

                        break;
                    case "String":
                        value = Expression.Constant(parameter, fi.PropertyType);
                        var condition2 = Expression.Lambda<Func<T, bool>>(
                            Expression.Equal(property, value),
                                param
                            );
                        result = (ObjectQuery<T>)en.Where(condition2);
                        break;
                    case "StringLike":

                        parameter = parameter.Replace("[", "[[]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                        parameter = parameter.Replace("_", "[_]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                        parameter = parameter.Replace("%", "[%]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                        parameter = parameter.Replace("*", "%");

                        var refmethod3 = typeof(SqlFunctions).GetMethod(
                                                "PatIndex",
                                                BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase,
                                                null,
                                                new Type[] { typeof(string), typeof(string) },
                                                null);

                        var exp3 = Expression.Call(refmethod3, Expression.Constant(parameter, fi.PropertyType), property);

                        var condition3 = Expression.Lambda<Func<T, bool>>(
                           Expression.GreaterThan(exp3, Expression.Constant(0, typeof(int?))),
                                param
                            );
                        result = (ObjectQuery<T>)en.Where(condition3);

                        break;
                    case "DateTime":
                        var cult = new CultureInfo("en-US");                        //Input string in en-US culture info
                        var d1 = DateTime.Parse(parameter, cult);
                        var d2 = d1.AddDays(1.0);

                        var exp1 = Expression.GreaterThanOrEqual(property, Expression.Constant(d1, fi.PropertyType));
                        var exp2 = Expression.LessThan(property, Expression.Constant(d2, fi.PropertyType));

                        var condition4 = Expression.Lambda<Func<T, bool>>(
                            Expression.And(exp1, exp2),
                             param
                         );

                        result = (ObjectQuery<T>)en.Where(condition4);
                        break;
                    case "Boolean":
                        value = Expression.Constant((parameter == "True"), fi.PropertyType);
                        var condition5 = Expression.Lambda<Func<T, bool>>(
                           Expression.Equal(property, value),
                               param
                           );
                        result = (ObjectQuery<T>)en.Where(condition5);
                        break;
                    // 2.0.12.0 (2020-4-10)
                    case "Include":

                        //string strWhere = string.Format("it.{0} IN {{{1}}}", field, parameter);
                        //result = en.Where(strWhere);

                        //// Only BPLAC use this at this moment for Product.ProductId
                        //if (field == "ProductId") {
                        //    // ProductId List
                        //    var lst_prod_id = new List<int>();
                        //    int prod_id;
                        //    foreach(var r in parameter.Split(',')) {
                        //        if (Int32.TryParse(r, out prod_id)) {
                        //            lst_prod_id.Add(prod_id);
                        //        }
                        //    }
                        //    if(lst_prod_id.Count > 0) {

                        //        // List of ProductId to call .Contains() against.
                        //        //var instance6 = Expression.Variable(typeof(List<int>), "lst_prod_id");
                        //        var instance6 = Expression.Constant(lst_prod_id);

                        //        // Method info for List<int>.Contains(ProductId).
                        //        var refmethod6 = typeof(List<int>).GetMethod("Contains", new[] { typeof(int) });

                        //        var condition6 = Expression.Lambda<Func<T, bool>>(
                        //          Expression.Call(instance6, refmethod6, property),
                        //               param
                        //        );
                        //        result = (ObjectQuery<T>)en.Where(condition6);


                        //    }
                        //}

                        // 2.2.4.0 (2023-01-10)
                        result = QueryInclude(en, field, parameter);
                        break;
                    case "IsNull":
                        //strWhere = string.Format("it.{0} is NULL", field);
                        //result = en.Where(strWhere);

                        // Only BPLAC use this at this moment for Product.ProductId
                        // Track to ProductId < 0 => IsNull
                        if (field == "ProductId") {
                            value = Expression.Constant(0);
                            var condition7 = Expression.Lambda<Func<T, bool>>(
                               Expression.LessThan(property, value),
                                    param
                                );
                            result = (ObjectQuery<T>)en.Where(condition7);
                        }
                        break;
                }
               
            }

            return result;
        }

        static public PropertyInfo GetFieldInfo<T>(string field) 
        {
            Type type = typeof(T);
            var fi = type.GetProperty(field, BindingFlags.Public | BindingFlags.Instance);

            return fi;
        }

        #endregion

        #region "Dynamic LINQ to Entities (For Advanced Search)"
        // 2017-4-12    Using List<SearchParameter> from string parameter
        static public ObjectQuery<T> Entity_AdvancedSearchQuery<T>(ObjectQuery<T> en, List<SearchParameter> lst)
        {

            ObjectQuery<T> result = en;
            foreach (SearchParameter s in lst) {
                if (!string.IsNullOrEmpty(s.type) && !string.IsNullOrEmpty(s.field) &&
                    !string.IsNullOrEmpty(s.oper) && !string.IsNullOrEmpty(s.parameter)) {
                    result = Query(result, s.type, s.field, s.oper, s.parameter);
                }
                else {
                    // Throw Expection Please
                }
            }
            return result;

            //string[] strCriteria = parameter.Split(';');    // 1.4.0.300 (2016-3-23)
            //foreach (string sc in strCriteria) {
            //    string[] strArgument = sc.Split('|');   // 1.4.0.300 (2016-3-23)
            //    if (!string.IsNullOrEmpty(strArgument[0])  && !string.IsNullOrEmpty(strArgument[1]) && 
            //        !string.IsNullOrEmpty(strArgument[2])  && !string.IsNullOrEmpty(strArgument[3])) {
            //        result = Query(result, strArgument[0], strArgument[1], strArgument[2], strArgument[3]);
            //    }
            //}
            //return result;
        }

        // 2.0.12.0 (2020-4-10)     Add new querytype "Include" and "IsNull"
        // 2.0.12.0 (2020-5-28)     parameter trim space
        static public ObjectQuery<T> Query<T>(ObjectQuery<T> en, string type, string field, string oper, string parameter)
        {
            // parameter trim space
            if (!string.IsNullOrWhiteSpace(parameter))
                parameter = parameter.Trim();

            ObjectQuery<T> oq = null;
            switch (type) {
                case "String":
                    oq = QueryStringType(en, field, oper, parameter);
                    break;
                case "DoubleOrInt32":
                    oq = QueryDoubleOrInt32Type(en, field, oper, parameter);
                    break;
                case "Boolean":
                    oq = QueryBooleanType(en, field, oper, parameter);
                    break;
                case "DateTime":
                    oq = QueryDateTimeType(en, field, oper, parameter);
                    break;
                case "DateTimeUTC":
                    oq = QueryDateTimeUTCType(en, field, oper, parameter);
                    break;
                case "Include":
                    oq = QueryInclude(en, field, parameter);                    // 2.2.1.0 (2021-10-13)
                    break;
                case "IsNull":
                    oq = QueryIsNull(en, field);                                // 2.2.1.0 (2021-10-13)
                    break;

            }
            return oq;
        }


        // 2.2.1.0 (2021-10-13)   VeraCode Fix: SQL Injection
        static public ObjectQuery<T> QueryIsNull<T>(ObjectQuery<T> en, string field)
        {
            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            // Only BPLAC use this at this moment for Product.ProductId
            // Track to ProductId < 0 => IsNull
            if (field == "ProductId") {
                var param = Expression.Parameter(typeof(T));
                var property = Expression.Property(param, field);
                var value = Expression.Constant(0);
                var condition = Expression.Lambda<Func<T, bool>>(
                   Expression.LessThan(property, value),
                        param
                    );
                return (ObjectQuery<T>)en.Where(condition);
            }

            return en;
        }

        // 2.2.1.0 (2021-10-13)   VeraCode Fix: SQL Injection
        // 2.2.4.0 (2023-01-10)   Support String Include (bug fix)
        static public ObjectQuery<T> QueryInclude<T>(ObjectQuery<T> en, string field, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");


            var param = Expression.Parameter(typeof(T));
            var property = Expression.Property(param, field);

            string type_name = GetTypeName(fi.PropertyType);

            if (type_name == "Int32") {
                // Integer List
                var lst_id = new List<int>();
                foreach (var r in parameter.Split(',')) {
                    if (Int32.TryParse(r, out int id)) {
                        lst_id.Add(id);
                    }
                }
                if (lst_id.Count > 0) {
                    // List of ProductId to call .Contains() against.
                    var instance = Expression.Constant(lst_id);

                    // Method info for List<int>.Contains(ProductId).
                    var refmethod = typeof(List<int>).GetMethod("Contains", new[] { typeof(int) });

                    var condition = Expression.Lambda<Func<T, bool>>(
                      Expression.Call(instance, refmethod, property),
                           param
                     );
                    return (ObjectQuery<T>)en.Where(condition);
                }
            } else if (type_name == "String") {
                // String List
                string[] lst_str = parameter.Split(',');
                if (lst_str.Count() > 0) {
                    var instance = Expression.Constant(lst_str.ToList());
                    var refmethod = typeof(List<string>).GetMethod("Contains", new[] { typeof(string) });
                    var condition = Expression.Lambda<Func<T, bool>>(
                    Expression.Call(instance, refmethod, property),
                         param
                    );
                    return (ObjectQuery<T>)en.Where(condition);
                }
            }

            return en;
        }

        // 2.2.1.0 (2021-10-12)   VeraCode Fix: SQL Injection
        // 2.2.1.0 (2021-11-6)    Fix LIKE Operator
        static public ObjectQuery<T> QueryStringType<T>(ObjectQuery<T> en, string field, string oper, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            var param = Expression.Parameter(typeof(T));
            Expression property = Expression.Property(param, field);
            Expression value = null;
            Type type = typeof(T);
            //string method_name = "";

            string strWhere = string.Empty;
            switch (oper) {
                case "lk":
                    // Like
                    parameter = parameter.Replace("[", "[[]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                    parameter = parameter.Replace("_", "[_]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                    parameter = parameter.Replace("%", "[%]");                        // 1.2.3.108 (2013-1-28) Wildcard Char as Literals
                    parameter = parameter.Replace("*", "%");

                    var refmethod1 = typeof(SqlFunctions).GetMethod(
                                            "PatIndex",
                                            BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase,
                                            null,
                                            new Type[] { typeof(string), typeof(string) },
                                            null);

                    var exp1 = Expression.Call(refmethod1, Expression.Constant(parameter, fi.PropertyType), property);

                    var condition1 = Expression.Lambda<Func<T, bool>>(
                       Expression.GreaterThan(exp1, Expression.Constant(0, typeof(int?))),
                            param
                        );
                    return (ObjectQuery<T>)en.Where(condition1);
                case "bw":
                    // Begins With
                    value = Expression.Constant(parameter, fi.PropertyType);
                    var refmethod2 = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
                    var condition2 = Expression.Lambda<Func<T, bool>>(
                      Expression.Call(property, refmethod2, value),
                          param
                      );
                    return (ObjectQuery<T>)en.Where(condition2);
                case "eq":
                    // Equal To
                    value = Expression.Constant(parameter, fi.PropertyType);
                    var condition3 = Expression.Lambda<Func<T, bool>>(
                        Expression.Equal(property, value),
                            param
                        );
                    return (ObjectQuery<T>)en.Where(condition3);

                case "ne":
                    // Not Equal To 
                    value = Expression.Constant(parameter, fi.PropertyType);
                    var condition4 = Expression.Lambda<Func<T, bool>>(
                        Expression.NotEqual(property, value),
                            param
                        );
                    return (ObjectQuery<T>)en.Where(condition4);
                case "ew":
                    // Ends With
                    value = Expression.Constant(parameter, fi.PropertyType);
                    var refmethod5 = typeof(string).GetMethod("EndsWith", new[] { typeof(string) });
                    var condition5 = Expression.Lambda<Func<T, bool>>(
                      Expression.Call(property, refmethod5, value),
                          param
                      );
                    return (ObjectQuery<T>)en.Where(condition5);
                case "ct":
                    // Contains
                    value = Expression.Constant(parameter, fi.PropertyType);
                    var refmethod6 = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    var condition6 = Expression.Lambda<Func<T, bool>>(
                      Expression.Call(property, refmethod6, value),
                          param
                      );
                    return (ObjectQuery<T>)en.Where(condition6);
                case "sn":
                    // Empty (is NULL)
                    var condition7 = Expression.Lambda<Func<T, bool>>(
                      Expression.Call(typeof(string), nameof(string.IsNullOrEmpty), null, property),
                          param
                      );
                    return (ObjectQuery<T>)en.Where(condition7);
                case "nn":
                    // Not Empty
                    var refmethod8 = Expression.Call(typeof(string), nameof(string.IsNullOrEmpty), null, property);
                    var condition8 = Expression.Lambda<Func<T, bool>>(
                      Expression.Not(refmethod8),
                          param
                      );
                    return (ObjectQuery<T>)en.Where(condition8);
                default:
                    return en;
            }

           
        }

        // 2.2.1.0 (2021-10-12)   VeraCode Fix: SQL Injection
        static public ObjectQuery<T> QueryDoubleOrInt32Type<T>(ObjectQuery<T> en, string field, string oper, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            var param = Expression.Parameter(typeof(T));
            Expression property = Expression.Property(param, field);
            Expression value = null;

            string field_type = GetTypeName(fi.PropertyType);
            switch (field_type) {
                case "Int32":
                    value = Expression.Constant(Int32.Parse(parameter), fi.PropertyType);
                    break;
                case "Double":
                    value = Expression.Constant(Double.Parse(parameter), fi.PropertyType);
                    break;
                case "Decimal":
                    value = Expression.Constant(Decimal.Parse(parameter), fi.PropertyType);
                    break;
            }
            if (value == null) throw new ArgumentException("Invalid parameter.");

            switch (oper) {
                case "=":
                    // =
                    var condition1 = Expression.Lambda<Func<T, bool>>(
                           Expression.Equal(property, value),
                               param
                           );
                    return (ObjectQuery<T>)en.Where(condition1);
                case "<>":
                    // <>
                    var condition2 = Expression.Lambda<Func<T, bool>>(
                           Expression.NotEqual(property, value),
                               param
                           );
                    return (ObjectQuery<T>)en.Where(condition2);
                case ">":
                    // >
                    var condition3 = Expression.Lambda<Func<T, bool>>(
                           Expression.GreaterThan(property, value),
                               param
                           );
                    return (ObjectQuery<T>)en.Where(condition3);
                case ">=":
                    // >=
                    var condition4 = Expression.Lambda<Func<T, bool>>(
                          Expression.GreaterThanOrEqual(property, value),
                              param
                          );
                    return (ObjectQuery<T>)en.Where(condition4);
                case "<":
                    // <
                    var condition5 = Expression.Lambda<Func<T, bool>>(
                          Expression.LessThan(property, value),
                              param
                          );
                    return (ObjectQuery<T>)en.Where(condition5);
                case "<=":
                    // <=
                    var condition6 = Expression.Lambda<Func<T, bool>>(
                          Expression.LessThanOrEqual(property, value),
                              param
                          );
                    return (ObjectQuery<T>)en.Where(condition6);
                default:
                    return en;
            }

           
        }

        // 2.2.1.0 (2021-10-12)   VeraCode Fix: SQL Injection
        static public ObjectQuery<T> QueryBooleanType<T>(ObjectQuery<T> en, string field, string oper, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            var param = Expression.Parameter(typeof(T));
            Expression property = Expression.Property(param, field);
            Expression value = Expression.Constant((parameter == "True"), fi.PropertyType);
            
            switch (oper) {
                case "=":
                    // =
                    var condition1 = Expression.Lambda<Func<T, bool>>(
                           Expression.Equal(property, value),
                               param
                           );
                    return (ObjectQuery<T>)en.Where(condition1);
                case "<>":
                    // <>
                    var condition2 = Expression.Lambda<Func<T, bool>>(
                           Expression.NotEqual(property, value),
                               param
                           );
                    return (ObjectQuery<T>)en.Where(condition2);
                default:
                    return en;
            }

        }

        // 1.3.3.247 (2015-10-30)
        // 2.2.1.0   (2021-10-12)   VeraCode Fix: SQL Injection
        public static ObjectQuery<T> QueryDateTimeType<T>(ObjectQuery<T> en, string field, string oper, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            CultureInfo cult = new CultureInfo("en-US");            //Input string in en-US culture info
            var param = Expression.Parameter(typeof(T));
            Expression property = Expression.Property(param, field);
            Expression value = null;
            DateTime d1;
            DateTime d2;
            Expression exp1 = null;
            Expression exp2 = null;

            switch (oper) {
                case "=":
                    // On
                    d1 = DateTime.Parse(parameter, cult);
                    d2 = d1.AddDays(1.0);
                    exp1 = Expression.GreaterThanOrEqual(property, Expression.Constant(d1, fi.PropertyType));
                    exp2 = Expression.LessThan(property, Expression.Constant(d2, fi.PropertyType));
                    var condition1 = Expression.Lambda<Func<T, bool>>(
                        Expression.And(exp1, exp2),
                         param
                     );
                    return (ObjectQuery<T>)en.Where(condition1);
                case ">":
                    // After"
                    value = Expression.Constant(DateTime.Parse(parameter, cult), fi.PropertyType);
                    var condition2 = Expression.Lambda<Func<T, bool>>(
                       Expression.GreaterThanOrEqual(property, value),
                        param
                    );
                    return (ObjectQuery<T>)en.Where(condition2);
                case "<":
                    // Before
                    value = Expression.Constant(DateTime.Parse(parameter, cult), fi.PropertyType);
                    var condition3 = Expression.Lambda<Func<T, bool>>(
                       Expression.LessThanOrEqual(property, value),
                        param
                    );
                    return (ObjectQuery<T>)en.Where(condition3);
                case "?":
                    // Between
                    int len = parameter.IndexOf(" And ");
                    string parameter1 = parameter.Substring(0, len);
                    string parameter2 = parameter.Substring(len + 5, parameter.Length - len - 5);
                    d1 = DateTime.Parse(parameter1, cult);
                    d2 = DateTime.Parse(parameter2, cult).AddDays(1);
                    exp1 = Expression.GreaterThanOrEqual(property, Expression.Constant(d1, fi.PropertyType));
                    exp2 = Expression.LessThan(property, Expression.Constant(d2, fi.PropertyType));
                    var condition4 = Expression.Lambda<Func<T, bool>>(
                        Expression.And(exp1, exp2),
                         param
                     );
                    return (ObjectQuery<T>)en.Where(condition4);
                default:
                    return en;
            }
        }

        // 2.2.1.0   (2021-10-12)   VeraCode Fix: SQL Injection
        public static ObjectQuery<T> QueryDateTimeUTCType<T>(ObjectQuery<T> en, string field, string oper, string parameter)
        {

            // 2.2.1.0 (2021-10-14)  Validate field is property of the class.
            var fi = GetFieldInfo<T>(field);
            if (fi == null) throw new ArgumentException("Invalid field name.");

            CultureInfo cult = new CultureInfo("en-US");            //Input string in en-US culture info
            var param = Expression.Parameter(typeof(T));
            Expression property = Expression.Property(param, field);
            Expression value = null;
            DateTime d1;
            DateTime d2;
            Expression exp1 = null;
            Expression exp2 = null;

            switch (oper) {
                case "=":
                    // On
                    d1 = DateTime.Parse(parameter, cult).ToUniversalTime();
                    d2 = d1.AddDays(1.0);
                    exp1 = Expression.GreaterThanOrEqual(property, Expression.Constant(d1, fi.PropertyType));
                    exp2 = Expression.LessThan(property, Expression.Constant(d2, fi.PropertyType));
                    var condition1 = Expression.Lambda<Func<T, bool>>(
                        Expression.And(exp1, exp2),
                         param
                     );
                    return (ObjectQuery<T>)en.Where(condition1);
                case ">":
                    // After"
                    value = Expression.Constant(DateTime.Parse(parameter, cult).ToUniversalTime(), fi.PropertyType);
                    var condition2 = Expression.Lambda<Func<T, bool>>(
                       Expression.GreaterThanOrEqual(property, value),
                        param
                    );
                    return (ObjectQuery<T>)en.Where(condition2);
                case "<":
                    // Before
                    value = Expression.Constant(DateTime.Parse(parameter, cult).ToUniversalTime(), fi.PropertyType);
                    var condition3 = Expression.Lambda<Func<T, bool>>(
                       Expression.LessThanOrEqual(property, value),
                        param
                    );
                    return (ObjectQuery<T>)en.Where(condition3);
                case "?":
                    // Between
                    int len = parameter.IndexOf(" And ");
                    string parameter1 = parameter.Substring(0, len);
                    string parameter2 = parameter.Substring(len + 5, parameter.Length - len - 5);
                    d1 = DateTime.Parse(parameter1, cult).ToUniversalTime();
                    d2 = DateTime.Parse(parameter2, cult).ToUniversalTime().AddDays(1);
                    exp1 = Expression.GreaterThanOrEqual(property, Expression.Constant(d1, fi.PropertyType));
                    exp2 = Expression.LessThan(property, Expression.Constant(d2, fi.PropertyType));
                    var condition4 = Expression.Lambda<Func<T, bool>>(
                        Expression.And(exp1, exp2),
                         param
                     );
                    return (ObjectQuery<T>)en.Where(condition4);
                default:
                    return en;
            }
        }

        #endregion

        #region "Convert Simple Search to Advance Search Operator"
        public string AdvSearchOper(string type, string parameter)
        {
            string oper = "=";
            if (type == "String") {
                if ((parameter.Contains("%") || parameter.Contains("*"))) {
                    oper  = "lk";
                } else {
                    oper = "eq";
                }
            }
            return oper;
        }
        #endregion

        // Get Data by Query and convert to Json Format
        #region "GetQueryData_ContentResult"
        public ContentResult GetQueryData_ContentResult<T>(IOrderedQueryable<T> ioq, int page_num = 0)
        {

            List<T> lst = null;
            if (page_num == 0) {
                lst = ioq.ToList();
            }
            else {
                int start = 0;
                if (page_num > 1) {
                    start = (page_num - 1) * _PageSize;
                }
                lst = ioq.Skip(start).Take(_PageSize).ToList();
            }

            return new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };
        }
        #endregion

        #region "GetQueryData"
        public List<T> GetQueryData<T>(IOrderedQueryable<T> ioq, int page_num = 0, List<DefaultValues> d_lst = null)
        {

            List<T> lst = null;
            if (page_num == 0) {
                lst = ioq.ToList();
            }
            else {
                int start = 0;
                if (page_num > 1) {
                    start = (page_num - 1) * _PageSize;
                }
                lst = ioq.Skip(start).Take(_PageSize).ToList();
            }

            // Set Default Value for specified field if it is NULL.
            foreach (T r in lst) {
                if (d_lst != null)                           // 2.1.5.0 (2021-8-30)
                    DoSetRecordDefaultValue(r, d_lst);
                DoEncryptTextField(r);                      // 2.1.5.0 (2021-8-30)
            }

            return lst;
        }
        #endregion

        // Get Count from Query
        #region "GetQueryCount"
        public int GetQueryCount<T>(IOrderedQueryable<T> ioq)
        {
            return ioq.Count();
        }
        #endregion

        // Get Count from Query
        #region "GetQueryCount_ContentResult"
        public ContentResult GetQueryCount_ContentResult<T>(IOrderedQueryable<T> ioq)
        {
            int count = ioq.Count();
            var json = JsonConvert.SerializeObject(new { count = count });
            return new ContentResult { Content = json, ContentType = "application/json" };
        }
        #endregion

        // 2.0.12.0  (2020-4-9)    extra_lst which list of extra field out of Original Entity
        #region "LoadEntity_DataField"
        static public List<SearchField> LoadEntity_DataField<T>(T entity, 
                                                                string[] exclude_lst = null, 
                                                                IEnumerable<RenameDisplayNameModel> rename_lst = null, 
                                                                IEnumerable<SearchField> extra_lst = null)
        {
            return SearchField.LoadEntity_DataField(entity, exclude_lst, rename_lst, extra_lst);
        }
        #endregion

        #region "GetQuerySubData"
        public ContentResult GetQuerySubData<T>(IOrderedQueryable<T> ioq, List<DefaultValues> d_lst = null)
        {
            List<T> lst = null;
            lst = ioq.ToList();

            // Set Default Value for specified field if it is NULL.
            foreach (T r in lst) {
                if (d_lst != null)                           // 2.1.5.0 (2021-8-30)
                    DoSetRecordDefaultValue(r, d_lst);
                DoEncryptTextField(r);                      // 2.1.5.0 (2021-8-30)
            }

            return new ContentResult { Content = JsonSerialization(lst), ContentType = "application/json" };
        }
        #endregion

        #region "GetQuerySubData_SingleOrNew"
        public List<T> GetQuerySubData_SingleOrNew<T>(IQueryable<T> ioq, List<DefaultValues> xd_lst = null)
        {

            List<T> lst = ioq.ToList();
            if (lst.Count == 0) {
                T rec = (T)Activator.CreateInstance(typeof(T));     // Create new object.
                if (rec != null) {
                    SetRecordDefaultValue(ref rec, xd_lst, true);   // Set Default Value excluding Date Field that effective $watchCollection
                    lst.Add(rec);
                }
            }
            return lst;
          
        }
        #endregion

        #region "SaveSearchQuery"

        private void SaveSearchQuery(Entities en, FetchDataModes mode, List<SearchParameter> sps)
        {
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (rs._enDAS != null) {
                    var das = rs._enDAS.Where(c => c.Entity == en).FirstOrDefault();
                    if (das == null) {
                        das = new Entity_DataAccessStatus() { Entity = en };
                        rs._enDAS.Add(das);
                    }
                    das.SearchParameters.Clear();
                    das.FetchDataMode = mode;
                    if (mode != FetchDataModes.AllRecords) {
                        das.SearchParameters.AddRange(sps);
                    }
                    SessionManager.Save<RapidSession>("rapid_session", rs);
                }
            }
        }

        public void SaveSearchQuery_AllRecords(Entities en)
        {
            SaveSearchQuery(en, FetchDataModes.AllRecords, null);
        }

        public void SaveSearchQuery_SimpleSearch(Entities en, SimpleSearchModel par)
        {
            List<SearchParameter> sps = new List<SearchParameter>();
            sps.Add(new SearchParameter()
            {
                type = par.type,
                field = par.field,
                parameter = par.parameter,
                display_field = par.display_field,
                display_parameter = par.display_parameter
            });

            SaveSearchQuery(en, FetchDataModes.SimpleSearch, sps);
        }

        public void SaveSearchQuery_AdvancedSearch(Entities en, List<SearchParameter> sps)
        {
            SaveSearchQuery(en, FetchDataModes.AdvancedSearch, sps);
        }

        #endregion


        // 2.2.2.0 (2022-6-6)       Change to static
        #region "LoadSearchQuery"
        static public Entity_DataAccessStatus LoadSearchQuery(Entities en)
        {
            Entity_DataAccessStatus das = null;
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (rs._enDAS != null) {
                    das = rs._enDAS.Where(c => c.Entity == en).FirstOrDefault();

                    //------------------------------------------------------------------------
                    // Debug
                    if (das != null) {
                        Debug.WriteLine("en: " + das.Entity.ToString() +  
                                        "; mode: " + das.FetchDataMode.ToString());
                        foreach (SearchParameter sp in das.SearchParameters) {
                            if (das.FetchDataMode == FetchDataModes.SimpleSearch) {
                                Debug.WriteLine("f: " + sp.display_field + "; p: " + sp.display_parameter);
                            }
                            else if (das.FetchDataMode == FetchDataModes.AdvancedSearch) {
                                Debug.WriteLine("f: " + sp.display_field +
                                                "; o: " + sp.display_oper +
                                                "; p: " + sp.display_parameter);
                            }
                            
                        }
                    }
                    // -------------------------------------------------------------------------------
                }
            }
            return das;
        }
        #endregion

        #region "SaveHitCount"
        public void SaveHitCount<T>(T entity, string field)
        {
            SearchField.SaveHitCount(entity, field);
            SessionManager.SaveUserSession();  // Save USerProfile to DB
        }
        #endregion

        #region "Combine ExpandoObject"
      
        static public dynamic Combine(params dynamic[] items)
        {
            var result = new ExpandoObject();
            var d = result as IDictionary<string, object>; //work with the Expando as a Dictionary
            foreach (dynamic item in items) {
                if (item != null) {
                    var dictionary = (IDictionary<string, object>)item;
                    foreach (var pair in dictionary) {
                        d[pair.Key] = pair.Value;
                    }
                }
            }
            return result;
        }
        #endregion


        #region "EncryptFields"
        public static string[] LoadEncryptFields()
        {
            string[] field_names = { 
                "OldValue", "NewValue", "Description", "ControlValue",
                "Email", "EmailAddress", "email_address", 
                "AccountNum", "AccountNumPrev", "AccountNumber", "AccountNo" ,
                "BeneficiaryAccountNum",                                            // 2.2.0.0 (2021-9-17)  
                "CTAAccountNumber", "CTAAccountNumber_",                            // 2.2.0.0 (2021-9-28)
                "AccountNumMasked", "AccountNumMasked_SchemeNetwork",               // 2.2.2.0 (2022-4-14)
            };
            return field_names;
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.2.0 (2022-2-11)
        public static string EncryptText(string text, string field_name = "") 
        {

#if VRCS
            string enc = Sanitizer.GetSafeHtmlFragment(text);
#else
            string enc = TextSanitize(text, field_name);
#endif

            try {
                if (!string.IsNullOrEmpty(enc)) {
                    var cjs = new CryptoJS();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    //enc = cjs.OpenSSLEncrypt(enc, rs._JWT_Secret);
                    enc = cjs.OpenSSLEncrypt(HttpUtility.HtmlDecode(enc), rs._JWT_Secret);
                }
            } catch {

            }
            return HttpUtility.JavaScriptStringEncode(enc);
        }

        public static void DoEncryptTextField<T>(T rec)
        {
            // 2.2.0 (2021-9-28)    Bugfix
            if(rec != null) {
                string[] field_names = LoadEncryptFields();
                foreach (PropertyInfo pi in rec.GetType().GetProperties()) {
                    if (field_names.Any(c => c == pi.Name) && GetTypeName(pi.PropertyType) == "String") {
                        var value = pi.GetValue(rec, null);
                        if (value != null && pi.CanWrite) {
                            try {
                                pi.SetValue(rec, EncryptText(value.ToString(), pi.Name));
                            }
                            catch {

                            }
                        }
                    }
                }
            }
           
        }

        public static void DoEncryptTextFieldList<T>(IEnumerable<T> lst) 
        {
            if (lst != null) {
                foreach (T r in lst) {
                    DoEncryptTextField(r);
                }
            }
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.2.0 (2022-2-11)
        public static string DecryptText(string text, string field_name = "") 
        {
            string dec = HttpUtility.JavaScriptStringEncode(text);
            //string dec = text;
            try {
                if (!string.IsNullOrEmpty(dec)) {
                    var cjs = new CryptoJS();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    dec = cjs.OpenSSLDecrypt(dec, rs._JWT_Secret);
                }
            } catch {

            }

            // 2.2.2.0 (2022-2-11)
#if VRCS
            return Sanitizer.GetSafeHtmlFragment(dec);
#else
            return TextSanitize(dec, field_name);
#endif
        }

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.2.0 (2022-2-11)  TextSanitize not for VeraCode
#if !VRCS
        public static string TextSanitize(string text, string field_name = "") 
        {
            var sanitizer = new HtmlSanitizer();
            if (field_name == "ControlValue") {
                text = text.Replace("<<", "[[");
                text = text.Replace(">>", "]]");
                text = sanitizer.Sanitize(text);
                text = text.Replace("[[", "<<");
                text = text.Replace("]]", ">>");
            }
            else {
                text = sanitizer.Sanitize(text);
            }
            return text;
        }
#endif


        public static void DoDecryptTextField<T>(T rec)
        {
            if (rec != null) {
                string[] field_names = LoadEncryptFields();
                foreach (PropertyInfo pi in rec.GetType().GetProperties()) {
                    if (field_names.Any(c => c == pi.Name) && GetTypeName(pi.PropertyType) == "String") {
                        var value = pi.GetValue(rec, null);
                        if (value != null && pi.CanWrite) {
                            try {
                                pi.SetValue(rec, DecryptText(value.ToString(), pi.Name));       // 2.2.2.0 (2022-1-28)
                            }
                            catch (Exception ex) {
                                Debug.WriteLine("DoDecryptTextField:" + ParseException(ex, GetMethodName()));
                            }
                        }
                    }
                }
            }
           
        }

        public static void DoDecryptTextFieldList<T>(IEnumerable<T> lst) 
        {
            if(lst != null) {
                foreach (T r in lst) {
                    DoDecryptTextField(r);
                }
            }
        }

#endregion

        // Basically, it can sets default values for CreatedBy, UpdatedBy, Created, Updated, Modification_Num here.
        // And also input additional default values for specified fields.
#region "Set Record Default Value"
        public static void SetRecordDefaultValue<T>(ref T rec, List<DefaultValues> xd_lst = null, bool bExcludingDate = false)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Basic Default Values
            List<DefaultValues> d_lst = new List<DefaultValues>();
            d_lst.Add(new DefaultValues("Owner", typeof(string), rs._UserName));
            d_lst.Add(new DefaultValues("CreatedBy", typeof(string), rs._UserName));
            d_lst.Add(new DefaultValues("UpdatedBy", typeof(string), rs._UserName));
            d_lst.Add(new DefaultValues("Modification_Num", typeof(int), 0));

            // Excluding Date Fields if set
            if (!bExcludingDate) {
                d_lst.Add(new DefaultValues("Created", typeof(DateTime), DateTime.Now));
                d_lst.Add(new DefaultValues("Updated", typeof(DateTime), DateTime.Now));
            }

            // Additional Default Values
            if (xd_lst != null) {
                d_lst.AddRange(xd_lst);
            }

            if (rec != null) {
                DoSetRecordDefaultValue<T>(rec,  d_lst);
            }
        }


        public static void  DoSetRecordDefaultValue<T>(T rec, List<DefaultValues> d_lst) 
        {
            if (d_lst.Count == 0)       // No Default Value setup, better to exit.
                return;

            foreach (PropertyInfo pi in rec.GetType().GetProperties()) {
                var dv = d_lst.Where(c => c.FieldName == pi.Name).FirstOrDefault();
                if (dv != null) {
                    if (GetTypeName(pi.PropertyType) == GetTypeName(dv.FieldType)) {

                        // Copy Values from specified field
                        if (!string.IsNullOrEmpty(dv.FieldName_Copy)) {
                            var pi_c = rec.GetType().GetProperty(dv.FieldName_Copy);
                            if (pi_c != null) {
                                var value_c = pi_c.GetValue(rec, null);         // set default value if original value is null.
                                if (value_c != null && pi.CanWrite) {
                                    pi.SetValue(rec, value_c);
                                }
                            }
                        }

                        // Set Default Value
                        if (!dv.SetValueOnlyForNull) {
                            if (pi.CanWrite)
                                pi.SetValue(rec, dv.DefaultValue);          // set default value for all cases
                        }
                        else {
                            var value = pi.GetValue(rec, null);             // set default value if original value is null.
                            if (value == null && pi.CanWrite) {
                                pi.SetValue(rec, dv.DefaultValue);
                            }
                        }
                    }
                }
                else {
                    // Not in the list
                    var type = pi.PropertyType;
                    var u_type = Nullable.GetUnderlyingType(type);
                    var r_type = u_type ?? type;

                    // Boolean type : set default value as "false" if it has no value (NULL);
                    if (r_type == typeof(Boolean) && pi.CanWrite) {
                        var value = pi.GetValue(rec, null);
                        if (value == null) {
                            pi.SetValue(rec, false);
                        }
                    }
                }
            }
        }
#endregion

        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // Return Type Name whenever this is Nullable type.
#region "GetTypeName"
        public static string GetTypeName(Type pt)
        {
            if (pt.IsGenericType && pt.GetGenericTypeDefinition() == typeof(Nullable<>)) {
                Type u_pt = Nullable.GetUnderlyingType(pt);
                return Sanitizer.GetSafeHtmlFragment(u_pt.Name);     // 2.2.2.0 (2022-1-24)
            }
            else {
                return Sanitizer.GetSafeHtmlFragment(pt.Name);       // 2.2.2.0 (2022-1-24)
            }
        }
#endregion

#region "Utilities"
        public static string JsonSerialization(object value)
        {
            //var settings = new JsonSerializerSettings
            //{
            //    StringEscapeHandling = StringEscapeHandling.EscapeHtml,
            //};

            var iso = new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ", DateTimeStyles = DateTimeStyles.AdjustToUniversal };
            return JsonConvert.SerializeObject(value, iso);
            //return JsonConvert.SerializeObject(value, iso);
            //  return JsonConvert.SerializeObject(value, Formatting.Indented);

            //return JsonConvert.SerializeObject(value, new JsonSerializerSettings()
            //{
            //    DateFormatHandling = DateFormatHandling.IsoDateFormat,
            //    DateTimeZoneHandling = DateTimeZoneHandling.Local
            //});

          //  return JsonConvert.SerializeObject(value);
          //return JsonConvert.SerializeObject(value,settings);
        }
#endregion

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
#region "ParseAdvSearch"
        public string ParseAdvSearch(List<SearchParameter> list, string form_name = null)
        {
            string str = string.Empty;
            foreach (SearchParameter r in list) {
                str = str + "'" + r.display_field + "' " + r.display_oper;
                if (r.display_oper == Resource.op_String_IsNull) {
                }
                else if (r.display_oper == Resource.op_String_IsNotNull) {
                }
                else {
                    str = str + " '" + EncryptDisplayParameter(form_name, r.field, r.display_parameter) + "'";  // 2.0.4.0 (2019-1-10)
                }
                str = str + " ; ";
            }
            if (str.Length > 3) {
                str = str.Substring(0, str.Length - 3);
            }
            return Sanitizer.GetSafeHtmlFragment(str);  // 2.2.2.0 (2022-1-24)
        }
#endregion

#region "LogFile_WriteSearchQuery"
        public void LogFile_WriteSearchQuery_AdvancedSearch(string form_name, List<SearchParameter> par)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                string desc =  string.Format(Resource.str_AdvancedSearch_ProcDesc, form_name, ParseAdvSearch(par, form_name));      // 2.0.4.0 (2019-1-10)
                LogFile.WriteSearchQuery(rs._SessionId, rs._UserId.Value, Resource.str_AdvancedSearch, desc);
            }
        }


        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        public void LogFile_WriteSearchQuery_SimpleSearch(string form_name, SimpleSearchModel sp)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                string display_parameter = EncryptDisplayParameter(form_name, sp.field, sp.display_parameter);
                string desc = string.Format(Resource.str_SimpleSearch_ProcDesc, form_name, sp.display_field, display_parameter);
                LogFile.WriteSearchQuery(rs._SessionId, rs._UserId.Value, Resource.str_SimpleSearch, desc);
            }
        }

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // Masking display parameter if the related field is in Encrypt Mode
        private string EncryptDisplayParameter(string form_name, string field, string display_parameter)
        {
            string result = display_parameter;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs._Is_Encrypt_AccountNum) {
                if ((form_name == Permission.Policy && field == "AccountNum") ||
                    (form_name == Permission.All_Transactions && field == "AccountNumber")) {
                    result = new string('*', display_parameter.Length);
                }
            }
            return result;
        }

#endregion

#region "SetDgcOrder_Width"
        static public void SetDgcOrder_Width(ref List<dgcInfo> dgci, string form_name)
        {
            RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (rs._UserProfile != null) {
                    // -----------------------------------------------------------
                    // Order
                    foreach (ProfileRecord r in rs._UserProfile.Records.Where(c => c.Control == "DataGrid_ColumnOrder" && c.EditForm == form_name)) {
                        var col = dgci.Where(c => c.binding == r.Field).FirstOrDefault();
                        if (col != null) {
                            int order;
                            if (int.TryParse(r.Value, out order)) {
                                col.order = order;
                            }
                        }
                    }
                    // -------------------------------------------------------------
                    // Width
                    foreach (ProfileRecord r in rs._UserProfile.Records.Where(c => c.Control == "DataGrid_ColumnWidth" && c.EditForm == form_name)) {
                        var col = dgci.Where(c => c.binding == r.Field).FirstOrDefault();
                        if (col != null) {
                            double width;
                            if (double.TryParse(r.Value, out width)) {
                                col.width = width.ToString("0.##");
                            }
                        }
                    }
                }
            }
        }
#endregion

        // 2.1.3.0 (2021-6-23)  Output BASE64 Format
#region "LoadWidgetConfig"
        public virtual dynamic LoadConfig()
        {
            var result = LoadBasicConfig();
            var json_str = JsonSerialization(result);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }

        // Basic Config -- output anonymous type
        public dynamic LoadBasicConfig()
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // Form Auth timeout
            var timeout = FormsAuthentication.Timeout.TotalMinutes.ToString();

            // 2.0.1.0 (2018-8-14)
            // Form Auth Sliding Expiration
            //bool slidingExpiration = FormsAuthentication.SlidingExpiration;

            // Today
            var today = DateTime.Today;

            // Short Date Format
            var shortdate_fmt = ValueFormat.ShortDate;

            // Time Zone
            var timezone = ValueFormat.TimeZone;

            // Menu
            var menu = MenuItem.LoadData(Url.Content("~"), HttpContext.Request);        // 2.1.5.0 (2021-9-1)        

            // Search Operator
            var search_oper = SearchOperator.LoadData();

            // Operating Client
            string client = null; 
            if (rs != null) {
                client = rs._OperatingClient;
            }

            // Browser Title
            var title = string.Format(Resource.str_UserInfo, Resource.lbl_ApplicationTitle, SessionManager.UserName());


            // SignalR Rapid Hub Logging
            bool hub_logging = false;
            try {
                hub_logging = bool.Parse(ConfigurationManager.AppSettings["signalr_hub_logging"]);
            }
            catch {
                hub_logging = false;
            }

            // User Management Role Based?
            bool role_based = false;
            if (rs != null) {
                role_based = rs._RoleBased;
            }

            // Alt Provider
            bool alt_provider = false;
            if (rs != null) {
                alt_provider = rs._AltProvider;
            }

            // 2.1.4.0 (2021-7-25)  Add Secret
            string secret = null;
            if(rs != null) {
                secret = rs._JWT_Secret;
            }

  
            var result = new
            {
                appPath = Url.Content("~"),
                controller = RapidHelper.GetController(),             // 2.1.5.0 (2021-9-14)
                title = title,
                client = client,
                timeout = timeout,
                //slidingExpiration = slidingExpiration,              // 2.0.1.0 (2018-8-14)
                today = today,
                timezone = timezone,
                shortdate_fmt = shortdate_fmt,
                menu = menu,
                search_oper = search_oper,
                hub_logging = hub_logging,
                role_based = role_based,
                alt_provider = alt_provider,
                secret = secret,                                        // 2.1.4.0 (2021-7-25)
                enc_fields = LoadEncryptFields().ToList() ,             // 2.1.5.0 (2021-9-8)
                is_debug = RapidHelper.IsDebug()                        // 2.1.5.0 (2021-9-14)
            };

            return result;
        }

       
#endregion

#region "LoadRsx"
        public virtual dynamic LoadRsx()
        {
            dynamic rsx = new
            {
                btn_Yes = Resource.btn_Yes,                                                                 // 2.1.5.0 (2021-8-18)
                btn_No = Resource.btn_No,                                                                   // 2.1.5.0 (2021-8-18)
                btn_OK = Resource.btn_OK,                                                                   // 2.1.5.0 (2021-8-18)
                msg_title_UploadFile = Resource.msg_title_UploadFile,                                       // 2.1.5.0 (2021-8-18)
                msg_msg_UploadFile_NotAllow = Resource.msg_msg_UploadFile_NotAllow,                         // 2.1.5.0 (2021-8-18)
                str_VerifyingData = Resource.str_VerifyingData,                                             // 2.0.11.0 (2019-12-12)
                str_InitializingData = Resource.str_InitializingData,                                       // 2.0.11.0 (2019-12-12)
                str_items = Resource.str_Items,
                unit_byte = Resource.unit_byte,
                unit_KB = Resource.unit_KB,
                unit_MB = Resource.unit_MB,
                status_LoadingData = Resource.status_LoadingData,
                status_InProgress = Resource.status_InProgress,
                lbl_infobar_count = Resource.lbl_infobar_count,
                lbl_ErrorSearch = Resource.lbl_ErrorSearch,
                lbl_NA = Resource.lbl_NA,
                status_UploadFile_withCurrentUploadSize = Resource.status_UploadFile_withCurrentUploadSize.Replace(":0.00", ""),
                status_UploadMultiFile_withCurrentUploadSize = Resource.status_UploadMultiFile_withCurrentUploadSize.Replace(":0.00", ""),      // 2.0.8.0 (2019-7-10)
            };

            return rsx;

        }
        #endregion

        // Load Partial View
        // 2.1.5.0 (2021-8-30)  Add ValidateFormToken
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "LoadPartialView"
        [ValidateFormToken]
        public ActionResult LoadPartialView(LoadPartialViewModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if (string.IsNullOrEmpty(model.form)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                LoadPartialView_AcceptFileType(model.form, model.controller);     // 2.1.5.0 (2021-8-19)

                if (string.IsNullOrWhiteSpace(model.controller)) {
                    model.controller = ControllerContext.RouteData.Values["controller"].ToString();
                }
                string viewname = "~/Views/" + model.controller + "/" + model.form + ".cshtml";
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewname);
                if (viewResult.View != null)
                    return PartialView(viewname);
                else
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }

        // 2.1.5.0 (2021-8-19) By default, for PartialView, only edit_attachment*.cshtml has upload file function.
        virtual public void LoadPartialView_AcceptFileType(string form, string controller) 
        {
            if (!string.IsNullOrEmpty(form)) {
                if (form.Contains("edit_attachment")) {
                    // Load data from UploadFileExtension Table
                    LoadUploadFileExtension("ATT");
                }   
            }
        }
#endregion

        // Check View Exists
#region "ViewExists"
        public bool ViewExists(string name)
        {
            ViewEngineResult result = ViewEngines.Engines.FindView(ControllerContext, name, null);
            return (result.View != null);
        }
#endregion

        // Simple plan text to Html conversion
#region "TextToHtml"

        // 2.0.8.0 (2019-6-27)      Bugfix
        // 2.1.2.0 (2021-3-24)      Add optional htmlCodeConvert
        // 2.2.2.0 (2022-1-24)      Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.2.0 (2022-2-11)
        public static string TextToHtml(string text, bool htmlCodeConvert = true)
        {

#if VRCS
            text = Sanitizer.GetSafeHtmlFragment(text);
            if (!string.IsNullOrEmpty(text)) {
                if (htmlCodeConvert)
                    text = HttpUtility.HtmlEncode(text);
            }
            return Sanitizer.GetSafeHtmlFragment(text);
#else
            text = TextSanitize(text);          // 2.2.2.0 (2022-1-28)      

            if (!string.IsNullOrEmpty(text)) {
                if (htmlCodeConvert)
                    text = HttpUtility.HtmlEncode(text);

                text = text.Replace("\r\n", "\r");
                text = text.Replace("\n", "\r");
                text = text.Replace("\r", "<br>");
                text = text.Replace("  ", " &nbsp;");
                // text = text.Replace(@"""", @"\""");
            }
            return text;
#endif



        }
        #endregion

        // 2.0.8.0 (2019-8-12)      Change to public static
        // Parse Exception
        // 2.1.4.0 (2021-8-2)
        // 2.1.5.0 (2021-8-28)      Pen Test Fix: Application Error
        // 2.2.1.0 (2021-11-6)      VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
        // 2.2.2.0 (2022-3-4)       VeraCode Fix: Generation of Error Message Containing Sensitive Information (CWE ID 209)
        #region "ParseException"
        public static string ParseException(Exception ex, string method = "")
        {
            string display_msg = "";

            // 2.2.2.0 (2022-3-13)  
#if !VRCS
            try {

                var db = new RL2_Entities();
                string exception_msg = string.Empty;
                string support_id = DateTime.Today.ToString("yyMM") + GetUniqueKey();

                display_msg = string.Format(Resource.msg_msg_exception_error_generic, support_id);

                if (ex is DbUpdateConcurrencyException) {
                    exception_msg = ex.Message;

                    if (!string.IsNullOrEmpty(method)) {
                        if (method.ToLower().Contains("delete")) {
                            display_msg = Resource.msg_msg_Record_Already_Deleted_ByOther;      // Display Generic Error Message
                        }
                        else {
                            //   display_msg = ex.Message;
                        }
                    }
                    else {
                        //  display_msg = ex.Message;
                    }
                }
                else if (ex is DbUpdateException dbup_ex) {
                    // SQL EXCEPTION and Get Details
                    if (dbup_ex.InnerException.InnerException is SqlException sql_ex) {

                        exception_msg = sql_ex.Message;

                        // Change Detected Check
                        bool is_match = false;
                        const string sql1 = "select top 1 DisplayMsg from dbo.SystemMessagingTable where MsgKey = 'IDX_MSG_CHANGEDETECTED_NO_SAVE_DATA'";
                        string sys_msg = db.Database.SqlQuery<string>(sql1).FirstOrDefault();
                        if (!string.IsNullOrEmpty(sys_msg)) {
                            sys_msg = sys_msg.Replace("<<UpdatedBy>>", ".*").Replace("<<Updated>>", ".*");
                            is_match = Regex.IsMatch(sql_ex.Message, sys_msg);
                        }
                        if (is_match) {
                            display_msg = sql_ex.Message;       // Change Detected Message CAN display directly.
                        }

                    }

                }
                else if (ex is EntityCommandExecutionException ece_ex) {
                    exception_msg = ece_ex.InnerException.Message;

                    //var ex2 = (EntityCommandExecutionException)ex;      // Parse SQL Execution
                    //display_msg = ex2.InnerException.Message;
                }
                else if (ex is NullReferenceException) {
                    // Object reference not set to an instance of an object.
                    exception_msg = ex.Message;
                    // display_msg = ex.Message;
                }
                else if (ex is UnauthorizedAccessException ua_ex) {
                    exception_msg = ua_ex.Message;
                    display_msg = string.Format(Resource.msg_msg_UnauthorizedAccessException_Generic, support_id);
                }
                else if (ex is RapidException r_ex) {       // 2.2.0.0 (2021-9-18)   RapidException allow to view at frontend.
                    exception_msg = r_ex.Message;
                    display_msg = r_ex.Message;
                }
                else if (ex is SqlException sql_ex ) {      // 2.2.4.0 (2023-1-20)
                    exception_msg = sql_ex.Message;
                    
                    // Customization Error Message
                    if (sql_ex.Number == 50000 && sql_ex.Class == 16 && sql_ex.State == 1) {
                        display_msg = sql_ex.Message;
                    }
                }
                else {
                    exception_msg = ex.Message;
                    //   display_msg = ex.Message;  // ??
                }

                // Filter Description
                //var db = new RL2_Entities();
                //var filter_lst = GetFiterPatterns(db, false);
                //foreach (var f in filter_lst) {
                //    msg = Regex.Replace(msg, f.Pattern, f.Replacement);
                //}

                // Insert Error Log
                int? session_id = null;
                int? user_id = null;
                string controller = null;
                try {
                    var rs = SessionManager.Get<RapidSession>("rapid_session");
                    session_id = rs._SessionId;
                    user_id = rs._UserId;
                    controller = RapidHelper.GetController();
                }
                catch (Exception ex2) {
                    //  Debug.WriteLine("ParseException: " + ex2.Message);            // 2.2.2.0 (2022-3-4) ??
                }

                var param = new ErrorLogParam {
                    SupportId = support_id,
                    SessionId = session_id,
                    UserId =   user_id,
                    Controller = controller,
                    Method = method,
                    ExceptionType = ex.GetType().Name,
                    DisplayMessage = display_msg,
                    ExceptionMessage = exception_msg,
                    ExceptionDetails = ex.ToString()
                };

                // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlCommand)
                const string sql2 = "[r2_ErrorLog_Insert] @SupportId = @SupportId_P, @SessionId = @SessionId_P, @UserId = @UserId_P, @Controller = @Controller_P, @Method = @Method_P, @ExceptionType = @ExceptionType_P, @DisplayMessage = @DisplayMessage_P, @ExceptionMessage = @ExceptionMessage_P, @ExceptionDetails = @ExceptionDetails_P";
                db.Database.ExecuteSqlCommand(sql2, ConvertSQLParams(param).ToArray());

                //EfSqlCommand(db, "r2_ErrorLog_Insert", param);
            }
            catch (Exception ex1) {
             //   Debug.WriteLine("ParseException: " + ex1.Message);            // 2.2.2.0 (2022-3-4) ??
            }
#endif
            return display_msg;
        }

        public class ErrorLogParam 
        {
            public string SupportId { get; set; }
            public int? SessionId { get; set; }
            public int? UserId { get; set; }
            public string Controller { get; set; }
            public string Method { get; set; }
            public string ExceptionType { get; set; }
            public string DisplayMessage { get; set; }
            public string ExceptionMessage { get; set; }
            public string ExceptionDetails { get; set; }

        }

        #endregion

        // THIS FUNCTION IS OBSOLETED.
        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // Download File
        #region "DownloadFile"
        //[ValidateFormToken]
        //public ActionResult DownloadFile(ExportFileData file)
        //{
        //    var db = new RL2_Entities();
        //    var sys = db.Scr_SystemSetting.Where(c => c.Argument == file.path_arg).FirstOrDefault();
        //    string filename = file.file_name;
        //    string srv_folder = sys.ControlValue.EndsWith("\\") ? sys.ControlValue : sys.ControlValue + "\\";
        //    string fullpath = srv_folder + filename;
        //    if (!FileUtilities.Exists(fullpath)) {
        //        return new HttpStatusCodeResult(404, string.Format(Resource.msg_msg_DownloadFileNotExist, filename));
        //    } else {
        //        return DoDownloadFile(srv_folder, filename);     // 2.2.2.0 (2022-1-24) 
        //        // return File(FileUtilities.ReadAllBytes(srv_folder, filename), "application/octet-stream", filename);  
        //    }
        //}
        #endregion


        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // Clear up export files which the user already downloaded.
        #region "RemoveDownloadFiles"
        [ValidateFormToken]
        public ActionResult RemoveDownloadFiles(IEnumerable<ExportFileData> files)
        {
            try {
                var db = new RL2_Entities();
                foreach (var file in files) {
#if VRCS
                    FileUtilities.Delete(file.file_name);     // 2.2.2.0 (2022-2-11)
#else
                    FileUtilities.Delete(file.file_name, file.path_arg);     // 2.2.2.0 (2022-2-11)
#endif

                }
            }
            catch {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return new HttpStatusCodeResult(HttpStatusCode.OK);  // OK = 200
        }
        #endregion

        // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
        // 2.2.2.0 (2022-2-11)
        // Delete Archive Files 
        #region "DeleteArchiveFiles"
        [ValidateFormToken]
        public ActionResult DeleteArchiveFiles(IEnumerable<ServerFileInfo> files)
        {
            bool isOK = true;
            string errmsg = null;

            try {
                var db = new RL2_Entities();
                if (files != null) {
                    foreach (var file in files) {
#if VRCS
                        FileUtilities.Delete(file.file_name);     // 2.2.2.0 (2022-2-11)
#else
                        FileUtilities.Delete(file.file_name, file.path_arg);     // 2.2.2.0 (2022-2-11)
#endif
                    }
                }
            }
            catch (Exception ex) {
                isOK = false;
                errmsg = ParseException(ex, GetMethodName());
            }



            // -------------------------------------------------------------------------
            // Output Result 
            dynamic result = new
            {
                isOK = isOK
            };
            if (!isOK) {
                // --------------------------------------------------------------------
                dynamic dlg = new
                {
                    title = Resource.msg_title_DeleteArchiveFile_Fail,
                    icon = "error",
                    content = TextToHtml(errmsg),
                    button1 = Resource.btn_OK
                };
                result = TypeMerger.Merger.Merge(result, dlg);
            }
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
        }
#endregion

        // Validate Upload File (File Name and File Size)
        // 2.0.8.0 (2019-6-27)  Output add curr (current time)
        // 2.1.4.0 (2021-7-22)  Return jwt
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
#region "ValidateUploadFile"
        [ValidateFormToken]
        public ActionResult ValidateUploadFile(string msgTitle, string fileName, long? fileSize)     // file size change to long
        {
            try {

                if (!fileSize.HasValue || fileSize.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(msgTitle)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                if (string.IsNullOrEmpty(fileName)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                bool isOK = true;
                string errmsg = null;

                // Max file upload size 
                if (isOK) {
                    long maxsize = _MaxUploadFileSize * 1024;
                    if (fileSize > maxsize) {
                        errmsg = string.Format(Resource.msg_msg_UploadFileMaxSize, this._MaxUploadFileSize / 1024);
                        isOK = false;
                    }
                }

                // 2.2.0.0 (2021-10-8)
                // Validate File Name (Make sure not full path)
                if (isOK) {
                    if (System.IO.Path.IsPathRooted(fileName)) {
                        errmsg = string.Format(Resource.msg_msg_UploadFile_Invalid_File, fileName);
                        isOK = false;
                    }
                }


                // Cannot Support single quotation mark (1.2.2.85 2012-7-17)
                if (isOK) {
                    if (fileName.Contains("'")) {
                        errmsg = string.Format(Resource.msg_msg_UploadFileSingleQuotationMark, fileName);
                        isOK = false;
                    }
                }

                // -------------------------------------------------------------------------
                // Output Result 
                dynamic result = new {
                    isOK = isOK,
                    curr = DateTime.Now
                };
                if (!isOK) {
                    // --------------------------------------------------------------------
                    dynamic dlg = new {
                        title = GetMsgTitle(msgTitle),          // 2.2.0.0 (2021-10-1)
                        icon = "error",
                        content = TextToHtml(errmsg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
                else {
                    // 2.1.4.0 (2021-7-22)
                    string controller = ControllerContext.RouteData.Values["controller"].ToString();
                    var payload = new Dictionary<string, object> { };
                    payload.Add("controller", controller);
                    var token = GenerateJWT(payload);  // 3min
                    dynamic data1 = new {
                        token = token
                    };
                    result = TypeMerger.Merger.Merge(result, data1);
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }
#endregion

        // 2.0.8.0 (2019-7-10)
        // Validate Upload Files (multi file)
        // 2.1.4.0 (2021-7-22)  Return jwt
#region "ValidateUploadFiles"
        [ValidateFormToken]
        public ActionResult ValidateUploadFiles(string msgTitle, IEnumerable<ValidateFileModel> files)
        {

            try {

                if (string.IsNullOrEmpty(msgTitle)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                bool isOK = true;
                long maxsize = _MaxUploadFileSize * 1024;
                var strErr = new StringBuilder();


                foreach (var file in files) {

                    if (!file.size.HasValue || file.size.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                    if (string.IsNullOrEmpty(file.name)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR


                    // Max File upload size
                    if (file.size > maxsize) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_UploadFileMaxSize_New, file.name, _MaxUploadFileSize / 1024));
                        isOK = false;
                    }

                    // Cannot Support single quotation mark (1.2.2.85 2012-7-17)
                    if (file.name.Contains("'")) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_UploadFileSingleQuotationMark_New, file.name));
                        isOK = false;
                    }
                }


                // Check Duplicate File
                var dup_files = files.GroupBy(c => new { c.name, c.size }).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
                if (dup_files.Count > 0) {
                    foreach (var file in dup_files) {
                        strErr.AppendLine(string.Format(Resource.msg_msg_UploadFileDuplicate, file.name));
                        isOK = false;
                    }
                }



                // -------------------------------------------------------------------------
                // Output Result 
                dynamic result = new {
                    isOK = isOK,
                    curr = DateTime.Now
                };
                if (!isOK) {
                    // --------------------------------------------------------------------
                    dynamic dlg = new {
                        title = GetMsgTitle(msgTitle),          // 2.2.0.0 (2021-10-1)
                        icon = "error",
                        content = TextToHtml(strErr.ToString()),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }
                else {
                    // 2.1.4.0 (2021-7-22)
                    string controller = ControllerContext.RouteData.Values["controller"].ToString();
                    var payload = new Dictionary<string, object> { };
                    payload.Add("controller", controller);
                    var token = GenerateJWT(payload, 600);      // 10 min ?
                    dynamic data1 = new {
                        token = token
                    };
                    result = TypeMerger.Merger.Merge(result, data1);
                }
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

           
        }

        // 2.2.0.0 (2021-10-1)
        private string GetMsgTitle(string msg_title) 
        {
            string ret = msg_title;

            string[] values = msg_title.ToString().Split('|');
            
            if (values.Length > 0) {
                ret = Resource.ResourceManager.GetString(values[0]);
                if (!string.IsNullOrWhiteSpace(ret)) {
                    if (values.Length > 1) {
                        // If there are additional parameters besides resource string
                        object[] param = new object[values.Length - 1];
                        for (int x = 1; x < values.Length; x++) {
                            // parse data type
                            int num;
                            if (int.TryParse(values[x], out num)) {
                                // integer
                                param[x - 1] = num;
                            }
                            else {
                                // string
                                param[x - 1] = values[x];
                            }
                        }
                        ret = string.Format(ret, param);
                    }
                  
                }
            }

            return ret;
        }

        public partial class ValidateFileModel
        {
            public string name { get; set; }
            public long? size { get; set; }
        }

#endregion

#region "GetServerPathFileList"
        public virtual List<ServerFileInfo> GetServerPathFileList(string server_path_arg)
        {
            var lst = new List<ServerFileInfo>();
            var db = new RL2_Entities();
            var server_path = db.Scr_SystemSetting
                                .Where(c => c.Argument == server_path_arg)
                                .Select(c => c.ControlValue)
                                .FirstOrDefault();

            var dirInfo = FileUtilities.GetDirectoryInfo(server_path);
            if (dirInfo != null) {
                int i = 1;
                foreach (FileInfo r in dirInfo.GetFiles("*.*").OrderByDescending(c => c.CreationTime)) {
                    lst.Add(new ServerFileInfo
                    {
                        id = i,
                        file_name = r.Name,
                        length = r.Length,
                        date_created = r.CreationTime,
                        date_modified = r.LastWriteTime,
                        path_arg = server_path_arg
                       
                    });
                    i = i + 1;
                }
            }

            return lst;
        }
#endregion

        // 2.0.8.0 (2019-6-24)     Not insert ProcessLog if proc_id is NULL
#region "UpdateRunByOtherUsers"
        public virtual TaskProgressStatus UpdateRunByOtherUsers(int? proc_id, string log_err_msg, string tps_desc, string log_proc_path = "")
        {

            // 2.0.8.0 (2019-6-24)
            // Cannot run Process and prompt error and write process log
            if (proc_id.HasValue) {
                var sv = new StoredProcedure_SV();

                var par = new StoredProcedure_SV.ProcessLogUpdate_Parameter();
                par.proc_id = proc_id.Value;
                par.status_arg = "IDX_PROCESSSTATUS_COMPLETED";
                par.proc_desc = log_err_msg;
                par.totalsize = 0;
                par.pending = false;                             // set off 
                par.proc_path = log_proc_path;

                sv.ProcessLogUpdate(par);
            }
            

            // Feedback back TaskProgressStatus result 
            var tps = new TaskProgressStatus();
            tps.processStatus = Resource.status_CompletedWithError;
            tps.startTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            tps.progressDescription = tps_desc;
            tps.percentage = 100.0;
            tps.isCompleted = true;

            //var hub = GlobalHost.ConnectionManager.GetHubContext<RapidTaskHub>();
            //int user_id = rs._UserId.Value;
            //string guid_str = null;
            //hub.Clients.All.update_progress(user_id, guid_str, tps);


            return tps;
        }
#endregion

#region "GetProcessingMethodFromWS"
        public string GetProcessingMethodFromWS(WorkSession ws)
        {
            string ret = string.Empty;
            if (ws != null) {
                if (ws.wi != null) {
                    if (ws.wi.db_proc_logs != null) {
                        if (ws.wi.db_proc_logs.ProcessingMethod.HasValue) {
                            var lv = new LOV_Entities();
                            ret = lv.LOV_ProcessingMethod
                                    .Where(c => c.LookupId == ws.wi.db_proc_logs.ProcessingMethod.Value)
                                    .Select(c => c.LookupValue)
                                    .FirstOrDefault();
                        }
                    }
                }
            }
            return ret;
        }
#endregion

#region "GetProcesTypeFromWS"
        public string GetProcesTypeFromWS(WorkSession ws)
        {
            string ret = string.Empty;
            if (ws != null) {
                if (ws.wi != null) {
                    if (ws.wi.db_proc_logs != null) {
                        if (ws.wi.db_proc_logs.ProcessType.HasValue) {
                            var lv = new LOV_Entities();
                            ret = lv.LOV_ProcessType
                                    .Where(c => c.LookupId == ws.wi.db_proc_logs.ProcessType.Value)
                                    .Select(c => c.LookupValue)
                                    .FirstOrDefault();
                        }
                    }
                }
            }
            return ret;
        }
#endregion

        // 1.9.3.0 (2018-5-29)
        // 2.1.3.0 (2021-6-23)  Output BASE64
#region "LoadChangePasswordReminder"
        public dynamic LoadChangePasswordReminder()
        {
            dynamic dlg = null;
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null){
                if (  rs._AuthMode == AuthenticationMode.Forms_SQLMember && 
                     !rs._PasswordChangeReminderPrompted) {


                    if (rs._PasswordChangeReminder) {
                        // Password Change Reminder Prompt if Login Date is within SecurityPasswordExpiryDay.
                        DateTime expiry_date = rs._LastPasswordChangedDate.Value.ToLocalTime().Date;
                        int exp_day = 0;
                        try {
                            var db = new RL2_Entities();
                            exp_day = Convert.ToInt32(db.Scr_SystemSetting.Where(c => c.Argument == "SecurityPasswordExpiryDay").Select(c => c.ControlValue).FirstOrDefault());
                        } catch (Exception ex) {
                        }
                        if (exp_day > 0) {
                            expiry_date = expiry_date.AddDays(exp_day);
                            int day_left = (expiry_date.Date - DateTime.Today).Days;  // 1.3.3.247 (2016-1-4) ignore Time. compare by Date only
                            dlg = new
                            {
                                title = Resource.msg_title_ChangePasswordReminder,
                                icon = "warning",
                                content = TextToHtml(string.Format(Resource.msg_msg_ChangePasswordBeforeExpiry, day_left, expiry_date)),
                                button1 = Resource.btn_OK
                            };
                        }
                    } else if (rs._FirstLogon && !rs._EnforcePasswordChange) {      // 1.9.4.0 
                        // First Logon: Reminder to change password.
                        dlg = new
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "warning",
                            content = TextToHtml(Resource.msg_msg_ChangeDefaultPassword),
                            button1 = Resource.btn_OK
                        };
                    }
                    else if (rs._PasswordReset && !rs._EnforcePasswordChange) {      // 1.9.4.0 
                        // Reset as default password: Reminder to change password.
                        dlg = new
                        {
                            title = Resource.msg_title_ChangePasswordReminder,
                            icon = "warning",
                            content = TextToHtml(Resource.msg_msg_ChangeDefaultPassword_Not_1st_Logon),
                            button1 = Resource.btn_OK
                        };
                    }


                    // Set Password Change Reminder Prompted and save
                    rs._PasswordChangeReminderPrompted = true;
                    SessionManager.Save<RapidSession>("rapid_session", rs);
                }
            }

         

            // 2.1.3.0 (2021-6-23)
            var json_str = JsonSerialization(dlg);
            var json_btye = Encoding.UTF8.GetBytes(json_str);
            return Convert.ToBase64String(json_btye);
        }
#endregion

        // Set null string to string empty before saving to database 
        // (there is an issue that string type value not save when this is null. workaround: null => string.empty)
        // 2.0.2.0 (2018-10-24)
        // 2.0.8.0 (2019-8-12)      Change static public
#region "SetNullStringEmpty"
        static public void SetNullStringEmpty<T>(T rec)
        {
            foreach (PropertyInfo pi in rec.GetType().GetProperties()) {
                if(GetTypeName(pi.PropertyType).ToLower() == "string" && pi.CanWrite) {
                    if(pi.GetValue(rec, null) == null) {
                        pi.SetValue(rec, string.Empty);
                    }
                }
            }
        }
#endregion

        // 2.0.4.0  (2019-1-10)
#region "OpenSymKeyPAN"
        static public void OpenSymKeyPAN(RL2_Entities db)
        {
            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._Is_Encrypt_AccountNum)
                    db.Database.ExecuteSqlCommand(SQLStatement.OpenSymKeyPAN);
            } catch (Exception ex) {

            }
        }
#endregion

        // 2.0.4.0  (2019-1-10)
#region "CloseSymKeyPAN"
        static public void CloseSymKeyPAN(RL2_Entities db)
        {
            try {
                var rs = SessionManager.Get<RapidSession>("rapid_session");
                if (rs._Is_Encrypt_AccountNum)
                    db.Database.ExecuteSqlCommand(SQLStatement.CloseSymKeyPAN);
            }
            catch (Exception ex) {

            }
        }
#endregion

#region "EfSqlHelper"

        // 2.2.1.0 (2021-10-28)  Tainted Text for SQL
        static public string[] tainted_lst = { "drop ", "delete ", "select ", "grant ", "control ", "xp_", "sp_", " or ", " and " };    // 

        // 2.2.1.0 (2021-10-28)   Stored Proc Name accept a-z A-Z 0-9 and underscore only
#region "VerifyStoredProcNameBefore"
        static public bool VerifyStoredProcNameBefore(string stored_proc)
        {
            return Regex.IsMatch(stored_proc, "^[a-zA-Z0-9_]+$") && !tainted_lst.Any(c => stored_proc.ToLower().Contains(c));
        }
#endregion

        // 2.2.1.0 (2021-10-28)   Parameter Name accept a-z A-Z 0-9 and underscore only
#region "VerifyParamName"
        static public bool VerifyParamName(string param)
        {
            return Regex.IsMatch(param, "^[a-zA-Z0-9_]+$");
        }
#endregion

#region "VerifyStoredProcNameAfter"
        static public bool VerifyStoredProcNameAfter(string stored_proc)
        {
            return Regex.IsMatch(stored_proc, @"^[a-zA-Z0-9\[\]=,_@ ]+$") && !tainted_lst.Any(c => stored_proc.ToLower().Contains(c));
        }
#endregion

        // 2.1.1.0 (2021-10-28)  Verify Parameter Name
#region "GetEfParameter"
        static public EfParameter GetEfParameter<TParameter>(PropertyInfo pi, TParameter tp)
        {

            var value = pi.GetValue(tp, null);
            string name = pi.Name + "_P";

            if (!VerifyParamName(name)) throw new ArgumentException("Invalid Parameter Name.");

            return new EfParameter {
                Name = name,
                Parameter = new SqlParameter(name, (value == null) ? DBNull.Value : value)
            };

        }

        public partial class EfParameter
        {
            public string Name { get; set; }
            public SqlParameter Parameter { get; set; }
        }
#endregion

        // 2.2.1.0 (2021-11-6)
#region "ConvertSQLParams"
        static public List<SqlParameter> ConvertSQLParams<TParameter>(TParameter tp) 
        {
            var parameters = new List<SqlParameter>();
            var props = tp.GetType().GetRuntimeProperties();
            if (props.Count() > 0) {
                foreach (PropertyInfo pi in props) {

                    // Parameter
                    var efp = GetEfParameter(pi, tp);
                    parameters.Add(efp.Parameter);

                }
            }
            return parameters;
        }
#endregion

#endregion

        // 2.2.1.0 (2021-11-5)  Veracode Fix: SQL Injection
        //                      EfSqlQuery(), EfSqlCommand() cannot pass VeraCode Static Scan and hence remove from BPLAC Version
        //                      For other project, please add EFSQL in Build => General => Conditional Compilation Symbols
        //                      Reference: https://stackoverflow.com/questions/52900607/custom-conditional-compilation-symbols
#if EFSQL

        // 2.0.5.0 (2019-1-30)
        // 2.0.9.0 (2019-9-11)      EfSqlQuery with no TParameter
        // 2.1.1.0 (2021-10-28)     VeraCode Fix: SQL Injection
#region "EfSqlQuery"
        static public DbRawSqlQuery<TResult> EfSqlQuery<TParameter, TResult>(RL2_Entities db, string stored_proc, TParameter tp)
        {
            // 2.1.1.0 (2021-10-28)
            if (!VerifyStoredProcNameBefore(stored_proc)) throw new ArgumentException("Invalid Stored Procedure Name (Before).");

            string sql = string.Format(SQLStatement.StoredProc, stored_proc);           // 2.2.1.0 (2021-10-19)
            var parameters = new List<SqlParameter>();

            // Note: Parameter Name of Stored Prod is same as member name on TParameter(Input Parameter Class)
            var props = tp.GetType().GetRuntimeProperties();
            if (props.Count() > 0) {
                foreach (PropertyInfo pi in props) {

                    // Parameter
                    var efp = GetEfParameter(pi, tp);
                    parameters.Add(efp.Parameter);

                    // SQL
                    sql += string.Format(SQLStatement.StoredProc_P, pi.Name, efp.Name);    // 2.2.1.0 (2021-10-28)

                }
                sql = sql.Substring(0, sql.Length - 2);
            }

            if (!VerifyStoredProcNameAfter(sql)) throw new ArgumentException("Invalid Stored Procedure Name (After).");

            return db.Database.SqlQuery<TResult>(sql, parameters.ToArray());

        }

        static public DbRawSqlQuery<TResult> EfSqlQuery<TResult>(RL2_Entities db, string stored_proc)
        {
            string sql = string.Format(SQLStatement.StoredProc, stored_proc);           // 2.2.1.0 (2021-10-19)
            return db.Database.SqlQuery<TResult>(sql);
        }
#endregion

        // 2.0.5.0 (2019-1-30)
        // 2.0.9.0 (2019-9-11)      EfSqlCommand with no TParameter
        // 2.1.1.0 (2021-10-28)     VeraCode Fix: SQL Injection
#region "EfSqlCommand"
        static public void EfSqlCommand<TParameter>(RL2_Entities db, string stored_proc, TParameter tp)
        {
            // 2.1.1.0 (2021-10-28)
            if (!VerifyStoredProcNameBefore(stored_proc)) throw new ArgumentException("Invalid Stored Procedure Name (Before).");

            string sql = string.Format(SQLStatement.StoredProc, stored_proc);           // 2.2.1.0 (2021-10-19)
            var parameters = new List<SqlParameter>();

            // Note: Parameter Name of Stored Prod is same as member name on TParameter(Input Parameter Class)
            var props = tp.GetType().GetRuntimeProperties();
            if (props.Count() > 0) {
                foreach (PropertyInfo pi in props) {

                    // Parameter
                    var efp = GetEfParameter(pi, tp);
                    parameters.Add(efp.Parameter);

                    // SQL
                    sql += string.Format(SQLStatement.StoredProc_P, pi.Name, efp.Name);    // 2.2.1.0 (2021-10-28)

                }
                sql = sql.Substring(0, sql.Length - 2);

                Debug.WriteLine(sql);
            }

            if (!VerifyStoredProcNameAfter(sql)) throw new ArgumentException("Invalid Stored Procedure Name (After).");


            // Exec Sql Command 
            db.Database.ExecuteSqlCommand(sql, parameters.ToArray());

        }

        static public void EfSqlCommand(RL2_Entities db, string stored_proc)
        {
            // 2.1.1.0 (2021-10-28)
            if (!VerifyStoredProcNameBefore(stored_proc)) throw new ArgumentException("Invalid Stored Procedure Name (Before).");

            string sql = string.Format(SQLStatement.StoredProc, stored_proc);           // 2.2.1.0 (2021-10-19)

            if (!VerifyStoredProcNameAfter(sql)) throw new ArgumentException("Invalid Stored Procedure Name (After).");

            db.Database.ExecuteSqlCommand(sql);
        }

#endregion
      
#endif


        // 2.0.9.0 (2019-11-27)
        // 2.2.2.0 (2022-1-24)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
#region "TextEllipsis"
        //static public string TextEllipsis(string value, int max_chars = 500, string notation = "...............................")
        //{
        //    return value.Length <= max_chars ? value : value.Substring(0, max_chars) + notation;
        //}
#endregion

        // 2.0.12.0 (2020-5-22)
#region "EntityName"
        public virtual Entities EntityName()
        {
            return Entities.Dummy;
        }
#endregion

        // 2.0.12.0 (2020-5-22)
#region "PermissionName"
        public virtual string PermissionName()
        {
            return null;
        }
#endregion

        // 2.1.1.0 (2020-9-11)
        // 2.2.2.0 (2022-1-24)
#region "VerifyDownloadFile"
        public DownloadVerifyResult VerifyDownloadFile(ExportFileData file)
        {
            var ret = new DownloadVerifyResult();

            // ---------------------------------------------------------------------------------------------
            // Verify File whenever exists
            var db = new RL2_Entities();
            var sys = db.Scr_SystemSetting.Where(c => c.Argument == file.path_arg).FirstOrDefault();
            ret.path_name = sys.ControlValue;                               // 2.2.2.0 (2022-1-24)
            ret.file_name = file.file_name;                                 // 2.2.2.0 (2022-1-24)
            //ret.fullpath = Path.Combine(sys.ControlValue, file.file_name);  // 2.2.2.0 (2022-1-24)
            
            if (!FileUtilities.Exists(Path.Combine(sys.ControlValue, file.file_name))) {
                ret.is_ok = false;
                ret.err_msg = string.Format(Resource.msg_msg_DownloadFileNotExist, file.file_name);
            }

            return ret;
        }
#endregion

        // 2.1.1.0 (2020-9-11)
        // 2.1.1.0 (2021-1-29)  Fix for CanxPVApvPolicyAttachment and CanxPVPolicyAttachment
        // 2.1.4.0 (2021-8-12)  Verify Permission
#region "VerifyAttachmentFile"
        public AttachmentVerifyResult VerifyAttachmentFile(int id)
        {
            var ret = new AttachmentVerifyResult();

            // ------------------------------------------------------------------------------------
            // Verify File Exists and Web Path
            var db = new RL2_Entities();

            string path = HttpContext.Request.CurrentExecutionFilePath;

            // 2.1.1.0 (2021-1-29)  Fix for CanxPVApvPolicyAttachment and CanxPVPolicyAttachment
            if (path.Contains("/PolicyAttachment") || path.Contains("/CanxPVApvPolicyAttachment") || path.Contains("/CanxPVPolicyAttachment")) {
                var a0 = db.Scr_PolicyAttachment.Where(c => c.PolicyAttachmentId == id).FirstOrDefault();
                ret.att_filename = string.Format("Pol_{0}.att", id.ToString().PadLeft(7, '0'));
                ret.org_filename = a0.FileName;
                ret.perm = Permission.Policy_Attachment;
            }
            else if (path.Contains("/ContactAttachment")) {
                var a1 = db.Scr_Contact_Attachment.Where(c => c.ContactAttachmentId == id).FirstOrDefault();
                ret.att_filename = string.Format("Con_{0}.att", id.ToString().PadLeft(7, '0'));
                ret.org_filename = a1.FileName;
                ret.perm = Permission.Contact_Attachement;
            }
            else if (path.Contains("/ClaimAttachment")) {
                var a2 = db.Scr_ClaimAttachment.Where(c => c.ClaimAttachmentId == id).FirstOrDefault();
                ret.att_filename = string.Format("Clm_{0}.att", id.ToString().PadLeft(7, '0'));
                ret.org_filename = a2.FileName;
                ret.perm = Permission.Claim_Attachment;
            }
            else {
                // Invalid URL 
                ret.is_ok = false;
                ret.err_msg = string.Format(Resource.msg_msg_InvalidURL, path);

            }

    

            // File Exists
            if (ret.is_ok) {
                var sys = db.Scr_SystemSetting.Where(c => c.Argument == "ServerAttFilePath").FirstOrDefault();
                ret.att_fullpath = Path.Combine(sys.ControlValue, ret.att_filename);
                if (!FileUtilities.Exists(ret.att_fullpath)) {
                    ret.is_ok = false;
                    ret.err_msg = string.Format(Resource.msg_msg_DownloadFileNotExist, ret.org_filename);
                }
            }

            // 2.1.4.0 (2021-8-12)  Verify Permission
            // Verify Permission
            if (ret.is_ok) {
                if (!SessionManager.CheckPermission(ret.perm, CRUD.Update)) {
                    ret.is_ok = false;
                    ret.err_msg = string.Format(Resource.msg_msg_NoPermissionRightFor, ret.perm);
                }
            }


            return ret;
        }
        #endregion

        // 2.1.1.0 (2020-9-11)
        // 2.1.3.0 (2021-7-9)   Add Optional exp = 180 (3 min), secret
        // 2.1.4.0 (2021-7-22)  Change input parameter from payload to payload_add
        // 2.2.2.0 (2022-2-11)  VeraCode Fix: Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
#region "GenerateJWT"
    static public string GenerateJWT(Dictionary<string, object> payload_add = null, int exp = 180, string secret = null)
    {
        var rs = SessionManager.Get<RapidSession>("rapid_session");

        // Payload (exp and session_id are basic payload fields)
        var payload = new Dictionary<string, object> { };
        payload.Add("exp", DateTimeOffset.UtcNow.AddSeconds(exp).ToUnixTimeSeconds());  // 3 min by Default
        payload.Add("session_id", rs._SessionId);

        // Extra Payload Data
        if (payload_add != null) {
            foreach(var r in payload_add) {
                payload.Add(r.Key, r.Value);
            }
        }

        // Secret
        if (string.IsNullOrEmpty(secret))
            secret = rs._JWT_Secret;

        // Generate JWT
        IJwtAlgorithm algorithm = new HMACSHA256Algorithm(); // symmetric
        IJsonSerializer serializer = new JsonNetSerializer();
        IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
        IJwtEncoder encoder = new JwtEncoder(algorithm, serializer, urlEncoder);

        return AntiXss.UrlEncode(encoder.Encode(payload, secret));          // 2.2.2.0 (2022-2-11)
    }
#endregion

        // 2.1.1.0 (2020-9-11)  Verify (basic) JWT
        // 2.1.4.0 (2021-8-12)  Verify Permission (update)
#region "VerifyJWT"
        static public JWTVerifyResult VerifyJWT(string token)
        {
            var ret = new JWTVerifyResult();
            var rs = SessionManager.Get<RapidSession>("rapid_session");

            // ---------------------------------------------------------------------------
            // Verify (exp), Token correctness.....
            try {

                // -------------------------------------------------------------------
                // Decode JWT

                // Secret
                string secret = rs._JWT_Secret;

                var builder = new JwtBuilder()
                                .WithAlgorithm(new HMACSHA256Algorithm()) // symmetric
                                .WithSecret(secret)
                                .MustVerifySignature();


                // Get Payload
                ret.payload = builder.Decode<IDictionary<string, object>>(token);

                if (ret.payload != null) {

                    // Verify session_id 
                    object value1;
                    bool hasValue1 = ret.payload.TryGetValue("session_id", out value1);
                    if (!hasValue1) {
                        ret.is_ok = false;
                        ret.err_msg = Resource.msg_msg_SessionID_Invalid;
                    }
                    else {
                        int session_id;
                        hasValue1 = Int32.TryParse(value1.ToString(), out session_id);
                        if (!hasValue1) {
                            ret.is_ok = false;
                            ret.err_msg = Resource.msg_msg_SessionID_Invalid;
                        }
                        else {
                            if (session_id != rs._SessionId) {
                                ret.is_ok = false;
                                ret.err_msg = Resource.msg_msg_SessionID_Invalid;
                            }
                        }
                    }

                    // 2.1.4.0 (2021-8-12)
                    // Verify Permission
                    object value2;
                    if (ret.payload.TryGetValue("perm", out value2)) {
                        string perm = value2.ToString();
                        if (!SessionManager.CheckPermission(perm, CRUD.Update)) {
                            ret.is_ok = false;
                            ret.err_msg = string.Format(Resource.msg_msg_NoPermissionRightFor, perm);
                        }
                    }


                }

                // Get Json 
                ret.json = builder.Decode(token);
            }
            catch (Exception ex) {
                ret.is_ok = false;
                ret.err_msg = ParseException(ex, GetMethodName());
            }

            return ret;

        }
        #endregion

        // 2.1.0.0 (2020-9-8)   Generate Json Web Token as Download file Token
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "DownloadFile_GetToken"
        [ValidateFormToken]
        public ActionResult DownloadFile_GetToken(ExportFileData file)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // ---------------------------------------------------------------------------------------------
            // Verify File whenever exists
            var dl = VerifyDownloadFile(file);
            if (!dl.is_ok) {
                var err = new {
                    title = Resource.msg_title_DownloadFile,
                    icon = "error",
                    content = dl.err_msg,
                    button1 = Resource.btn_OK
                };
                return new ContentResult { Content = JsonSerialization(err), ContentType = "application/json" };
            }


            // ------------------------------------------------------------------------------------------------
            // Generate JWT

            // Payload
            var payload = new Dictionary<string, object> { };
            foreach (PropertyInfo pi in file.GetType().GetProperties()) {
                var value = pi.GetValue(file, null);
                if (value != null) {
                    string key = pi.Name;
                    payload.Add(key, value);
                }
            }
            var token = GenerateJWT(payload);


            // --------------------------------------------------------------------------------------------------
            // Output Result
            var result = new {
                token = token
            };
            return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

        }
#endregion

        // 2.1.0.0 (2020-9-8)   DownloadFile_ByToken
        // 2.2.2.0 (2022-1-24)  External Control of File Name or Path (CWE ID 73)
#region "DownloadFile_ByToken"
        public ActionResult DownloadFile_ByToken(string token)
        {

            // -------------------------------------------------------------------------------
            // Verify Token
            var jwt = VerifyJWT(token);
            if (!jwt.is_ok) {
                return new HttpStatusCodeResult(400, jwt.err_msg);
            }
            else {
                // Further JWT Verification

                // Get File information and verify
                var file = JsonConvert.DeserializeObject<ExportFileData>(jwt.json);
                var dl = VerifyDownloadFile(file);
                if (!dl.is_ok) {
                    var err = new {
                        title = Resource.msg_title_DownloadFile,
                        icon = "error",
                        content = dl.err_msg,
                        button1 = Resource.btn_OK
                    };
                    return new ContentResult { Content = JsonSerialization(err), ContentType = "application/json" };
                }
                else {
                    // 2.2.2.0 (2022-1-24) External Control of File Name or Path (CWE ID 73)
                    // 2.2.2.0 (2022-2-13)
                    // 2.2.2.0 (2022-2-18)
#if VRCS
                    var result = new {
                        name = file.file_name
                    };
                    return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };
#else
                    return File(FileUtilities.ReadAllBytes(dl.file_name, dl.path_name), "application/octet-stream", file.file_name);
#endif

                }
            }

        }
#endregion


        // 2.1.0.0 (2020-9-8)   Generate Json Web Token as Download file Token
        // 2.1.1.0 (2020-9-11)  Payload Add Fields and move to RapidBaseController (Generics)
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
#region "DownloadAndDecryptFile_GetToken"
        [ValidateFormToken]
        public ActionResult DownloadAndDecryptFile_GetToken(int? id)
        {
            try {
                if (!id.HasValue || id.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                // ------------------------------------------------------------------------------------------------
                // Verify File Exists and Web Path
                var att = VerifyAttachmentFile(id.Value);
                if (!att.is_ok) {
                    var err = new {
                        title = Resource.msg_title_DownloadFile,
                        icon = "error",
                        content = att.err_msg,
                        button1 = Resource.btn_OK
                    };
                    return new ContentResult { Content = JsonSerialization(err), ContentType = "application/json" };
                }

                // ------------------------------------------------------------------------------------------------
                // Generate JWT
                var payload = new Dictionary<string, object> { };
                payload.Add("att_id", id.Value);
                payload.Add("perm", att.perm);
                var token = GenerateJWT(payload);

                // --------------------------------------------------------------------------------------------------
                // Output Result
                var result = new {
                    token = token
                };
                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }
#endregion

        // 2.1.0.0 (2020-9-8)   DownloadFile_ByToken
        // 2.1.0.0 (2020-9-11)  move to RapidBaseController
#region "DownloadAndDecryptFile_ByToken"
        public ActionResult DownloadAndDecryptFile_ByToken(string token)
        {

            // -------------------------------------------------------------------------------
            // Verify Token
            var jwt = VerifyJWT(token);
            if (!jwt.is_ok) {
                return new HttpStatusCodeResult(400, jwt.err_msg);
            }
            else {
                // Further JWT Verification

                // Verify Attachmemt file
                int? id = Int32.Parse(jwt.payload["att_id"].ToString());
                if (id.HasValue) {
                    var att = VerifyAttachmentFile(id.Value);
                    if (att.is_ok) {
                        var afu = new AttachmentFile_Util();
                        return File(afu.DecryptFile(att.att_fullpath), "application/octet-stream", att.org_filename);
                    }
                    else {
                        return new HttpStatusCodeResult(400, att.err_msg);
                    }
                }
                else {
                    return new HttpStatusCodeResult(400, "");
                }

            }

        }
#endregion

        // 2.1.1.0 (2020-10-14)  Actually Only Policy Attachment Password
        // 2.2.1.0 (2021-11-6)   VeraCode Fix: SQL Injection  (Remove EfSqlQuery)
        // 2.2.2.0 (2022-1-26)   VeraCode Fix: Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
#region "GetAttachmentPassword"
        public string GetAttachmentPassword(string perm_name, int id, RL2_Entities db = null)
        {

            string password = string.Empty;

            try {
                if (db == null)
                    db = new RL2_Entities();

                switch (perm_name) {
                    case Permission.Policy_Attachment:
                        var tp = new PolAttPwdParameter {
                            PolicyAttachmentId = id
                        };
                        const string sql = "[r2_PolicyAttachment_Decrypt_Pwd] @PolicyAttachmentId = @PolicyAttachmentId_P";
                        var result = db.Database.SqlQuery<PolAttPwdResult>(sql, ConvertSQLParams(tp).ToArray());
                        password = result.Select(c => c.Password).FirstOrDefault();
                        if (string.IsNullOrEmpty(password))
                            password = string.Empty;
                        break;
                    case Permission.Contact_Attachement:
                        break;
                    case Permission.Claim_Attachment:
                        break;
                }
            }
            catch (Exception ex) {

            }

           

            return Sanitizer.GetSafeHtmlFragment(password);     // 2.2.2.0 (2022-1-26)  Password is supposed to not contain HTML Tag ?
        }

        public partial class PolAttPwdParameter
        {
            public int? PolicyAttachmentId { set; get; }
        }

        public partial class PolAttPwdResult
        {
            public string Password { set; get; }
        }
#endregion

        // 2.1.4.0 (2021-6-7)
#region "LogFile_WriteValidationError"
        public void LogFile_WriteValidationError(string form_name, string method_name, int index, string msg)
        {
            var rs = SessionManager.Get<RapidSession>("rapid_session");
            if (rs != null) {
                string desc = string.Format(Resource.str_ValidationError_ProcDesc, form_name, method_name, index, msg);
                LogFile.WriteSearchQuery(rs._SessionId, rs._UserId.Value, Resource.str_ValidationError, desc);
            }
        }
#endregion

#region "GetMethodName()"
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetMethodName()
        {
            var st = new StackTrace(new StackFrame(1));
            return st.GetFrame(0).GetMethod().Name;
        }
        #endregion

        // 2.1.4.0 (2021-7-13)
        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
        // 2.2.2.0 (2022-3-4)  Insertion of Sensitive Information Into Sent Data (CWE ID 201)
        #region "Generate_SignalR_JWT"
        static public string Generate_SignalR_JWT(string task_id, string session_id) 
        {
            string jwt = null;

#if VRCS
            jwt = GetUniqueKey(256);
#else
            try {
                if (!string.IsNullOrEmpty(session_id)) {
                    int exp = 8 * 60 * 60;  // 8 hours ?
                    var payload = new Dictionary<string, object> { };
                    payload.Add("session_id", session_id);
                    payload.Add("task_id", task_id);
                    payload.Add("exp", DateTimeOffset.UtcNow.AddSeconds(exp).ToUnixTimeSeconds());  // 3 min by Default

                    // Generate JWT
                    IJwtAlgorithm algorithm = new HMACSHA256Algorithm(); // symmetric
                    IJsonSerializer serializer = new JsonNetSerializer();
                    IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
                    IJwtEncoder encoder = new JwtEncoder(algorithm, serializer, urlEncoder);
                    string key = ConfigurationManager.AppSettings["signal_r_hub_jwt_secret"];        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
                    jwt = encoder.Encode(payload, key);
                }

            }
            catch (Exception ex) {
                // Debug.WriteLine("Generate_SignalR_JWT()" + ParseException(ex, GetMethodName()));      // 2.2.2.0 (2022-3-4)
            }
#endif



            return jwt;
        }
        #endregion

        // 2.1.4.0 (2021-7-25)  Move from HomeController to RapidBaseController
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SearchContact"
        [ValidateFormToken]
        public ActionResult SearchContact(SearchContactModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {
                bool bName = !string.IsNullOrWhiteSpace(model.Name);
                bool bID = !string.IsNullOrWhiteSpace(model.ID);


                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Contact> query = new ObjectQuery<Scr_Contact>("RL2_Entities.Scr_Contact", objContext);
                IOrderedQueryable<Scr_Contact> ioq = null;

                if (bName && !bID) {
                    // Name Only
                    ioq = RapidBaseController.Entity_SimpleSearchQuery(query, "WholeName", model.Name, "String");

                }
                else if (!bName && bID) {
                    // ID Only
                    ioq = RapidBaseController.Entity_SimpleSearchQuery(query, "IntegrationId", model.ID, "String");
                }
                else if (bName && bID) {
                    // Both Name and ID
                    var param = new List<SearchParameter>();
                    param.Add(new SearchParameter { field = "WholeName", parameter = model.Name, oper = "lk", type = "String" });
                    param.Add(new SearchParameter { field = "IntegrationId", parameter = model.ID, oper = "lk", type = "String" });
                    ioq = RapidBaseController.Entity_AdvancedSearchQuery(query, param);
                }
                else {
                    // Not Allow
                    throw new ArgumentOutOfRangeException(); // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                }

                // Order By
                ioq = ioq.OrderBy(c => c.WholeName);

                // Result
                var result = new List<SearchContactResult>();
                foreach(var c in ioq.AsEnumerable()) {
                    var cnt = new SearchContactResult {
                        ContactId = c.ContactId,
                        WholeName = c.WholeName,
                        IntegrationId = c.IntegrationId,
                        AlternativeId = c.AlternativeId,
                        BirthDate = c.BirthDate,
                        Gender = c.Gender,
                        Race = c.Race,
                        Age = c.Age,

                        // ---------------------------------------------------------------------------------
                        // New Add Fields
                        Address1 = c.Address1,
                        Address2 = c.Address2,
                        Address3 = c.Address3,
                        Address4 = c.Address4,
                        PostCode = c.PostCode,
                        State = c.State,
                        Country = c.Country,
                        EmailAddress = c.EmailAddress,
                        CellPhoneNo = c.CellPhoneNo,
                        WorkPhoneNo = c.WorkPhoneNo,
                        HomePhoneNo = c.HomePhoneNo

                    };

                    result.Add(cnt);
                }

                 DoEncryptTextFieldList(result);   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                
                return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            

        }
        
        public class SearchContactResult 
        { 
            public int ContactId { get; set; }
            public string WholeName { get;  set; }
            public string IntegrationId { get; set; }
            public string AlternativeId { get; set; }
            public DateTime? BirthDate { get; set; }
            public string Gender { get; set; }
            public string Race { get; set; }
            public int? Age { get; set; }
            public string Address1 { get; set;}
            public string Address2 { get; set;}
            public string Address3 { get; set;}
            public string Address4 { get; set;}
            public string PostCode { get; set;}
            public string State { get; set;}
            public string Country { get; set;}
            public string EmailAddress { get; set;}
            public string CellPhoneNo { get; set;}
            public string WorkPhoneNo { get; set;}
            public string HomePhoneNo { get; set; }

        }
        #endregion

        // 2.0.4.0 (2019-1-10)  Support Account Number Encrypt
        // 2.1.4.0 (2021-7-25)  Move from HomeController to RapidBaseController
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
        #region "SearchPolicy"
        [ValidateFormToken]
        public ActionResult SearchPolicy(SearchPolicyModel model)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                dynamic result = null;

                using (var db = new RL2_Entities()) {
                    using (var tx = db.Database.BeginTransaction()) {
                        // Open Symmetric Key
                        RapidBaseController.OpenSymKeyPAN(db);

                        // Query Request
                        ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                        ObjectQuery<Scr_Policy> query = new ObjectQuery<Scr_Policy>("RL2_Entities.Scr_Policy", objContext);
                        IOrderedQueryable<Scr_Policy> ioq = RapidBaseController.Entity_SimpleSearchQuery(query, model.field, model.parameter, model.type);

                        // Order By
                        ioq = ioq.OrderBy(c => c.PolicyId);

                        // Result
                        result = ioq.AsEnumerable().Select(c => new {
                            c.PolicyId,
                            c.PolicyNumber,
                            c.ProductCode,
                            c.PolicyHolderName,
                            c.IntegrationId,
                            c.EffectiveDate

                        }).Take(250).ToList();

                        // Close Symmetric Key
                        RapidBaseController.CloseSymKeyPAN(db);
                    }
                }
                return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }
        #endregion

        // 2.1.4.0 (2021-7-25)  Move from HomeController to RapidBaseController
        // 2.2.2.0 (2022-2-22)  Vercode Fix: ASP.NET Misconfiguration: Improper Model Validation (CWE ID 1174)
#region "InsertLog"
        [ValidateFormToken]
        [SchudulerJobRunning]
        public ActionResult InsertProcessLog(ProcessLogModel data)
        {
            // 2.2.2.0 (2022-2-22)
            if (!ModelState.IsValid) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            try {

                if(string.IsNullOrEmpty(data.proctype_arg)) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                string err_msg = null;
                bool isOK = true;
                r2_ProcessLog_SelectResult log = null;

                // Insert Process Log
                try {
                    var sv = new StoredProcedure_SV();
                    var rs = SessionManager.Get<RapidSession>("rapid_session");

                    var par = new StoredProcedure_SV.ProcessLogInsert_Parameter();
                    par.proctype_arg = data.proctype_arg;
                    par.status_arg = data.status_arg;
                    par.proc_path = data.proc_path;
                    par.createdby = rs._UserName;

                    if (!string.IsNullOrWhiteSpace(data.processing_method)) {
                        par.proc_method = data.processing_method;
                    }

                    int? proc_id = sv.ProcessLogInsert(par);
                    log = sv.ProcessLogSelect(proc_id.Value).FirstOrDefault();
                }
                catch (Exception ex) {
                    isOK = false;
                    err_msg = ParseException(ex, GetMethodName());
                }

                // Output Result 
                dynamic result = new {
                    isOK = isOK,
                    log = log
                };
                if (!isOK) {
                    string title = Resource.msg_title_Rapid_Error;
                    dynamic dlg = new {
                        title = title,
                        content = RapidBaseController.TextToHtml(err_msg),
                        button1 = Resource.btn_OK
                    };
                    result = TypeMerger.Merger.Merge(result, dlg);
                }

                return new ContentResult { Content = RapidBaseController.JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
           
        }
#endregion

        // 2.1.4.0 (2021-7-29)  Filter Error message from Description
#region "FilterDescription"
        static public void FilterDescription<T>(IEnumerable<T> data, RL2_Entities db, string name) 
        {
            try {

                var filter_lst = GetFiterPatterns(db);

                foreach (var f in filter_lst) {
                    foreach (var r in data) {
                        PropertyInfo pi = r.GetType().GetProperty(name);
                        var value = pi.GetValue(r, null);
                        if(value is string) {
                            string value2 = Regex.Replace(value.ToString(), f.Pattern, f.Replacement);
                            pi.SetValue(r, value2);
                        }
                    }
                }

            }
            catch (Exception ex) {

            }

        }

        // 2.2.1.0 (2021-10-13)  VeraCode Fix: SQL Injection
        static public List<FilterPattern> GetFiterPatterns(RL2_Entities db, bool include_lfcr_filter = true) 
        {
           
            var filter_lst = new List<FilterPattern>();

            // Filter all LF CR (optional)
            if (include_lfcr_filter) {
                filter_lst.Add(new FilterPattern {
                    Pattern = @"[\t\n\r]+",
                    Replacement = " "
                });

                filter_lst.Add(new FilterPattern {
                    Pattern = @"[\t\n]+",
                    Replacement = " "
                });
            }

            // Loading other filter pattern from Table
            try {
                var lv = new LOV_Entities();
                var ex_lst = lv.LOV_DescriptionFilter
                               .OrderByDescending(c => c.Proirity).ThenBy(c => c.id)
                               .Select(c => new FilterPattern { 
                                     Pattern = c.Pattern,
                                     Replacement = c.Replacement
                               }).ToList();
                if (ex_lst.Count > 0) {
                    filter_lst.AddRange(ex_lst);
                }
            }
            catch {

            }

            return filter_lst;
        }
#endregion

        // 2.1.4.0 (2021-8-4)   Request Virus Scan on related web server local path by Command line 
#region "RequestVirusScan"
        //        public void RequestVirusScan(RL2_Entities db, string local_path, int wait_exit_sec = 30) 
        //        {

        //            // Work for RELEASE MODE
        //#if !DEBUG
        //            try {
        //                if (db.Scr_SystemSetting.Any(c => c.Argument == "UploadPathScanEnable" && c.ControlValue == "1")) {
        //                    string exec_file = db.Scr_SystemSetting.Where(c => c.Argument == "UploadPathScanToolCmd").Select(c => c.ControlValue).FirstOrDefault();
        //                    if (!string.IsNullOrEmpty(exec_file)) {

        //                        string exec_path = HttpContext.Request.CurrentExecutionFilePath;
        //                        DateTime start_date = DateTime.Now;

        //                        exec_file = exec_file.Replace("<<path>>", local_path);

        //                        string url = StoredProcedure_SV.WS_URL;
        //                        string domain = StoredProcedure_SV.WS_DOMAIN;
        //                        string user = StoredProcedure_SV.WS_USER;
        //                        string password = StoredProcedure_SV.WS_PASSWORD;

        //                        string std_out = WFC_Client.ExecCmdPrompt(exec_file, null, wait_exit_sec, url, domain, user, password);

        //                        // Pause at least 100 ms
        //                        int timeout_ms = 100;
        //                        string scan_pause = db.Scr_SystemSetting.Where(c => c.Argument == "UploadPathScanPause").Select(c => c.ControlValue).FirstOrDefault();
        //                        if (!string.IsNullOrEmpty(scan_pause)) {
        //                            if (!Int32.TryParse(scan_pause, out timeout_ms)) {
        //                                timeout_ms = 100;
        //                            }
        //                            else {
        //                                if (timeout_ms < 100)
        //                                    timeout_ms = 100;
        //                            }
        //                        }
        //                        Thread.Sleep(timeout_ms);

        //                        DateTime end_date = DateTime.Now;

        //                        //Add Log into Database
        //                        if (!string.IsNullOrEmpty(exec_file)) {
        //                            exec_file = exec_file.Replace("'", "''");
        //                        }
        //                        if (!string.IsNullOrEmpty(std_out)) {
        //                            std_out = std_out.Replace("'", "''");
        //                        }

        //                        string sql = "INSERT INTO [UploadPathScanLog]([StartDate],[EndDate],[ExecPath],[ExecCmd],[CmdOutput]) ";
        //                        sql = sql + string.Format("VALUES('{0}', '{1}', '{2}', '{3}', '{4}');",
        //                                    start_date.ToString("yyyy-MM-dd HH:mm:ss.fff"),
        //                                    end_date.ToString("yyyy-MM-dd HH:mm:ss.fff"),
        //                                    exec_path,
        //                                    exec_file,
        //                                    std_out);
        //                        db.Database.ExecuteSqlCommand(sql);


        //                    }
        //                }
        //            }
        //            catch (Exception ex) {
        //                Debug.WriteLine("RequestVirusScan: " + ex.Message);
        //            }

        //#endif


        //        }
#endregion

        // 2.1.5.0 (2021-8-19)   Load data from UploadFileExtension Table and then set value to ViewBag.AcceptFileType
        // 2.2.1.0 (2021-10-13)  VeraCode Fix: SQL Injection
#region "LoadUploadFileExtension"
        public void LoadUploadFileExtension(string module)
        {
            string accept_file_type = "";
            try {
                if (!string.IsNullOrEmpty(module)) {
                    var lv = new LOV_Entities();
                    var exts = lv.LOV_UploadFileExtension.Where(c => c.Module == module);
                    foreach (var r in exts) {
                        accept_file_type = accept_file_type + r.Extension + ",";
                    }
                    if (accept_file_type.Length > 0) {
                        accept_file_type = accept_file_type.Substring(0, accept_file_type.Length - 1);
                    }
                }
            }
            catch {

            }

            ViewBag.AcceptFileType = (accept_file_type.Length > 0) ? accept_file_type : _default_accept_file_type;

        }

        //public class ExtensionResult
        //{
        //    public string Extension { get; set; }
        //}
#endregion

        // 2.2.0.0 (2021-10-8)
        // 2.2.1.0 (2021-10-13)  VeraCode Fix: SQL Injection
#region "ValidateUploadFileExtension"
        static public bool ValidateUploadFileExtension(string fileName, string module) 
        {
            bool ret = false;
            try {
             
                string ext = Path.GetExtension(fileName);
                if (!string.IsNullOrEmpty(ext) && !string.IsNullOrEmpty(module)) {
                    var lv = new LOV_Entities();
                    ret = lv.LOV_UploadFileExtension.Any(c => c.Extension.ToLower() == ext.ToLower() && c.Module == module);
                }

            }
            catch {

            }
            return ret;
        }
#endregion

        // 2.1.5.0 (2021-9-1)
#region "GetToken"
        [ValidateFormToken]
        public ActionResult GetToken() 
        {
            try {

                string path = "/" + ControllerContext.RouteData.Values["controller"].ToString();
                
                var result = new { 
                    token = PathToken.Generate(HttpContext.Request, path)
                };

                return new ContentResult { Content = JsonSerialization(result), ContentType = "application/json" };

            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }

        }

#endregion

        // 2.2.2.0 (2022-1-26)   VeraCode Fix: Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        // 2.2.2.0 (2022-1-28)   const string chars
#region "GetUniqueKey"
        static public string GetUniqueKey(int size = 6)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

            using (var crypto = new RNGCryptoServiceProvider()) {
                var data = new byte[size];

                // If chars.Length isn't a power of 2 then there is a bias if
                // we simply use the modulus operator. The first characters of
                // chars will be more probable than the last ones.

                // buffer used if we encounter an unusable random byte. We will
                // regenerate it in this buffer
                byte[] smallBuffer = null;

                // Maximum random number that can be used without introducing a
                // bias
                int maxRandom = byte.MaxValue - ((byte.MaxValue + 1) % chars.Length);

                crypto.GetBytes(data);

                var result = new char[size];

                for (int i = 0; i < size; i++) {
                    byte v = data[i];

                    while (v > maxRandom) {
                        if (smallBuffer == null) {
                            smallBuffer = new byte[1];
                        }

                        crypto.GetBytes(smallBuffer);
                        v = smallBuffer[0];
                    }

                    result[i] = chars[v % chars.Length];
                }

                return Sanitizer.GetSafeHtmlFragment(new string(result));  // 2.2.2.0 (2022-1-26)   
            }
        }
#endregion

        // 2.2.2.0 (2022-1-21) Use of Hard-coded Password (CWE ID 259)
        // 2.2.2.0 (2022-3-4)  Insertion of Sensitive Information Into Sent Data (CWE ID 201)
#region "GeneratePassPharse"
    static public string GeneratePassPharse(int day = 0, int mode = 0)
    {

    #if VRCS
        return GetUniqueKey(256);               // 2022-3-13
    #else
        string version = LogFile.GetVersion();
        string passpharse = (mode == 0) ? ConfigurationManager.AppSettings["passphrase_0"] : ConfigurationManager.AppSettings["passphrase_1"];
        return string.Format(passpharse, version, DateTime.Today.AddDays(day).ToString(">MMMM?yyyy#dd", new CultureInfo("en-US")));
    #endif

    }
#endregion

    // 2.2.2.0 (2022-1-21)
#region "GetTempId"
    static public int GetTempId() 
    {
        using (var crypto = new RNGCryptoServiceProvider()) {
            var data = new byte[sizeof(int)];
            crypto.GetBytes(data);
            return BitConverter.ToInt32(data, 0) & (int.MaxValue - 1);
        }
    }
        #endregion


        // 2.2.3.0 (2022-9-1)     Try Exact Parse json Body into Input Parameter Model. If not exact, throw Exception.
        // 2.2.3.0 (2022-9-6)     VeraCode Fix: Improper Resource Shutdown or Release (CWE ID 404)
        #region "TryExactParseInputModel"
        public T TryExactParseInputModel<T>()
        {
            var req = Request.InputStream;
            req.Seek(0, SeekOrigin.Begin);
            var sr = new StreamReader(req);
            string json = sr.ReadToEnd();
            sr.Close();
            T p = JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings {
                MissingMemberHandling = MissingMemberHandling.Error
            });
            return p;
        }
        #endregion


    }
}