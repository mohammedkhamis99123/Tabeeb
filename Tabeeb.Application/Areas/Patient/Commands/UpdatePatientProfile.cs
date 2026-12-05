using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Patient.Queries.GetPatientProfileQuery;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Patient.Commands
{
    public  class UpdatePatientProfile:IRequest
    {
        public string ArName { get; set; } = null!;

        public string EnName { get; set; } = null!;


        public string Address { get; set; } = null!;

        public string Email { get; set; } = null!;


        public string PhoneNumber { get; set; } = null!;

        public string IdentityNumber { get; set; } = null!;
    }

    public class UpdatePatientProfileHandler
       (IAppDbContext appDbContext,
       IStringLocalizer<SharedResource> localizer,
       ICurrentUserService currentUser)
       : IRequestHandler<UpdatePatientProfile>
    {
        public async Task Handle(UpdatePatientProfile request, CancellationToken cancellationToken)
        {
            var customerId = currentUser.CustomerId;

            var customer = await appDbContext.Customers
                .Include(a=>a.AppUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == customerId,  cancellationToken);

            if (customer is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

           customer.UserId = customer.UserId;
           customer.Id = customerId.Value;
           customer.AppUser.ArName = request.ArName;
           customer.AppUser.EnName = request.EnName.Trim();
           customer.AppUser.Email = request.Email;
           customer.AppUser.PhoneNumber = request.PhoneNumber;

            var data= request.Adapt<Domain.Entities.Customer>();
            data.UserId = customer.UserId;
           data.Id = customerId.Value;
            //data.AppUser.ArName = request.ArName;
            //data.AppUser.EnName = request.EnName.Trim();
            //data.AppUser.Email = request.Email;
            //data.AppUser.PhoneNumber = request.PhoneNumber;
           
            appDbContext.Customers.Update(data);

            await appDbContext.SaveChangesAsync(cancellationToken);


        }
    }
}
