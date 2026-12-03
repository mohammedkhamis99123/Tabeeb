using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public  class GetReservationsTable:IRequest<ReservationTableDto>
    {
        public int doctorId {  get; set; }

        public DateOnly date {  get; set; }
    }

    public class GetReservationsTableHandler
        (IAppDbContext appDbContext,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetReservationsTable, ReservationTableDto>
    {
        public async Task<ReservationTableDto> Handle(GetReservationsTable request, CancellationToken cancellationToken)
        {
            var day = request.date.DayOfWeek;

            var reservations= await appDbContext.Reservations
                                 .Include(a=>a.PatientVital)
                                 .IgnoreQueryFilters()
                               .Where(a => a.DoctorID == request.doctorId
                               && a.ClinicId == currentUserService.ClinicId
                               && DateOnly.FromDateTime(a.Date) == request.date)
                               .Select(a => new ReservationInfoDto
                               {
                                  
                                   CustomerName = a.CustomerFullName,
                                   CustomerAge = a.CustomerAge,
                                   CustomerPhone = a.CustomerPhone,
                                   Status = a.Status,
                                   Amount = a.TotalAfterDiscount,
                                   StartTime = a.StartAt,
                                   EndTime = a.EndAt,
                                   ReservationId = a.Id,
                                   doctorId=a.DoctorID,
                                   Date = DateOnly.FromDateTime(a.Date),
                                   PrescriptionId=a.Prescription==null ? null : a.Prescription.Id,
                                   Notes = a.Notes,
                                   PatientVitalId=a.PatientVital==null ?null :a.PatientVital.Id,
                                   MedicalFile = a.Customer.ClinicCustomer.FirstOrDefault(a => a.ClinicId == currentUserService.ClinicId).MedicalFile,

                               }).ToListAsync();

            var doctorworkTime = appDbContext.DoctorWorkTimes
                .Include(a=>a.Doctor)
                .Where(a => a.DoctorID == request.doctorId
                               && a.ClinicId == currentUserService.ClinicId);



            return new ReservationTableDto
            {
                schedule = new ScheduleDto
                {
                    ScheduleStartTime = doctorworkTime.Where(a => a.DayOfWeek == day).FirstOrDefault() is null
                    ?null
                    : doctorworkTime.Where(a => a.DayOfWeek == day).FirstOrDefault()?.StartAt,

                    ScheduleEndTime = doctorworkTime.Where(a => a.DayOfWeek == day).FirstOrDefault() is null? null
                    : doctorworkTime.Where(a => a.DayOfWeek == day).FirstOrDefault()?.EndAt,




                },
                reservationInfo = reservations
            };
        }
    }

}
