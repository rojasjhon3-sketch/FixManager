using FixManager.Models;
using Microsoft.AspNetCore.Identity;
namespace FixManager.Data;
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Administrador", "Recepcionista", "Tecnico" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        const string email = "admin@fixmanager.local";
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, NombreCompleto = "Administrador FixManager" };
            var result = await users.CreateAsync(admin, "FixManager2026!");
            if (result.Succeeded) await users.AddToRoleAsync(admin, "Administrador");
        }
    }
}
