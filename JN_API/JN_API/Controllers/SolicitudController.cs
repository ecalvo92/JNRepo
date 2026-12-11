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
                return NotFound(new ResponseApi { Mensaje = "No hay solicitudes en este momento" });

            return Ok(response);
        }

        [HttpGet]
        [Route("ConsultarSolicitudesAdmin")]
        public IActionResult ConsultarSolicitudesAdmin()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var response = context.Query<SolicitudResponseModel>("sp_ConsultarSolicitudesAdmin", parameters);

            if (!response.Any())
                return NotFound(new ResponseApi { Mensaje = "No hay solicitudes en este momento" });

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
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se canceló su solicitud correctamente" });

            return Ok(new ResponseApi { Mensaje = "Se canceló su solicitud correctamente" });
        }

        [HttpPut]
        [Route("ResolverSolicitudAdmin")]
        public IActionResult ResolverSolicitudAdmin(ResolverSolicitudModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdSolicitud", model.IdSolicitud);
            parameters.Add("@IdUsuarioAdmin", _password.ObtenerConsecutivoToken());
            parameters.Add("@Solucion", model.Solucion);

            var response = context.Execute("sp_ResolverSolicitud", parameters);

            if (response <= 0)
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se resolvió la solicitud correctamente" });

            return Ok(new ResponseApi { Mensaje = "Se resolvió la solicitud correctamente" });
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
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se registró su solicitud correctamente" });

            return Ok(new SolicitudResponseModel { IdSolicitud = response });
        }
    }
}
