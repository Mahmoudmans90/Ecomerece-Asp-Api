using AutoMapper;
using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Order;
using Ecomerece.Application.Spacifications;
using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Order;
using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IBasketRepository basketRepository;

        public OrderServices(IMapper mapper , IUnitOfWork unitOfWork , IBasketRepository basketRepository)
        {
            this.mapper = mapper;
            this.unitOfWork = unitOfWork;
            this.basketRepository = basketRepository;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default)
        {
            var Basket = await basketRepository.GetBasketAsync(orderDto.BasketId);
            if (Basket is null) return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket.NotFound", "Basket is not found"));
            if (Basket.Items.Count  == 0) return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket.Empty", "Basket is Empty"));
            var ProductRepo = unitOfWork.GetRepository<Product, int>();
            var basketIds = Basket.Items.Select(b => b.Id).ToHashSet();
            var Products = await ProductRepo.GetAllWithSpecificationsAsync(new ProductWithIdsSpacification(basketIds) , ct);
            var OrderItems = new List<OrderItem>(Basket.Items.Count);
            foreach (var item in Basket.Items)
            {
                var prod = Products.FirstOrDefault(p => p.Id == item.Id);
                if (prod is null)
                {
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product.NotFound", "Product is not found"));
                }
                OrderItems.Add(new OrderItem()
                {
                    Price = prod.Price,
                    Qty = item.Quantity,
                    Product = new ProductItemOrdered
                    {
                        PictureUrl = prod.PictureUrl,
                        ProductId = item.Id,
                        ProductName = prod.Name,
                    }

                });
            }
            var address = mapper.Map<OrderAddress>(orderDto.ShippingAddress);
            var delveryMethod = await unitOfWork.GetRepository<DliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethod ,ct);
            if (delveryMethod is null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("DeliveryMethod.NotFound", "Delivery Method not found"));
            }
            var subTotal = OrderItems.Sum(i => i.Price * i.Qty);
            var order = new Order()
            {
                PayerEmail = email,
                Items = OrderItems,
                ShippingAddress = address,
                DliveryMethodId = delveryMethod.Id,
                Suptotal = subTotal,
                DliveryMethod = delveryMethod,
                PaymentIntentId = Basket.PaymentIntentId
                
            };
            unitOfWork.GetRepository<Order, Guid>().Add(order);
            var res = await unitOfWork.SaveChangesAsync();
            if (res <= 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Failure("Order.Failer", "Order Can Not Created"));
                
            }
            await basketRepository.DeleteBasket(orderDto.BasketId , ct);
            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));

        }

        public async Task<Result<IReadOnlyList<DlivaryMethodDto>>> GetDeliveryMethodsAsync( CancellationToken ct = default)
        {
            var dliveryMethods = await unitOfWork.GetRepository<DliveryMethod , int>().GetAllAsync(ct);
            return Result<IReadOnlyList<DlivaryMethodDto>>.Ok(mapper.Map<IReadOnlyList< DlivaryMethodDto >> (dliveryMethods));
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByEmailAndIdAsync(string email, Guid Id, CancellationToken ct = default)
        {
            var Order = await unitOfWork.GetRepository<Order, Guid>().GetByIdWithSpacificationAsync(new OrderSpacification(Id , email));
            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(Order));
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetOrdersByEmailAsync(string email, CancellationToken ct = default)
        {
            var Orders = await unitOfWork.GetRepository<Order, Guid>().GetAllWithSpecificationsAsync(new OrderSpacification(email));
            return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>> (Orders));
        }
    }
}
