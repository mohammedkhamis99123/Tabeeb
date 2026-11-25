using Tabeeb.Application.Areas.Clinic.Queries;

namespace Tabeeb.Application.Areas.Profile.TabeebProfile.Queries
{
    public  class ClinicDtoWithEvaluation:ClinicDto
    {
      public double Evaluation {  get; set; }
    }
}