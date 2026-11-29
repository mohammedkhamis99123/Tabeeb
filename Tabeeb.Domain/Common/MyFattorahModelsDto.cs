using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Common
{
    public class SendPaymentRequestDto
    {
        public decimal InvoiceValue { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerMobile { get; set; } = string.Empty;
        public string MobileCountryCode { get; set; } = "+966";
        public string DisplayCurrencyIso { get; set; } = "SAR";
        public string CallBackUrl { get; set; } = string.Empty;
        public string ErrorUrl { get; set; } = string.Empty;
        public string CustomerReference { get; set; } = string.Empty; // رقم الحجز أو الاشتراك في نظامك
        public string Language { get; set; } = "ar";

        public string NotificationOption { get; set; }

    }

    public class MyFatoorahResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public class SendPaymentData
    {
        public long InvoiceId { get; set; }
        public string InvoiceURL { get; set; } = string.Empty;
        public string CustomerReference { get; set; } = string.Empty;
    }

    public class GetPaymentStatusRequestDto
    {
        public string Key { get; set; } = string.Empty;
        public string KeyType { get; set; } = "PaymentId"; // أو InvoiceId
    }

    public class PaymentStatusData
    {
        public long InvoiceId { get; set; }
        public string InvoiceStatus { get; set; } = string.Empty; // Paid, Pending, Failed
        public string CustomerReference { get; set; } = string.Empty;
        public decimal InvoiceValue { get; set; }

        public byte[] InvoicePDF {  get; set; }
    }
}
