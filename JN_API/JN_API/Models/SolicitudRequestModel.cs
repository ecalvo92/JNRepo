using System.ComponentModel.DataAnnotations;

namespace JN_API.Models
{
    public class SolicitudRequestModel
    {
        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
    }
}
