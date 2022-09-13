using System.Linq.Expressions;

namespace RecoHouse.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        T GetByID(int id);
        int GetCount(Expression<Func<T, bool>> filter = null);
        IEnumerable<T> Get(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int? pageNumber = default, int? pageSize = default, bool enableNoTracking = true, bool ignoreQueryFilters = false);
        void Insert(T entity);
        void InsertRange(IEnumerable<T> entities);
        IQueryable<T> GetQueryable(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int? pageNumber = default, int? pageSize = default, bool enableNoTracking = true, bool ignoreQueryFilters = false);
        void Update(T entityToUpdate, string propertiesModified = "", string collectionPropertiesModified = "", string referencePropertiesModified = "", string collectionPropertiesNotModified = "", string referencePropertiesNotModified = "");
    }
}
