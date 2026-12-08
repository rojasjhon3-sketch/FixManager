using System.ComponentModel.DataAnnotations;
namespace FixManager.Models;
public class HistorialOrden
{
    public int Id { get; set; }
    public int OrdenServicioId { get; set; }
    public OrdenServicio? OrdenServicio { get; set; }
    public EstadoOrden Estado { get; set; }
    [StringLength(1000)] public string? Observacion { get; set; }
    [Required, StringLength(150)] public string Usuario { get; set; } = "Sistema";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
