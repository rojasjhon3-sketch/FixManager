using Microsoft.AspNetCore.Identity;
namespace FixManager.Models;
public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
}
