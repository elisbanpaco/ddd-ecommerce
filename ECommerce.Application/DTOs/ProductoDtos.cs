using ECommerce.Domain;

namespace ECommerce.Application.DTOs
{
    public  record CreateProductoDto(string NombreProducto, int Cantidad, decimal Precio, string? Descripcion=null);
    public record UpdateProductoDto(string? NombreProducto= null, int? cantidad= null, decimal? Preci= null, string? Descripcion=null);
    public record DeleteProductoDto(Guid IdProducto);
}
