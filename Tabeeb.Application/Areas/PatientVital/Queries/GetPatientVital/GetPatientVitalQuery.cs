using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.PatientVital.Queries.GetPatientVital
{
    public  record GetPatientVitalQuery(long Id):IRequest<Domain.Entities.PatientVital>
    {
    }

    public class GetPatientVitalQueryHandler
        (IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<GetPatientVitalQuery, Domain.Entities.PatientVital>
    {
        public async Task<Domain.Entities.PatientVital> Handle(GetPatientVitalQuery request, CancellationToken cancellationToken)
        {
            var Vital = await appDbContext.PatientVitals.FirstOrDefaultAsync(a => a.Id == request.Id);

            if (Vital == null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            return Vital;
        }
    }
}
