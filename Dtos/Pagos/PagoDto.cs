namespace Utilidades.Dtos.Pagos
{
    /// <summary>
    /// Pago recibido por una plataforma de pago (un registro por transacción). Es el contrato que consumen los demás
    /// microservicios al recibir el evento PAGOCREADO (que solo trae el Id). Plataforma y estado van como texto porque
    /// los enumeradores pertenecen al microservicio de pagos. No incluye datos del pagador.
    /// </summary>
    public class PagoDto
    {
        public int Id { get; set; }
        public Guid CodigoTransaccion { get; set; }
        public string IdTransaccion { get; set; } = null!;
        public string Plataforma { get; set; } = null!;
        public int EmpresaId { get; set; }
        public string? IdsOrigen { get; set; }
        public string? Producto { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal? Valor { get; set; }
        public decimal? PorcentajeIva { get; set; }
        public decimal? ValorIva { get; set; }
        public string EstadoPago { get; set; } = null!;
        public int UsuarioCreadorId { get; set; }
        public DateTime FechaCreado { get; set; }
        public int? UsuarioModificadorId { get; set; }
        public DateTime? FechaModificado { get; set; }
    }
}
