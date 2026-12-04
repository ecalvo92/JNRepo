using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace JN_API.Hubs
{
    [Authorize]
    public class ChatHub(IConfiguration _configuration): Hub
    {
        public override async Task OnConnectedAsync()
        {
            var consecutivo = ObtenerConsecutivoUsuario();
            await Groups.AddToGroupAsync(Context.ConnectionId, $"usuario-{consecutivo}");
            await base.OnConnectedAsync();
        }

        public async Task UnirseASala(int idSolicitud)
        {
            if (!TieneAcceso(idSolicitud))
                throw new HubException("Acceso denegado a esta sala.");

            await Groups.AddToGroupAsync(Context.ConnectionId, $"solicitud-{idSolicitud}");
        }

        private bool TieneAcceso(int idSolicitud)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdSolicitud", idSolicitud);
            parameters.Add("@IdUsuario", ObtenerConsecutivoUsuario());

            return context.QuerySingle<int>("sp_ValidarAccesoSolicitud", parameters) > 0;
        }

        private int ObtenerConsecutivoUsuario()
        {
            var valor = Context.User?.FindFirstValue("IdUsuario");
            return int.TryParse(valor, out var id) ? id : 0;
        }

    }
}
