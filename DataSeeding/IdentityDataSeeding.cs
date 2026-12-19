using Gym_Project.Entites.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym_Project.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01223234341"
                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                }

                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "FrontDesk@gym.com",
                    PhoneNumber = "01223234342"
                };

                await userManager.CreateAsync(admin, "P@ssw0rd");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }

                var user = new ApplicationUser()
                {
                    FirstName = "Mostafa",
                    LastName = "Mohamed",
                    UserName = "MostafaMohamed",
                    Email = "mustafatrail47@gmail.com",
                    PhoneNumber = "01222434324"
                };
                result = await userManager.CreateAsync(user, "P@ssw0rd");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
    }
}
