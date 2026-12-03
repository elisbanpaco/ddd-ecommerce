using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain
{
    public enum TipoPago
    {
        yape = 1,
        tarjeta = 2,
        efectivo = 3,
        otro = 4
    }
    public class Pago
    {
        public Guid IdPago { get; private set; }
        public TipoPago Tipo { get; private set; }
        public decimal Monto { get; private set; }
        public DateTime CreateAt { get; private set; }
        public Pago(TipoPago tipo, decimal monto)
        {
            if (monto <= 0.0m)
            {
                throw new ArgumentException("El valor de monto no puede ser negativo o igual a cero.");
            }

            if (!Enum.IsDefined(tipo))
            {
                throw new ArgumentException("No puede ser una opcion fuera de lo establecido.");
            }

            IdPago = Guid.NewGuid();
            Tipo = tipo;
            Monto = monto;
            CreateAt = DateTime.UtcNow;
        }

        public void limiteYape(TipoPago tipo, decimal monto)
        {
            if (monto < 20000.0m && tipo == TipoPago.yape)
            {
                throw new ArgumentException("El monto para yape solo puede ser como maximo 200000 por transaccion limite.");
            }
        }

    }


}
