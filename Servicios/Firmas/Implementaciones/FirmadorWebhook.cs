using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Utilidades.Servicios.Firmas.Interfaces;

namespace Utilidades.Servicios.Firmas.Implementaciones
{
    public class FirmadorWebhook : IFirmadorWebhook
    {
        private const string PrefijoSecreto = "whsec_";
        private const string VersionFirma = "v1";

        public string GenerarSecreto()
        {
            return PrefijoSecreto + Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        }

        public string Firmar(string secreto, long timestamp, byte[] cuerpo)
        {
            if (string.IsNullOrEmpty(secreto))
                throw new ArgumentException("El secreto de firma es obligatorio.", nameof(secreto));
            ArgumentNullException.ThrowIfNull(cuerpo);

            var prefijo = Encoding.UTF8.GetBytes(timestamp.ToString(CultureInfo.InvariantCulture) + ".");
            var contenido = new byte[prefijo.Length + cuerpo.Length];
            Buffer.BlockCopy(prefijo, 0, contenido, 0, prefijo.Length);
            Buffer.BlockCopy(cuerpo, 0, contenido, prefijo.Length, cuerpo.Length);

            var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secreto), contenido);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        public string ConstruirCabecera(string secreto, long timestamp, byte[] cuerpo)
        {
            return $"{VersionFirma}={Firmar(secreto, timestamp, cuerpo)}";
        }

        public bool Verificar(string? cabeceraFirma, string secreto, long timestamp, byte[] cuerpo, int toleranciaSegundos = 300, DateTimeOffset? ahora = null)
        {
            if (string.IsNullOrWhiteSpace(cabeceraFirma) || string.IsNullOrEmpty(secreto))
                return false;

            var ahoraUnix = (ahora ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
            if (Math.Abs(ahoraUnix - timestamp) > toleranciaSegundos)
                return false;

            var esperada = Encoding.ASCII.GetBytes(Firmar(secreto, timestamp, cuerpo));

            foreach (var parte in cabeceraFirma.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var elementos = parte.Split('=', 2);
                if (elementos.Length != 2 || elementos[0] != VersionFirma)
                    continue;

                var recibida = Encoding.ASCII.GetBytes(elementos[1].Trim().ToLowerInvariant());
                if (recibida.Length == esperada.Length && CryptographicOperations.FixedTimeEquals(recibida, esperada))
                    return true;
            }

            return false;
        }
    }
}
