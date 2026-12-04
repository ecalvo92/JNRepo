namespace JN_API.Models
{
    public class SolicitudChatResponseModel
    {
        public int IdSolicitud { get; set; }
        public string NombreInterlocutor { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
    }
}
