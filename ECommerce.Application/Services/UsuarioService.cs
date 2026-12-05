using ECommerce.Application.DTOs;
using ECommerce.Domain;
using ECommerce.Domain.Repositories;

namespace ECommerce.Application.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _Usuariorepository;
        public UsuarioService(IUsuarioRepository usuarioRepository )
        {
            _Usuariorepository = usuarioRepository;
        }

        public async Task CreateUsuario(CreateUsuarioDto dto)
        {
            var crearUsuario = new Usuario(dto.Nombre, dto.Apellidos, dto.Correo, dto.Password);
            await _Usuariorepository.AddAsync(crearUsuario);
        }
    }
}
