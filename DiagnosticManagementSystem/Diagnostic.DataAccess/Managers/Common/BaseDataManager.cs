using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess
{
    public abstract class BaseDataManager
    {
        protected readonly DiagnosticDbConModel dbModel;

        protected BaseDataManager(DiagnosticDbConModel context)
        {
            dbModel = context;
        }

        protected T? FindEntity<T>(int id) where T : class
        {
            return dbModel.Find<T>(id);
        }

        protected T? GetEntityFirstRowData<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class
        {
            return dbModel.Set<T>().FirstOrDefault(predicate);
        }

        protected IList<T> GetEntityListDataNoTracking<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class
        {
            return dbModel.Set<T>().AsNoTracking().Where(predicate).ToList();
        }

        protected IList<T> GetListData<T>(string sql) where T : class
        {
            return dbModel.Set<T>().FromSqlRaw(sql).AsNoTracking().ToList();
        }

        protected void AddUpdateEntity<T>(T entity) where T : class
        {
            dbModel.Set<T>().Add(entity);
            dbModel.SaveChanges();
        }

        protected bool UpdateAndArchiveEntity<T>(T updated, T? original) where T : class
        {
            if (original == null) return false;
            dbModel.Entry(original).CurrentValues.SetValues(updated);
            dbModel.SaveChanges();
            return true;
        }

        protected bool DeleteEntity<T>(T entity) where T : class
        {
            dbModel.Set<T>().Remove(entity);
            dbModel.SaveChanges();
            return true;
        }
    }
}
