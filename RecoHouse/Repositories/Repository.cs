using RecoHouse.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using RecoHouse.Data;

namespace RecoHouse.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext Context;
        protected readonly DbSet<T> DbSet;
        public Repository(DbContext context)
        {
            Context = context;
            DbSet = Context.Set<T>();
        }
        public T GetByID(int id)
        {
            return DbSet.Find(id);
        }
        public IQueryable<T> GetQueryable(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int? pageNumber = default, int? pageSize = default, bool enableNoTracking = true, bool ignoreQueryFilters = false)
        {
            IQueryable<T> query = enableNoTracking ? DbSet.AsNoTracking() : DbSet;

            if (ignoreQueryFilters)
            {
                query = query.IgnoreQueryFilters();
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            var propertiesToInclude = includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var includeProperty in propertiesToInclude)
            {
                query = query.Include(includeProperty.Trim());
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            if (pageNumber != null && pageSize != null)
            {
                var skip = ((int)pageNumber - 1) * (int)pageSize;
                query = query.Skip(skip).Take((int)pageSize);
            }
            return query;
        }
        public void Insert(T entity)
        {
            DbSet.Add(entity);
        }
        public void InsertRange(IEnumerable<T> entities)
        {
            DbSet.AddRange(entities);
        }

        public IEnumerable<T> Get(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int? pageNumber = null, int? pageSize = null, bool enableNoTracking = true, bool ignoreQueryFilters = false)
        {
            return GetQueryable(filter, orderBy, includeProperties, pageNumber, pageSize, enableNoTracking, ignoreQueryFilters).ToList();
        }

        public int GetCount(Expression<Func<T, bool>> filter = null)
        {
            IQueryable<T> query = DbSet;
            if (filter != null)
            {
                return query.Where(filter).Count();
            }
            else
            {
                return query.Count();
            }
        }

        public void Update(T entityToUpdate, string propertiesModified = "", string collectionPropertiesModified = "", string referencePropertiesModified = "", string collectionPropertiesNotModified = "", string referencePropertiesNotModified = "")
        {
            var entity = Context.Entry(entityToUpdate);

            entity.State = EntityState.Modified;

            foreach (var property in propertiesModified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Context.Entry(entityToUpdate).Property(property.Trim()).IsModified = true;
            }

            foreach (var property in referencePropertiesModified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Context.Entry(entityToUpdate).Reference(property.Trim()).IsModified = true;
            }

            foreach (var property in referencePropertiesNotModified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Context.Entry(entityToUpdate).Property(property.Trim()).IsModified = false;
            }

            foreach (var property in collectionPropertiesModified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Context.Entry(entityToUpdate).Collection(property.Trim()).IsModified = true;
            }

            foreach (var property in collectionPropertiesNotModified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Context.Entry(entityToUpdate).Collection(property.Trim()).IsModified = false;
            }
        }
    }
}
