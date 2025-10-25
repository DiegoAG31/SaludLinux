using Microsoft.EntityFrameworkCore;
using SaludLinux.web.Data.Entities;

namespace SaludLinux.web.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Afiliado> Afiliados { get; set; }
    public DbSet<Funcionario> Funcionarios { get; set; }
    public DbSet<Turno> Turnos { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar herencia (TPT: una tabla por tipo)
        modelBuilder.Entity<Afiliado>().ToTable("Afiliados");
        modelBuilder.Entity<Funcionario>().ToTable("Funcionarios");
    }
}
