using System;

namespace HuertoUrbanoAPI.Models
{
    public class Cosecha
    {
        public int Id { get; set; }
        public int CultivoId { get; set; } // Para saber qué planta se cosechó
        public DateTime Fecha { get; set; }
        public double CantidadKilos { get; set; }
    }
}