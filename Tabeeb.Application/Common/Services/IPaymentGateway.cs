using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Domain.Common;

namespace Tabeeb.Application.Common.Services
{
    public interface IPaymentGateway
    {
       
            Task<SendPaymentData> CreatePaymentLinkAsync(SendPaymentRequestDto request, CancellationToken ct = default);
            Task<PaymentStatusData> GetPaymentStatusAsync(string key, string keyType = "PaymentId", CancellationToken ct = default);
        
    }
}
