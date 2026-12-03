using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Domain.Enums;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable
{
    public  class ReservationTableDto
    {

        public ScheduleDto schedule { get; set; }
       
        public List<ReservationInfoDto> reservationInfo { get; set; }


    }

    public class ReservationInfoDto
    {
    
        public long? PatientVitalId { get; set; }
        public int doctorId { get; set; }

        public string Notes { get; set; }

        public long? MedicalFile { get; set; }

        public long ReservationId { get; set; }


        public TransactionType Type { get; set; }

        public string CustomerName { get; set; }

        public int CustomerAge { get; set; }

        public string CustomerPhone { get; set; }

        public string DoctorName { get; set; }

        public string ClinicName { get; set; }

        public string CreatorName { get; set; }

        public decimal Amount { get; set; }

        public decimal DicountAmount { get; set; }


        public decimal RemainAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public ReservationStatus Status { get; set; }
        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public long? PrescriptionId {  get; set; }
    }
}