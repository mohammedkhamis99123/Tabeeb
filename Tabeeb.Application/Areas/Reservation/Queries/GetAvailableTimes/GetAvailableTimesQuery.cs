using MediatR;
using Microsoft.EntityFrameworkCore;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetAvailableTimes
{
    public class GetAvailableTimesQuery : IRequest<List<TimeOnly>>
    {
        public int ClinicId { get; set; }
        public int DoctorId { get; set; }
        public DateOnly Date { get; set; }
    }

    public class GetAvailableTimesQueryHandler(IAppDbContext appDbContext)
        : IRequestHandler<GetAvailableTimesQuery, List<TimeOnly>>
    {
        public async Task<List<TimeOnly>> Handle(GetAvailableTimesQuery request, CancellationToken cancellationToken)
        {
            DayOfWeek day = request.Date.DayOfWeek;

            var workTime = await appDbContext.DoctorWorkTimes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    a => a.ClinicId == request.ClinicId
                      && a.DoctorID == request.DoctorId
                      && a.DayOfWeek == day,
                    cancellationToken);

            var doctorClinic = await appDbContext.doctorClinics
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    a => a.DoctorId == request.DoctorId
                      && a.ClinicId == request.ClinicId,
                    cancellationToken);

            if (workTime?.StartAt is null || workTime.EndAt is null || doctorClinic is null || doctorClinic.SessionDuration <= 0)
                return new List<TimeOnly>();

            TimeOnly current = workTime.StartAt.Value;
            TimeOnly end = workTime.EndAt.Value;
            int durationMinutes = doctorClinic.SessionDuration;

            List<TimeOnly> candidateSlots = new();

            while (current < end)
            {
                TimeOnly next = current.AddMinutes(durationMinutes);

                // لو AddMinutes لفّت على منتصف الليل (next < current) أو تجاوزت نهاية الدوام
                if (next < current || next > end)
                    break;

                candidateSlots.Add(current);
                current = next;
            }

            if (candidateSlots.Count == 0)
                return new List<TimeOnly>();

            DateTime dayStart = request.Date.ToDateTime(TimeOnly.MinValue);
            DateTime dayEnd = dayStart.AddDays(1);

            var reservedTimes = await appDbContext.Reservations
                .AsNoTracking()
                .Where(a => a.DoctorID == request.DoctorId
                         && a.ClinicId == request.ClinicId
                         && a.Date >= dayStart
                         && a.Date < dayEnd
                         && a.Status!=Domain.Enums.ReservationStatus.canceled
                         && a.Status!=Domain.Enums.ReservationStatus.Expired
                         && a.Status!=Domain.Enums.ReservationStatus.PaymentFailed)
                .Select(a => new { a.StartAt, a.EndAt })
                .ToListAsync(cancellationToken);

            var availableTimes = candidateSlots
                .Where(slotStart =>
                {
                    TimeOnly slotEnd = slotStart.AddMinutes(durationMinutes);

                    return !reservedTimes.Any(r =>
                        slotStart < r.EndAt && slotEnd > r.StartAt);
                })
                .ToList();


           

            return availableTimes;
        }
    }
}