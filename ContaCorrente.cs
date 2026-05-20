using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class ContaCorrente : Conta
    {
        public double Taxa = 5;

        public override void Sacar(double valor)
        {
            Saldo -= valor + Taxa;
        }
    }
}