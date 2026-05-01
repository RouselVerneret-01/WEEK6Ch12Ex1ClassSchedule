using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ClassSchedule.Models
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected ClassScheduleContext context { get; set; }
        private DbSet<T> dbSet { get; set; }

        public Repository(ClassScheduleContext ctx)
        {
            context = ctx;
            dbSet = context.Set<T>();
        }

        public IEnumerable<T> List(QueryOptions<T> options)
        {
            IQueryable<T> query = dbSet;

            // WHERE
            if (options.HasWhere)
                query = query.Where(options.Where);

            // INCLUDE
            if (options.HasIncludes)
            {
                foreach (string include in options.GetIncludes())
                    query = query.Include(include);
            }

            // ORDER BY
            if (options.HasOrderBy)
            {
                var ordered = query.OrderBy(options.OrderBy);

                if (options.HasThenOrderBy)
                    ordered = ordered.ThenBy(options.ThenOrderBy);

                query = ordered;
            }

            return query.ToList();
        }

        public T Get(QueryOptions<T> options)
        {
            IQueryable<T> query = dbSet;

            if (options.HasWhere)
                query = query.Where(options.Where);

            if (options.HasIncludes)
            {
                foreach (string include in options.GetIncludes())
                    query = query.Include(include);
            }

            return query.FirstOrDefault();
        }

        // CRUD
        public void Insert(T entity) => dbSet.Add(entity);
        public void Delete(T entity) => dbSet.Remove(entity);
        public void Save() => context.SaveChanges();
    }
}