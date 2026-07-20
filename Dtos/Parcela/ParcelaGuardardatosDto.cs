using System.ComponentModel.DataAnnotations;

namespace HUERTOURBANOAPI.Dtos.Parcela
{
    public class ParcelaGuardardatosDto
    {
        [Required(ErrorMessage = "El nombre de la parcela es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tamaño o área de la parcela es obligatoria.")]
        [Range(0.1, 10000.0, ErrorMessage = "El área debe ser mayor a 0.")]
        public double Area { get; set; }

        [Required(ErrorMessage = "La ubicación en el huerto es obligatoria.")]
        public string Ubicacion { get; set; } = string.Empty;
    }
}
