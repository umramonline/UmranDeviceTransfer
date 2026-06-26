using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Core.Extensions
{
    public static class StringExtensions
    {
        public static string IsToUpper(this string str)
        {
            if (str.IsNotNullOrEmpty())
            {
                return str.ToUpper();
            }
            else
            {
                return str;
            }
        }
        public static decimal toDecimal(this string str)
        {
            if (str.IsNotNullOrEmpty())
            {
                return Convert.ToDecimal(str);
            }
            else
            {
                return 0;
            }
        }
        public static DateTime? ToDateTime(this string str)
        {
            if (str.IsNotNullOrEmpty())
            {
                return Convert.ToDateTime(str);
            }
            else
            {
                return null;
            }
        }
        public static long? ToInt64(this string str)
        {
            if (str.IsNotNullOrEmpty())
            {
                return Convert.ToInt64(str);
            }
            else
            {
                return null;
            }
        }
        public static int? ToInt32(this string str)
        {
            if (str.IsNotNullOrEmpty())
            {
                return Convert.ToInt32(str);
            }
            else
            {
                return null;
            }
        }
        public static bool IsNotNullOrEmpty(this string str)
        {
            return !str.IsNullOrEmpty();
        }

        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNotNullOrWhiteSpace(this string str)
        {
            return !str.IsNullOrWhiteSpace();
        }

        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        /// <summary>
        /// string.Format(str, prms)
        /// </summary>
        /// <param name="str"></param>
        /// <param name="prms"></param>
        /// <returns></returns>
        public static string Format(this string str, params object[] prms)
        {
            return string.Format(str, prms);
        }

        public static string FormatSql(this string str, List<string> columnsList, List<string> joinList,
            List<string> whereList)
        {
            return string.Format(str, string.Join(",", columnsList), string.Join(" ", joinList),
                string.Join(" AND ", whereList));
        }

        public static string ToEnglishString(this string str)
        {
            str = str.Replace(" ", "_");
            str = str.Replace("Ş", "S");
            str = str.Replace("ş", "s");
            str = str.Replace("Ç", "C");
            str = str.Replace("ç", "c");
            str = str.Replace("Ö", "O");
            str = str.Replace("ö", "o");
            str = str.Replace("Ü", "U");
            str = str.Replace("ü", "u");
            str = str.Replace("Ğ", "G");
            str = str.Replace("İ", "I");
            return str;
        }

        public static bool Contains(this string input, string findMe, StringComparison comparisonType)
        {
            return !string.IsNullOrWhiteSpace(input) && input.IndexOf(findMe, comparisonType) > -1;
        }
        public static string GetFullFnString(string fn, params string[] parameters)
        {
            var func = "";
            var match = Regex.Match(fn, @"^(?<fn>.[^(]+)\((?<params>.[^)]+)?\)$");
            if (match.Success)
            {
                var liste = parameters.ToList();
                var prevParams = match.Groups["params"].Value.Split(',');
                for (var i = 0; i < prevParams.Length; i++)
                {
                    liste.Insert(i, prevParams[i]);
                }
                func = match.Groups["fn"].Value + "(" + string.Join(",", liste) + ")";
            }
            else
            {
                if (parameters == null || parameters.Length == 0)
                {
                    func = fn + (fn.Contains("(") ? "" : "()");
                }
                else
                {
                    func = fn + "(" + string.Join(",", parameters) + ")";
                }
            }
            return func;
        }
    }

}
