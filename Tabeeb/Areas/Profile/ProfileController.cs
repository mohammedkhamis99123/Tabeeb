using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Profile.ClinicProfile.Queries.ClinicProfileQuery;
using Tabeeb.Application.Areas.Profile.TabeebProfile.Queries;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Areas.Reservation.Commands.CreateReservationCommand;
using Tabeeb.Application.Areas.Reservation.Queries.GetAvailableTimes;
using Tabeeb.Application.Areas.Reservation.Queries.GetOffersByDate;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Extensions;

namespace Tabeeb.Areas.Profile
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController (ISender sender,IPaymentGateway paymentGateway) : ControllerBase
    {

        [HttpGet("TabeebProfile")]
        public async Task<IActionResult> TabeebProfile()
        {
            return await sender.Send(new GetTabeebProfileInfo()).ToGenericReponse();
        }

        [HttpGet("ClinicProfile/{id}")]
        public async Task<IActionResult> ClinicProfile([FromRoute]ClinicProfileQuery clinicProfile)
        {
            return await sender.Send(clinicProfile).ToGenericReponse();
        }

        [HttpPost("GetAvailableTimes")]
        public async Task<IActionResult> GetAvailableTimesQuery( GetAvailableTimesQuery query)
        {
            return await sender.Send(query).ToGenericReponse();
        }

        [HttpPost("CreateReservation")]
        public async Task<IActionResult> CreateReservation(CreateReservationCommand command)
        {
            return await sender.Send(command).ToGenericReponse();
        }


        [HttpGet("VerifyPayment/{paymentId}")]
        public async Task<IActionResult> VerifyPayment([FromRoute] CheckPaymentStatusCommand command)
        {
            return await sender.Send(command).ToGenericReponse();
        }

        [HttpPost("GetOffersByDate")]
        public async Task<IActionResult> GetOffersByDate(GetOffersByDateQuery query)
        {
            return await sender.Send(query).ToGenericReponse();
        }
    }
}
