namespace ECommerce.Domain.Repositories
{
    public interface IProductoRepository
    {
        Task<Producto> GetIdAsync(Guid id);
        Task<IEnumerable<Producto>> GetAllAsync();
        Task UpdateAsync(Producto producto);
        Task DeleteAsync(Guid id);
        Task AddAsync(Producto producto);
    }
}
