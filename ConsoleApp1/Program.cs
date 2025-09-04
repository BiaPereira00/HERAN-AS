using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace herança
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro c = new Carro { qtdPorta = 4, volante = "sim", qtdVidro = 6, anoFab = 2024, comb = "gasolina", preco = 18000000, cor = "cinza", modelo = "Nivus", marca = "Volkswagen" };
            c.exibir();
        }
        public class Veiculo
        {
            public int qtdRodas;
            public double ptcMotor;

            public void Mover()
            {
                Console.WriteLine("O veículo se move");
            }
           
        }
        public class Carro : Veiculo
        {
            public int qtdPorta;
            public string volante;
            public int qtdVidro;
            public int anoFab;
            public string comb;
            public double preco;
            public string cor;
            public string modelo;
            public string marca;

            public void Acelerar()
            {
                Console.WriteLine("O carro acelera");
            }
            public void Freiar()
            {
                Console.WriteLine("O carro freia");
            }

            public void exibir()
            {
                Console.WriteLine($"O carro {modelo}, da marca: {marca},tem {qtdPorta} portas, possui volante: {volante}, tem {qtdVidro} vidros, foi fabricado em {anoFab}, usa {comb}, custa: {preco}, tem a cor {cor},  ");
            }

        }
    }
}
