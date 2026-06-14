namespace HuertoUrbanoAPI.Models
{
    public class Cultivo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Ejemplo: Fruta, Verdura
        public int TiempoCosechaDias { get; set; }
    }
}