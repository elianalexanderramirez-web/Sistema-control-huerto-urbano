using Microsoft.EntityFrameworkCore;
using HuertoUrbano.Domain.Entities;

namespace HuertoUrbano.Infrastructure.Context
{
    public class HuertoContext : DbContext
    {
        public HuertoContext(DbContextOptions<HuertoContext> options) : base(options) { }
        
        public DbSet<Parcela> Parcelas { get; set; }
    }
}