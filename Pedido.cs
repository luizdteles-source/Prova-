using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Pedido
    {
        public double ValorTotal;

        public virtual double CalcularEntrega()
        {
            return 0;
        }
    }
}
