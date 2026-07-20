using HUERTOURBANOAPI.Dtos.Parcela;

namespace HUERTOURBANOAPI.Contract
{
    public interface IParcelaService
    {
        // Este es el contrato: promete que quien lo implemente sabrá cómo guardar una parcela
        Task<bool> GuardarParcelaAsync(ParcelaGuardarDto model);
    }
}