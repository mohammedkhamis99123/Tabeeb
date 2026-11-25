using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.SupscriptionPackage.commands.AddSubscriptionPackage
{
    public class AddSubscriptionPackageValidator : AbstractValidator<AddSubscriptionPackage>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        // حروف عربية ومسافات فقط
         string ArabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
         string EnglishOnlyPattern = Patterns.EnglishOnlyPattern;

        public AddSubscriptionPackageValidator(
            IAppDbContext appDbContext,
            IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(a => a.ArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(a => a.EnName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(200)
                .WithMessage(localizer["MaxLength", 200])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(a => a.ArDescription)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(500)
                .WithMessage(localizer["MaxLength", 500])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(a => a.EnDescription)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(500)
                .WithMessage(localizer["MaxLength", 500])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(x => x.DurationInDays)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .GreaterThanOrEqualTo(1)
                .WithMessage(localizer["InvalidDuration"]);

            RuleFor(x => x.Price)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .InclusiveBetween(1, 1000000)
                .WithMessage(localizer["InvalidPrice"]);

            RuleFor(x => x)
                .MustAsync(async (command, cancellationToken) => await IsUniqueName(command, cancellationToken))
                .WithMessage(localizer["AlreadyExist"]);
        }

        private async Task<bool> IsUniqueName(AddSubscriptionPackage command, CancellationToken cancellationToken)
        {
            return !await appDbContext.SubscriptionPackages
                .AnyAsync(a => a.ArName == command.ArName || a.EnName == command.EnName, cancellationToken);
        }
    }
}