using App.Infrastructure.Context;
using App.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementations
{
    public abstract class BaseRepositpry<T> : IBaseRepository<T> where T : class
    {
        protected readonly ApplicationDbContext context;

        protected abstract DbSet<T> DbSet { get; }

        public BaseRepositpry(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IEnumerable<T> GetAll() => DbSet.ToList();

        public T? GetById(int id) => DbSet.Find(id);

        public T Add(T entity)
        {
            DbSet.Add(entity);
            return entity;
        }

        public T Update(T entity)
        {
            DbSet.Update(entity);
            return entity;
        }

        public void Delete(T entity) => DbSet.Remove(entity);

        public int SaveChanges() => context.SaveChanges();
    }
}