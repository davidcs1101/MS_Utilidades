namespace Utilidades.Helpers
{
    public static class UrlWebhookHelper
    {
        /// <summary>
        /// Una URL de webhook debe ser absoluta, http o https, y sin credenciales incrustadas (usuario:clave@).
        /// </summary>
        public static bool EsValida(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;

            return (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                && string.IsNullOrEmpty(uri.UserInfo);
        }
    }
}
