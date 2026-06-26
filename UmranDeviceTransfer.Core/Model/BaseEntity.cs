using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Core.SessionStorage;

namespace UmranDeviceTransfer.Core.Model
{
    public abstract partial class BaseEntity<T> where T : class, IHasKey, new()
    {
        public virtual int? Id { get; set; }
        public static string TableName { get; set; }



        #region Where Extensions

        #endregion

        #region Find Extensions

        public static IEnumerable<T> FindAll()
        {
            var criteriaQuery =
                SessionFactory.GetCurrentSession().QueryOver<T>();

            return (List<T>)criteriaQuery.List<T>();
        }

    
        public static IEnumerable<T> FindAll(Expression<Func<T, bool>> where)
        {
            return FindAllQueryOver(where).List<T>();
        }

        public static IQueryOver<T> FindAllQueryOver(Expression<Func<T, bool>> where)
        {
            return SessionFactory.GetCurrentSession().QueryOver<T>().Where(where);
        }

        public static bool Exist(Expression<Func<T, bool>> where)
        {
            return FindAllQueryOver(where).RowCount() > 0;
        }
        public static bool Exist()
        {
            return FindAllQueryOver(arg => true).RowCount() > 0;
        }

        public static IQueryOver<T, T> QueryOver()
        {
            return SessionFactory.GetCurrentSession().QueryOver<T>();
        }

        public static IQueryOver<T, T> QueryOver(Expression<Func<T, bool>> where)
        {
            return SessionFactory.GetCurrentSession().QueryOver<T>().Where(where);
        }

        public static IQueryable<T> Query(Expression<Func<T, bool>> where)
        {
            return SessionFactory.GetCurrentSession().Query<T>().Where(where);
        }

        public static IQueryable<T> Query()
        {
            return SessionFactory.GetCurrentSession().Query<T>();
        }
        public static Y GetValueBy<Y>(Expression<Func<T, bool>> selector, Expression<Func<T, Y>> valueSelector)
        {
            return SessionFactory.GetCurrentSession()
                .Query<T>()
                .Where(selector)
                .Select(valueSelector).SingleOrDefault();
        }
        #endregion

        #region Implementations

        private static ISession GetSession()
        {
            return SessionFactory.GetCurrentSession();
        }


        public static Y GetValue<Y>(int? id, Expression<Func<T, Y>> valueSelector)
        {
            if (id > 0)
            {
                //var vSelect = valueSelector
                return
                    SessionFactory.GetCurrentSession()
                        .Query<T>()
                        .Where(p => p.Id == id)
                        .Select(valueSelector).SingleOrDefault();
                ;
            }
            return default(Y);
        }
        public static T GetBy(Expression<Func<T, bool>> selector)
        {

                return SessionFactory.GetCurrentSession().Query<T>().FirstOrDefault(selector);
            
        }
        public static T LoadById(object id)
        {
            return SessionFactory.GetCurrentSession().Load<T>(id);
        }

        public static T GetById(object id)
        {

            if (id != null && Convert.ToInt64(id) > 0)
            {
                return SessionFactory.GetCurrentSession().Get<T>(id);
            }
            return default(T);
        }
        public virtual void CommitChanges()
        {
           var session=SessionFactory.GetCurrentSession();
            if (session.Transaction != null && session.Transaction.IsActive)
            {

                try
                {
                    session.Transaction.Commit();
                }
                catch (Exception)
                {
                    session.Transaction.Rollback();
                    throw;
                }

            }
            else
            { 
                using (session.BeginTransaction())
                {

                    try
                    {
                        session.Transaction.Commit();
                    }
                    catch (Exception)
                    {
                        session.Transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public void Delete()
        {
            if (this.Id > 0)
            {

                SessionFactory.GetCurrentSession().Update(this);

                SessionFactory.GetCurrentSession().Delete(this);
                CommitChanges();
            }
        }


        #endregion
    }
}
