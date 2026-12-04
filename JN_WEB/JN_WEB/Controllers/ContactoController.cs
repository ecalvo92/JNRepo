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
    }
}
