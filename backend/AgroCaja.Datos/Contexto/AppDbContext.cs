using AgroCaja.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
namespace AgroCaja.Datos.Contexto;


// La puerta hacia PostgreSQL: dice qué tablas existen.
public class AppDbContext : DbContext
{

    // La puerta hacia PostgreSQL: dice qué tablas existen.
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones) 
    { 

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    // La tabla de categorías.
    public DbSet<Categoria> Categorias { get; set; }
}