using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Enums;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Employee.Commands.AddEmployee
{
    public  class AddEmployeeCommandValidator:AbstractValidator<AddEmployeeCommand>
    {
        private readonly IAppDbContext appDbContext;
        private readonly IStringLocalizer<SharedResource> localizer;
        private string ArabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
        private string EnglishOnlyPattern = Patterns.EnglishOnlyPattern;


        private string SaudiIdentityPattern = Patterns.SaudiIdentityPattern;
        public AddEmployeeCommandValidator(IAppDbContext appDbContext,IStringLocalizer<SharedResource> localizer)
        {
            this.appDbContext = appDbContext;
            this.localizer = localizer;

            // 1. الاسم بالعربية
            RuleFor(d => d.ArName)
                 .NotEmpty().WithMessage(localizer["Required"])
                 .MaximumLength(150).WithMessage(localizer["MaxLength", 150])
                 .Matches(ArabicOnlyPattern)
                 .WithMessage(localizer["ArabicOnly"]);

            RuleFor(d => d.EnName)
                        .NotEmpty().WithMessage(localizer["Required"])
                        .MaximumLength(150).WithMessage(localizer["MaxLength", 150])
                         .Matches(EnglishOnlyPattern)
                 .WithMessage(localizer["EnglishOnly"]); ;

            RuleFor(d => d.Addrees)
               .NotEmpty().WithMessage(localizer["Required"])
               .MaximumLength(250).WithMessage(localizer["MaxLength", 250])
               ;


            RuleFor(d => d.Email)
                 .NotEmpty()
                 .WithMessage(localizer["EmailRequired"])
                 .MaximumLength(250)
                 .WithMessage(localizer["MaxLength",250]);

   
            RuleFor(a => a.IdentityNumber)
               .NotEmpty()
               .WithMessage(localizer["Required"])
               .Matches(SaudiIdentityPattern)
               .WithMessage(localizer["InavildIdentity"]);

            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.DoctorId)
                .NotEmpty()
                .When(a => a.Role == Roles.DoctorAssistant)
                .WithMessage(localizer["Required"]);

            RuleFor(A => A.Image)
               .NotEmpty()
               .WithMessage(localizer["Required"]);



        }
    }
}
