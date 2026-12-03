using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Prescriptions.Commands.AddPrecrecriptionCommand;
using Tabeeb.Extensions;

namespace Tabeeb.Areas
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController (ISender sender): ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(AddPrescriptionCommand command)
        {
            return await sender.Send(command).ToGenericReponse();
        }
    }
}
