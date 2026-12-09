using FixManager.Models;
using Microsoft.AspNetCore.Identity;

namespace FixManager.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in new[] { "Administrador", "Recepcionista", "Tecnico" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                await roles.CreateAsync(new IdentityRole(role));
            }
        }

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        await CrearUsuario(
            users,
            "admin@fixmanager.local",
            "FixManager2026!",
            "Administrador FixManager",
            "Administrador");

        await CrearUsuario(
            users,
            "recepcion@fixmanager.local",
            "Recepcion2026!",
            "Recepcionista FixManager",
            "Recepcionista");

        await CrearUsuario(
            users,
            "tecnico@fixmanager.local",
            "Tecnico2026!",
            "Tecnico FixManager",
            "Tecnico");
    }

    private static async Task CrearUsuario(
        UserManager<ApplicationUser> users,
        string email,
        string password,
        string nombre,
        string role)
    {
        var user = await users.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NombreCompleto = nombre
            };

            var result = await users.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await users.IsInRoleAsync(user, role))
        {
            var roleResult = await users.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
