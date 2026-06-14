namespace HuertoUrbanoAPI.Models
{
    public class Parcela
    {
        public int Id { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public double TamanoMetrosCuadrados { get; set; }
        public bool EstaOcupada { get; set; }
    }
}