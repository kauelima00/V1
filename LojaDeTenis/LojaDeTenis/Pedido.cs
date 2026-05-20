using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    internal class Pedido 
    {
        public int NumPedido;
        public decimal Valor;
        public string FormaP;
        public Cliente Cliente;
        
        public void CalcularTotal(List<Produtos> produtos)
        {
            
            //Falta termina essa parte
        }
        public void FinalizarPedido()
        {
            Console.WriteLine("Forma de Pagamento");
            Console.WriteLine("[1] - Dinheiro");
            Console.WriteLine("[2] - Cartão de Débito");
            Console.WriteLine("[3] - Cartão de Crédito");
            Console.WriteLine("[4] - Pix");
        }

        internal void ExibirPedido()
        {
            ;
        }
    }
}
