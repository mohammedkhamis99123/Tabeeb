using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.ClinicDoctor.Command.AddClinicDoctor
{
    public class AddClinicDoctorValidator : AbstractValidator<AddClinicDoctorCommand>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;

        // حروف عربية ومسافات فقط
        // حروف عربية ومسافات فقط
        private string ArabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
        private string EnglishOnlyPattern = Patterns.EnglishOnlyPattern;

        // رقم هوية / إقامة سعودي: 10 أرقام تبدأ بـ 1 أو 2
        private string SaudiIdentityPattern = Patterns.SaudiIdentityPattern;

        public AddClinicDoctorValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            // 1. الاسم بالعربية
            RuleFor(d => d.ArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150])
                .Matches(ArabicOnlyPattern)
                .WithMessage(localizer["ArabicOnly"]);

            // 2. الاسم بالإنجليزية
            RuleFor(d => d.EnName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(150)
                .WithMessage(localizer["MaxLength", 150])
                .Matches(EnglishOnlyPattern)
                .WithMessage(localizer["EnglishOnly"]);

            // 3. البريد الإلكتروني
            RuleFor(d => d.Email)
                .NotEmpty()
                .WithMessage(localizer["EmailRequired"])
                .EmailAddress()
                .WithMessage(localizer["InvalidEmailFormat"]);

            // 4. التخصص
            RuleFor(d => d.SpecializationId)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MustAsync(async (id, cancellationToken) => await IsValidSpecialization(id, cancellationToken))
                .WithMessage(localizer["InvalidSpecialization"]);

            // 5. الهوية / الإقامة السعودية (10 أرقام تبدأ بـ 1 أو 2)
            RuleFor(a => a.IdentityNumber)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .Matches(SaudiIdentityPattern)
                .WithMessage(localizer["InvalidSaudiIdentity"]);

            // 6. مدة الجلسة
            RuleFor(a => a.SessionDuration)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .GreaterThan(0)
                .WithMessage(localizer["InvalidSessionDuration"]);

            // 7. سعر الجلسة
            RuleFor(a => a.SessionPrice)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .GreaterThanOrEqualTo(1)
                .WithMessage(localizer["InvalidSessionPrice"]);

            // 8. الصورة والختم
            RuleFor(a => a.Image)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(a => a.Stamp)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            // 9. العيادة
            RuleFor(d => d.ClinicId)
                .GreaterThan(0)
                .WithMessage(localizer["ClinicRequired"]);
        }

        private async Task<bool> IsValidSpecialization(byte id, CancellationToken cancellationToken)
        {
            return await appDbContext.Specializations.AnyAsync(x => x.Id == id, cancellationToken);
        }
    }
}