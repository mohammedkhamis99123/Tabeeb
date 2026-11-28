using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.ForgetPasswordCommand
{
    public  class ForgetPasswordCommandValidator:AbstractValidator<ForgetPasswordCommand.ForgotPasswordCommand>
    {
        public ForgetPasswordCommandValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Email)
               .EmailAddress()
               .WithMessage(localizer["InvalidEmail"])
               .NotEmpty()
               .WithMessage(localizer["Required"]);
        }
    }
}
