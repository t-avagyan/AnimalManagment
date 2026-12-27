using AnimalManagment.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace AnimalManagment.Infrastructure.Seed
{
    public class IdentitySeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentitySeeder(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            const string adminRole = "Admin";

            const string userRole = "User";

            const string adminEmail = "admin@animalmanagement.com";

            const string adminPassword = "Admin123!";

            if (!await _roleManager.RoleExistsAsync(adminRole))
            {
                await _roleManager.CreateAsync(
                    new IdentityRole(adminRole));
            }

            if (!await _roleManager.RoleExistsAsync(userRole))
            {
                await _roleManager.CreateAsync(
                    new IdentityRole(userRole));
            }

            var admin = await _userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ",
                            result.Errors.Select(error => error.Description)));
                }
            }

            if (!await _userManager.IsInRoleAsync(admin, adminRole))
            {
                await _userManager.AddToRoleAsync(admin, adminRole);
            }

            var users = _userManager.Users.ToList();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (!roles.Any())
                {
                    await _userManager.AddToRoleAsync(user, "User");
                }
            }
        }
    }
}