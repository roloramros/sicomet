using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SiCoMet.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<RegistroAcceso> RegistrosAcceso => Set<RegistroAcceso>();
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();

    public DbSet<Area> Areas => Set<Area>();
    public DbSet<TipoInstrumento> TiposInstrumento => Set<TipoInstrumento>();
    public DbSet<Instrumento> Instrumentos => Set<Instrumento>();
    public DbSet<Calibracion> Calibraciones => Set<Calibracion>();

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Tanque> Tanques => Set<Tanque>();
    public DbSet<AforoTanque> AforosTanque => Set<AforoTanque>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Un tanque con aforos no se puede eliminar desde la aplicación (EliminarTanque lo impide);
        // Restrict lo garantiza también en la base de datos y evita perder certificados.
        builder.Entity<AforoTanque>()
            .HasOne(a => a.Tanque)
            .WithMany(t => t.Aforos)
            .HasForeignKey(a => a.TanqueId)
            .OnDelete(DeleteBehavior.Restrict);

        // Auditoría y Control de acceso se consultan paginados en la base, ordenados por fecha:
        // sin estos índices PostgreSQL tendría que ordenar la tabla completa en cada página.
        builder.Entity<RegistroAuditoria>().HasIndex(r => r.FechaHora);
        builder.Entity<RegistroAcceso>().HasIndex(r => r.FechaHora);
    }
}
