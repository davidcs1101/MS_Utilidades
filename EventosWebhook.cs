namespace Utilidades
{
    /// <summary>Nombres publicos de los eventos que reciben los programas externos por webhook (cabecera X-PAL-Event).</summary>
    public static class EventosWebhook
    {
        /// <summary>El cuerpo es la foto completa del pago; sirve tanto para creacion como para cambio de estado.</summary>
        public const string PAGO_ESTADO = "pago.estado";
    }
}
