using System.ComponentModel.DataAnnotations;

namespace FixManager.Models;

public class Tecnico
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Especialidad { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Telefono { get; set; }

    [EmailAddress]
    public string? Correo { get; set; }

    public bool Activo { get; set; } = true;
}
