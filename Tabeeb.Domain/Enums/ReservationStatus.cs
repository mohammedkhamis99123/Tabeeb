using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Enums
{
    public enum  ReservationStatus
    {
      Confirmed=1,
      canceled,
      Completed,
      Expired,
      PendingPayment,
      PaymentFailed
    }
}
