using Microsoft.AspNetCore.Identity;

namespace FlowerShop.Api.Data;

public static class OwnerAccountSeeder
{
    public const string RoleName = "Owner";

    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        var email = configuration["OwnerAccount:Email"];
        var password = configuration["OwnerAccount:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        await using var scope = services.CreateAsyncScope();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        if (!await roles.RoleExistsAsync(RoleName))
        {
            EnsureSucceeded(await roles.CreateAsync(new IdentityRole(RoleName)));
        }

        var owner = await users.FindByEmailAsync(email);

        if (owner is null)
        {
            owner = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            EnsureSucceeded(await users.CreateAsync(owner, password));
        }

        if (!await users.IsInRoleAsync(owner, RoleName))
        {
            EnsureSucceeded(await users.AddToRoleAsync(owner, RoleName));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Owner account setup failed: {errors}");
        }
    }
}