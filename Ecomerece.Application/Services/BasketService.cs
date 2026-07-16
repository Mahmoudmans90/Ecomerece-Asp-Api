using AutoMapper;
using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Basket;
using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository basketRepo;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository basketRepo , IMapper mapper)
        {
            this.basketRepo = basketRepo;
            this.mapper = mapper;
        }
        public async Task<Result<CustomerBasketDto>> CreateOrUpdateBasketAsync(CustomerBasketDto basket, CancellationToken ct = default)
        {
            var customerBasket = mapper.Map<CastomerBasket>(basket);
            var res = await basketRepo.CreateOrUpdateBasket(customerBasket , TimeSpan.FromDays(1) , ct);
            return res is not null ? Result<CustomerBasketDto>.Ok(mapper.Map<CustomerBasketDto>(res)) : Result<CustomerBasketDto>.Fail(
                Error.Failure("CreateOrUpdateBasket.Fail", "Can not create this basket")
                );
        }

        public async Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            var res = await basketRepo.DeleteBasket(id, ct);
            return res ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("DeleteBasket.Fail","Failed txo delete basket" ));
        }

        public async Task<Result<CustomerBasketDto>> GetBasketAsync(string id, CancellationToken ct = default)
        {
            var basket = await basketRepo.GetBasketAsync(id, ct);
            if (basket is null)
            {
                return Result<CustomerBasketDto>.Fail(Error.Failure("GetBasket.Fail" , "Can not Get Basket"));
            }
            return Result<CustomerBasketDto>.Ok(mapper.Map<CustomerBasketDto>(basket));
        }
    }
}
