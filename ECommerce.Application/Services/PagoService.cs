using ECommerce.Application.DTOs;
using ECommerce.Domain;
using ECommerce.Domain.Repositories;

namespace ECommerce.Application.Services
{
    public class PagoService
    {
        private readonly IPagoRepository _pagoRepository;

        public PagoService(IPagoRepository pagoRepository)
        {
            _pagoRepository = pagoRepository;
        }

        public async Task<PagoDto> CrearAsync(CreatePagoDto dto)
        {
            var pago = new Pago(dto.Tipo, dto.Monto);

            await _pagoRepository.AddAsync(pago);

            return new PagoDto(pago.IdPago, pago.Tipo, pago.Monto, pago.CreateAt);
        }

    }
}
