using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Diretor:Professor
    {
         public override void Apresentar()
        {
            Console.WriteLine("Eu sou "+Nome+" e meu salario é "+Salario);
            
        }
    }
}