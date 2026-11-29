using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Application.Common.Services
{
    public  interface IInvoiceGenerator
    {
         byte[] GenerateSubscriptionInvoice(SubscriptionInvoiceDto subscriptionInvoice);
    }
}
