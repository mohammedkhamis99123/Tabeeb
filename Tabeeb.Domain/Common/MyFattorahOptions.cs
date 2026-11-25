using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Common
{
    public class MyFattorahOptions
    {
        public string BaseUrl { get; set; } 

        public string ApiToken { get; set; } = null!;

        public string WebhookSecretKey { get; set; } = null!;

    

        public string CallBackUrl { get; set; } = null!;

        public string ErrorUrl { get; set; } = null!;
    }
}
