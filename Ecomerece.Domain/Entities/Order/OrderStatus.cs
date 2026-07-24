using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Order
{
    public enum OrderStatus
    {
        Pending,
        PaymentRecived,
        PaymentFail
    }
}
