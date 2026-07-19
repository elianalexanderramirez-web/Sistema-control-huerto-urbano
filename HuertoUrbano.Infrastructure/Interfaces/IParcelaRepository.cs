using HuertoUrbano.Domain.Entities;

namespace HuertoUrbano.Infrastructure.Interfaces
{
    public interface IParcelaRepository
    {
        Task<IEnumerable<Parcela>> GetAllAsync();
    }
}