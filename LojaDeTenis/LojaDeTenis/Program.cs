using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float opcao;

            Tenis tenis = new Tenis();
            Cliente cliente = new Cliente();
            Pedido pedido = new Pedido();
            Tenis T = new Tenis();


            Console.WriteLine("======LOJA DE TENIS======");
            Console.WriteLine("-------------------------");
            Console.WriteLine("[1] - Tênis");
            Console.WriteLine("[2] - Cliente");
            Console.WriteLine("[3] - Funcionário");
            Console.WriteLine("[4] - Pedido");
            Console.WriteLine("[0] - Sair");

            opcao = float.Parse(Console.ReadLine());

            if (opcao == 1)
            {
               T.Menu();
            }
            else if (opcao == 2)
            {
               cliente.Menu();
            }
        }
    }
}
