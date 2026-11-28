using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.ResetPasswordCommand
{
    public  class ResetPasswordValidator:AbstractValidator<ResetPasswordCommand>
    {
        private const string StrongPasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$";

        public ResetPasswordValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Email)
                .EmailAddress()
                .WithMessage(localizer["InvalidEmail"])
                .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x=>x.Token)
                 .NotEmpty()
                .WithMessage(localizer["Required"]);

            RuleFor(x => x.NewPassword)
               .NotEmpty()
               .WithMessage(localizer["Required"])
               .MinimumLength(8)
               .WithMessage(localizer["MinLength", 8])
               .MaximumLength(100)
               .WithMessage(localizer["MaxLength", 100])
               .Matches(StrongPasswordPattern)
               .WithMessage(localizer["WeakPassword"]);

        }
    }
}
