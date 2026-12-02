using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.PatientVital.Commands.CreatePatientVital
{
    public class CreatePatientVitalCommandValidator:AbstractValidator<CreatePatientVitalCommand>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        public CreatePatientVitalCommandValidator(IAppDbContext appDbContext,IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(x => x.Temperature)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.BloodSugar)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.BMI)
              .NotEmpty()
              .WithMessage(localizer["Required"]);

            RuleFor(x => x.Height)
                .NotEmpty()
                .WithMessage(localizer["Required"]);


            RuleFor(x => x.HeartRate)
              .NotEmpty()
              .WithMessage(localizer["Required"]);

            RuleFor(x => x.DiastolicBP)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.ReservationId)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.OxygenSaturation)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.Weight)
            .NotEmpty()
            .WithMessage(localizer["Required"]);

            RuleFor(x => x.DiastolicBP)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.ReservationId)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.OxygenSaturation)
                .NotEmpty()
                .WithMessage(localizer["Required"]);


        }
    }
}
