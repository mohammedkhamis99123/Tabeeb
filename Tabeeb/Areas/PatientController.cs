using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Offer.Commands.AddOffer;
using Tabeeb.Application.Areas.Offer.Queries.GetOffers;
using Tabeeb.Application.Areas.Patient.Commands;
using Tabeeb.Application.Areas.Patient.Queries.GetPatientProfileQuery;
using Tabeeb.Attributes;
using Tabeeb.Extensions;

namespace Tabeeb.Areas
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController (ISender sender): ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            return await sender.Send(new GetPatientProfileQuery()).ToGenericReponse();
        }


        [HttpPut]
        public async Task<IActionResult> Create(UpdatePatientProfile command)
        {
            return await sender.Send(command).ToGenericReponse();
        }

    }
}
