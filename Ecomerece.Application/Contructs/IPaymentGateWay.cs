using Ecomerece.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IPaymentGateWay
    {
        Task<PaymentIntentResult> CreatePaymentIntent(decimal amount, string currency, CancellationToken ct = default);
        Task<PaymentIntentResult> UpdatePaymentIntent(string paymentIntentId,decimal amount, CancellationToken ct = default);
    }
}
