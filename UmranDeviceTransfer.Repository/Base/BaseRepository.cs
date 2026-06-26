using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Core.SessionStorage;

namespace UmranDeviceTransfer.Repository.Base
{
    internal class BaseRepository
    {
    }
    public abstract class BaseRepository<T> where T : class, new()
    {
        private static readonly T _instance;

        static BaseRepository()
        {
            _instance = new T();
        }

        public static T Instance
        {
            get { return _instance; }
        }

        protected ISession Session()
        {

            return SessionFactory.GetCurrentSession();
        }



        public virtual long? UniqueResultSql(string sqlStr)
        {
            return (long?)Session().CreateSQLQuery(sqlStr).UniqueResult();
        }



        protected internal string getDate(DateTime dateTime)
        {
            return "'" + dateTime.ToString("yyyy-MM-dd") + "'";
        }

        protected internal string getDateTime(DateTime dateTime)
        {
            return "'" + dateTime.ToString("yyyy-MM-dd HH:mm") + "'";
        }

        protected internal string getTime(TimeSpan timeSpan)
        {
            return "'" + timeSpan.ToString("hh\\:mm") + "'";
        }


        private string GetShortName(string longName)
        {
            var type = Type.GetType(longName);

            if (type == typeof(byte))
                return "byte";
            if (type == typeof(sbyte))
                return "sbyte";
            if (type == typeof(short))
                return "short";
            if (type == typeof(ushort))
                return "ushort";
            if (type == typeof(int))
                return "int";
            if (type == typeof(uint))
                return "uint";
            if (type == typeof(long))
                return "long";
            if (type == typeof(ulong))
                return "ulong";
            if (type == typeof(byte))
                return "byte";
            if (type == typeof(char))
                return "char";
            if (type == typeof(float))
                return "float";
            if (type == typeof(double))
                return "double";
            if (type == typeof(decimal))
                return "decimal";
            if (type == typeof(bool))
                return "bool";
            if (type == typeof(string))
                return "string";
            if (type == typeof(byte[]))
                return "byte[]";
            if (type == typeof(DateTime))
                return "DateTime?";

            if (type == typeof(object))
                return "object";


            return longName;
        }


        public string GetServerIp()
        {
            return "xxx.xxx.xxx.xxx";
        }

        public string GetEnglishText(string text)
        {
            var returnValue = new StringBuilder();
            for (var i = 0; i < text.Length; i++)
            {
                if ((text[i] >= 'a' && text[i] <= 'z') || (text[i] >= 'A' && text[i] <= 'Z') ||
                    (text[i] >= '0' && text[i] <= '9'))
                    returnValue.Append(text[i]);

                switch (text[i])
                {
                    case ' ':
                    case '-':
                        returnValue.Append('_');
                        break;

                    case 'ı':
                        returnValue.Append('i');
                        break;

                    case 'İ':
                        returnValue.Append('I');
                        break;

                    case 'ğ':
                        returnValue.Append('g');
                        break;

                    case 'Ğ':
                        returnValue.Append('G');
                        break;

                    case 'ü':
                        returnValue.Append('u');
                        break;

                    case 'Ü':
                        returnValue.Append('U');
                        break;

                    case 'ş':
                        returnValue.Append('s');
                        break;

                    case 'Ş':
                        returnValue.Append('S');
                        break;

                    case 'ç':
                        returnValue.Append('c');
                        break;

                    case 'Ç':
                        returnValue.Append('C');
                        break;

                    case 'ö':
                        returnValue.Append('o');
                        break;

                    case 'Ö':
                        returnValue.Append('O');
                        break;
                }
            }

            return returnValue.ToString().ToUpperInvariant();
        }

        public bool DegerNumerikMi(string kelime)
        {
            long tmp;
            return long.TryParse(kelime, out tmp);
        }

        /// <summary>
        ///     string tipindeki DB parametrelerini set ederken özel karakterleri escape karakterleri ile değiştirir.
        /// </summary>
        /// <example>String.Format("'{0}',", EscapeString(value));</example>
        /// <param name="value"></param>
        /// <returns></returns>

        #region CreateSqlQuery




        protected virtual ISQLQuery CreateSqlQuery(string sql, params Parameter[] parameters)
        {
            var query = Session().CreateSQLQuery(sql);
            if (parameters != null && parameters.Length > 0)
            {
                foreach (var parameter in parameters)
                {
                    if (!sql.Contains(":" + parameter.Name))
                    {
                        continue;
                    }

                    if (parameter.Type != null)
                    {
                        query.SetParameter(parameter.Name, parameter.Value, parameter.Type);
                    }
                    else
                    {
                        if (parameter.Value != null)
                        {
                            var valueType = parameter.Value.GetType();
                            if (valueType.IsAssignableFrom(typeof(IEnumerable)))
                            {
                                query.SetParameterList(parameter.Name, (IEnumerable)parameter.Value);
                            }
                            else
                            {
                                query.SetParameter(parameter.Name, parameter.Value);
                            }
                        }
                        else
                        {
                            query.SetParameter(parameter.Name, DBNull.Value, NHibernateUtil.String);
                        }
                    }
                }
            }
            return query;
        }


        #endregion
    }

}
