using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Common
{
    public class FrontendSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string ResetPasswordPath { get; set; } = "/reset-password";
    }
}
