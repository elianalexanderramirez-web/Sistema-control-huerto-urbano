using HUERTOURBANOAPI.Dtos.Parcela;

namespace HUERTOURBANOAPI.Contract
{
    public interface IParcelaService
    {
        
        Task<bool> GuardarParcelaAsync(ParcelaGuardarDto model);
    }
}