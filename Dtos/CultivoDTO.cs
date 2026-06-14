namespace HuertoUrbanoAPI.DTOs
{
    public class CultivoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public int TiempoMaduracionDias { get; set; }
        public int ParcelaId { get; set; }
    }
}