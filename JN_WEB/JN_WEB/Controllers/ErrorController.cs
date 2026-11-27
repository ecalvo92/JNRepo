using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace JN_WEB.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult CapturarError()
        {
            var ex = HttpContext.Features.Get<IExceptionHandlerFeature>();

            if (ex?.Error.GetBaseException() is UnauthorizedAccessException)
            {
                HttpContext.Session.Clear();

                if (Request.Headers.XRequestedWith == "XMLHttpRequest")
                    return Unauthorized();

                return RedirectToAction("Login", "Home");
            }

            return View("Error");
        }
    }
}
