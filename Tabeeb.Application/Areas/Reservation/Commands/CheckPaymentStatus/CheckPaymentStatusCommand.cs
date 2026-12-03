using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using QRCoder;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Enums;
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

            var reservationData = long.Parse(status.CustomerReference);
            var transaction = appDbContext.PaymentTransactions.FirstOrDefault(a => a.ReservationId == reservationData);

            if (transaction is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            transaction.InvoiceId = status.InvoiceId.ToString();
            transaction.InvoiceStatus = status.InvoiceStatus.ToString();
            transaction.PaidAt = DateTime.UtcNow;
            transaction.Status = PaymentStatus.Paid;

            await appDbContext.SaveChangesAsync();
            var invoiceBytes = patientInvoiceGenerator.GeneratePatientInvoice(dto);

            return new PaymentStatusData
            {
                CustomerReference = status.CustomerReference,
                InvoiceId = status.InvoiceId,
                InvoiceStatus = status.InvoiceStatus,
                InvoicePDF = invoiceBytes
            };
        }
        else
        {

            var reservationData = long.Parse(status.CustomerReference);
            var transaction = appDbContext.PaymentTransactions.FirstOrDefault(a => a.ReservationId == reservationData);

            if (transaction is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            
            transaction.InvoiceStatus = status.InvoiceStatus.ToString();
            transaction.PaidAt = null;
            transaction.Status = PaymentStatus.Failed;

            await appDbContext.SaveChangesAsync();



            return new PaymentStatusData
            {
                CustomerReference = status.CustomerReference,
                InvoiceId = status.InvoiceId,
                InvoiceStatus = status.InvoiceStatus,
                InvoicePDF = null
            };

        }
    }
}