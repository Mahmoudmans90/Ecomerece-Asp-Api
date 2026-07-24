using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Services;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Payments
{
    public class StripePaymentGateway : IPaymentGateWay
    {
        private readonly PaymentIntentService paymentIntentService = new();

        public async Task<PaymentIntentResult> CreatePaymentIntent(decimal amount, string currency, CancellationToken ct = default)
        {
            var intentOpts = new PaymentIntentCreateOptions
            {
                Amount = (long)  amount,
                Currency = currency,
                PaymentMethodTypes = ["card"]
            };
            var intent = await paymentIntentService.CreateAsync(intentOpts  , cancellationToken:ct);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntent(string paymentIntentId, decimal amount, CancellationToken ct = default)
        {
            var intentOpts = new PaymentIntentUpdateOptions
            {
                Amount = (long)amount,
            };
            var intent = await paymentIntentService.UpdateAsync( paymentIntentId, intentOpts, cancellationToken: ct);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }
        public StripePaymentGateway(IOptions<PaymentGatewaySettings> options)
        {
            StripeConfiguration.ApiKey = options.Value.SecretKey;
        }
    }
   
}
