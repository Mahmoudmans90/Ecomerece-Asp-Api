using Ecomerece.Domain.Common;
using Ecomerece.Domain.Contracts;
using Ecomerece.Infrastructur.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext dbContext;
        private readonly Dictionary<string , object> Repos = [];
        public UnitOfWork(StoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IGenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntitiy<TKey>
        {
            var typename = typeof(TEntity).Name;
            if (Repos.TryGetValue(typename , out object oldRepo))
            {
                return (IGenaricRepository<TEntity , TKey>) oldRepo;
            }
            var newRepo = new GenaricRepository<TEntity, TKey>(dbContext);
            Repos[typename] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
