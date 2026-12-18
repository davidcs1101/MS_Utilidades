using System.Net;
using System.Net.Sockets;

namespace Utilidades.Servicios.Http.Seguridad
{
    /// <summary>
    /// Evita que un webhook (cuya URL la define un tercero) llegue a la red interna: loopback, redes privadas,
    /// link-local y metadata de nube (169.254.169.254). Se valida la IP ya resuelta al momento de conectar,
    /// lo que tambien cubre el DNS rebinding.
    /// </summary>
    public static class ProteccionSsrf
    {
        public static bool EsDireccionPublica(IPAddress direccion)
        {
            if (direccion.IsIPv4MappedToIPv6)
                direccion = direccion.MapToIPv4();

            if (IPAddress.IsLoopback(direccion) || direccion.Equals(IPAddress.Any) || direccion.Equals(IPAddress.IPv6Any)
                || direccion.Equals(IPAddress.None))
                return false;

            var bytes = direccion.GetAddressBytes();

            if (direccion.AddressFamily == AddressFamily.InterNetworkV6)
            {
                if (direccion.IsIPv6LinkLocal || direccion.IsIPv6SiteLocal || direccion.IsIPv6Multicast)
                    return false;
                return (bytes[0] & 0xFE) != 0xFC; //fc00::/7 (direcciones locales unicas)
            }

            return !(bytes[0] == 0
                || bytes[0] == 10
                || bytes[0] == 127
                || (bytes[0] == 100 && bytes[1] >= 64 && bytes[1] <= 127) //100.64.0.0/10 (CGNAT)
                || (bytes[0] == 169 && bytes[1] == 254)                   //link-local y metadata de nube
                || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                || (bytes[0] == 192 && bytes[1] == 168)
                || (bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 0)
                || (bytes[0] == 198 && (bytes[1] == 18 || bytes[1] == 19))
                || bytes[0] >= 224);                                      //multicast y reservadas
        }

        /// <summary>
        /// Para SocketsHttpHandler.ConnectCallback: resuelve el host y solo conecta a direcciones publicas.
        /// </summary>
        public static async ValueTask<Stream> ConectarSoloDestinosPublicosAsync(SocketsHttpConnectionContext contexto, CancellationToken cancelacion)
        {
            var host = contexto.DnsEndPoint.Host;
            var direcciones = await Dns.GetHostAddressesAsync(host, cancelacion);
            var permitidas = direcciones.Where(EsDireccionPublica).ToArray();
            if (permitidas.Length == 0)
                throw new HttpRequestException($"El destino '{host}' no resuelve a una direccion publica permitida.");

            var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                await socket.ConnectAsync(permitidas, contexto.DnsEndPoint.Port, cancelacion);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }
    }
}
