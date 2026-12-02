namespace ECommerce.Domain
{
    public class Pedido
    {
        public Guid Id { get; private set; }
        public Guid Producto { get; private set; }
        public Guid Pago { get; private set; }
        public DateTime create_at { get; private set; }
    }
}
