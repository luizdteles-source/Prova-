using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _20_05_26
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public virtual void Apresentar()
        {
            Console.WriteLine("eu sou "+Nome+" e minha idade é "+Idade);
        }
    }
}