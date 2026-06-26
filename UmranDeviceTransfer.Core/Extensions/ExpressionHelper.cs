using System;
using System.Linq.Expressions;

namespace UmranDeviceTransfer.Core.Extensions
{
    public static class ExpressionHelper
    {
        public static Expression<Func<T, object>> ConvertToObjectExpression<T, Y>(this Expression<Func<T, Y>> expression)
        {
            var converted = Expression.Convert(expression.Body, typeof(object));
            var result = Expression.Lambda<Func<T, object>>(converted, expression.Parameters); ;
            return result;
        }
    }
}
