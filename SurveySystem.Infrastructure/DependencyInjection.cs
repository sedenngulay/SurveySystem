using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SurveySystem.Application.Security;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Infrastructure.Auth;
using SurveySystem.Infrastructure.Persistence;
using SurveySystem.Infrastructure.Persistence.Repositories;
using SurveySystem.Infrastructure.Security;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<SurveyDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("SqlServer")));


        // security
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IPasswordService, PasswordService>();

        // unit of work
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAnswerTemplateRepository, AnswerTemplateRepository>();
        services.AddScoped<IAnswerOptionRepository, AnswerOptionRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<ISurveyRepository, SurveyRepository>();
        services.AddScoped<ISurveyQuestionRepository, SurveyQuestionRepository>();
        services.AddScoped<ISurveyAssignmentRepository, SurveyAssignmentRepository>();
        services.AddScoped<ISurveyResponseRepository, SurveyResponseRepository>();
        services.AddScoped<ISurveyAnswerRepository, SurveyAnswerRepository>();

        return services;
    }
}
