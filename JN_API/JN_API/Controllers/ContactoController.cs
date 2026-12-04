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
    }
}
