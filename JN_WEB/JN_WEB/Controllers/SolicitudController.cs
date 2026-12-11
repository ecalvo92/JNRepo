using JN_WEB.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Headers;

namespace JN_WEB.Controllers
{
    public class SolicitudController(HttpClient _httpClient, IConfiguration _configuration, IWebHostEnvironment _env) : Controller
    {
        [HttpGet]
        public IActionResult Bandeja()
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ConsultarSolicitudesUsuario";

            var response = client.GetAsync(url).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;
                return View(new List<SolicitudResponseModel>());
            }

            var datos = response.Content.ReadFromJsonAsync<List<SolicitudResponseModel>>().Result;
            return View(datos);
        }

        [HttpPost]
        public IActionResult CancelarSolicitud(int id)
        {
            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/CancelarSolicitudUsuario?id=" + id;

            var response = client.DeleteAsync(url).Result;
            var datos = response.Content.ReadFromJsonAsync<ResponseApi>().Result;

            return Json(datos?.Mensaje);
        }

        [HttpPost]
        public IActionResult ResolverSolicitud(int id, string solucion)
        {
            var model = new ResolverSolicitudModel
            {
                IdSolicitud = id,
                Solucion = solucion
            };

            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ResolverSolicitudAdmin";

            var response = client.PutAsJsonAsync(url, model).Result;
            var datos = response.Content.ReadFromJsonAsync<ResponseApi>().Result;

            return Json(datos?.Mensaje);
        }

        [HttpGet]
        public IActionResult AgregarSolicitud()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AgregarSolicitud(SolicitudRequestModel model, [Required(ErrorMessage = "El PDF es obligatorio")] IFormFile Imagen)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var client = _httpClient;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/RegistrarSolicitudUsuario";

            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;
                return View(model);
            }

            var idSolicitud = response.Content.ReadFromJsonAsync<SolicitudResponseModel>().Result!.IdSolicitud;
            var carpeta = Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "Storage", "pdfs"));
            GuardarPDF(Imagen, idSolicitud, carpeta);

            return RedirectToAction("Bandeja", "Solicitud");
        }

        private static void GuardarPDF(IFormFile archivo, int idSolicitud, string carpeta)
        {
            if (archivo != null && archivo.Length > 0)
            {
                Directory.CreateDirectory(carpeta);

                var ruta = Path.Combine(carpeta, $"{idSolicitud}.pdf");

                using var stream = new FileStream(ruta, FileMode.Create);
                archivo.CopyTo(stream);
            }
        }


    }
}
