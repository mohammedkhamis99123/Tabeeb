using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.SignUpCommand
{
    public class SignUpCommand : IRequest
    {
        public string ArName { get; set; } = string.Empty;
        public string EnName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class SignUpCommandHandler(
        UserManager<AppUser> userManager,
        IStringLocalizer<SharedResource> localizer)
        : IRequestHandler<SignUpCommand>
    {
        private const string DefaultRole = "Customer";

        public async Task Handle(SignUpCommand request, CancellationToken cancellationToken)
        {
            var normalizedPhone = NormalizeSaudiPhone(request.PhoneNumber);

            var user = new AppUser
            {
                ArName = request.ArName.Trim(),
                EnName = request.EnName.Trim(),
                UserName = request.UserName.Trim(),
                Email = request.Email.Trim(),
                PhoneNumber = normalizedPhone
            };

            var createResult = await userManager.CreateAsync(user, request.Password);

            if (!createResult.Succeeded)
            {
                var errors = createResult.Errors
                    .Select(e => e.Description)
                    .ToList();

                throw new ItemNotFoundException(string.Join(" | ", errors));
            }

            var roleResult = await userManager.AddToRoleAsync(user, DefaultRole);

            if (!roleResult.Succeeded)
            {
                // Rollback حتى لا يبقى حساب بدون صلاحية
                await userManager.DeleteAsync(user);

                var roleErrors = roleResult.Errors
                    .Select(e => e.Description)
                    .ToList();

                throw new ItemNotFoundException(
                    $"{localizer["RoleAssignmentFailed"]}: {string.Join(" | ", roleErrors)}");
            }
        }

        private static string NormalizeSaudiPhone(string phone)
        {
            var cleaned = new string(phone.Where(char.IsDigit).ToArray());

            if (cleaned.StartsWith("9665") && cleaned.Length == 12)
                return "+" + cleaned;

            if (cleaned.StartsWith("05") && cleaned.Length == 10)
                return "+966" + cleaned[1..];

            if (cleaned.StartsWith("5") && cleaned.Length == 9)
                return "+966" + cleaned;

            return phone.Trim();
        }
    }
}