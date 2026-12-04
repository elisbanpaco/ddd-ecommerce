namespace ECommerce.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetIdUsuario(Guid id);
        Task DeleteAsync(Guid id);
        Task UpdateAsync(Usuario usuario);
        Task AddAsync(Usuario usuario);
    }
}
