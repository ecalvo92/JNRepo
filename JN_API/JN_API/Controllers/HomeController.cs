using Dapper;
using JN_API.Models;
using JN_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace JN_API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {
        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@CorreoElectronico", model.CorreoElectronico);

            var response = context.QueryFirstOrDefault<UsuarioResponseModel>("sp_IniciarSesion", parameters);

            if (response == null || !BCrypt.Net.BCrypt.Verify(model.Contrasenna, response.Contrasenna))
                return NotFound(new ResponseApi { Mensaje = "No se validó la información correctamente" });

            response.Contrasenna = string.Empty;
            response.Token = _password.GenerarToken(response.IdUsuario, response.IdRol, response.NombreCompleto);

            return Ok(response);
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(RegisterRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@Identificacion", model.Identificacion);
            parameters.Add("@NombreCompleto", model.NombreCompleto);
            parameters.Add("@CorreoElectronico", model.CorreoElectronico);
            parameters.Add("@Contrasenna", model.Contrasenna);

            var response = context.Execute("sp_RegistrarUsuario", parameters);

            if (response <= 0)
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se registró la información correctamente" });

            return Ok(new ResponseApi { Mensaje = "Se registró la información correctamente" });
        }

        [HttpPost]
        [Route("Forgot")]
        public IActionResult Forgot(ForgotRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            //Validar que el usuario exista
            var parameters = new DynamicParameters();
            parameters.Add("@CorreoElectronico", model.CorreoElectronico);

            var response = context.QueryFirstOrDefault<UsuarioResponseModel>("sp_ConsultarCorreo", parameters);

            if (response == null)
                return NotFound(new ResponseApi { Mensaje = "No se validó la información correctamente" });

            //Mecanismo de recuperación
            var horas = 1;
            var usuarioId = _password.Cifrar(response.IdUsuario.ToString(), TimeSpan.FromHours(horas));
            var linkCorreo = _configuration.GetValue<string>("Variables:LinkForgot") + usuarioId;

            //Enviar correo electrónico
            var html = System.IO.File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Template", "RecuperarAcceso.html"))
                .Replace("{{NOMBRE}}", System.Net.WebUtility.HtmlEncode(response.NombreCompleto))
                .Replace("{{LINK}}", System.Net.WebUtility.HtmlEncode(linkCorreo))
                .Replace("{{HORAS}}", horas.ToString());

            _password.EnviarCorreo(model.CorreoElectronico, "Recuperación de Acceso", html);
            return Ok(new ResponseApi { Mensaje = "Se envió un correo para recuperar el acceso" });
        }

        [HttpPut]
        [Route("ChangePassword")]
        public IActionResult ChangePassword(ChangePasswordRequestModel model)
        {
            string usuarioId = _password.Descifrar(model.UsuarioId);

            if (string.IsNullOrEmpty(usuarioId))
                return UnprocessableEntity(new ResponseApi { Mensaje = "El enlace no es válido o ya expiró" });

            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@UsuarioId", usuarioId);
            parameters.Add("@Contrasenna", model.ContrasennaNueva);
            var response = context.Execute("sp_ActualizarContrasenna", parameters);

            if (response <= 0)
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se actualizó la información correctamente" });

            return Ok(new ResponseApi { Mensaje = "Se actualizó la información correctamente" });
        }

    }
}
