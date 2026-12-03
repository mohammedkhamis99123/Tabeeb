using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Offer.Commands.AddOffer;
using Tabeeb.Application.Areas.PatientVital.Commands.CreatePatientVital;
using Tabeeb.Application.Areas.PatientVital.Queries.GetPatientVital;
using Tabeeb.Attributes;
using Tabeeb.Extensions;

namespace Tabeeb.Areas.PatientVital
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientVitalController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [HasPermission(Domain.Enums.Permission.AddPatientVital)]

        public async Task<IActionResult> Create(CreatePatientVitalCommand command)
        {
            return await sender.Send(command).ToGenericReponse();
        }

        [HttpGet("{Id}")]
        [HasPermission(Domain.Enums.Permission.ViewPatientVital)]

        public async Task<IActionResult> GetVital([FromRoute] GetPatientVitalQuery Query)
        {
            return await sender.Send(Query).ToGenericReponse();
        }



    }
}
