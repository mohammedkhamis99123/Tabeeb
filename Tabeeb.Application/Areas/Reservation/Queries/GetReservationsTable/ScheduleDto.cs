namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public class ScheduleDto
    {
        public TimeOnly? ScheduleStartTime { get; set; }

        public TimeOnly ?ScheduleEndTime { get; set; }
    }
}