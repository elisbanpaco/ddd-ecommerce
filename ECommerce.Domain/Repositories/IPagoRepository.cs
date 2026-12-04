namespace ECommerce.Domain.Repositories
{
    public interface IPagoRepository
    {
        Task<Pago> GetIdAsync(Guid id);
        Task<IEnumerable<Pago>> GetAllAsync();
        Task UpdateAsync(Pago pago);
        Task DeleteAsync(Guid id);

    }
}
