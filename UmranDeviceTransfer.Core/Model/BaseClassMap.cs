using FluentNHibernate.Mapping;
using UmranDeviceTransfer.Core.SessionStorage;

namespace UmranDeviceTransfer.Core.Model
{
    public abstract class BaseClassMap<T> : ClassMap<T>
        where T : BaseEntity<T>, IHasKey, new()
    {
        protected BaseClassMap(string tableName)
            : this(tableName, string.Empty)
        {
        }
        protected BaseClassMap(string tableName, string description) : this()
        {
            Table(tableName);

        }
        protected BaseClassMap()
        {
            this.Not.LazyLoad();

            this.OptimisticLock.None();
        }

        #region Tablo Konfigürasyon İşlemleri
        public new void Table(string tableName)
        {
            BaseEntity<T>.TableName = tableName;
            base.Table(tableName);
        }




        #endregion
    }
}