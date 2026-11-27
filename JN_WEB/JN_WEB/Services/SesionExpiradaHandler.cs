using System.Net;

namespace JN_WEB.Services
{
    public class SesionExpiradaHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException("La sesión expiró o el token no es válido");

            return response;
        }
    }
}
