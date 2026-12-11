namespace JN_API.Services
{
    public interface IPasswordService
    {
        string Cifrar(string userId, TimeSpan vigencia);
        string Descifrar(string token);
        Task EnviarCorreo(string to, string subject, string htmlBody);
        string GenerarToken(int idUsuario, int idRol, string nombreCompleto);
        int ObtenerConsecutivoToken();
        int ObtenerRolToken();
        string ObtenerNombreToken();

        Task<bool?> EsMensajeInapropiadoAsync(string mensaje);

        Task<bool?> EsConversacionDeportivaAsync(string mensaje);
    }
}
