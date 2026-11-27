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

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                ViewBag.Mensaje = "No hay solicitudes en este momento.";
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
            var datos = response.Content.ReadAsStringAsync().Result;

            return Json(datos);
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
                ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
                return View(model);
            }

            var idSolicitud = response.Content.ReadFromJsonAsync<int>().Result;
            var carpeta = Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "Storage", "pdfs"));
            GuardarPDF(Imagen, idSolicitud, carpeta);

            ViewBag.Mensaje = "La solicitud se registró correctamente";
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
