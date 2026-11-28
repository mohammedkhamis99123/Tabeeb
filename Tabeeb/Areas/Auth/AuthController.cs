using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Tabeeb.Application.Areas.Auth.Commands.ForgetPasswordCommand;
using Tabeeb.Application.Areas.Auth.Commands.LoginCommand;
using Tabeeb.Application.Areas.Auth.Commands.RefreshTokenCommand;
using Tabeeb.Application.Areas.Auth.Commands.ResetPasswordCommand;
using Tabeeb.Application.Areas.Auth.Commands.SelectClinicCommand;
using Tabeeb.Application.Areas.Auth.Commands.SignUpCommand;
using Tabeeb.Extensions;

namespace Tabeeb.Areas.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(ISender Sender) : ControllerBase
    {
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(Login command)
        {
            return await Sender.Send(command).ToGenericReponse();
        }

        [HttpPost("RefreshToken")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(RefreshTokenCommand command)
        {
            return await Sender.Send(command).ToGenericReponse();
        }

        [HttpPost("SignUp")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUp(SignUpCommand command)

        {
            return await Sender.Send(command).ToGenericReponse();
        }

        [HttpPost("ForgetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordCommand command)

        {
            return await Sender.Send(command).ToGenericReponse();
        }

        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordCommand command)

        {
            return await Sender.Send(command).ToGenericReponse();
        }

        [HttpPost("SelectClinic")]
        public async Task<IActionResult> SelectClinic([FromBody]SelectClinicCommand command)
        {
            return await Sender.Send(command).ToGenericReponse();
        }

       
    }
}
