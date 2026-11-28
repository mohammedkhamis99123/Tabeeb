using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.ForgetPasswordCommand
{
  

 
        public class ForgotPasswordCommand : IRequest
        {
            public string Email { get; set; } = string.Empty;
        }

  

        public class ForgotPasswordCommandHandler(
            UserManager<AppUser> userManager,
            IStringLocalizer<SharedResource> localizer,
            IOptions<FrontendSettings> options,
            IEmailSender emailSender)
            : IRequestHandler<ForgotPasswordCommand>
        {
            public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
            {
                var email = request.Email.Trim();
                var user = await userManager.FindByEmailAsync(email);

                if (user is null)
                    throw new ItemNotFoundException(localizer["NotFound"]);

                // توليد Token رسمي من Microsoft Identity
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                // لو هتبعته في رابط للفرونت أو إيميل، يفضل عمل URL encode للـ token:
                 var encodedToken = Uri.EscapeDataString(token);

            var resetLink = BuildResetPasswordLink(
                options.Value.BaseUrl,
                options.Value.ResetPasswordPath,
                user.Email!,
                token);

            // TODO: ابعت الـ token (أو رابط إعادة التعيين) للمستخدم عبر IEmailService
            await emailSender.SendResetPasswordEmail(user.Email!, resetLink,null);
        }

        private static string BuildResetPasswordLink(
            string baseUrl,
            string resetPath,
            string email,
            string token)
        {
            var cleanBaseUrl = baseUrl.TrimEnd('/');
            var cleanPath = "/" + resetPath.TrimStart('/');
            var targetUrl = $"{cleanBaseUrl}{cleanPath}";

            var queryParams = new Dictionary<string, string?>
            {
                ["email"] = email,
                ["token"] = token
            };

            return QueryHelpers.AddQueryString(targetUrl, queryParams);
        }
    
    }
}
