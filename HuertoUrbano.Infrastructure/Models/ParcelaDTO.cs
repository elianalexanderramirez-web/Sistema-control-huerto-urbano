namespace HuertoUrbano.Infrastructure.Models
{
    public class ParcelaDTO
    {
        public int Id { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public double TamanoMetrosCuadrados { get; set; }
    }
}