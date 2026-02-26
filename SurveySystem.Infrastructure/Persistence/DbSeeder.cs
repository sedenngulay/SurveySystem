using Microsoft.EntityFrameworkCore;
using SurveySystem.Application.Security;
using SurveySystem.Domain.Entities;
using SurveySystem.Domain.Enums;

namespace SurveySystem.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(SurveyDbContext db, IPasswordService password)
    {
        if (await db.Users.AnyAsync())
            return;

        db.Users.AddRange(
            new User("admin@test.com", password.Hash("123456"), UserRole.Admin),
            new User("user@test.com", password.Hash("123456"), UserRole.User)
        );

        await db.SaveChangesAsync();
    }
}