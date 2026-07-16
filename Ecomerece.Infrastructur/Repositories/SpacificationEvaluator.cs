using Ecomerece.Domain.Common;
using Ecomerece.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Repositories
{
    public static class SpacificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity , TKey>(IQueryable<TEntity> query , ISpacifications<TEntity , TKey> spacifications) where TEntity : BaseEntitiy<TKey> 
        {
            var newQuery = query;
            if (spacifications.IncludeExpression.Count > 0)
            {
                newQuery =spacifications.IncludeExpression.Aggregate(query, (c, ex) => c.Include(ex));
            }
            if (spacifications.Criteria is not null)
            {
                newQuery = newQuery.Where(spacifications.Criteria);
            }
            if (spacifications.OrderBy is not null)
            {
                newQuery = newQuery.OrderBy(spacifications.OrderBy);
            }
            if (spacifications.OrderByDesc is not null)
            {
                newQuery = newQuery.OrderByDescending(spacifications.OrderByDesc);
            }
            if (spacifications.IsPaginated)
            {
                newQuery = newQuery.Skip(spacifications.Skip).Take(spacifications.Take);
            }
            return newQuery;
        }
    }
}
