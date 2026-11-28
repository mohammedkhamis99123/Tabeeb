using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.ResetPasswordCommand
{
    public  class ResetPasswordCommand:IRequest
    {
        public string Token {  get; set; }

        public string Email {  get; set; }

        public string NewPassword {  get; set; }
    }

    public class ResetPasswordCommandHandler(
    UserManager<AppUser> userManager,
    IStringLocalizer<SharedResource> localizer)
    : IRequestHandler<ResetPasswordCommand>
    {
        public async Task Handle(
            ResetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var result = await userManager.ResetPasswordAsync(
                user,
                request.Token,
                request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(x => x.Description));

                throw new InvalidOperationException(errors);
            }
        }
    }
}
