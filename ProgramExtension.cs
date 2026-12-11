using Gym_Project.Context;
using Gym_Project.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeeding(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDbSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }

    }
}
