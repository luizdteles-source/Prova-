using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Desenvolvedor:Funcionarios
    {
        public override double CalcularBonus()
        {
            return Salario *0.10;
        }
    }
}