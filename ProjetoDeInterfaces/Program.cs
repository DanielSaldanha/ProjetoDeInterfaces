using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoDeInterfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            Interface i = new Calculadora();
            Console.WriteLine(i.Soma(1, 2));

            Somas s = new Calculadora();
            s.Escrever();
        }
    }
}
