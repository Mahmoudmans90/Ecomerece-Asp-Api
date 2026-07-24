using Ecomerece.Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Spacifications
{
    public class OrderSpacification :BaseSpacification<Order , Guid>
    {
        public OrderSpacification(string email):base(o=>o.PayerEmail  == email)
        {
            AddInclude(o => o.DliveryMethod);
            AddInclude(o => o.ShippingAddress);
            AddInclude(o => o.Items);
            AddOrderBy(o => o.OrderDate);
        }
        public OrderSpacification(Guid Id, string email) : base(o => o.PayerEmail == email && o.Id == Id)
        {
            AddInclude(o => o.DliveryMethod);
            AddInclude(o => o.ShippingAddress);
            AddInclude(o => o.Items);
            AddOrderBy(o => o.OrderDate);
        }

    }
}
