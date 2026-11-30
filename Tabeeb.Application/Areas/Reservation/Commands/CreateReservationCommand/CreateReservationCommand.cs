using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;
using Tabeeb.Domain.Enums;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Reservation.Commands.CreateReservationCommand
{


    public class CreateReservationCommand : IRequest<SendPaymentData>
    {
      //public PaymentPurpose Purpose { get; set; }

        public DateTime Date { get; set; }

        public TimeOnly StartAt {  get; set; }

        //public long CustomerId { get; set; }

       

        public int ClinicId {  get; set; }

        public string CustomerName { get; set; }

        public int CustomerGender { get; set; }

        public int CustomerAge { get; set; }
        public string CustomerPhone { get; set; }


        public string Notes { get; set; }
        public int doctorId { get; set; }





    }
    public class CreateReservationCommandHandler
    : IRequestHandler<CreateReservationCommand, SendPaymentData>
    {
        private readonly IAppDbContext _context;
        private readonly IPaymentGateway _paymentGateway;
        private readonly ICurrentUserService currentUserService;
        private readonly IStringLocalizer<SharedResource> localizer;

        public CreateReservationCommandHandler(
            IAppDbContext context,
            IPaymentGateway paymentGateway,
            ICurrentUserService currentUserService,
            IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _paymentGateway = paymentGateway;
            this.currentUserService = currentUserService;
            this.localizer = localizer;
        }

        public async Task<SendPaymentData> Handle(
            CreateReservationCommand request,
            CancellationToken cancellationToken)
        {

            var customerId = currentUserService.CustomerId;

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
                Status = ReservationStatus.PendingPayment,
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
                EndAt=request.StartAt.AddMinutes(DoctorClinic.SessionDuration)

                


            };

            await _context.Reservations.AddAsync(reservation);

           


            var customerClinic=_context.ClinicCustomers.FirstOrDefault(a=>a.CustomerId== customerId.Value && a.ClinicId==request.ClinicId);

            if(customerClinic != null)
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
                Provider = "MyFatoorah"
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

                payment.ProviderIntentionId = gatewayResult.CustomerReference;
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
    }
}
