namespace Utilidades.Servicios.Http.Interfaces
{
    public interface IPublicadorEventosWebhookServicio
    {
        /// <summary>
        /// Envia el cuerpo (JSON ya serializado) a la URL del tercero firmado con HMAC-SHA256.
        /// Lanza excepcion si el destino no responde 2xx, para que la cola reintente.
        /// </summary>
        /// <param name="url">URL destino del webhook.</param>
        /// <param name="tipoEvento">Nombre publico del evento (cabecera X-PAL-Event).</param>
        /// <param name="payload">Cuerpo JSON exacto que se envia y se firma.</param>
        /// <param name="idEntrega">Identificador estable de la entrega (X-PAL-Delivery-Id); los reintentos lo conservan.</param>
        /// <param name="secreto">Secreto de firma en claro.</param>
        Task PublicarActualizacion(string url, string tipoEvento, string payload, string idEntrega, string secreto);
    }
}
