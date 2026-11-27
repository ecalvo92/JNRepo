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
    public class SolicitudController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarSolicitudesUsuario")]
        public IActionResult ConsultarSolicitudesUsuario()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var response = context.Query<SolicitudResponseModel>("sp_ConsultarSolicitudesUsuario", parameters);

            if (!response.Any())
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete]
        [Route("CancelarSolicitudUsuario")]
        public IActionResult CancelarSolicitudUsuario(int id)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdSolicitud", id);
            parameters.Add("@IdUsuarioRegular", _password.ObtenerConsecutivoToken());

            var response = context.Execute("sp_CancelarSolicitud", parameters);

            if (response <= 0)
                return UnprocessableEntity("No se canceló su solicitud correctamente");

            return Ok("Se canceló su solicitud correctamente");
        }

        [HttpPost]
        [Route("RegistrarSolicitudUsuario")]
        public IActionResult RegistrarSolicitudUsuario(SolicitudRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@Titulo", model.Titulo);
            parameters.Add("@Descripcion", model.Descripcion);
            parameters.Add("@IdUsuarioRegular", _password.ObtenerConsecutivoToken());

            var response = context.QuerySingle<int>("sp_RegistrarSolicitud", parameters);

            if (response <= 0)
                return UnprocessableEntity("No se registró su solicitud correctamente");

            return Ok(response);
        }
    }
}
