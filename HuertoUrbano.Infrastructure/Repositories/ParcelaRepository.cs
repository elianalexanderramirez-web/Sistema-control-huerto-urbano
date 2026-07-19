using HuertoUrbano.Domain.Entities;
using HuertoUrbano.Infrastructure.Context;
using HuertoUrbano.Infrastructure.Core;
using HuertoUrbano.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HuertoUrbano.Infrastructure.Repositories
{
    public class ParcelaRepository : BaseRepository, IParcelaRepository
    {
        public ParcelaRepository(HuertoContext context) : base(context) { }

        public async Task<IEnumerable<Parcela>> GetAllAsync()
        {
            return await _context.Parcelas.ToListAsync();
        }
    }
}