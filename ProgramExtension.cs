using Gym_Project.Context;
using Gym_Project.DataSeeding;
using Gym_Project.Entites.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeeding(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            await dbContext.Database.MigrateAsync();

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDbSeeding.SeedAsync(dbContext, folderPath);


            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await IdentityDataSeeding.IdentitySeedAsync(userManager , roleManager);
                

            return app;
        }

    }
}
