using Ecomerece.Domain.Common;
using Ecomerece.Domain.Contracts;
using Ecomerece.Infrastructur.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Repositories
{
    public class GenaricRepository<TEntity, TKey> : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntitiy<TKey>
    {
        private readonly StoreDbContext dbContext;

        public GenaricRepository(StoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Add(TEntity entity)
        {
            dbContext.Set<TEntity>().Add(entity);
        }

        public void Delete(TEntity entity)
        {
            dbContext.Set<TEntity>().Remove(entity);

        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            var res = await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
            return res;
        }

        public async Task<IReadOnlyList<TEntity>> GetAllWithSpecificationsAsync(ISpacifications<TEntity, TKey> spacifications, CancellationToken ct = default)
        {
            var res = SpacificationEvaluator.CreateQuery<TEntity, TKey>(dbContext.Set<TEntity>() , spacifications);

            return await res.ToListAsync(ct);
        }

        public async Task<TEntity> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            var res = await dbContext.Set<TEntity>().FindAsync( id, ct);
            return res;
        }

        public async Task<TEntity> GetByIdWithSpacificationAsync(ISpacifications<TEntity, TKey> spacifications, CancellationToken ct = default)
        {
            var res = SpacificationEvaluator.CreateQuery<TEntity, TKey>(dbContext.Set<TEntity>(), spacifications);
            return await res.FirstOrDefaultAsync(ct);
        }

        public async Task<int> GetCountWithSpecificationsAsync(ISpacifications<TEntity, TKey> spacifications, CancellationToken ct = default)
        {
            var res = SpacificationEvaluator.CreateQuery<TEntity, TKey>(dbContext.Set<TEntity>(), spacifications);
            return await res.CountAsync(ct);
        }

        public void Update(TEntity entity)
        {
            dbContext.Set<TEntity>().Update(entity);
        }
    }
}
