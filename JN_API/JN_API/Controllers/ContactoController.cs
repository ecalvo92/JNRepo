using Dapper;
using JN_API.Models;
using JN_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace JN_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactoController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarSolicitudesChat")]
        public IActionResult ConsultarSolicitudesChat()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var IdUsuario = _password.ObtenerConsecutivoToken();
            var IdRol = _password.ObtenerRolToken();

            var parameters = new DynamicParameters();
            parameters.Add("@IdUsuario", IdUsuario);
            parameters.Add("@IdRol", IdRol);

            var response = context.Query<SolicitudChatResponseModel>("sp_ConsultarSolicitudesAbiertas", parameters);

            if (!response.Any())
                return NotFound(new ResponseApi { Mensaje = "No hay solicitudes abiertas en este momento" });

            return Ok(response);
        }

        [HttpGet]
        [Route("ConsultarMensajes")]
        public IActionResult ConsultarMensajes(int idSolicitud)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdSolicitud", idSolicitud);
            parameters.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var acceso = context.QuerySingle<int>("sp_ValidarAccesoSolicitud", parameters);

            if (acceso == 0)
                return Forbid();

            var parametersMensaje = new DynamicParameters();
            parametersMensaje.Add("@IdSolicitud", idSolicitud);

            var response = context.Query<MensajeResponseModel>("sp_ConsultarMensajes", parametersMensaje).ToList();

            if (!response.Any())
                return NotFound(new ResponseApi { Mensaje = "No hay mensajes en el historial" });

            return Ok(response);
        }
    }
}
