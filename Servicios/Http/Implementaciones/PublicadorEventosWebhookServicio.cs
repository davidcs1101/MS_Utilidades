using System.Net.Http.Headers;
using System.Text;
using Utilidades.Excepciones;
using Utilidades.Servicios.Firmas.Interfaces;
using Utilidades.Servicios.Http.Interfaces;
using Utilidades.Servicios.Http.Seguridad;

namespace Utilidades.Servicios.Http.Implementaciones
{
    public class PublicadorEventosWebhookServicio : IPublicadorEventosWebhookServicio
    {
        private const int MaximoCaracteresError = 500;

        private readonly HttpClient _httpClient;
        private readonly IFirmadorWebhook _firmadorWebhook;
        private readonly WebhookPublicadorOpciones _opciones;

        public PublicadorEventosWebhookServicio(HttpClient httpClient, IFirmadorWebhook firmadorWebhook, WebhookPublicadorOpciones opciones)
        {
            _httpClient = httpClient;
            _firmadorWebhook = firmadorWebhook;
            _opciones = opciones;
        }

        public async Task PublicarActualizacion(string url, string tipoEvento, string payload, string idEntrega, string secreto)
        {
            if (string.IsNullOrWhiteSpace(secreto))
                throw new InvalidOperationException(Textos.Webhooks.MENSAJE_WEBHOOK_SIN_SECRETO);

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttps && !(_opciones.PermitirHttp && uri.Scheme == Uri.UriSchemeHttp)))
                throw new InvalidOperationException(Textos.Webhooks.MENSAJE_WEBHOOK_URL_NO_PERMITIDA);

            //Se serializa una sola vez: los bytes que se firman son exactamente los que se envian.
            var cuerpo = Encoding.UTF8.GetBytes(payload ?? string.Empty);
            //La firma se calcula en cada intento (no al encolar) para que los reintentos no queden fuera de la ventana del receptor.
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            using var solicitud = new HttpRequestMessage(HttpMethod.Post, uri) { Content = new ByteArrayContent(cuerpo) };
            solicitud.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
            solicitud.Headers.TryAddWithoutValidation("X-Webhook-Event", tipoEvento);
            solicitud.Headers.TryAddWithoutValidation("X-Webhook-Delivery-Id", idEntrega);
            solicitud.Headers.TryAddWithoutValidation("X-Webhook-Timestamp", timestamp.ToString());
            solicitud.Headers.TryAddWithoutValidation("X-Webhook-Signature", _firmadorWebhook.ConstruirCabecera(secreto, timestamp, cuerpo));
            solicitud.Headers.UserAgent.ParseAdd("Webhook/1.0");

            using var respuesta = await _httpClient.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead);
            if (respuesta.IsSuccessStatusCode)
                return;

            var detalle = await LeerCuerpoLimitadoAsync(respuesta);
            throw new SolicitudHttpException(Textos.Webhooks.MENSAJE_WEBHOOK_ERROR_ENTREGA((int)respuesta.StatusCode, detalle));
        }

        //La respuesta viene de un tercero: se lee un maximo de caracteres para no guardar ni cargar cuerpos enormes.
        private static async Task<string> LeerCuerpoLimitadoAsync(HttpResponseMessage respuesta)
        {
            try
            {
                await using var flujo = await respuesta.Content.ReadAsStreamAsync();
                using var lector = new StreamReader(flujo);
                var buffer = new char[MaximoCaracteresError];
                var leidos = await lector.ReadBlockAsync(buffer, 0, buffer.Length);
                return new string(buffer, 0, leidos);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
