using Ecomerece.Application.Common;
using Ecomerece.Application.Dto_s.Order;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IOrderServices
    {
        Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto , string email , CancellationToken ct =default);
        Task<Result<OrderToReturnDto>> GetOrderByEmailAndIdAsync( string email , Guid Id, CancellationToken ct =default);
        Task<Result<IReadOnlyList<OrderToReturnDto>>> GetOrdersByEmailAsync(string email , CancellationToken ct =default);
        Task<Result<IReadOnlyList<DlivaryMethodDto>>> GetDeliveryMethodsAsync( CancellationToken ct =default);
    }
}
