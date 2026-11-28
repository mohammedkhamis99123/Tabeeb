using MediatR;
using Microsoft.EntityFrameworkCore;
using Tabeeb.Application.Areas.SupscriptionPackage.Queries.GetSubscriptionPackages;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Profile.TabeebProfile.Queries
{
    public class GetTabeebProfileInfo : IRequest<TabeebProfileDto>
    {

    }

    public class GetTabeebProfileInfoHandler
        (IAppDbContext appDbContext)
        : IRequestHandler<GetTabeebProfileInfo, TabeebProfileDto>
    {
        public async  Task<TabeebProfileDto> Handle(GetTabeebProfileInfo request, CancellationToken cancellationToken)
        {
            return new TabeebProfileDto
            {
                ClinicsCount = appDbContext.Clinics.Count(),
                CustomersCount = appDbContext.Customers.Count(),
                DoctorsCount = appDbContext.Doctors.Count(),
                ReservationsCount = appDbContext.Reservations.Count(),
                Clinics = appDbContext.Clinics.Select(c => new ClinicDtoWithEvaluation
                {
                    CityArName = c.City.ArName,
                    CityEnName = c.City.EnName,
                    ArName = c.ArName,
                    EnName = c.EnName,
                    CountryArName = c.City.Country.ArName,
                    CountryEnName = c.City.Country.EnName,
                    bannerPath = c.Images.FirstOrDefault(a => a.ImageType == Domain.Enums.ImageType.Banner).ImagePath,
                    InstgramUser = c.InstgramUser,
                    WhatsappNumber = c.WhatsappNumber,
                    SnapshatUser = c.SnapshatUser,
                    ArDescription=c.ArDescription,
                    EnDescription=c.EnDescription,
                    DoctorsCount=c.Doctors.Count,
                    Id=c.Id




                }).ToList(),
                SubscriptionPackages = appDbContext.SubscriptionPackages.Select(a => new SubscriptionPackageDto
                {
                    EnName = a.EnName,
                    ArName = a.ArName,
                    EnDescription = a.EnDescription,
                    ArDescription = a.ArDescription,
                    Price = a.Price,
                    DurationInDays = a.DurationInDays,


                }).ToList(),
                Doctors = appDbContext.doctorClinics.Select(a => new ClinicDoctor.Command.ClinicDoctorDto
                {
                    ArName = a.Doctor.ArName,
                    EnName = a.Doctor.EnName,
                    ClinicArName = a.Clinic.ArName,
                    ClinicEnName = a.Clinic.EnName,
                    SpecializationArName = a.Doctor.Specialization.ArName,
                    ImagePath = a.ImagePath,
                    SessionDuration = a.SessionDuration,
                    SessionPrice = a.SessionPrice,
                    JoinDate = a.JoinDate,
                    SpecializationEnName = a.Doctor.Specialization.EnName,
                    ClinicId = a.ClinicId,
                    DoctorId = a.DoctorId,
                    worktimeDtos = a.Doctor.DoctorWorkTimes.Where(wt => wt.ClinicId == a.ClinicId).Select(a => new ClinicDoctor.Command.ClinicDoctorWorktimeDto
                    {
                        DayOfWeek = a.DayOfWeek,
                        EndAt = a.EndAt,
                        StartAt = a.StartAt
                    }).ToList()



                }).ToList()
            };
        }
    }

}