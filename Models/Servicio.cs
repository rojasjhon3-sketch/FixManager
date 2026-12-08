using System.ComponentModel.DataAnnotations;
namespace FixManager.Models;
public class Servicio
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [StringLength(400)] public string? Descripcion { get; set; }
    [Range(0, 1000000)] public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
