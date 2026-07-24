using AutoMapper;
using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Basket;
using Ecomerece.Application.Spacifications;
using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Order;
using Ecomerece.Domain.Entities.Product;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Services
{
    internal class PaymentServices : IPaymentServices
    {
        private readonly IBasketRepository basketRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IPaymentGateWay paymentGateWay;
        private readonly PaymentGatewaySettings stripeSettings;
        private readonly IMapper mapper;

        public PaymentServices(IBasketRepository basketRepository , IUnitOfWork unitOfWork 
            ,IPaymentGateWay paymentGateWay , IOptions<PaymentGatewaySettings> stripeSettings , IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.paymentGateWay = paymentGateWay;
            this.stripeSettings = stripeSettings.Value;
            this.mapper = mapper;
        }
        public async Task<Result<CustomerBasketDto>> CreateOrUpdatePaymentIntentAsync(string BasketId, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(BasketId , ct);
            if (basket is null) return Result<CustomerBasketDto>.Fail(Error.NotFound("Basket.NotFound", $"Basket with id {BasketId} is not found"));
            if (basket.Items.Count == 0) return Result<CustomerBasketDto>.Fail(Error.Validation("Basket.Empty", $"Basket with id {BasketId} is empty"));
            var productRepo = unitOfWork.GetRepository<Product, int>();
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = await productRepo.GetAllWithSpecificationsAsync(new ProductWithIdsSpacification(productIds));
            foreach (var item in basket.Items)
            {
                var prod = products.FirstOrDefault(p => p.Id == item.Id);
                if (prod is null) return Result<CustomerBasketDto>.Fail(Error.NotFound("Product.NotFound", $"product with id {item.Id} is not found"));
                item.Price = prod.Price;
            }
            var deliveryRepo = unitOfWork.GetRepository<DliveryMethod, int>();
            var deliveryMethod = await deliveryRepo.GetByIdAsync(basket.DeliveryMethodId.Value, ct);
            if (deliveryMethod is null) return Result<CustomerBasketDto>.Fail(Error.NotFound("deliveryMethod.NotFound", $"deliveryMethod with id {basket.DeliveryMethodId.Value} is not found"));
            basket.ShippingPrice = deliveryMethod.Coast;
            var subtotal = basket.Items.Sum(i => i.Quantity * i.Price);
            var amount = (long)Math.Round(subtotal + deliveryMethod.Coast * 100m);
            if (!string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var res = await paymentGateWay.UpdatePaymentIntent(basket.PaymentIntentId, amount, ct);
                basket.PaymentIntentId = res.PaymentIntentId;
                basket.ClientSecret = res.ClientSecret;
            }
            else
            {
                var res = await paymentGateWay.CreatePaymentIntent(amount, stripeSettings.DefaultCurrency, ct);
                basket.PaymentIntentId = res.PaymentIntentId;
                basket.ClientSecret = res.ClientSecret;
            }
            await basketRepository.CreateOrUpdateBasket(basket , ct:ct);
            return Result<CustomerBasketDto>.Ok(mapper.Map<CustomerBasketDto>(basket));

        }
    }
    public class PaymentGatewaySettings
    {
        public string SecretKey { get; set; } = default!;
        public string DefaultCurrency { get; set; } = "USD";
    }
}
