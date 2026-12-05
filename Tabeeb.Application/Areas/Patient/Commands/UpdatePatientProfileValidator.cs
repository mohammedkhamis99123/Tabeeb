using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Patient.Commands
{
    public  class UpdatePatientProfileValidator:AbstractValidator<UpdatePatientProfile>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;


        // رقم جوال سعودي: يبدأ بـ 05 (10 أرقام) أو 9665 / +9665 (12 رقم بعد الكود) أو 5 (9 أرقام)
        private const string SaudiPhonePattern = @"^(?:\+?9665|05|5)[0-9]{8}$";
        public UpdatePatientProfileValidator(IAppDbContext appDbContext, IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            RuleFor(x => x.ArName)
                .NotEmpty()
                .WithMessage(localizer["required"])
                .MaximumLength(150)
                .WithMessage(localizer["maxLength", 150])
                .Matches(Patterns.ArabicOnlyPattern)
                .WithMessage(localizer["OnlyArabicAllowed"]);

            RuleFor(x => x.EnName)
              .NotEmpty()
              .WithMessage(localizer["required"])
              .MaximumLength(150)
              .WithMessage(localizer["maxLength", 150])
                .Matches(Patterns.EnglishOnlyPattern)
                .WithMessage(localizer["OnlyEnglishAllowed"]); ;

            RuleFor(x => x.Address)
             .NotEmpty()
             .WithMessage(localizer["required"])
             .MaximumLength(150)
             .WithMessage(localizer["maxLength", 250]);

            RuleFor(x => x.PhoneNumber)
             .NotEmpty()
             .WithMessage(localizer["required"])
             .Matches(SaudiPhonePattern)
             .WithMessage(localizer["InvalidPhoneNumber"]);

            RuleFor(x => x.IdentityNumber)
           .NotEmpty()
           .WithMessage(localizer["required"])
           .Matches(Patterns.SaudiIdentityPattern)
           .WithMessage(localizer["InvalidIdentity"]);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .EmailAddress()
                .WithMessage(localizer["InvalidEmail"]);

        
                
        }


    }
}
