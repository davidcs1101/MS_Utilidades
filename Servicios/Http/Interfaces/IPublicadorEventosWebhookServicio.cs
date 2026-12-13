namespace Utilidades.Servicios.Http.Interfaces
{
    public interface IPublicadorEventosWebhookServicio
    {
        Task<HttpResponseMessage> PublicarActualizacion(string url, string tipoEvento, string payload = "");
    }
}
