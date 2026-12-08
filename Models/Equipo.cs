using System.ComponentModel.DataAnnotations;
namespace FixManager.Models;
public class Equipo
{
    public int Id { get; set; }
    [Required] public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    [Required, StringLength(60)] public string Tipo { get; set; } = "Laptop";
    [Required, StringLength(80)] public string Marca { get; set; } = string.Empty;
    [StringLength(100)] public string? Modelo { get; set; }
    [StringLength(100)] public string? NumeroSerie { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}
