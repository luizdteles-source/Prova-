using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class ContaPoupanca : Conta
    {
        public void Render()
        {
            Depositar(50);
        }
    }
}