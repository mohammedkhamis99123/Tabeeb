using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Clinic.Commands.AddClinic
{
    public class AddClinicValidator : AbstractValidator<AddClinicCommand>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        // حروف عربية ومسافات فقط
        private  string ArabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
        private  string EnglishOnlyPattern = Patterns.EnglishOnlyPattern;


        public AddClinicValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(x => x.ArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(x => x.EnName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(a => a.ArDescription)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(a => a.EnDescription)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(a => a.ProfileAr)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(100)
                .WithMessage(localizer["MaxLength", 100])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(a => a.ProfileEn)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(100)
                .WithMessage(localizer["MaxLength", 100])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(a => a.StreetArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(100)
                .WithMessage(localizer["MaxLength", 100])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(a => a.StreetEnName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(100)
                .WithMessage(localizer["MaxLength", 100])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(a => a.Langitude)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150]);

            RuleFor(a => a.Latitude)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150]);

            RuleFor(a => a.CityId)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MustAsync((cityId, CancellationToken) => IsValidCity(cityId))
                .WithMessage(localizer["InvalidCity"]);

            RuleFor(a => a.SubscriptionPackageId)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MustAsync((SubscriptionPackageId, CancellationToken) => IsValidPackage(SubscriptionPackageId))
                .WithMessage(localizer["InvalidPackage"]);

            RuleFor(a => a.SubscriptionStartAt)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .Must(x => IsValidDate(x))
                .WithMessage(localizer["InvalidSubscriptionStartDate"]);
        }

        private bool IsValidDate(DateOnly x)
        {
            return x >= DateOnly.FromDateTime(DateTime.Now);
        }

        private async Task<bool> IsValidPackage(byte subscriptionPackageId)
        {
            return await appDbContext.SubscriptionPackages
                             .AnyAsync(a => a.Id == subscriptionPackageId && a.IsActive);
        }

        private async Task<bool> IsValidCity(int cityId)
        {
            return await appDbContext.Cities
                               .AnyAsync(a => a.Id == cityId && a.IsActive);
        }
    }
}