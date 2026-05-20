using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Funcionarios
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

public virtual double CalcularBonus()
        {
            return 0;
        }
    }
}