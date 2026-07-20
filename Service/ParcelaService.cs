using HUERTOURBANOAPI.Contract;
using HUERTOURBANOAPI.Dtos.Parcela;
using HuertoUrbano.Domain.Entities; 
using HuertoUrbano.Infrastructure.Context; 
namespace HUERTOURBANOAPI.Service
{
    public class ParcelaService : IParcelaService
    {
        private readonly HuertoContext _context;

        public ParcelaService(HuertoContext context)
        {
            _context = context;
        }

        public async Task<bool> GuardarParcelaAsync(ParcelaGuardarDto model)
        {
            
            var nuevaParcela = new Parcela
            {
                Nombre = model.Nombre,
                Area = model.Area,
                Ubicacion = model.Ubicacion
            };

            
            await _context.Parcelas.AddAsync(nuevaParcela);
            var filasAfectadas = await _context.SaveChangesAsync();

            
            return filasAfectadas > 0;
        }
    }
}