using FluentValidation;
using Microsoft.Extensions.Localization;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Auth.Commands.SignUpCommand
{
    public class SignUpCommandValidator : AbstractValidator<SignUpCommand>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IAppDbContext _appDbContext;

        // حروف عربية ومسافات فقط
        private readonly string _arabicOnlyPattern = Patterns.ArabicOnlyPattern;

        // حروف إنجليزية ومسافات فقط
        private readonly string _englishOnlyPattern = Patterns.EnglishOnlyPattern;

        // قواعد Microsoft Identity الافتراضية لـ UserName: حروف إنجليزية، أرقام، و - . _ @ +
        private const string IdentityUserNamePattern = @"^[a-zA-Z0-9\-._@+]+$";

        // رقم جوال سعودي: يبدأ بـ 05 (10 أرقام) أو 9665 / +9665 (12 رقم بعد الكود) أو 5 (9 أرقام)
        private const string SaudiPhonePattern = @"^(?:\+?9665|05|5)[0-9]{8}$";

        // كلمة مرور قوية متوافقة مع Identity: حرف كبير، حرف صغير، رقم، ورمز خاص
        private const string StrongPasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$";

        public SignUpCommandValidator(IStringLocalizer<SharedResource> localizer, IAppDbContext appDbContext)
        {
            _localizer = localizer;
            _appDbContext = appDbContext;

            RuleFor(x => x.ArName)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .MaximumLength(200)
                .WithMessage(_localizer["MaxLength", 200])
                .Matches(_arabicOnlyPattern)
                .WithMessage(_localizer["ArabicOnly"]);

            RuleFor(x => x.EnName)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .MaximumLength(200)
                .WithMessage(_localizer["MaxLength", 200])
                .Matches(_englishOnlyPattern)
                .WithMessage(_localizer["EnglishOnly"]);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .MaximumLength(256)
                .WithMessage(_localizer["MaxLength", 256])
                .EmailAddress()
                .WithMessage(_localizer["InvalidEmail"]);

            RuleFor(x => x.UserName)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .MinimumLength(3)
                .WithMessage(_localizer["MinLength", 3])
                .MaximumLength(256)
                .WithMessage(_localizer["MaxLength", 256])
                .Matches(IdentityUserNamePattern)
                .WithMessage(_localizer["InvalidUserName"]);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .Matches(SaudiPhonePattern)
                .WithMessage(_localizer["InvalidSaudiPhone"]);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(_localizer["Required"])
                .MinimumLength(8)
                .WithMessage(_localizer["MinLength", 8])
                .MaximumLength(100)
                .WithMessage(_localizer["MaxLength", 100])
                .Matches(StrongPasswordPattern)
                .WithMessage(_localizer["WeakPassword"]);
        }
    }
}