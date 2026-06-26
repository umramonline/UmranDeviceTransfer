using System;
using System.Linq.Expressions;

namespace UmranDeviceTransfer.Core.Model
{
    public class TableColumn<T>
    {
        public TableColumn(string columnName, Expression<Func<T, object>> expression)
        {
            ColumnName = columnName;
            Expression = expression;
        }

        public string ColumnName { get; set; }
        public bool Key { get; set; }
        public Expression<Func<T, object>> Expression { get; set; }
    }
}
