using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string , Object> _repositories = [];
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => dbContext.SaveChangesAsync(ct);
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if(_repositories.TryGetValue(typeName , out object? repository))
                return (IGenericRepository<TEntity, TKey>)repository;
            else
            {
                var newRpository = new GenericRepository<TEntity, TKey>(dbContext);
                _repositories[typeName] = newRpository;
                return newRpository;
            }
        }

    }
}
