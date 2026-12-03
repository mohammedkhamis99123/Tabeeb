using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Infrastructure.DbContexts;
using Tabeeb.Infrastructure.Services;

namespace Tabeeb.Configuration
{
    public static  class DependencyInjectionConfig
    {
        public static void ConfigDependencyInjection(this IServiceCollection services,IConfiguration configuration)
        {
            services.Configure<MyFattorahOptions>(
                       configuration.GetSection("MyFatoorah"));
            services.Configure<FrontendSettings>(
                       configuration.GetSection("FrontendSettings"));

            services.AddScoped<IAppDbContext, AppDbContext>();
            services.AddScoped<IJWTService, JWTService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IInvoiceGenerator, InvoiceGenerator>();
            services.AddScoped<IPatientInvoiceGenerator, PatientInvoiceGenerator>();
            services.AddScoped<IQrCodeGernerator, QrCodeGenerator>();
            services.AddHttpClient<IPaymentGateway, PaymentGateway>();
            services.AddScoped<IPrescriptionPdfGenerator, PrescriptionPdfGenerator>();
            services.AddHttpContextAccessor();
        }
    }
}
