using System.ComponentModel.DataAnnotations;
namespace FixManager.Models;
public enum EstadoOrden { Pendiente, Diagnostico, EnReparacion, Terminada, Entregada, Cancelada }
public class OrdenServicio
{
    public int Id { get; set; }
    [Required] public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    [Required] public int ServicioId { get; set; }
    public Servicio? Servicio { get; set; }
    public int? TecnicoId { get; set; }
    public Tecnico? Tecnico { get; set; }
    [Required, StringLength(1000)] public string Problema { get; set; } = string.Empty;
    [StringLength(2000)] public string? Diagnostico { get; set; }
    public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;
    public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEntrega { get; set; }
    public decimal? CostoFinal { get; set; }
    public ICollection<HistorialOrden> Historial { get; set; } = new List<HistorialOrden>();
}
