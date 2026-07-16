using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecomerece.Domain.Contracts
{
    public interface ISpacifications<TEntity , TKey> where TEntity : BaseEntitiy<TKey>
    {
        List<Expression<Func<TEntity, object>>> IncludeExpression { get; }
        Expression<Func<TEntity , bool>> Criteria { get; }

        Expression<Func<TEntity, object>> OrderBy { get; }
        Expression<Func<TEntity, object>> OrderByDesc { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPaginated { get; }
    }
}
