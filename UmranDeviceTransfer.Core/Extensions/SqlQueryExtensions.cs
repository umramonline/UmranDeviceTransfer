using NHibernate;
using NHibernate.Transform;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace UmranDeviceTransfer.Core.Extensions
{
    public static class SqlQueryExtensions
    {
        public static ISQLQuery AddScalars<TModel>(this ISQLQuery sqlQuery,
            Expression<Func<TModel, object>> excludedProperties = null,
            Expression<Func<TModel, object>> onlyIncludeProperties = null)
            where TModel : class, new()
        {
            // BaseResponseModel'deki sabit property'leri çıkartacaz mecburen. Yoksam hata fırlatıyoo.
            var excludedFields = new List<string> { "Success", "Message", "ResponseId", "GUID" };
            if (excludedProperties != null)
            {
                var memberExpr = excludedProperties.Body as MemberExpression;
                if (memberExpr == null)
                {
                    var properties = excludedProperties.Body.Type.GetProperties();
                    excludedFields.AddRange(properties.Select(propertyInfo => propertyInfo.Name));
                }
                else if (memberExpr != null && memberExpr.Member.MemberType == MemberTypes.Property)
                    excludedFields.Add(memberExpr.Member.Name);
            }

            PropertyInfo[] includedProperties;
            var modelType = typeof(TModel);

            // Eğer sadece bazı propertyler işleme dahil edilecekse
            if (onlyIncludeProperties != null)
            {
                includedProperties = onlyIncludeProperties.Body.Type.GetProperties();
            }
            else
            {
                includedProperties = modelType.GetProperties();
            }


            foreach (var propertyInfo in includedProperties)
            {
                if (excludedFields.Contains(propertyInfo.Name))
                {
                    continue;
                }

                if (!propertyInfo.CanWrite)
                {
                    continue;
                }

                var property = propertyInfo.PropertyType;
                if (property.IsGenericType)
                {
                    property = propertyInfo.PropertyType.GetGenericArguments()[0];
                }

                IType type = NHibernateUtil.String;

                if (propertyInfo.Name == "Id")
                {
                    type = NHibernateUtil.Int32;
                }

                else if (property == typeof(int))
                {
                    type = NHibernateUtil.Int32;
                }
                else if (property == typeof(DateTime))
                {
                    type = NHibernateUtil.DateTime;
                }
                else if (property == typeof(Double))
                {
                    type = NHibernateUtil.Double;
                }
                else if (property == typeof(Decimal))
                {
                    type = NHibernateUtil.Decimal;
                }
                else if (property == typeof(decimal))
                {
                    type = NHibernateUtil.Decimal;
                }
                else if (property == typeof(float))
                {
                    type = NHibernateUtil.Double;
                }
                else if (property == typeof(long))
                {
                    type = NHibernateUtil.Int64;
                }
                else if (property == typeof(TimeSpan))
                {
                    type = NHibernateUtil.TimeAsTimeSpan;
                }
                else if (property == typeof(bool))
                {
                    type = NHibernateUtil.Boolean;
                }
                else if (property == typeof(object))
                {
                    type = NHibernateUtil.String;
                }
                else
                {
                    type = NHibernateUtil.GuessType(property);
                }

                sqlQuery = sqlQuery.AddScalar(propertyInfo.Name, type);
            }

            return sqlQuery;
        }

        public static ulong ExecuteUpdateAndGetInsertId(this IQuery query)
        {
            query.ExecuteUpdate();
            //var id =
            //    SessionFactory.GetCurrentSession()
            //        .CreateSQLQuery("??")
            //        .UniqueResult();
            //return ulong.Parse(id.ToString());
            return 0;
        }

        public static List<T> ToList<T>(this IQuery query)
        {
            return query.List<T>().ToList();
        }


        /// <summary>
        ///     query sonunda 'SetResultTransformer' kullanmadan sonucu dönebilmek için kullanılır.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <returns></returns>
        public static List<T> ToTransformedList<T>(this IQuery query) where T : class
        {
            return query.SetResultTransformer(Transformers.AliasToBean<T>())
                .List<T>().ToList();
        }


        /// <summary>
        ///     query sonunda 'SetResultTransformer' kullanmadan sonucu dönebilmek için kullanılır.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <returns></returns>
        public static T TransformedUniqueResult<T>(this IQuery query) where T : class
        {
            return query.SetResultTransformer(Transformers.AliasToBean<T>())
                .UniqueResult<T>();
        }

        /// <summary>
        ///     query.SetResultTransformer(Transformers.AliasToBean<T>() ifadesi için kısayoldur.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <returns></returns>
        public static IQuery TransformTo<T>(this IQuery query) where T : class
        {
            return query.SetResultTransformer(Transformers.AliasToBean<T>());
        }



        public static IQuery SetParameterIfExist(this IQuery query, string parameterName, object parameterValue)
        {
            if (query.QueryString.Contains(":" + parameterName))
            {
                query.SetParameter(parameterName, parameterValue);
            }
            return query;
        }
    }
}
