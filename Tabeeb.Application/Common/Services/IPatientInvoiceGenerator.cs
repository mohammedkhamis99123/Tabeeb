using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Infrastructure.Services
{
    public  interface IPatientInvoiceGenerator
    {
         byte[] GeneratePatientInvoice(ReservationDto reservation);

    }
}
