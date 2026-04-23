using ejercicio3taller3.models;
using Microsoft.EntityFrameworkCore;


namespace ejercicio3taller3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {

        }

        public DbSet<Categoria> Categorias => Set<Categoria>();

        public DbSet<Producto> Productos => Set<Producto>();    
    }
}
