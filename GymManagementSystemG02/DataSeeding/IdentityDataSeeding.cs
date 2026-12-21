using GymManagementSystemG02.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemG02.DataSeeding
{
    /// <summary>
    /// Session 07 - Identity data seeding.
    /// There is no Register page in the gym system: staff accounts are created by the system at
    /// startup. Two roles (SuperAdmin, Admin) and two accounts are seeded once; on later runs the
    /// roles and users already exist, so nothing is duplicated.
    /// </summary>
    public static class IdentityDataSeeding
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            string[] roles = { "SuperAdmin", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    logger.LogInformation("[Seed] Role {Role} created.", role);
                }
            }

            // Gym Admin - the SuperAdmin account
            await SeedUserAsync(userManager, logger,
                userName: "GymAdmin",
                email: "Admin@gym.com",
                phone: "01000000000",
                firstName: "Gym",
                lastName: "Admin",
                password: "Gym@12345",
                role: "SuperAdmin");

            // Front Desk - the Admin account
            await SeedUserAsync(userManager, logger,
                userName: "FrontDesk",
                email: "desk@gym.com",
                phone: "01100000000",
                firstName: "Front",
                lastName: "Desk",
                password: "Desk@12345",
                role: "Admin");
        }

        private static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, ILogger logger,
            string userName, string email, string phone, string firstName, string lastName, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    PhoneNumber = phone,
                    FirstName = firstName,
                    LastName = lastName,
                    EmailConfirmed = true
                };

                var created = await userManager.CreateAsync(user, password);
                if (!created.Succeeded)
                {
                    logger.LogError("[Seed] Could not create {Email}: {Errors}", email,
                        string.Join(" | ", created.Errors.Select(e => e.Description)));
                    return;
                }

                logger.LogInformation("[Seed] User {Email} created.", email);
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
                logger.LogInformation("[Seed] User {Email} added to {Role}.", email, role);
            }
        }
    }
}
