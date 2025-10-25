using Microsoft.EntityFrameworkCore;
using SaludLinux.web.Data.Entities;
 
namespace SaludLinux.web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
 
        public DbSet<Afiliado> Afiliados { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
 
        // Aquí puedes agregar más DbSet<T> para otras entidades
    }
}