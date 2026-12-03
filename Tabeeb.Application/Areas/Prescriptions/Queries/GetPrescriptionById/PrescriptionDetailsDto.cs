using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Domain.Common;

namespace Tabeeb.Application.Areas.Prescriptions.Queries.GetPrescriptionById
{
    public  class PrescriptionDetailsDto
    {
            public long Id { get; set; }
            public long ReservationId { get; set; }
            public DateTime Date { get; set; }
            public string Diagnosis { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
            public List<PrescriptionMedicineItemDto> Medicines { get; set; } = [];
        }
    
}
