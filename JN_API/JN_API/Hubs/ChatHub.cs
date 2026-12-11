using Dapper;
using JN_API.Models;
using JN_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace JN_API.Hubs
{
    [Authorize]
    public class ChatHub(IConfiguration _configuration, IPasswordService _password): Hub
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

        public async Task EnviarMensaje(int idSolicitud, string mensaje)
        {
            if (!TieneAcceso(idSolicitud))
                throw new HubException("Acceso denegado a esta sala.");

            if (await _password.EsMensajeInapropiadoAsync(mensaje) is bool resultado)
            {
                if (resultado)
                    throw new HubException("El mensaje fue bloqueado por contener contenido inapropiado.");
            }
            else
            {
                throw new HubException("El servicio de mensajería está temporalmente fuera de servicio. Intente nuevamente más tarde.");
            }

            if (await _password.EsConversacionDeportivaAsync(mensaje) == true)
                throw new HubException("No se permiten conversaciones sobre deportes.");

            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@Mensaje", mensaje);
            parameters.Add("@IdUsuario", ObtenerConsecutivoUsuario());
            parameters.Add("@IdSolicitud", idSolicitud);

            var idMensaje = context.QuerySingle<int>("sp_RegistrarMensaje", parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            var modelo = new MensajeResponseModel
            {
                IdMensaje = idMensaje,
                Mensaje = mensaje,
                FechaHora = DateTime.UtcNow,
                IdUsuario = ObtenerConsecutivoUsuario(),
                NombreUsuario = Context.User?.FindFirstValue("NombreCompleto") ?? string.Empty
            };

            await Clients.Group($"solicitud-{idSolicitud}").SendAsync("RecibirMensaje", modelo);

            var notifParams = new DynamicParameters();
            notifParams.Add("@IdSolicitud", idSolicitud);
            notifParams.Add("@IdUsuario", ObtenerConsecutivoUsuario());

            var otroUsuario = context.QuerySingleOrDefault<int?>("sp_ObtenerInterlocutorSolicitud", notifParams,
                commandType: System.Data.CommandType.StoredProcedure);

            if (otroUsuario.HasValue)
                await Clients.Group($"usuario-{otroUsuario.Value}").SendAsync("NuevoMensaje");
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
