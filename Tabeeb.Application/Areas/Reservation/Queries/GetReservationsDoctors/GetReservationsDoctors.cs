using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.ClinicDoctor.Command;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsDoctors
{
    public record GetReservationsDoctors : IRequest<List<ClinicDoctorDto>>;


    public class GetReservationsDoctorsHandler
        (IAppDbContext appDbContext,
        ICurrentUserService currentUser,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<GetReservationsDoctors, List<ClinicDoctorDto>>
    {
        public async  Task<List<ClinicDoctorDto>> Handle(GetReservationsDoctors request, CancellationToken cancellationToken)
        {
            var day = DateTime.Now.DayOfWeek;
            return await appDbContext.doctorClinics
                                     .Where(a => a.ClinicId == currentUser.ClinicId)
                                     .Select(a => new ClinicDoctorDto
                                     {
                                         ArName=a.Doctor.ArName,
                                         EnName=a.Doctor.EnName,
                                         SessionDuration=a.SessionDuration,
                                         SpecializationArName=a.Doctor.Specialization.ArName,
                                         SpecializationEnName=a.Doctor.Specialization.EnName,
                                         ImagePath=a.ImagePath,
                                         DoctorId=a.DoctorId,
                                         StartTime=a.Doctor.DoctorWorkTimes.Where(a=>a.DayOfWeek==day).FirstOrDefault().StartAt,
                                         EndTime = a.Doctor.DoctorWorkTimes.Where(a => a.DayOfWeek == day).FirstOrDefault().EndAt,
                                         ReservationsCount=a.Doctor.Reservations.Where(a=>a.Status!=Domain.Enums.ReservationStatus.PaymentFailed && a.Status!=Domain.Enums.ReservationStatus.PendingPayment && DateOnly.FromDateTime(a.Date)==DateOnly.FromDateTime(DateTime.Now)).Count()


                                     }).ToListAsync();
        }
    }


}
