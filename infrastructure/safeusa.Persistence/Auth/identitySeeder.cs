using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using safeusa.domain;

namespace safeusa.Persistence.Auth
{
    public static class identitySeeder
    {
        public static readonly string[] Roles = { "Admin", "Customer" };

        /// <summary>
        /// At startup: create the roles, and the first admin if "SeedAdmin:Email" and "SeedAdmin:Password"
        /// are set (put them in User Secrets). Safe to run every time.
        /// </summary>
        public static async Task SeedIdentityAsync(this IServiceProvider services, IConfiguration config)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("identitySeeder");

            foreach (var name in Roles)
                if (!await roleManager.RoleExistsAsync(name))
                    await roleManager.CreateAsync(new Role { Name = name });

            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new User
                {
                    UserName = email, Email = email, EmailConfirmed = true, CurrentStatus = true,
                    Name = "Admin", family = "", Country = "US", Date = DateTime.UtcNow
                };
                var created = await userManager.CreateAsync(admin, password);
                if (!created.Succeeded)
                {
                    log.LogError("Could not create the admin user: {Errors}", string.Join(" ", created.Errors.Select(e => e.Description)));
                    return;
                }
                log.LogInformation("Created admin user {Email}.", email);
            }
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
