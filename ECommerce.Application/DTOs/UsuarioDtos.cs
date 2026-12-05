namespace ECommerce.Application.DTOs
{
    public record UsuarioDto(Guid IdUsuario, string Nombre, string Apellidos, string Correo, byte[] HashPassword, string Salt );
    public record CreateUsuarioDto (string Nombre, string Apellidos, string Correo, string Password);
    public record UpdateUsuarioDto (string? Nombre = null, string? Apellidos=null);
    public record DeleteUsuarioDto (Guid IdUsuario);
}
