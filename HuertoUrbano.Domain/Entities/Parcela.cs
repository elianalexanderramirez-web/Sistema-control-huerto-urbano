using HuertoUrbano.Domain.Core;

namespace HuertoUrbano.Domain.Entities
{
    public class Parcela : BaseEntity
    {
        public string Ubicacion { get; set; } = string.Empty;
        public double TamanoMetrosCuadrados { get; set; }
        public bool EstaOcupada { get; set; }
    }
}