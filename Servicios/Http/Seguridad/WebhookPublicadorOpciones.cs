namespace Utilidades.Servicios.Http.Seguridad
{
    public class WebhookPublicadorOpciones
    {
        public bool PermitirHttp { get; set; }
        public bool PermitirDestinosPrivados { get; set; }
        public int TimeoutSegundos { get; set; } = 15;
    }
}
