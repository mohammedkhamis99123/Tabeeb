using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Domain.Enums;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public  class ReservationTableDto:ReservationDto
    {

        public TimeOnly ScheduleStartTime {  get; set; }

        public TimeOnly ScheduleEndTime {  get; set; }

        public string Notes {  get; set; }

        public long? MedicalFile {  get; set; }

    }
}