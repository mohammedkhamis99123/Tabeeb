using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Tabeeb.Application.Common;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tabeeb.Infrastructure.Services
{
    public class PaymentGateway : IPaymentGateway
    {
        private readonly HttpClient _httpClient;
        private readonly MyFattorahOptions _options;


 

        public PaymentGateway(HttpClient httpClient, IOptions<MyFattorahOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;

            var baseUrl = _options.BaseUrl;
            var token = _options.ApiToken;

            _httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<SendPaymentData> CreatePaymentLinkAsync(SendPaymentRequestDto request, CancellationToken ct = default)
        {
            request.CallBackUrl = _options.CallBackUrl;
            request.ErrorUrl = _options.ErrorUrl;

            var response = await _httpClient.PostAsJsonAsync("/v2/SendPayment", request, ct);
            var rawBody = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"MyFatoorah 400 Body: {rawBody}");

            var result = await response.Content.ReadFromJsonAsync<MyFatoorahResponse<SendPaymentData>>(cancellationToken: ct);
            if (result is null || !result.IsSuccess || result.Data is null)
                throw new Exception(result?.Message ?? "Failed to create MyFatoorah payment link.");

            return result.Data;
        }

        public async Task<PaymentStatusData> GetPaymentStatusAsync(string key, string keyType = "PaymentId", CancellationToken ct = default)
        {
            var payload = new GetPaymentStatusRequestDto { Key = key, KeyType = keyType };

            var response = await _httpClient.PostAsJsonAsync("/v2/GetPaymentStatus", payload, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<MyFatoorahResponse<PaymentStatusData>>(cancellationToken: ct);
            if (result is null || !result.IsSuccess || result.Data is null)
                throw new Exception(result?.Message ?? "Failed to verify MyFatoorah payment status.");

            return result.Data;
        }

    }
}
