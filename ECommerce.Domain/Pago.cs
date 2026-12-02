using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain
{
    public class Pago
    {
        public Guid id { get; private set; }
        public string tipo { get; private set; }
        public decimal monto { get; private set; }
        public DateTime create_at { get; private set; }
        public DateTime update_at { get; private set; }
    }
}
