using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetInvoiceQuery
{
    public record GetInvoiceQuery(long Id) : IRequest<ReservationDto>;


    public class GetInvoiceQueryHandler
        (IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<GetInvoiceQuery, ReservationDto>
    {
        public  async Task<ReservationDto> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
        {
            var reservation=await appDbContext.Reservations
                .Include(a=>a.Clinics)
                  .ThenInclude(a=>a.Images)
                .FirstOrDefaultAsync(a=>a.Id==request.Id,cancellationToken);

            if (reservation is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var dto = new ReservationDto
            {
                ClinicName = reservation.Clinics?.ArName ?? string.Empty,
                CustomerAge = reservation.CustomerAge,
                ClinicLogo=reservation.Clinics.Images.FirstOrDefault(a=>a.ImageType==Domain.Enums.ImageType.Logo)?.ImagePath,
                CustomerName = reservation.CustomerFullName,
                CreatorName = reservation.Customer?.ArName ?? string.Empty,
                DoctorName = reservation.Doctor?.ArName ?? string.Empty,
                CustomerPhone = reservation.CustomerPhone,
                Date = DateOnly.FromDateTime(reservation.Date),
                Time = reservation.StartAt,
                ReservationId = reservation.Id,
                Amount = reservation.TotalBeforeDiscount,
                DicountAmount = reservation.TotalBeforeDiscount - reservation.TotalAfterDiscount,
                PaidAmount = reservation.TotalAfterDiscount,
                RemainAmount = 0,
                Type = TransactionType.Payment
            };

            return dto;
        }
    }


}
