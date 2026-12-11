using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace JN_API.Services
{
    public class PasswordService(IConfiguration _configuration, IHttpContextAccessor _httpContext, HttpClient _httpClient) : IPasswordService
    {
        private readonly byte[] Key = Convert.FromBase64String("sy+v61jJHH5tZTjth2g+PwKpfUiNXWA0ImlUWxikTKUedfPEC6zrkDSzsneTbfkTXJnaEchH7BcVBF4XkqIMDw==");

        public string Cifrar(string userId, TimeSpan vigencia)
        {
            var payload = Encoding.UTF8.GetBytes($"{userId}|{DateTime.UtcNow.Add(vigencia).Ticks}");
            using (var aes = Aes.Create())
            using (var hmac = new HMACSHA256(Key.AsSpan(32).ToArray()))
            {
                aes.Key = Key.AsSpan(0, 32).ToArray();
                aes.GenerateIV();
                var cifrado = aes.CreateEncryptor().TransformFinalBlock(payload, 0, payload.Length);

                var datos = new byte[16 + cifrado.Length + 32];
                Buffer.BlockCopy(aes.IV, 0, datos, 0, 16);
                Buffer.BlockCopy(cifrado, 0, datos, 16, cifrado.Length);
                Buffer.BlockCopy(hmac.ComputeHash(datos, 0, 16 + cifrado.Length), 0, datos, 16 + cifrado.Length, 32);

                return Convert.ToBase64String(datos).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            }
        }

        public string Descifrar(string token)
        {
            try
            {
                var b64 = token.Replace('-', '+').Replace('_', '/');
                var datos = Convert.FromBase64String(b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '='));
                if (datos.Length < 16 + 16 + 32) return string.Empty;

                int largoMac = datos.Length - 32;
                using (var hmac = new HMACSHA256(Key.AsSpan(32).ToArray()))
                {
                    var macEsperado = hmac.ComputeHash(datos, 0, largoMac);
                    int diff = 0;
                    for (int i = 0; i < 32; i++) diff |= macEsperado[i] ^ datos[largoMac + i];
                    if (diff != 0) return string.Empty;
                }

                using (var aes = Aes.Create())
                {
                    aes.Key = Key.AsSpan(0, 32).ToArray();
                    aes.IV = datos.AsSpan(0, 16).ToArray();
                    var plano = aes.CreateDecryptor().TransformFinalBlock(datos, 16, largoMac - 16);
                    var partes = Encoding.UTF8.GetString(plano).Split('|');

                    if (DateTime.UtcNow.Ticks > long.Parse(partes[1])) return string.Empty;
                    return partes[0];
                }
            }
            catch { return string.Empty; }
        }

        public async Task EnviarCorreo(string to, string subject, string htmlBody)
        {
            var cuenta = _configuration.GetValue<string>("Variables:CuentaCorreo") ?? string.Empty;
            var clave = _configuration.GetValue<string>("Variables:ClaveCorreo") ?? string.Empty;

            if (string.IsNullOrEmpty(clave))
                return;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Web JN", cuenta));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(cuenta, clave);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public string GenerarToken(int idUsuario, int idRol, string nombreCompleto)
        {
            var claims = new[]
            {
                new System.Security.Claims.Claim("IdUsuario", idUsuario.ToString()),
                new System.Security.Claims.Claim("IdRol", idRol.ToString()),
                new System.Security.Claims.Claim("NombreCompleto", nombreCompleto)
            };
            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:SecretKey")!));
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: _configuration.GetValue<string>("Variables:JwtIssuer"),
                audience: _configuration.GetValue<string>("Variables:JwtAudience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );
            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }

        public int ObtenerConsecutivoToken()
        {
            var valor = _httpContext.HttpContext?.User.FindFirstValue("IdUsuario");
            return int.TryParse(valor, out var id) ? id : 0;
        }

        public int ObtenerRolToken()
        {
            var valor = _httpContext.HttpContext?.User.FindFirstValue("IdRol");
            return int.TryParse(valor, out var id) ? id : 0;
        }

        public string ObtenerNombreToken()
        {
            var valor = _httpContext.HttpContext?.User.FindFirstValue("NombreCompleto");
            return valor ?? string.Empty;
        }

        public async Task<bool?> EsMensajeInapropiadoAsync(string mensaje)
        {
            string apiKey = _configuration.GetValue<string>("Variables:ApiKey") ?? string.Empty;
            string prompt = $"¿El siguiente mensaje contiene insultos graves, amenazas, contenido sexual o discurso de odio? Palabras levemente informales NO se consideran inapropiadas. Mensaje: {mensaje}";

            StringContent content = new(
                JsonSerializer.Serialize(new
                {
                    systemInstruction = new
                    {
                        parts = new[] { new { text = "Eres un moderador de contenido para una plataforma universitaria de Costa Rica. Conoces el español costarricense y sus regionalismos. Responde ÚNICAMENTE con 'true' si el mensaje contiene insultos, amenazas, acoso, contenido sexual o discurso de odio (incluyendo jerga costarricense ofensiva como 'maje', 'zángano', 'patán' usados como insulto directo hacia alguien). Responde 'false' si el mensaje es apropiado. Nada más." } }
                    },
                    contents = new[]
                    {
                        new { parts = new[] { new { text = prompt } } }
                    },
                    generationConfig = new { temperature = 0, topK = 1, maxOutputTokens = 5 }
                }),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}",
                content);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                return null;
            }

            using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            string respuesta = doc.RootElement
                                  .GetProperty("candidates")[0]
                                  .GetProperty("content")
                                  .GetProperty("parts")[0]
                                  .GetProperty("text")
                                  .GetString()!
                                  .Trim()
                                  .ToLower()
                                  .Replace(".", "")
                                  .Replace(",", "");

            // "false" takes priority — only block when the model explicitly says "true"
            if (respuesta.Contains("false")) return false;
            if (respuesta.Contains("true")) return true;

            return null;
        }

        public async Task<bool?> EsConversacionDeportivaAsync(string mensaje)
        {
            string apiKey = _configuration.GetValue<string>("Variables:ApiKey") ?? string.Empty;

            StringContent content = new(
                JsonSerializer.Serialize(new
                {
                    systemInstruction = new
                    {
                        parts = new[] { new { text = "Eres un clasificador de temas para una plataforma universitaria de Costa Rica. Responde ÚNICAMENTE con 'true' si el mensaje trata sobre deportes (fútbol, equipos, partidos, resultados, jugadores, apuestas deportivas, etc.). Responde 'false' en cualquier otro caso, incluyendo usos no deportivos de palabras como 'partido' o 'liga'. Nada más." } }
                    },
                    contents = new[]
                    {
                new { parts = new[] { new { text = $"Mensaje: {mensaje}" } } }
                    },
                    generationConfig = new { temperature = 0, topK = 1, maxOutputTokens = 5 }
                }),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}",
                content);

            if (!response.IsSuccessStatusCode)
                return null;

            using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            string respuesta = doc.RootElement
                                  .GetProperty("candidates")[0]
                                  .GetProperty("content")
                                  .GetProperty("parts")[0]
                                  .GetProperty("text")
                                  .GetString()!
                                  .Trim()
                                  .ToLower();

            if (respuesta.Contains("false")) return false;
            if (respuesta.Contains("true")) return true;

            return null;
        }
    }
}