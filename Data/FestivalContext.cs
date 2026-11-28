using FestivalComics.Models;
using Microsoft.EntityFrameworkCore;

namespace FestivalComics.Data;

public class FestivalContext : DbContext
{
    public FestivalContext(DbContextOptions<FestivalContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas { get; set; }
    public DbSet<Actividad> Actividades { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Actividad>()
            .HasMany(a => a.Personas)
            .WithOne(p => p.Actividad)
            .HasForeignKey(p => p.ActividadId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
