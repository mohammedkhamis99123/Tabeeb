using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using QRCoder;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Infrastructure.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;

public class CheckPaymentStatusCommand : IRequest<PaymentStatusData>
{
    public string paymentId { get; set; } = string.Empty;
}

public class CheckPaymentStatusCommandHandler(
    IAppDbContext appDbContext,
    IPaymentGateway paymentGateway,
    IPatientInvoiceGenerator patientInvoiceGenerator,
    IStringLocalizer<SharedResource> localizer,
    IQrCodeGernerator qrCodeGernerator)
    : IRequestHandler<CheckPaymentStatusCommand, PaymentStatusData>
{
    public async Task<PaymentStatusData> Handle(CheckPaymentStatusCommand request, CancellationToken cancellationToken)
    {
        var status = await paymentGateway.GetPaymentStatusAsync(request.paymentId, ct: cancellationToken);

        if (status.InvoiceStatus == "Paid")
        {
            var hasValidId = long.TryParse(status.CustomerReference, out var reservationId);

            var reservation = await appDbContext.Reservations
                .Include(r => r.Clinics)
                .Include(r => r.Customer)
                .Include(r => r.Doctor)
                .FirstOrDefaultAsync(
                    r => hasValidId ? r.Id == reservationId : r.Id.ToString() == status.CustomerReference,
                    cancellationToken);

            if (reservation is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            if (reservation.Status != Domain.Enums.ReservationStatus.Confirmed)
            {
                reservation.Status = Domain.Enums.ReservationStatus.Confirmed;
                await appDbContext.SaveChangesAsync(cancellationToken);
            }

            var dto = new ReservationDto
            {
                ClinicName = reservation.Clinics?.ArName ?? string.Empty,
                CustomerAge = reservation.CustomerAge,
                CustomerName = reservation.CustomerFullName,
                CreatorName = reservation.Customer?.ArName ?? string.Empty,
                DoctorName = reservation.Doctor?.ArName ?? string.Empty,
                CustomerPhone = reservation.CustomerPhone,
                Date = DateOnly.FromDateTime(reservation.Date),
                Time = reservation.StartAt,
                ReservationId = reservation.Id,
                Amount = reservation.TotalBeforeDiscount,
                DicountAmount = reservation.TotalBeforeDiscount - reservation.TotalAfterDiscount,
                PaidAmount = reservation.TotalAfterDiscount,
                RemainAmount = 0,
                Type = TransactionType.Payment,
                QrCode = await qrCodeGernerator.GetReservationInvoiceQrCode(reservation.Id.ToString())

            };

            var invoiceBytes = patientInvoiceGenerator.GeneratePatientInvoice(dto);

            return new PaymentStatusData
            {
                CustomerReference = status.CustomerReference,
                InvoiceId = status.InvoiceId,
                InvoiceStatus = status.InvoiceStatus,
                InvoicePDF = invoiceBytes
            };
        }

        return new PaymentStatusData
        {
            CustomerReference = status.CustomerReference,
            InvoiceId = status.InvoiceId,
            InvoiceStatus = status.InvoiceStatus,
            InvoicePDF = null
        };
    }
}