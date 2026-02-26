using Microsoft.Extensions.DependencyInjection;
using SurveySystem.Application.Services;
using SurveySystem.Application.Services.Impl;

namespace SurveySystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAdminAnswerTemplatesService, AdminAnswerTemplatesService>();
        services.AddScoped<IAdminQuestionsService, AdminQuestionsService>();
        services.AddScoped<IAdminSurveysService, AdminSurveysService>();
        services.AddScoped<IAdminUsersService, AdminUsersService>();
        services.AddScoped<IAdminReportsService, AdminReportsService>();
        services.AddScoped<IMeSurveysService, MeSurveysService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
