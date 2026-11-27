using System.ComponentModel.DataAnnotations;

namespace JN_WEB.Models
{
    public class SolicitudRequestModel
    {
        public int IdSolicitud { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaFinalizacion { get; set; }
        public string NombreAdmin { get; set; } = string.Empty;
        public string NombreEstado { get; set; } = string.Empty;
    }
}
