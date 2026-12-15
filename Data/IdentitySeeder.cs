using System.Security.Cryptography;
using GymManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace GymManagement.Data;

public static class IdentitySeeder
{
    public static string DemoFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "GymManagement06");

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        var environment = services.GetRequiredService<IWebHostEnvironment>();

        foreach (var role in new[] { "SuperAdmin", "Admin" })
        {
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));
        }

        await CreateStaff("GymAdmin", "Gym", "Admin", "Admin@gym.com", "01000000000", "SuperAdmin");
        await CreateStaff("FrontDesk", "Front", "Desk", "desk@gym.com", "01100000000", "Admin");

        async Task CreateStaff(string name, string first, string last, string email, string phone, string role)
        {
            var user = await users.FindByNameAsync(name);
            if (user == null)
            {
                var password = config["Seed:" + name];
                if (string.IsNullOrWhiteSpace(password))
                {
                    if (!environment.IsDevelopment())
                        throw new InvalidOperationException("Configure Seed:" + name + " before first run.");

                    // Temporary credentials belong to the local Windows user, outside Git.
                    Directory.CreateDirectory(DemoFolder);
                    password = Convert.ToHexString(RandomNumberGenerator.GetBytes(10)) + "!aA1";
                    await File.WriteAllTextAsync(Path.Combine(DemoFolder, name + ".txt"), password);
                }

                user = new ApplicationUser
                {
                    UserName = name, Email = config["Seed:" + name + "Email"] ?? email,
                    FirstName = first, LastName = last, PhoneNumber = phone,
                    EmailConfirmed = true, LockoutEnabled = true
                };
                Check(await users.CreateAsync(user, password));
            }
            if (!await users.IsInRoleAsync(user, role))
                Check(await users.AddToRoleAsync(user, role));
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
