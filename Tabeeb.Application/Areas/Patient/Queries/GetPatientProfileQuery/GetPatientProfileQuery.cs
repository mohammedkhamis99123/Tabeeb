using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Patient.Queries.GetPatientProfileQuery
{
    public record GetPatientProfileQuery : IRequest<PatientProfileDto>;


    public class GetPatientProfileQueryHandler
        (IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer,
        ICurrentUserService currentUser)
        : IRequestHandler<GetPatientProfileQuery, PatientProfileDto>
    {
        public async  Task<PatientProfileDto> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
        {
            var customerId = currentUser.CustomerId;

            var customer  =  await appDbContext.Customers.FirstOrDefaultAsync(a => a.Id == customerId);

            if (customer is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            return customer.Adapt<PatientProfileDto>();
        }
    }
}
