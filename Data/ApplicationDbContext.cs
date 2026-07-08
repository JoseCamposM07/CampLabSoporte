using Microsoft.EntityFrameworkCore;
using CampLabSoporte.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CampLabSoporte.Data;

public class ApplicationDbContext : IdentityDbContext<Usuario>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {}

    // Tablas
    public DbSet<TicketSolicitud> TicketSolicitudes { get; set; }
    public DbSet<Progreso> Progresos { get; set; }
    public DbSet<TicketServicio> TicketServicios { get; set; }
    public DbSet<Servicio> Servicios { get; set; }
    public DbSet<TicketServicioDetalle> TicketServicioDetalles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TicketSolicitud>()
            .HasOne(tsolid => tsolid.TicketServicio)
            .WithOne(tserv => tserv.TicketSolicitud)
            .HasForeignKey<TicketServicio>(tserv => tserv.TicketSolicitudId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TicketServicioDetalle>()
            .HasOne(tservd => tservd.TicketServicio)
            .WithMany(tserv => tserv.Detalles)
            .HasForeignKey(tservd => tservd.TicketServicioId);

        modelBuilder.Entity<TicketServicioDetalle>()
            .HasOne(tservd => tservd.Servicio)
            .WithMany(serv => serv.ServicioDetalles)
            .HasForeignKey(tservd => tservd.ServicioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketSolicitud>()
            .HasOne(ts => ts.Usuario)
            .WithMany(u => u.Solicitudes)
            .HasForeignKey(ts => ts.UsuarioId);

        modelBuilder.Entity<TicketServicio>()
            .HasOne(tserv => tserv.Tecnico)
            .WithMany(tec => tec.ServiciosRealizados)
            .HasForeignKey(tserv => tserv.TecnicoId);

        modelBuilder.Entity<TicketServicioDetalle>()
            .Property(tservd => tservd.Costo)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TicketServicio>()
            .Property(tserv => tserv.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Servicio>()
            .Property(s => s.CostoInicial)
            .HasPrecision(18, 2);
    }
}