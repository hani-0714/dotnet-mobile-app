using Cbt.Application.Abstractions;
using Cbt.Application.Options;
using Cbt.Application.Security;
using Cbt.Infrastructure.Persistence;
using Cbt.Infrastructure.Security;
using Cbt.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cbt.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));

        if (environment.IsEnvironment("Testing"))
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("CbtTests"));
        }
        else
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        }

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<ISessionTokenService, SessionTokenService>();
        services.AddSingleton<IMobileNormalizer, MobileNormalizer>();
        services.AddHttpClient("twilio");
        services.AddSingleton<IOtpSender, RealOtpSender>();
        services.AddScoped<IPinHasher, PinHasher>();
        services.AddScoped<IPendingUserCleanupService, PendingUserCleanupService>();

        return services;
    }
}
