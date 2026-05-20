using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Conta
    {
       public string Titular { get; set; }
       public int Numero { get; set; }
       protected double Saldo { get; set; }
       public double VerSaldo()
        {
            return Saldo;
        }
       public void Depositar(double valor)
        {
            Saldo += valor;
        }
  
    
       public virtual void Sacar(double valor)
        {
            Saldo -= valor;
        }
   
}
}
