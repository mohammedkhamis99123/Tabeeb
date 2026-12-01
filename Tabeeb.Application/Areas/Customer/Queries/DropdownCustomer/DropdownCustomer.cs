using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Country.Queries.CountryDropDown;
using Tabeeb.Application.Common.GenericReponse;
using Tabeeb.Application.Common.Pagination;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Customer.Queries.DropdownCustomer
{
    public  class DropdownCustomer: IRequest<List<GenericDropDownDto>>
    {
    }

    public class DropdownCustomerHandler
        (IAppDbContext appDbContext,
        ICurrentUserService currentUser)
        : IRequestHandler<DropdownCustomer, List<GenericDropDownDto>>
    {
        public async Task<List<GenericDropDownDto>> Handle(DropdownCustomer request, CancellationToken cancellationToken)
        {
            return await appDbContext.ClinicCustomers
                .Where(a=>a.ClinicId==currentUser.ClinicId)
                .Include(a=>a.Customer)
                .Select(a=>a.Customer)
                 .ProjectToType<GenericDropDownDto>()
                 .ToListAsync();
        }
    }
}
