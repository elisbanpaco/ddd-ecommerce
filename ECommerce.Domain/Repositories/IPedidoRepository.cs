namespace ECommerce.Domain.Repositories
{
    public interface IPedidoRepository
    {
        Task<Pedido> GetByIdAsync(int id);
        Task AddAsync (Pedido pedido);
        Task DeleteAsync(Guid id);
       
    }
}
