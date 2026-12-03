using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;
using Tabeeb.Domain.Enums;
using Tabeeb.Infrastructure.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Reservation.Commands.CreateReservationCommand
{


    public class CreateReservationCommand : IRequest<SendPaymentData?>
    {
      //public PaymentPurpose Purpose { get; set; }

        public DateTime Date { get; set; }

        public TimeOnly StartAt {  get; set; }

        public long? CustomerId { get; set; }

       

        public int ClinicId {  get; set; }

        public string CustomerName { get; set; }

        public int CustomerGender { get; set; }

        public int CustomerAge { get; set; }
        public string CustomerPhone { get; set; }


        public string Notes { get; set; }
        public int doctorId { get; set; }

        public ReservationSource source { get; set; } = ReservationSource.Web;





    }
    public class CreateReservationCommandHandler
    : IRequestHandler<CreateReservationCommand, SendPaymentData>
    {
        private readonly IAppDbContext _context;
        private readonly IPaymentGateway _paymentGateway;
        private readonly ICurrentUserService currentUserService;
        private readonly IStringLocalizer<SharedResource> localizer;
        private readonly IPatientInvoiceGenerator patientInvoiceGenerator;
        private readonly IEmailSender emailSender;
        private readonly IQrCodeGernerator qrCodeGernerator;

        public CreateReservationCommandHandler(
            IAppDbContext context,
            IPaymentGateway paymentGateway,
            ICurrentUserService currentUserService,
            IStringLocalizer<SharedResource> localizer,
            IPatientInvoiceGenerator patientInvoiceGenerator,
            IEmailSender emailSender,
            IQrCodeGernerator qrCodeGernerator)
        {
            _context = context;
            _paymentGateway = paymentGateway;
            this.currentUserService = currentUserService;
            this.localizer = localizer;
            this.patientInvoiceGenerator = patientInvoiceGenerator;
            this.emailSender = emailSender;
            this.qrCodeGernerator = qrCodeGernerator;
        }

        public async Task<SendPaymentData?> Handle(
            CreateReservationCommand request,
            CancellationToken cancellationToken)
        {

            var customerId = currentUserService.CustomerId ?? request.CustomerId;

            var DoctorClinic = await _context.doctorClinics
                .Include(a => a.Offer)
                .Where(a => a.DoctorId == request.doctorId
                && a.ClinicId == request.ClinicId)
                .FirstOrDefaultAsync();


            var offerPercent = DoctorClinic.Offer != null
               ? (request.Date >= DoctorClinic.Offer.StartAt
               && request.Date <= DoctorClinic.Offer.EndAt
               && DoctorClinic.Offer.IsActive)
               ? DoctorClinic.Offer.Percentage
               : 0
               : 0;


            var Customer = _context.Customers.Where(a => a.Id == customerId).FirstOrDefault();

            if (Customer is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var Amount = DoctorClinic.SessionPrice - (DoctorClinic.SessionPrice * (offerPercent*100)) / 100;



            var reservation = new Domain.Entities.Reservation
            {
                ClinicId = request.ClinicId,
                CustomerId = customerId.Value,
                DoctorID = request.doctorId,
                OfferId = offerPercent <= 0 ? null : DoctorClinic.OfferId,
                Status = request.source==ReservationSource.Web? ReservationStatus.PendingPayment :ReservationStatus.Confirmed,
                TotalBeforeDiscount = DoctorClinic.SessionPrice,
                TotalAfterDiscount = Amount,
                Type = ReservationType.New,
                CustomerAge=request.CustomerAge,
                CustomerFullName=request.CustomerName,
                CustomerGender=request.CustomerGender,
                CustomerPhone=request.CustomerPhone,
                Notes=request.Notes,
                Date=request.Date,
                StartAt=request.StartAt,
                EndAt=request.StartAt.AddMinutes(DoctorClinic.SessionDuration),
                Source=request.source

                


            };

            await _context.Reservations.AddAsync(reservation);

           


            var customerClinic=_context.ClinicCustomers.FirstOrDefault(a=>a.CustomerId== customerId && a.ClinicId==request.ClinicId);

            if(customerClinic == null)
            {
                var customerData = new ClinicCustomer
                {
                    ClinicId = request.ClinicId,
                    CustomerId = customerId.Value,
                    MedicalFile = null

                };

                _context.ClinicCustomers.Add(customerData);

            }

            await _context.SaveChangesAsync();

            if (request.source == ReservationSource.Web)
            {



                // 3. Create local payment transaction
                var payment = new PaymentTransaction
                {
                    Reference = Guid.NewGuid(),
                    Purpose = PaymentPurpose.PatientReservation,
                    Status = PaymentStatus.Pending,
                    Amount = Amount,
                    Currency = "SAR",
                    ClinicId = request.ClinicId,
                    ReservationId = reservation.Id,
                    SubscriptionId = null,
                    Provider = TransactionProvider.MyFatoorah,
                    

                };

                _context.PaymentTransactions.Add(payment);

                await _context.SaveChangesAsync(cancellationToken);

                try
                {
                    // 4. Prepare Paymob request
                    var dto = new SendPaymentRequestDto
                    {
                        CustomerName = Customer.ArName,
                        CustomerEmail = Customer.Email,
                        MobileCountryCode = "+966",
                        CustomerMobile = Customer.PhoneNumber,
                        InvoiceValue = Amount,
                        DisplayCurrencyIso = "SAR",
                        NotificationOption = "LNK",
                        Language = "AR",
                        CustomerReference = reservation.Id.ToString(),

                    };

                    // 5. Create payment with Paymob
                    var gatewayResult = await _paymentGateway.CreatePaymentLinkAsync(
                        dto,
                        cancellationToken);

                    payment.CheckoutUrl = gatewayResult.InvoiceURL;
                    await _context.SaveChangesAsync(cancellationToken);

                    return gatewayResult;
                }
                catch
                {
                    // 7. Mark payment as failed if initiation fails
                    payment.Status = PaymentStatus.Failed;

                    await _context.SaveChangesAsync(cancellationToken);

                    throw;
                }
            }
            else
            {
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
                    QrCode=await qrCodeGernerator.GetReservationInvoiceQrCode(reservation.Id.ToString())
                };

                // 3. Create local payment transaction
                var payment = new PaymentTransaction
                {
                    Reference = Guid.NewGuid(),
                    Purpose = PaymentPurpose.PatientReservation,
                    Status = PaymentStatus.Paid,
                    Amount = Amount,
                    Currency = "SAR",
                    ClinicId = request.ClinicId,
                    ReservationId = reservation.Id,
                    SubscriptionId = null,
                    Provider = TransactionProvider.Clinic
                };

                _context.PaymentTransactions.Add(payment);

                await _context.SaveChangesAsync(cancellationToken);

                var invoiceBytes = patientInvoiceGenerator.GeneratePatientInvoice(dto);

                await emailSender.SendEmail(Customer.Email, "فاتورة الحجز", invoiceBytes);

                return null;

                
            }
        }
    }
}
