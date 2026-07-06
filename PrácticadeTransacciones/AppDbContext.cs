using Microsoft.EntityFrameworkCore;

namespace PrácticadeTransacciones
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Recuerda poner aquí tu usuario y contraseña reales de MySQL
            string connectionString = "Server=localhost;Database=ClientesDb;User=root;Password=tu_password;";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>().HasKey(c => c.Id);
        }
    }
}