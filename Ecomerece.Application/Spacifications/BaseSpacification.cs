using Ecomerece.Domain.Common;
using Ecomerece.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecomerece.Application.Spacifications
{
    public abstract class BaseSpacification<TEntity, TKey> : ISpacifications<TEntity, TKey> where TEntity : BaseEntitiy<TKey>
    {
        public List<Expression<Func<TEntity, object>>> IncludeExpression { get; private set; } = [];

        public Expression<Func<TEntity, bool>> Criteria { get; private set; }

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }

        public int Take{ get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; private set; }
          
        public void ApplayPagination(int pageSize , int PageIndex)
        {
            IsPaginated = true;
            Take = pageSize;
            Skip = (PageIndex - 1 )* pageSize;
        }

        protected BaseSpacification(Expression<Func<TEntity, bool>> Criteria = null)
        {
            this.Criteria = Criteria;
        }
        public void AddInclude(Expression<Func<TEntity , object>> expresion)
        {
            IncludeExpression.Add(expresion);
        }

        public void AddOrderBy(Expression<Func<TEntity, object>> expresion)
        {
            OrderBy = expresion;
        }
        public void AddOrderByDesc(Expression<Func<TEntity, object>> expresion)
        {
            OrderByDesc = expresion;
        }
    }
}
