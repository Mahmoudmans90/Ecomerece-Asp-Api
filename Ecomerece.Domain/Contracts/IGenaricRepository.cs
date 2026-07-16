using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Contracts
{
    public interface IGenaricRepository <TEntity , TKey> where TEntity : BaseEntitiy<TKey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);

        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct =default);
        Task<IReadOnlyList<TEntity>> GetAllWithSpecificationsAsync(ISpacifications<TEntity , TKey> spacifications ,CancellationToken ct =default);
        Task<int> GetCountWithSpecificationsAsync(ISpacifications<TEntity , TKey> spacifications ,CancellationToken ct =default);
        Task<TEntity> GetByIdAsync(TKey id ,CancellationToken ct=default);
        Task<TEntity> GetByIdWithSpacificationAsync(ISpacifications<TEntity , TKey> spacifications, CancellationToken ct =default);
    }
}
