using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Common
{

    public class PrescriptionMedicineItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class PrescriptionPdfDto
    {
        public long PrescriptionId { get; set; }
        public long ReservationId { get; set; }
        public DateTime Date { get; set; }

        public string ClinicName { get; set; } = string.Empty;
        public string? ClinicLogo { get; set; }

        public string DoctorName { get; set; } = string.Empty;
        public string SpecializationName { get; set; } = string.Empty;
        public string ? DoctorStampPath { get; set; }

        public string PatientName { get; set; } = string.Empty;
        public int PatientAge { get; set; }
        public string PatientPhone { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public List<PrescriptionMedicineItemDto> Medicines { get; set; } = [];
    }
}
