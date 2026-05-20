using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Professor:Pessoa
    {
        public decimal Salario{ get; set; }

         public override void Apresentar()
        {
            Console.WriteLine("eu sou "+Nome+" e meu salario é "+Salario);
        }
    }
}