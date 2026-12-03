using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Prescriptions.Commands.AddPrecrecriptionCommand;
using Tabeeb.Application.Areas.Prescriptions.Commands.UpdatePrescriptionCommand;
using Tabeeb.Application.Areas.Prescriptions.Queries.GetPrescriptionById;
using Tabeeb.Attributes;
using Tabeeb.Extensions;

namespace Tabeeb.Areas.Prescription
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController (ISender sender): ControllerBase
    {
        [HttpPost]
        [HasPermission(Domain.Enums.Permission.AddPrescription)]
        public async Task<IActionResult> Create(AddPrescriptionCommand command)
        {
            return await sender.Send(command).ToGenericReponse();
        }

        [HttpGet("{Id}")]
        [HasPermission(Domain.Enums.Permission.ViewPrescription)]

        public async Task<IActionResult> GetByID([FromRoute]GetPrescriptionByIdQuery Query)
        {
            return await sender.Send(Query).ToGenericReponse();
        }

        [HttpPut]
        [HasPermission(Domain.Enums.Permission.UpdatePrescription)]

        public async Task<IActionResult> Update(UpdatePrescriptionCommand Query)
        {
            return await sender.Send(Query).ToGenericReponse();
        }
    }
}
