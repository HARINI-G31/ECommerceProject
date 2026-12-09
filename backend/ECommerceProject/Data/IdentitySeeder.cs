
using ECommerceProject.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerceProject.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        // Seed Application Roles
        string[] roles = { "Admin", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role {role}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        // Read Admin Credentials from Environment Variables
        var adminEmail = Environment.GetEnvironmentVariable(
            "ECOMMERCE_ADMIN_EMAIL");

        if (string.IsNullOrWhiteSpace(adminEmail))
        {
            Console.WriteLine("Admin seeding skipped. No admin email provided.");
            return;
        }

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin != null)
        {
            if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
            {
                throw new InvalidOperationException(
                    "The configured admin email belongs to an existing " +
                    "non-admin account. Refusing automatic role escalation.");
            }

            Console.WriteLine("Admin account already exists.");
            return;
        }

        var adminPassword = Environment.GetEnvironmentVariable(
            "ECOMMERCE_ADMIN_PASSWORD");

        var adminUserCode = Environment.GetEnvironmentVariable(
            "ECOMMERCE_ADMIN_USERCODE");

        if (string.IsNullOrWhiteSpace(adminPassword) ||
            string.IsNullOrWhiteSpace(adminUserCode))
        {
            throw new InvalidOperationException(
                "Admin password and UserCode must be provided.");
        }

        // Create Admin Account
        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            UserCode = adminUserCode
        };

        var createResult = await userManager.CreateAsync(
            admin, adminPassword);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Failed to create admin: " +
                string.Join(", ", createResult.Errors.Select(e => e.Description)));
        }

        // Assign Admin Role
        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Failed to assign Admin role: " +
                string.Join(", ", roleResult.Errors.Select(e => e.Description)));
        }

        Console.WriteLine("Admin account created successfully.");
    }
}
