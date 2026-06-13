using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Models;

namespace NetGuardAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Incidente> Incidentes => Set<Incidente>();
    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();
}