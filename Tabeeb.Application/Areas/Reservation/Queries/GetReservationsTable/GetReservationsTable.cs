using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public  class GetReservationsTable:IRequest<List<ReservationDto>>
    {
        public int DoctorId {  get; set; }

        public DateTime Date {  get; set; }
    }

    public class GetReservationsTableHandler
        (IAppDbContext appDbContext,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetReservationsTable, List<ReservationDto>>
    {
        public async Task<List<ReservationDto>> Handle(GetReservationsTable request, CancellationToken cancellationToken)
        {
            return await appDbContext.Reservations
                               .Where(a => a.DoctorID == request.DoctorId
                               && a.ClinicId == currentUserService.ClinicId
                               && a.Date == request.Date)
                               .Select(a => new ReservationDto
                               {
                                   CreatorName = a.CustomerFullName,
                                   CustomerAge = a.CustomerAge,
                                   CustomerPhone = a.CustomerPhone,
                                   Status = a.Status,
                                   Amount = a.TotalAfterDiscount,

                               }).ToListAsync();
        }
    }

}
