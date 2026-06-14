using System;

namespace HuertoUrbanoAPI.Models
{
    public class Riego
    {
        public int Id { get; set; }
        public int ParcelaId { get; set; } // Para saber qué parcela se regó
        public DateTime FechaHora { get; set; }
        public double CantidadAguaLitros { get; set; }
    }
}