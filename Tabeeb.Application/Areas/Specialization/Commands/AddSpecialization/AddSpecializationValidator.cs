using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Specialization.Commands.AddSpecialization
{
    public class AddSpecializationValidator : AbstractValidator<AddSpecialization>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;

        // حروف عربية ومسافات فقط
        private const string ArabicOnlyPattern = @"^[\u0600-\u06FF\s]+$";

        // حروف إنجليزية ومسافات فقط
        private const string EnglishOnlyPattern = @"^[a-zA-Z\s]+$";

        public AddSpecializationValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.appDbContext = appDbContext;
            this.stringLocalizer = stringLocalizer;

            RuleFor(A => A.ArName)
                .NotEmpty()
                .WithMessage(stringLocalizer["Required"])
                .MaximumLength(150)
                .WithMessage(stringLocalizer["MaxLength", 150])
                .Matches(ArabicOnlyPattern)
                .WithMessage(stringLocalizer["ArabicOnly"]);

            RuleFor(A => A.EnName)
                .NotEmpty()
                .WithMessage(stringLocalizer["Required"])
                .MaximumLength(150)
                .WithMessage(stringLocalizer["MaxLength", 150])
                .Matches(EnglishOnlyPattern)
                .WithMessage(stringLocalizer["EnglishOnly"]);

            RuleFor(x => x)
                .MustAsync(async (command, cancellationToken) => await IsUniqueNames(command, cancellationToken))
                .WithMessage(stringLocalizer["AlreadyExistName"]);
        }

        private async Task<bool> IsUniqueNames(AddSpecialization command, CancellationToken cancellationToken)
        {
            return !await appDbContext.Specializations
                .AnyAsync(a => a.ArName == command.ArName || a.EnName == command.EnName, cancellationToken);
        }
    }
}