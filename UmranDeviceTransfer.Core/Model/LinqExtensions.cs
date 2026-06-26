using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UmranDeviceTransfer.Core.SessionStorage;

namespace UmranDeviceTransfer.Core.Model
{
    public static class LinqExtensions
    {
        public static string GetPropertyName<TModel>(this Expression<Func<TModel, object>> method)
        {
            var expression = GetMemberInfo(method);
            return expression.Member.Name;
        }

        public static MemberExpression GetMemberInfo<TModel>(this Expression<Func<TModel, object>> method)
        {
            LambdaExpression lambda = method;
            if (lambda == null)
                throw new ArgumentNullException("method");

            MemberExpression memberExpr = null;

            if (lambda.Body.NodeType == ExpressionType.Convert)
            {
                memberExpr =
                    ((UnaryExpression)lambda.Body).Operand as MemberExpression;
            }
            else if (lambda.Body.NodeType == ExpressionType.MemberAccess)
            {
                memberExpr = lambda.Body as MemberExpression;
            }

            if (memberExpr == null)
                throw new ArgumentException("method");

            return memberExpr;
        }

        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var sourceT in source)
            {
                action(sourceT);
            }
        }

        public static void DeleteAll<T>(this IEnumerable<T> source) where T : BaseEntity<T>, IHasKey, new()
        {
            foreach (var sourceT in source)
            {
                sourceT.Delete();
            }
        }

        public static void DeleteAllExceptFirst<T>(this IEnumerable<T> source) where T : BaseEntity<T>, IHasKey, new()
        {
            foreach (var sourceT in source.Skip(1))
            {
                sourceT.Delete();
            }
        }

        public static T Get<T>(this IEnumerable<T> source, Func<T, bool> selector) where T : class
        {
            return source.SingleOrDefault(selector);
        }

        public static int GetIndex<T>(this List<T> source, Func<T, bool> selector) where T : class
        {
            for (var i = 0; i < source.Count; i++)
            {
                if (selector(source[i]))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
