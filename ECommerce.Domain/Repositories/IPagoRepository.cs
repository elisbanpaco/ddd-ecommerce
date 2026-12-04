namespace ECommerce.Domain.Repositories
{
    public interface IPagoRepository
    {
        Task<Pago> GetByIdAsync(Guid id);
        Task<IEnumerable<Pago>> GetAllAsync();
        Task UpdateAsync(Pago pago);
        Task AddAsync (Pago pago);
        Task DeleteAsync(Guid id);

    }
}
