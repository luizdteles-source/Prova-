using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class PedidoExpresso : Pedido
    {
        public override double CalcularEntrega()
        {
            return 25;
        }
    }
}