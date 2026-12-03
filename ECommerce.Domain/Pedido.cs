namespace ECommerce.Domain
{
    public class Pedido
    {
        public Guid IdPedido { get; private set; }
        public Guid Producto { get; private set; }
        public Guid Pago { get; private set; }
        public Guid Usuario { get; private set; }
        public DateTime CreateAt { get; private set; }

        public Pedido(Guid producto, Guid pago, Guid usuario)
        {
            if (producto == Guid.Empty)
            {
                throw new ArgumentException("El ID de producto no puede estar vacio.");
            }
            if (pago == Guid.Empty)
            {
                throw new ArgumentException("El ID de pago no puede estar vacio.");
            }

            IdPedido = Guid.NewGuid();
            Producto = producto;
            Pago = pago;
            CreateAt = DateTime.UtcNow;
            Usuario = usuario;
        }

    }
}
