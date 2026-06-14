using Microsoft.EntityFrameworkCore;
using HuertoUrbanoAPI.Models;

namespace HuertoUrbanoAPI.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Las 4 tablas reales conectadas
        public DbSet<Cultivo> Cultivos { get; set; }
        public DbSet<Parcela> Parcelas { get; set; }
        public DbSet<Riego> Riegos { get; set; }
        public DbSet<Cosecha> Cosechas { get; set; }
    }
}