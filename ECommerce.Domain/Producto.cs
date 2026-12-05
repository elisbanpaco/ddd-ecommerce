using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace ECommerce.Domain
{
    public enum CategoriaProducto
    {
        Electronica = 1,
        Ropa = 2,
        Alimentos = 3,
        Deportes = 4,
        Libros =5,
        Otros = 6
    }
    public class Producto
    {
        public Guid IdProducto { get; private set; }
        public string NombreProducto { get; private  set; }
        public int Cantidad { get; private set; }
        public decimal Precio { get; private set; }
        public string Descripcion { get; private set; }
        public CategoriaProducto Categoria { get; private set; }
        public DateTime CreateAt { get; private set; }
        public DateTime UpdateAt { get; private set; }

        public Producto(string nombreProducto, int cantidad, decimal precio, string descripcion, CategoriaProducto categoria)
        {
            if (string.IsNullOrWhiteSpace(nombreProducto))
            {
                throw new ArgumentException("Se necesita un nombre para el producto.");
            }

            if (cantidad < 0)
            {
                throw new ArgumentException("La cantidad no puede ser un numero negativo.");
            }

            if (precio < 0m)
            {
                throw new ArgumentException("El precio no puede ser negativo.");
            }

            if (!Enum.IsDefined(categoria))
            {
                throw new AggregateException("Elija una de las opciones disponibles");
            }

            IdProducto = Guid.NewGuid();
            NombreProducto = nombreProducto;
            Cantidad = cantidad;
            Precio = precio;
            Descripcion = descripcion;
            Categoria = categoria ;
            CreateAt = DateTime.UtcNow;
            UpdateAt = DateTime.UtcNow;

        }

        public void AumentarStock(int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("Cantidad debe ser positivo");
            }

            Cantidad = checked(Cantidad + cantidad);
            UpdateAt = DateTime.UtcNow;
        }

        public void DescontarStock(int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("Cantidad debe ser positivo.");
            }

            if (cantidad > Cantidad)
            {
                throw new InvalidOperationException("Stock insuficiente");
            }

            Cantidad = checked(Cantidad - cantidad);
            UpdateAt = DateTime.UtcNow;
        }

        public void CambiarPrecio(decimal precio)
        {
            if (precio< 0)
            {
                throw new ArgumentException("El precio no puede ser negativo.");
            }
            Precio = precio;
            UpdateAt= DateTime.UtcNow;
        }

        public void ActualizarProducto (string? nombre, decimal? precio, string? descripcion)
        {
            if (nombre is not null)
            {
                NombreProducto = nombre;
            }
            if (precio is not null)
            {
                CambiarPrecio(precio.Value);
            }

        }

    }
}
