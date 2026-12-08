using FixManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace FixManager.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<OrdenServicio> OrdenesServicio => Set<OrdenServicio>();
    public DbSet<HistorialOrden> HistorialOrdenes => Set<HistorialOrden>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Servicio>().Property(x => x.Precio).HasPrecision(12,2);
        builder.Entity<OrdenServicio>().Property(x => x.CostoFinal).HasPrecision(12,2);
        builder.Entity<OrdenServicio>().HasOne(x => x.Equipo).WithMany().HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrdenServicio>().HasOne(x => x.Servicio).WithMany().HasForeignKey(x => x.ServicioId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrdenServicio>().HasOne(x => x.Tecnico).WithMany().HasForeignKey(x => x.TecnicoId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<HistorialOrden>().HasOne(x => x.OrdenServicio).WithMany(x => x.Historial).HasForeignKey(x => x.OrdenServicioId).OnDelete(DeleteBehavior.Cascade);
    }
}
