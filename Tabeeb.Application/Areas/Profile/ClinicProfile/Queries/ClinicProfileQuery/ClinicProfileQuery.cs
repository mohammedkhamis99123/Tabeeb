using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

using Tabeeb.Application.Areas.Clinic.Queries;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;

using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Profile.ClinicProfile.Queries.ClinicProfileQuery
{
    public record ClinicProfileQuery(int Id) : IRequest<ClinicProfileDto>;


    public class ClinicProfileQueryHandler 
        (IAppDbContext appDbContext,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<ClinicProfileQuery, ClinicProfileDto>
    {
        public async Task<ClinicProfileDto> Handle(ClinicProfileQuery request, CancellationToken cancellationToken)
        {
            var data = await appDbContext.Clinics
                                     .Include(a => a.Images)
                                     .Include(a => a.Subscriptions)
                                     .ThenInclude(a => a.Package)
                                     .Include(a=>a.Doctors)
                                        .ThenInclude(a=>a.Doctor)
                                          .ThenInclude(a=>a.DoctorWorkTimes)
                                        .Include(a => a.Doctors)
                                        .ThenInclude(a => a.Doctor)
                                          .ThenInclude(a => a.Specialization)
                                      .Include(a => a.Doctors)
                                     .Include(A=>A.City)
                                       .ThenInclude(a=>a.Country)
                                         .Include(a=>a.Doctors)
                                       .ThenInclude(A=>A.Offer)
                                      .Include(a=>a.Customers)
                                      .Include(A=>A.Reservations)
                                        .ThenInclude(a=>a.Evaluation)
                                       .AsSplitQuery()
                                       .AsNoTracking()                                   
                    .FirstOrDefaultAsync(a => a.Id == request.Id);

            if (data is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var result = new ClinicProfileDto
            {
                Id = data.Id,
                ArDescription = data.ArDescription,
                ArName = data.ArName,
                bannerPath = data.Images.Where(a => a.ImageType == Domain.Enums.ImageType.Banner).Select(a => a.ImagePath).FirstOrDefault(),
                EnDescription = data.EnDescription,
                EnName = data.EnName,
                InstgramUser = data.InstgramUser,
                ProfileAr = data.ProfileAr,
                ProfileEn = data.ProfileEn,
                SnapshatUser = data.SnapshatUser,
                StreetArName = data.StreetArName,
                StreetEnName = data.StreetEnName,
                WhatsappNumber = data.WhatsappNumber,
                ActivateOnlineBooking = data.ActivateOnlineBooking,
                LogoPath = data.Images.Where(a => a.ImageType == Domain.Enums.ImageType.Logo).Select(a => a.ImagePath).FirstOrDefault(),
                invoiceLogoPath = data.Images.Where(a => a.ImageType == Domain.Enums.ImageType.invoiceLogo).Select(a => a.ImagePath).FirstOrDefault(),
                CityArName = data.City.ArName,
                CityEnName = data.City.EnName,
                CountryArName = data.City.Country.ArName,
                CountryEnName = data.City.Country.EnName,
                Langitude = data.Langitude,
                OwnerEmail=data.OwnerEmail,
                DoctorCount=data.Doctors.Count,
                ReservationsCount=data.Reservations.Count(a=>a.Status==Domain.Enums.ReservationStatus.Confirmed),
                ReviewsCount=data.Reservations.Select(a=>a.Evaluation).Count(a=>a!=null),
                Evaluation=data.Reservations.Select(a=>a.Evaluation).Any(a=>a!=null) ? data.Reservations.Select(a => a.Evaluation).Select(a=>a.Rate).Average() :0,
                Latitude = data.Latitude,
                Doctors=data.Doctors.Select(a=>new ClinicDoctor.Command.ClinicDoctorDto
                {
                    ArName=a.Doctor.ArName,
                    EnName=a.Doctor.EnName,
                    ImagePath=a.ImagePath,
                    SpecializationArName=a.Doctor.Specialization.ArName,
                    SpecializationEnName=a.Doctor.Specialization.EnName,
                    IdentityNumber=a.Doctor.IdentityNumber,
                    JoinDate=a.JoinDate,
                    SessionDuration=a.SessionDuration,
                    SessionPrice=a.SessionPrice,
                    DoctorId=a.DoctorId,
                    OfferPercent=(a.Offer!=null && a.Offer.StartAt <=DateTime.Now && a.Offer.EndAt >=DateTime.Now) ?a.Offer.Percentage*100  :null,
                    worktimeDtos = a.Doctor.DoctorWorkTimes.Where(wt => wt.ClinicId == a.ClinicId).Select(a => new ClinicDoctor.Command.ClinicDoctorWorktimeDto
                    {
                        DayOfWeek = a.DayOfWeek,
                        EndAt = a.EndAt,
                        StartAt = a.StartAt
                    }).ToList()

                }).ToList(),
                Offers = data.Doctors
                    .Where(x => x.Offer != null)
                    .Select(x => x.Offer)
                    .Where(x => x != null)
                    .Select(a => new Offer.Queries.GetOffers.OfferDto
                    {
                        DoctorArName = a.doctorClinic.Doctor.ArName,
                        DoctorEnName = a.doctorClinic.Doctor.EnName,
                        Percentage = a.Percentage,
                        IsActive = a.IsActive,
                        EndAt = a.EndAt,
                        StartAt = a.StartAt,
                        Id = a.Id
                    })
                    .ToList()

            };

            return result;
        }
    }

}
