using System.ComponentModel.DataAnnotations;

namespace JN_API.Models
{
    public class ResolverSolicitudModel
    {
        [Required]
        public int IdSolicitud { get; set; }
        [Required]
        public string Solucion { get; set; } = string.Empty;
    }
}
