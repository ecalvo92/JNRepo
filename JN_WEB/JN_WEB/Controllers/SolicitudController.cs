using JN_WEB.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;

namespace JN_WEB.Controllers
{
    public class SolicitudController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        [HttpGet]
        public IActionResult Bandeja()
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ConsultarSolicitudesUsuario";

            var response = client.GetAsync(url).Result;
            var datos = response.Content.ReadFromJsonAsync<List<SolicitudResponse>>().Result;

            ViewBag.Mensaje = datos?.FirstOrDefault()?.Mensaje;

            return View(datos);
        }

        [HttpPost]
        public IActionResult CancelarSolicitud(int id)
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/CancelarSolicitudUsuario?id=" + id;

            var response = client.DeleteAsync(url).Result;
            var datos = response.Content.ReadAsStringAsync().Result;

            return Json(datos);
        }

        [HttpGet]
        public IActionResult AgregarSolicitud()
        {
            return View();
        }


    }
}
