using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Country.Commands.AddCountry
{
    public class AddCountryCommandValidator : AbstractValidator<AddCountryCommand>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        // حروف عربية ومسافات فقط
        private string ArabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
        private string EnglishOnlyPattern = Patterns.EnglishOnlyPattern;



        // كود ISO بحروف إنجليزية فقط (2 إلى 5 أحرف)

        private string IsoCodePattern = Patterns.IsoCodePattern;
        public AddCountryCommandValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(x => x)
                .MustAsync(async (command, cancellationToken) => await IsUniqueNames(command, cancellationToken))
                .WithMessage(localizer["AlreadyExists"]);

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

            RuleFor(x => x.ISOCode)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(5)
                .WithMessage(localizer["MaxLength", 5])
                .Matches(IsoCodePattern)
                .WithMessage(localizer["InvalidIsoCode"]);
        }

        private async Task<bool> IsUniqueNames(AddCountryCommand command, CancellationToken cancellationToken)
        {
            return !await appDbContext.Countries
                .AnyAsync(a => a.ArName == command.ArName || a.EnName == command.EnName, cancellationToken);
        }
    }
}