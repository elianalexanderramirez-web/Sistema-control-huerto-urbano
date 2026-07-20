using HUERTOURBANOAPI.Contract;
using HUERTOURBANOAPI.Dtos.Parcela;
using HuertoUrbano.Domain.Entities; // Asegúrate de que coincida con tu namespace de la entidad Parcela
using HuertoUrbano.Infrastructure.Context; // Asegúrate de que coincida con tu namespace de HuertoContext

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
            // Transforma el DTO a la Entidad de la Base de Datos
            var nuevaParcela = new Parcela
            {
                Nombre = model.Nombre,
                Area = model.Area,
                Ubicacion = model.Ubicacion
            };

            // Agrega y guarda los cambios de forma asíncrona
            await _context.Parcelas.AddAsync(nuevaParcela);
            var filasAfectadas = await _context.SaveChangesAsync();

            // Si se guardó al menos un registro, devuelve true
            return filasAfectadas > 0;
        }
    }
}