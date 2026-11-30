using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public  class GetReservationsTable:IRequest<List<ReservationTableDto>>
    {
        public int doctorId {  get; set; }

        public DateOnly date {  get; set; }
    }

    public class GetReservationsTableHandler
        (IAppDbContext appDbContext,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetReservationsTable, List<ReservationTableDto>>
    {
        public async Task<List<ReservationTableDto>> Handle(GetReservationsTable request, CancellationToken cancellationToken)
        {
            var day = request.date.DayOfWeek;

            return await appDbContext.Reservations
                               .Where(a => a.DoctorID == request.doctorId
                               && a.ClinicId == currentUserService.ClinicId
                               && DateOnly.FromDateTime(a.Date) == request.date)
                               .Select(a => new ReservationTableDto
                               {
                                   CustomerName = a.CustomerFullName,
                                   CustomerAge = a.CustomerAge,
                                   CustomerPhone = a.CustomerPhone,
                                   Status = a.Status,
                                   Amount = a.TotalAfterDiscount,
                                   StartTime=a.StartAt,
                                   EndTime=a.EndAt,
                                   ReservationId=a.Id,
                                   Date= DateOnly.FromDateTime(a.Date),
                                   Notes=a.Notes,
                                   MedicalFile=a.Customer.ClinicCustomer.FirstOrDefault(a=>a.ClinicId==currentUserService.ClinicId).MedicalFile,
                                   ScheduleStartTime=a.Doctor.DoctorWorkTimes.Where(a=>a.DayOfWeek==day).FirstOrDefault().StartAt.Value,
                                   ScheduleEndTime = a.Doctor.DoctorWorkTimes.Where(a => a.DayOfWeek == day).FirstOrDefault().EndAt.Value,

                               }).ToListAsync();
        }
    }

}
