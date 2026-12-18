namespace Utilidades.Servicios.Firmas.Interfaces
{
    /// <summary>
    /// Firma de webhooks con HMAC-SHA256. La firma cubre "{timestamp}.{cuerpo}" (timestamp en segundos unix),
    /// de modo que el receptor pueda comprobar el origen, que el contenido no fue alterado y rechazar reenvios antiguos.
    /// </summary>
    public interface IFirmadorWebhook
    {
        /// <summary>Genera un secreto aleatorio de 256 bits con prefijo "whsec_".</summary>
        string GenerarSecreto();

        /// <summary>Calcula la firma (hexadecimal en minusculas) de "{timestamp}.{cuerpo}" con el secreto indicado.</summary>
        string Firmar(string secreto, long timestamp, byte[] cuerpo);

        /// <summary>Valor de la cabecera de firma: "v1={firma}".</summary>
        string ConstruirCabecera(string secreto, long timestamp, byte[] cuerpo);

        /// <summary>
        /// Verifica una cabecera de firma en tiempo constante y valida que el timestamp este dentro de la tolerancia.
        /// Referencia para los receptores y para pruebas.
        /// </summary>
        bool Verificar(string? cabeceraFirma, string secreto, long timestamp, byte[] cuerpo, int toleranciaSegundos = 300, DateTimeOffset? ahora = null);
    }
}
