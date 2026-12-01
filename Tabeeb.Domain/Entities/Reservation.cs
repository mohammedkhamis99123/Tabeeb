using Tabeeb.Domain.Common;
using Tabeeb.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Entities
{
    public  class Reservation:BaseAuditableEntity<long>
    {

       
        public DateTime Date {  get; set; }

        //public int ClinicId {  get; set; }

        public TimeOnly StartAt { get; set; }

        public TimeOnly EndAt { get; set; }

        public long CustomerId {  get; set; }

        public Customer Customer { get; set; }
        public ReservationStatus Status {  get; set; }

        public ReservationType Type { get; set; }

        //public decimal TotalAmount {  get; set; }

        public int DoctorID {  get; set; }

        public Doctor Doctor { get; set; }

        public string CustomerFullName {  get; set; }

        public string CustomerPhone { get; set; }

        public int CustomerGender {  get; set; }

        
        public int CustomerAge {  get; set; }

        public string? Notes {  get; set; }
        public int ClinicId { get; set; }

        public string ?PaymentIntentId { get; set; }
        public Clinic Clinics { get; set; } 

        public Prescription Prescription { get; set; }


        public Evaluation Evaluation { get; set; }
        public virtual PatientVital PatientVital { get; set; } 


        public int? OfferId { get; set; }


        public Offer Offer { get; set; }


        public decimal TotalBeforeDiscount { get; set; }

       
        public decimal TotalAfterDiscount { get; set; }

        public ReservationSource Source { get; set; }


        public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();



    }
}
