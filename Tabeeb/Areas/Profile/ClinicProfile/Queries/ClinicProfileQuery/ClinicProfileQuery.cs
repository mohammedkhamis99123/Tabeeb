using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using MimeKit.Encodings;
using Tabeeb.Application.Areas.Clinic.Queries;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Infrastructure.DbContexts;
using Tabeeb.Resources;

namespace Tabeeb.Areas.Profile.ClinicProfile.Queries.ClinicProfileQuery
{
    public record ClinicProfileQuery(int Id) : IRequest<ClinicDto>;


    public class ClinicProfileQueryHandler 
        (IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<ClinicProfileQuery, ClinicDto>
    {
        public async Task<ClinicDto> Handle(ClinicProfileQuery request, CancellationToken cancellationToken)
        {
            var data = await appDbContext.Clinics
                                     .Include(a => a.Images)
                                     .Include(a => a.Subscriptions)
                                     .ThenInclude(a => a.Package)
                    .FirstOrDefaultAsync(a => a.Id == request.Id);

            if (data is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var result = data.Adapt<ClinicDto>();

            return result;
        }
    }

}
