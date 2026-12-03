using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Prescriptions.Queries.GetPrescriptionById
{
  

    public class GetPrescriptionByIdQuery : IRequest<PrescriptionDetailsDto>
    {
        public long Id { get; set; }
    }

 

    public class GetPrescriptionByIdQueryHandler(
        IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<GetPrescriptionByIdQuery, PrescriptionDetailsDto>
    {
        public async Task<PrescriptionDetailsDto> Handle(
            GetPrescriptionByIdQuery request,
            CancellationToken cancellationToken)
        {
            var prescription = await appDbContext.Prescriptions
                .AsNoTracking()
                .Include(p => p.Medicines)
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (prescription is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            return new PrescriptionDetailsDto
            {
                Id = prescription.Id,
                ReservationId = prescription.ReservationId,
                Date = prescription.Date,
                Diagnosis = prescription.Diagnosis,
                Notes = prescription.Notes,
                Medicines = prescription.Medicines.Select(m => new PrescriptionMedicineItemDto
                {
                    Name = m.Name,
                    Dose = m.Dose,
                    Notes = m.Notes
                }).ToList()
            };
        }
    }
}
