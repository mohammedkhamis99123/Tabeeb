using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Offer.Queries.GetOffers;
using Tabeeb.Application.Areas.Reservation.Queries.GetInvoiceQuery;
using Tabeeb.Application.Areas.Reservation.Queries.GetReservationsDoctors;
using Tabeeb.Application.Areas.Reservation.Queries.GetReservationsTable;
using Tabeeb.Attributes;
using Tabeeb.Extensions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Tabeeb.Areas.Reservation
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController (ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            return await sender.Send(new GetReservationsDoctors()).ToGenericReponse();
        }

        [HttpPost]
        public async Task<IActionResult> GetReservationsTable([FromBody]GetReservationsTable getReservationsTable)
        {
            return await sender.Send(getReservationsTable).ToGenericReponse();
        }

        [HttpGet("GetInvoice/{Id}")]
        public async Task<IActionResult> GetInvoice([FromRoute] GetInvoiceQuery Query)
        {
            return await sender.Send(Query).ToGenericReponse();
        }


    }
}
