using Microsoft.EntityFrameworkCore;
using ParqueaderoApp.Models;

namespace ParqueaderoApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Registro> Registros { get; set; }
    }
}

