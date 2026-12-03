namespace Tabeeb.Configuration
{
    public static class CorsConfig
    {

        public static void ConfigCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFront", policy =>
                {
                    policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
                   .AllowAnyMethod() // يسمح بـ GET, POST, PUT, DELETE, OPTIONS, إلخ
                   .AllowAnyHeader()
                   .AllowCredentials();
                });
            });
        }

    }
}
