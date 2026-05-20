using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Aluno:Pessoa
    {
        public double Nota { get; set; }

         public override void Apresentar()
        {
            Console.WriteLine("eu sou "+Nome+" e minha nota é "+Nota);
        }
    }
}