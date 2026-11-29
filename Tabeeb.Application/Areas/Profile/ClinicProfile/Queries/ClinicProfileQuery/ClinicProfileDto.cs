using Microsoft.Data.SqlClient.DataClassification;
using Tabeeb.Application.Areas.Clinic.Queries;
using Tabeeb.Application.Areas.ClinicDoctor.Command;
using Tabeeb.Application.Areas.Offer.Queries.GetOffers;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Application.Areas.Profile.ClinicProfile.Queries.ClinicProfileQuery
{
    public class ClinicProfileDto :ClinicDto
    {
        public List<ClinicDoctorDto>? Doctors { get; set; }

        public List<OfferDto>? Offers {  get; set; }

        public int DoctorCount { get; set; }

        public  int ReservationsCount { get; set; }

        public double Evaluation { get; set; }

        public int ReviewsCount { get; set; }
    }
}