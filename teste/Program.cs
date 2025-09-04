using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace teste
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Filho f = new Filho { nome = "Maria", sobrenome = "Campos" };
            f.exibirNome();
        }
        public class Pai
        {
            public string sobrenome;
        }
        public class Filho : Pai
        {
            public string nome;

            public void exibirNome()
            {
                Console.WriteLine($"{nome} {sobrenome}");
            }
        }
    }
}
