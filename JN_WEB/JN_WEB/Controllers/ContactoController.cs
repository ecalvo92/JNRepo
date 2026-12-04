using JN_WEB.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;

namespace JN_WEB.Controllers
{
    public class ContactoController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        [HttpGet]
        public IActionResult Chat()
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Contacto/ConsultarSolicitudesChat";

            var response = client.GetAsync(url).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;
                return View(new List<SolicitudChatModel>());
            }

            var datos = response.Content.ReadFromJsonAsync<List<SolicitudChatModel>>().Result;

            ViewBag.Token = HttpContext.Session.GetString("Token");
            ViewBag.UrlHub = _configuration.GetValue<string>("Variables:UrlHub");
            ViewBag.IdUsuario = HttpContext.Session.GetInt32("ConsecutivoUsuario");

            return View(datos);
        }

        [HttpGet]
        public IActionResult ConsultarMensajes(int idSolicitud)
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));

            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Contacto/ConsultarMensajes?idSolicitud=" + idSolicitud;

            var response = client.GetAsync(url).Result;

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return Unauthorized();

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            var json  = response.Content.ReadAsStringAsync().Result;
            return Content(json, "application/json");
        }
    }
}
