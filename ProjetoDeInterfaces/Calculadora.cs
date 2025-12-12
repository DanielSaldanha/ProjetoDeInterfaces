using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoDeInterfaces
{
    class Calculadora : Somas,Interface
    {
        public int Soma(int a, int b)
        {
            base.Escrever();
            return a + b;
        }
        public override void Escrever()
        {
            Console.WriteLine("Soma efetuada com sucesso");
        }
    }
}
