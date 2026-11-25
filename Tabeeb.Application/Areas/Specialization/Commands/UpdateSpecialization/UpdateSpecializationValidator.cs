using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Specialization.Commands.UpdateSpecialization
{
    public class UpdateSpecializationValidator : AbstractValidator<UpdateSpecialization>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        // حروف عربية ومسافات فقط
        private const string ArabicOnlyPattern = @"^[\u0600-\u06FF\s]+$";

        // حروف إنجليزية ومسافات فقط
        private const string EnglishOnlyPattern = @"^[a-zA-Z\s]+$";

        public UpdateSpecializationValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(A => A.ArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            RuleFor(A => A.EnName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            RuleFor(x => x)
                .MustAsync(async (command, cancellationToken) => await IsUniqueNames(command, cancellationToken))
                .WithMessage(localizer["AlreadyExistName"]);
        }

        private async Task<bool> IsUniqueNames(UpdateSpecialization command, CancellationToken cancellationToken)
        {
            return !await appDbContext.Specializations
                .AnyAsync(a => (a.ArName == command.ArName || a.EnName == command.EnName)
                               && a.Id != command.Id, cancellationToken);
        }
    }
}