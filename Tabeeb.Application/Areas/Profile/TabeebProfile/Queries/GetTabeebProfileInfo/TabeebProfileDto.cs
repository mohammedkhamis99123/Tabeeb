using Tabeeb.Application.Areas.Clinic.Queries;
using Tabeeb.Application.Areas.ClinicDoctor.Command;
using Tabeeb.Application.Areas.SupscriptionPackage.Queries.GetSubscriptionPackages;

namespace Tabeeb.Application.Areas.Profile.TabeebProfile.Queries
{
    public class TabeebProfileDto
    {
        public int ClinicsCount {  get; set; }

        public int CustomersCount {  get; set; }

        public int DoctorsCount {  get; set; }

        public int ReservationsCount {  get; set; }

        public List<ClinicDtoWithEvaluation> Clinics { get; set; }

        public List<SubscriptionPackageDto> SubscriptionPackages { get; set; }

        public List<ClinicDoctorDto> Doctors {  get; set; }
    }
}