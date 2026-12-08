using System.ComponentModel.DataAnnotations;
namespace FixManager.Models;
public class Cliente
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(25)] public string Telefono { get; set; } = string.Empty;
    [EmailAddress, StringLength(150)] public string? Correo { get; set; }
    [StringLength(250)] public string? Direccion { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
}
