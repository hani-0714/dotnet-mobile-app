using Cbt.Application.Abstractions;
using Cbt.Application.Options;
using Cbt.Application.Security;
using Cbt.Application.Services;
using Cbt.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Cbt.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<IcNumberValidator>();
        services.AddSingleton<ICustomerIdentifierValidator, IcNumberValidator>();
        services.AddScoped<FlowEngine>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IMigrationService, MigrationService>();
        services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<IOtpFlowService, OtpFlowService>();
        services.AddScoped<ContentService>();
        services.AddScoped<IContentService, ContentService>(sp => sp.GetRequiredService<ContentService>());
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ISecurityService, SecurityService>();
        return services;
    }
}
