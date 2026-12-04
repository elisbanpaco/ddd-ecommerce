using ECommerce.Domain;

namespace ECommerce.Application.DTOs
{
    public record CreatePagoDto(TipoPago Tipo, decimal Monto);
    public record PagoDto(Guid IdPago, TipoPago Tipo, decimal Monto, DateTime CreateAt);
}
